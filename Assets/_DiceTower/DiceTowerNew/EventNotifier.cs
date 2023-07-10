using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    

    public class EventsNotifier
    {
        private Dictionary<GameEvent, Func<object, Task>> _events;
        private Dictionary<object, List<GameEvent>> _eventsOwner; // only the owners can trigger the event.

        public EventsNotifier()
        {
            _events = new Dictionary<GameEvent, Func<object, Task>>();
            _eventsOwner = new Dictionary<object, List<GameEvent>>();
        }

        public void AddListener(GameEvent evt, Func<object, Task> listener)
        {
            if(listener != null)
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
            else
            {
                Debug.LogError($"Null callback for {evt}");
            }
        }

        public void RemoveListener(GameEvent evt, Func<object, Task> listener)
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
        public void CreateEvent<T>(T owner, GameEvent evt)
        {
            if (!HasAnyOwnerEvent(evt, out var evtOwner))
            {
                if (_eventsOwner.TryGetValue(owner, out var evtList))
                {
                    evtList.Add(evt);
                }
                else
                {
                    _eventsOwner.Add(owner, new List<GameEvent>() { evt });
                }
            }
            else if(!evtOwner.Equals(owner))
            {
                Debug.LogError($"Event {evt} already has an owner.");
            }
        }

        public async Task OnTriggerEvent<T>(T owner, GameEvent evt, object data = null)
        {
            if (owner == null)
            {
                Debug.LogError("Null event owner");
                return;
            }

            if (_eventsOwner.ContainsKey(owner) && HasOwnerEvent(owner, evt))
            {
                if(_events.TryGetValue(evt, out var callback))
                {
                   await callback?.Invoke(data);
                }
                else
                {
                    Debug.Log($"No listeners for {evt}");
                }
            }
            else
            {
                Debug.LogError($"Owner for event '{evt}', doesn't exist");
            }
        }

        private bool HasOwnerEvent<T>(T owner, GameEvent evt)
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

        private bool HasAnyOwnerEvent(GameEvent e, out object owner)
        {
            owner = null;

            foreach (var item in _eventsOwner)
            {
                for (int i = 0; i < item.Value.Count; i++)
                {
                    if (item.Value[i] == e)
                    {
                        owner = item.Key;

                        return true;
                    }
                }
            }

            return false;
        }

        internal void OnTriggerEvent<Data, UI>(CombatControllerBase<Data, UI> combatControllerBase, object onDoubleBet)
            where Data : CombatBaseData
            where UI : CombatUIBase
        {
            throw new NotImplementedException();
        }
    }
}
