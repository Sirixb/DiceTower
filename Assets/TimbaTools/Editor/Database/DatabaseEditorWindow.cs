using System;
using System.Collections;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Timba.Database
{
    public class DatabaseEditorWindow : OdinMenuEditorWindow
    {
        private static DatabaseEditorSettings settings;
        protected Dictionary<string, Definition> tempDefinitions;
        
        [MenuItem("Timba/Database Editor")]
        private static void OpenWindow()
        {
            GetWindow<DatabaseEditorWindow>().Show();
        }

        protected override OdinMenuTree BuildMenuTree()
        {
            if (settings == null)
            {
                // Look for an existing Settings file
                string[] settingsFiles = AssetDatabase.FindAssets("DatabaseEditorSettings");
                if (settingsFiles.Length > 1)
                {
                    settings = AssetDatabase.LoadAssetAtPath<DatabaseEditorSettings>(
                        AssetDatabase.GUIDToAssetPath(settingsFiles[0]));
                }
                else
                {
                    settings = ScriptableObject.CreateInstance<DatabaseEditorSettings>();
                    AssetDatabase.CreateAsset(settings, "Assets/_content/Databases/DatabaseEditorSettings.asset");
                    AssetDatabase.SaveAssets();
                }
                
            }
            tempDefinitions = new Dictionary<string, Definition>();
            var tree = new OdinMenuTree(supportsMultiSelect: false);
            
            // Add the settings menu
            tree.Add("Settings", settings, EditorIcons.SettingsCog);
            if (!AssetDatabase.IsValidFolder(settings.DATABASES_FOLDER))
            {
                Debug.LogErrorFormat("The databases folder '{0}' doesnt exist. Create it or change the value at DATABASES_FOLDER int the DatabaseEditorWindow settings");
            }
            
            // Add a menu for each Database
            AddDatabaseMenu(tree, CharacterDefinition.FOLDER_NAME, new CreateNewCharacterDefinition(this));
            AddDatabaseMenu(tree, PartDefinition.FOLDER_NAME, new CreateNewDefinition<PartDefinition>(tempDefinitions, "part"));
            AddDatabaseMenu(tree, ItemDefinition.FOLDER_NAME, new CreateNewDefinition<ItemDefinition>(tempDefinitions, "item"));
            AddDatabaseMenu(tree, CharacterRigDefinition.FOLDER_NAME, new CreateNewDefinition<CharacterRigDefinition>(tempDefinitions, "rig"));
            tree.Add($"{CharacterRigDefinition.FOLDER_NAME}/Create New Skin", new CreateNewSkin(this), EditorIcons.Plus);
            
            return tree;
        }

        private void AddDatabaseMenu(OdinMenuTree tree, string databaseName, ICreateNewDefinition createNewInstance)
        {
            string databaseFolder = $"{settings.DATABASES_FOLDER}/{databaseName}";
            if (!AssetDatabase.IsValidFolder(databaseFolder))
            {
                AssetDatabase.CreateFolder(settings.DATABASES_FOLDER, databaseName);
            }
            IEnumerable<OdinMenuItem> newMenu = tree.AddAllAssetsAtPath($"{databaseName}", databaseFolder, typeof(ScriptableObject), true, true);
            newMenu.SortMenuItemsByName();
            createNewInstance.SetIdByIndex(newMenu.Count());
            tree.Add($"{databaseName}/Create New", createNewInstance, EditorIcons.Plus);
        }

        protected override void OnBeginDrawEditors()
        {
            OdinMenuTreeSelection selected = this.MenuTree != null ? this.MenuTree.Selection : null;
            SirenixEditorGUI.BeginHorizontalToolbar();
            GUILayout.FlexibleSpace();
            if (SirenixEditorGUI.ToolbarButton("Delete Current"))
            {
                ItemDefinition entryToDelete = selected.SelectedValue as ItemDefinition;
                string path = AssetDatabase.GetAssetPath(entryToDelete);
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.SaveAssets();
            }

            SirenixEditorGUI.EndHorizontalToolbar();
            base.OnBeginDrawEditors();
        }

        // Clean up the temporary definitions object
        protected override void OnDestroy()
        {
            base.OnDestroy();
            foreach (ScriptableObject temp in tempDefinitions.Values)
            {
                if (temp != null)
                {
                    DestroyImmediate(temp);
                }
            }
        }

        public class CreateNewDefinition<T> : ICreateNewDefinition where T : Definition 
        {
            [InlineEditor(ObjectFieldMode = InlineEditorObjectFieldModes.Hidden)]
            public T definition;

            public string idPrefix;
            
            public T GetDefinition => definition;

            public CreateNewDefinition(Dictionary<string, Definition> tempDefinitions, string idPrefix)
            {
                this.idPrefix = idPrefix;
                definition = ScriptableObject.CreateInstance<T>();
                tempDefinitions[typeof(T).Name] = definition;
            }

            [Button("Create", ButtonSizes.Large), GUIColor(0.4f, 1f, 0.8f)]
            public void CreateNew()
            {
                FieldInfo field = typeof(T).GetField("FOLDER_NAME");
                string definitionTypeFolder = (string) field.GetValue(null);
            
                AssetDatabase.CreateAsset(definition, $"{settings.DATABASES_FOLDER}/{definitionTypeFolder}/{definition.FileName}.asset");
                AssetDatabase.SaveAssets();

                definition = ScriptableObject.CreateInstance<T>();
            }

            public void SetIdByIndex(int index)
            {
                definition.definitionId = $"{idPrefix}{index}";
            }
        }

        public interface ICreateNewDefinition
        {
            void SetIdByIndex(int index);
        }

        public class CreateNewCharacterDefinition : ICreateNewDefinition
        {
            [InlineEditor(ObjectFieldMode = InlineEditorObjectFieldModes.Hidden)]
            public CharacterDefinition definition;

            private const string ID_PREFIX = "character";
            private DatabaseEditorWindow m_databaseEditorWindow; 
            
            public CreateNewCharacterDefinition(DatabaseEditorWindow databaseEditorWindow)
            {
                m_databaseEditorWindow = databaseEditorWindow;
                definition = ScriptableObject.CreateInstance<CharacterDefinition>();
                databaseEditorWindow.tempDefinitions[typeof(CharacterDefinition).Name] = definition;
            }

            [Button("Create", ButtonSizes.Large), GUIColor(0.4f, 1f, 0.8f)]
            public void CreateNew()
            {
                AssetDatabase.CreateAsset(definition, $"{settings.DATABASES_FOLDER}/{CharacterDefinition.FOLDER_NAME}/{definition.FileName}.asset");
                AssetDatabase.SaveAssets();

                definition = ScriptableObject.CreateInstance<CharacterDefinition>();
                m_databaseEditorWindow.tempDefinitions[typeof(CharacterDefinition).Name] = definition;
            }

            public void SetIdByIndex(int index)
            {
                definition.definitionId = $"{ID_PREFIX}{index}";
            }
        }
        
        public class CreateNewSkin
        {
            [AssetList(AutoPopulate = true)]
            public CharacterRigDefinition characterRig;
            public Species species;
            public GameObject psbFile;
                
            private DatabaseEditorWindow m_databaseEditorWindow; 
            
            public CreateNewSkin(DatabaseEditorWindow databaseEditorWindow)
            {
                m_databaseEditorWindow = databaseEditorWindow;
            }
            
            [Button(ButtonSizes.Large), GUIColor(0.4f, 0.4f, 1)]
            public void CreateFromPSBFile()
            {
                // Create Character
                Skin newSkin = new Skin();
                newSkin.species = species;
                newSkin.parts = new PartDefinition[7];
                
                // Create parts
                int nextPartIndex = m_databaseEditorWindow.MenuTree.GetMenuItem("Parts").ChildMenuItems.Count();
                foreach (PartType partType in Enum.GetValues(typeof(PartType)))
                {
                    PartDefinition newPartDefinition = ScriptableObject.CreateInstance<PartDefinition>();
                    newPartDefinition.partType = partType;
                    newPartDefinition.gameplayPrefab = psbFile;
                    newPartDefinition.displayName = $"{species} {partType}";
                    newPartDefinition.definitionId = $"{"part"}{nextPartIndex}";
                    nextPartIndex++;
                    AssetDatabase.CreateAsset(newPartDefinition, $"{settings.DATABASES_FOLDER}/{PartDefinition.FOLDER_NAME}/{newPartDefinition.FileName}.asset");
                    newSkin.parts[(int) partType] = newPartDefinition;
                }
                AssetDatabase.SaveAssets();
                if (characterRig.skins == null)
                {
                    characterRig.skins = new Skin[1];
                }
                characterRig.skins = characterRig.skins.Append(newSkin).ToArray();
            }
        }

    }
}