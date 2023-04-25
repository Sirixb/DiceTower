using System;
using System.Collections;
using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.DataClasses.DataScriptables;
using UnityEngine;
using UnityEngine.SceneManagement;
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
        private List<UILineRenderer> _lines;
        private bool _isLinesCreated = false;
        public event Action<int, int> OnLevelSelected;

        /// <summary>
        /// CreateMap creates the map UI displaying all the levels and connections between them.
        /// </summary>
        /// <param name="map"> Tower map to be created.</param>
        /// <param name="currentLayer"> Int representing the current floor in the tower.</param>
        /// <param name="previewsRoom"> Int representing the previews room.</param>
        public void CreateMap(TowerMap map, int currentLayer, int previewsRoom)
        {
            DestroyRooms();
            for (int i = 0; i < map.floors.Count; i++)
            {
                _layers.Add(Instantiate(levelLayer, roomsContainer.transform));
                _layers[^1].transform.SetAsFirstSibling();
                _levels.Add(new List<MapUILevel>());
                for (int j = 0; j < map.floors[i].RoomData.Count; j++)
                {
                    _levels[^1].Add(Instantiate(levelPrefab, _layers[^1].transform));

                    bool hasConnection = IsThisRoomActive(map, currentLayer, previewsRoom, i, j);
                    _levels[^1][^1].SetLevel(i, j, (RoomData)map.floors[i].RoomData[j].Clone(), currentLayer,
                        hasConnection);
                    _levels[^1][^1].OnLevelSelected += SelectLevel;
                }
            }

            StartCoroutine(CreateLinesDelayed(map, currentLayer));
        }

        /// <summary>
        /// Determines if a room is active.
        /// </summary>
        /// <param name="map">The map.</param>
        /// <param name="currentLayer">The current floor in the tower.</param>
        /// <param name="previewsRoom">The previews room in the tower.</param>
        /// <param name="roomLayer">The room's floor.</param>
        /// <param name="roomIndex">The room's index.</param>
        /// <returns>True if the room is active, false otherwise.</returns>
        private bool IsThisRoomActive(TowerMap map, int currentLayer, int previewsRoom, int roomLayer, int roomIndex)
        {
            if (currentLayer != roomLayer)
            {
                return false;
            }

            if (currentLayer > 0)
            {
                return map.floors[currentLayer - 1].RoomData[previewsRoom]
                    .connections.Contains(roomIndex);
            }
            else
            {
                return true;
            }
        }
        /// <summary>
        /// Creates lines that connect rooms.
        /// </summary>
        /// <param name="map">The map.</param>
        /// <param name="currentLayer">The current floor in the map.</param>
        private IEnumerator CreateLinesDelayed(TowerMap map, int currentLayer)
        {
            if (!_isLinesCreated)
            {
                DestroyLines();
                yield return new WaitForSeconds(1f);
                SetScrollLevel(((float)currentLayer / map.floors.Count));
                yield return new WaitForSeconds(1f);
                CreateLines(map, currentLayer);
                _isLinesCreated = true;
            }
            else
            {
                for (int i = 0; i < _lines.Count; i++)
                {
                    _lines[i].transform.SetAsFirstSibling();
                }
            }

            yield return new WaitForSeconds(2);
        }
        /// <summary>
        /// Destroys all lines.
        /// </summary>
        private void DestroyLines()
        {
            if (_lines != null && _lines.Count > 0)
            {
                for (int i = 0; i < _lines.Count; i++)
                {
                    Destroy(_lines[i].gameObject);
                }
            }
        }
        /// <summary>
        /// Creates all lines.
        /// </summary>
        /// <param name="map">The map.</param>
        /// <param name="currentLayer">The current floor in the map.</param>
        private void CreateLines(TowerMap map, int currentLayer)
        {
            _lines = new List<UILineRenderer>();
            Vector3 offset = new Vector3(-_levels[0][0].transform.parent.GetComponent<RectTransform>().sizeDelta.x / 2,
                0, 0);
            for (int i = 0; i < _levels.Count - 1; i++) //LAYER
            {
                for (int j = 0; j < _levels[i].Count; j++) //LEVELS
                {
                    List<int> connections = _levels[i][j].GetConnections();
                    for (int k = 0; k < connections.Count; k++)
                    {
                        _lines.Add(Instantiate(linePrefab, roomsContainer.transform));
                        _lines[^1].transform.SetAsFirstSibling();
                        _lines[^1].Points = new Vector2[]
                        {
                            new Vector3(_levels[i][j].GetComponent<RectTransform>().anchoredPosition.x,
                                _levels[i][j].transform.position.y - _levels[i][j].transform.parent.parent
                                    .GetComponent<RectTransform>().sizeDelta.y / 2, 0) + offset,
                            new Vector3(_levels[i + 1][connections[k]].GetComponent<RectTransform>().anchoredPosition.x,
                                _levels[i + 1][connections[k]].transform.position.y - _levels[i][j].transform.parent
                                    .parent.GetComponent<RectTransform>().sizeDelta.y / 2, 0) + offset
                        };
                    }


                    // for (int k = 0; k < _levels[i + 1].Count; k++) //lEVES OF NEXT LAYER
                    // {
                    //     lines.Add(Instantiate(linePrefab, roomsContainer.transform));
                    //     lines[^1].transform.SetAsFirstSibling();
                    //     lines[^1].Points = new Vector2[]
                    //     {
                    //         new Vector3(_levels[i][j].GetComponent<RectTransform>().anchoredPosition.x,
                    //             _levels[i][j].transform.position.y, 0) + offset,
                    //         new Vector3(_levels[i + 1][k].GetComponent<RectTransform>().anchoredPosition.x,
                    //             _levels[i + 1][k].transform.position.y, 0) + offset
                    //     };
                    // }
                }
            }
        }
        /// <summary>
        /// Selects a level.
        /// </summary>
        /// <param name="layer">The level's layer.</param>
        /// <param name="level">The level's index.</param>
        private void SelectLevel(int layer, int level)
        {
            OnLevelSelected?.Invoke(layer, level);
        }
        /// <summary>
        /// Destroys all rooms.
        /// </summary>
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
        /// <summary>
        /// Sets the scrollview level.
        /// </summary>
        /// <param name="value">The scrollview level.</param>
        public void SetScrollLevel(float value)
        {
            scrollView.verticalScrollbar.value = value;
        }
        
        public void OnBackButtonPressed()
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}