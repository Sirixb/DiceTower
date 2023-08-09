using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class TowerMapUI : MonoBehaviour
    {
        [SerializeField] private ScrollRect _scroll;
        [SerializeField] private RectTransform _rowsParent;

        [SerializeField] private RectTransform _levelNode_TEST;
        [SerializeField] private TowerMapDecoratorUI _floorSeparatorPrefab;
        [SerializeField] private TowerMapDecoratorUI _nodePlaceholderPrefab;

        [SerializeField] private Sprite[] _Icons_Test;
        [SerializeField] private TowerMapFloorUI _rowPrefab_TEST;
        [SerializeField] private ContentSizeFitter _contentSizeFitter;
        [SerializeField] private RectTransform _scrollContent;

        [SerializeField] private GameObject freeSpace;
        public GameObject PopupBankrupt;

        private List<TowerMapFloorUI> _floors;
        [SerializeField] private bool _hasQuestionMark;

        [SerializeField] private GameObject backButton;

        [SerializeField] List<TowerSkin> towerSkins = new List<TowerSkin>();

        private List<GameObject> _decorations;

        [System.Serializable]
        public class TowerSkin
        {
            public Sprite _mainFloorSeparator;

            public Sprite[] _T1NodePlaceHolderSprite;
            public Sprite[] _T1FloorSeparatorSprites;
        }


        private void OnEnable()
        {
            backButton?.SetActive(true);
        }

        public void Init(TowerFloorInfo[] floorsData, Action<int, int> onRoomNodeClickCallback)
        {
            if (_floors == null)
            {
                _decorations = new List<GameObject>();
                _floors = new List<TowerMapFloorUI>();
            }

#if !UNITY_EDITOR
			_hasQuestionMark = true;
#endif

            _scroll.verticalNormalizedPosition = 0;

            DestroyAllObjects();

            gameObject.SetActive(true);

            var floorsLength = floorsData.Length;

            var nodeDecoratorIndex = 0;

            int towerIndex = PlayerPrefs.GetInt("Dungeon", 0);

            for (int i = 0; i < floorsLength; i++)
            {
                var separator = Instantiate(_floorSeparatorPrefab, _rowsParent);

                var floorSeparatorIndex = UnityEngine.Random.Range(0, towerSkins[towerIndex]._T1FloorSeparatorSprites.Length);

                separator.SetSprite(i == 0 ? towerSkins[towerIndex]._mainFloorSeparator : towerSkins[towerIndex]._T1FloorSeparatorSprites[floorSeparatorIndex]);

                _decorations.Add(separator.gameObject);

                var row = Instantiate(_rowPrefab_TEST, _rowsParent).GetComponent<TowerMapFloorUI>();

                row.name = "Row: " + (i + 1);

                _floors.Add(row);

                var roomCount = floorsData[i].RoomTypes.Length;

                if(nodeDecoratorIndex == towerSkins[towerIndex]._T1NodePlaceHolderSprite.Length)
                {
                    nodeDecoratorIndex = 0;
                }
                
                for (int j = 0; j < roomCount; j++)
                {
                    if (roomCount <= 2 && j == 0 && i + 1 < floorsLength)
                    {
                        var nodePlaceholder = Instantiate(_nodePlaceholderPrefab, row.transform);

                        nodePlaceholder.SetSprite(towerSkins[towerIndex]._T1NodePlaceHolderSprite[nodeDecoratorIndex]);

                        _decorations.Add(nodePlaceholder.gameObject);
                    }

                    var room = floorsData[i].RoomTypes[j];

                    var nodeTest = Instantiate(_levelNode_TEST).GetComponent<TowerRoomNodeUI>();

                    nodeTest.name = $"Row:{i}_Floor:{j}";

                    row.AddNode(nodeTest);


                    var rowIndex = i;
                    var roomIndex = j;

                    nodeTest.OnClick = () =>
                    {
                        onRoomNodeClickCallback(rowIndex, roomIndex);
                    };

                    // testing, please remove this.
                    if (room == RoomType.Combat)
                    {
                        nodeTest.SetIcon(_Icons_Test[0], TowerNodeSize.Normal, false);
                    }
                    else if (room == RoomType.Treasure)
                    {
                        nodeTest.SetIcon(_Icons_Test[1], TowerNodeSize.Normal, _hasQuestionMark);
                    }
                    else if (room == RoomType.NPC)
                    {
                        nodeTest.SetIcon(_Icons_Test[2], TowerNodeSize.Normal, _hasQuestionMark);
                    }
                    else if (room == RoomType.PVP)
                    {
                        nodeTest.SetIcon(_Icons_Test[3], TowerNodeSize.Normal, _hasQuestionMark);
                    }
                    else if (room == RoomType.Boss)
                    {
                        nodeTest.SetIcon(_Icons_Test[4], TowerNodeSize.Big, false);
                    }


                    if (roomCount <= 2 && j + 1 == roomCount && i + 1 < floorsLength)
                    {
                        var nodePlaceholder = Instantiate(_nodePlaceholderPrefab, row.transform);
                        nodePlaceholder.SetSprite(towerSkins[towerIndex]._T1NodePlaceHolderSprite[nodeDecoratorIndex]);

                        _decorations.Add(nodePlaceholder.gameObject);
                    }
                }

                nodeDecoratorIndex++;
            }

            _contentSizeFitter.gameObject.SetActive(false);

            Transform originalParent = freeSpace.transform.parent;
            freeSpace.transform.SetParent(null);
            freeSpace.transform.SetParent(originalParent);

            StartCoroutine(UpdateFitter());
        }

        private IEnumerator UpdateFitter()
        {
            yield return null;

            _contentSizeFitter.gameObject.SetActive(true);

            yield return null;

            var sizeDelta = _rowsParent.sizeDelta;

            sizeDelta.y = sizeDelta.y / 2;
            _scrollContent.sizeDelta = sizeDelta;
        }

        public void UpdateNodeLockState(TowerFloorInfo[] floorsData, int currentFloorIndex)
        {

            for (int i = 0; i < floorsData.Length; i++)
            {
                for (int j = 0; j < floorsData[i].RoomTypes.Length; j++)
                {
                    var node = _floors[i].GetNode(j);
                    node.SetUnlockState(currentFloorIndex == i,currentFloorIndex > i);
                    node.SetGlowOpacity(currentFloorIndex == i ? 1 : 0);
                    node.SetIconOpacity(currentFloorIndex > i ? 0.4f : 1);
#if !UNITY_EDITOR
                    node.QuestionMarkOff(currentFloorIndex > i);
#endif
                }

            }

            //Update vertical scroll position to show next floor:
            float auxVerticalPos = currentFloorIndex / (floorsData.Length - 1f);
            _scroll.verticalNormalizedPosition = auxVerticalPos;
        }

        private void OnDisable()
        {
            backButton?.SetActive(false);
        }

        // TODO: call this when the run ends, to destroy all objects.
        public void DestroyAllObjects()
        {
            for (int i = 0; i < _floors.Count; i++)
            {
                Destroy(_floors[i].gameObject);
            }

            for (int i = 0; i < _decorations.Count; i++)
            {
                Destroy(_decorations[i]);
            }

            _decorations.Clear();
            _floors.Clear();
        }
    }
}