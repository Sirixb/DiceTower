using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragAreaRoulette : MonoBehaviour, IDragHandler, IEndDragHandler
{
    public Vector3 startDragPosition;
    public Vector3 endDragPosition;
    public float initialTime;
    public float finalTime;
    public bool isDragging;
    public float speed;


    public event Action<float> OnEndDragAction;
    /// <summary>
    /// Handles the drag and end drag events
    /// </summary>
    /// <param name="eventData">Event data of the drag</param>
    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging)
        {
            initialTime = Time.time;
            startDragPosition = Input.mousePosition;
            isDragging = true;
        }
    }
    /// <summary>
    /// Handles the end drag event
    /// </summary>
    /// <param name="eventData">Event data of the end drag</param>
    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        endDragPosition = Input.mousePosition;
        finalTime = Time.time;
        speed = CalculateSpeed();
        OnEndDragAction?.Invoke(speed);
        //gameObject.SetActive(false);
    }
    /// <summary>
    /// Calculates the speed of the drag
    /// </summary>
    /// <returns>Speed of the drag</returns>
    public float CalculateSpeed()
    {
        float distance = Vector3.Distance(startDragPosition, endDragPosition) *
            (startDragPosition.x - endDragPosition.x) / Mathf.Abs((startDragPosition.x - endDragPosition.x));
        float timeElapsed = finalTime - initialTime;
        return distance / timeElapsed / 30;
    }
}