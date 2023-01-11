using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public static class GameObjectExtensions 
{
    /// <summary>
    /// Set this object as selected using EventSystem.current.SetSelectedGameObject method
    /// </summary>
    /// <param name="gameObject"></param>
    /// <returns></returns>
    public static IEnumerator SetSelected(this GameObject gameObject) {
        if(EventSystem.current.currentSelectedGameObject != gameObject) {
            EventSystem.current.SetSelectedGameObject(null);
            yield return null;
            Debug.Log("GameObject::SetSelected selecting after a frame");
            EventSystem.current.SetSelectedGameObject(gameObject);
        }
    }
}
