using Sirenix.OdinInspector;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Timba.Database
{
	/// <summary>A definition is one entry in a Database and is identified by an ID</summary>
	[System.Serializable]
	public abstract class Definition : ScriptableObject
	{
		public string definitionId;
		public string displayName;
		[TextArea] public string description;

		public static string FOLDER_NAME = "Definitions";

		public string GetFolderName()
		{
			return FOLDER_NAME;
		}

		#region RenameButton
#if UNITY_EDITOR
		[PropertyOrder(-9)]
		[HorizontalGroup("Split", 0.5f)]
		[Button("@\"Rename to: \" + FileName"), GUIColor(0.4f, 0.8f, 1)]
		public void RenameScriptableObject()
		{
			var path = AssetDatabase.GetAssetPath(this);
			AssetDatabase.RenameAsset(path, FileName);

		}
		
		public virtual string FileName
		{
			get
			{
				if (displayName == null)
				{
					displayName = "";
				}
				var trimmedName = System.Text.RegularExpressions.Regex.Replace(displayName, @"\s", "");
				return $"{definitionId}_{trimmedName}_ItemDef";
			}
		}
#endif
		#endregion
	}

}
