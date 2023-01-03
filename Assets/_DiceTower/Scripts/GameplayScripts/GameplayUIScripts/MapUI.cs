using System;
using System.Collections;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses.DataScriptables;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using UnityEngine.UIElements;

namespace _DiceTower.Scripts.GameplayScripts.GameplayUIScripts
{
    public class MapUI : MonoBehaviour
    {
        [SerializeField] private ScrollRect scrollView;
        [SerializeField] private GameObject roomsContainer;
        [SerializeField] private MapUILevel levelPrefab;
        [SerializeField] private GameObject levelLayer;
        [SerializeField] private UILineRenderer linePrefab;
        private List<List<MapUILevel>> _levels;
        private List<GameObject> _layers;
        private List<UILineRenderer> lines;
        private bool _isLinesCreated = false;
        public event Action<int> OnLevelSelected;

        public void CreateMap(TowerMap map, int currentLayer)
        {
            DestroyRooms();
            for (int i = 0; i < map.layers.Count; i++)
            {
                _layers.Add(Instantiate(levelLayer, roomsContainer.transform));
                _layers[^1].transform.SetAsFirstSibling();
                _levels.Add(new List<MapUILevel>());
                for (int j = 0; j < map.layers[i].RoomData.Count; j++)
                {
                    _levels[^1].Add(Instantiate(levelPrefab, _layers[^1].transform));
                    _levels[^1][^1].SetLevel(i, j, map.layers[i].RoomData[j], currentLayer);
                    _levels[^1][^1].OnLevelSelected += SelectLevel;
                }
            }

            StartCoroutine(CreateLinesDelayed(map, currentLayer));
//SET THE SCROLL POSITION TU THE CURRENT LEVEL
            //    SetScrollLevel(1 - ((float)currentLayer / map.layers.Count));
            SetScrollLevel(((float)currentLayer / map.layers.Count));
        }

        private IEnumerator CreateLinesDelayed(TowerMap map, int currentLayer)
        {
            if (!_isLinesCreated)
            {
                DestroyLines();
                yield return new WaitForSeconds(0.5f);
                CreateLines(map, currentLayer);
                _isLinesCreated = true;
            }
            else
            {
                for (int i = 0; i < lines.Count; i++)
                {
                    lines[i].transform.SetAsFirstSibling();
                }
            }

            yield return new WaitForSeconds(2);
            SetScrollLevel(((float)currentLayer / map.layers.Count));
        }

        private void DestroyLines()
        {
            if (lines != null && lines.Count > 0)
            {
                for (int i = 0; i < lines.Count; i++)
                {
                    Destroy(lines[i].gameObject);
                }
            }
        }

        private void CreateLines(TowerMap map, int currentLayer)
        {
            lines = new List<UILineRenderer>();
            Vector3 offset = new Vector3(-_levels[0][0].transform.parent.GetComponent<RectTransform>().sizeDelta.x / 2,
                0, 0);
            for (int i = 0; i < _levels.Count - 1; i++) //LAYER
            {
                for (int j = 0; j < _levels[i].Count; j++) //LEVELS
                {
                    for (int k = 0; k < _levels[i + 1].Count; k++) //lEVES OF NEXT LAYER
                    {
                        lines.Add(Instantiate(linePrefab, roomsContainer.transform));
                        lines[^1].transform.SetAsFirstSibling();
                        lines[^1].Points = new Vector2[]
                        {
                            new Vector3(_levels[i][j].GetComponent<RectTransform>().anchoredPosition.x,
                                _levels[i][j].transform.position.y, 0) + offset,
                            new Vector3(_levels[i + 1][k].GetComponent<RectTransform>().anchoredPosition.x,
                                _levels[i + 1][k].transform.position.y, 0) + offset
                        };
                    }
                }
            }
        }

        private void SelectLevel(int level)
        {
            OnLevelSelected?.Invoke(level);
        }

        private void DestroyRooms()
        {
            if (_layers != null)
            {
                for (int i = 0; i < _layers.Count; i++)
                {
                    Destroy(_layers[i].gameObject);
                }
            }

            _layers = new List<GameObject>();
            _levels = new List<List<MapUILevel>>();
        }

        public void SetScrollLevel(float value)
        {
            scrollView.verticalScrollbar.value = value;
        }
    }
}