using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    public enum Event
    {
        OnPlayerDiceThrown,
        OnDicePairingEnd
    }

    public class EventsNotifier
    {
        private Dictionary<Event, Action<object>> _events;
        private Dictionary<object, List<Event>> _eventsOwner; // only the owners can trigger the event.

        public EventsNotifier()
        {
            _events = new Dictionary<Event, Action<object>>();
            _eventsOwner = new Dictionary<object, List<Event>>();
        }

        public void AddListener(Event evt, Action<object> listener)
        {
            if (_events.TryGetValue(evt, out var listenerList))
            {
                listenerList += listener;
            }
            else
            {
                _events.Add(evt, listener);
            }
        }

        public void RemoveListener(Event evt, Action<object> listener)
        {
            if (_events.TryGetValue(evt, out var listenersList))
            {
                listenersList -= listener;

                if (listenersList == null)
                {
                    _events.Remove(evt);
                }
            }
            else
            {
                Debug.Log($"Event {evt} doesn't have any listeners.");
            }
        }

        /// <summary>
        /// Only owners of an event can trigger events.
        /// </summary>
        public void CreateEvent<T>(T owner, Event evt)
        {
            if (!HasAnyOwnerEvent(evt))
            {
                if (_eventsOwner.TryGetValue(owner, out var evtList))
                {
                    evtList.Add(evt);
                }
                else
                {
                    _eventsOwner.Add(owner, new List<Event>() { evt });
                }
            }
            else
            {
                Debug.LogError($"Event {evt} already has an owner.");
            }
        }

        public void OnTriggerEvent<T>(T owner, Event evt, object data = null)
        {
            if (owner == null)
            {
                Debug.LogError("Null event owner");
                return;
            }

            if (_eventsOwner.ContainsKey(owner) && HasOwnerEvent(owner, evt))
            {
                _events[evt](data);
            }
            else
            {
                Debug.LogError($"Owner doesn't exist");
            }
        }

        private bool HasOwnerEvent<T>(T owner, Event evt)
        {
            if (_eventsOwner.TryGetValue(owner, out var evtList)) 
            {
                for (int i = 0; i < evtList.Count; i++)
                {
                    if (evtList[i] == evt)
                    {
                        return true;
                    }
                }
            }
            else
            {
                Debug.LogError($"Owner {owner.GetType().Name} has no events attached.");
            }

            return false;
        }

        private bool HasAnyOwnerEvent(Event e)
        {
            foreach (var item in _eventsOwner)
            {
                for (int i = 0; i < item.Value.Count; i++)
                {
                    if (item.Value[i] == e)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
