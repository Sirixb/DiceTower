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

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging)
        {
            initialTime = Time.time;
            startDragPosition = Input.mousePosition;
            isDragging = true;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        endDragPosition = Input.mousePosition;
        finalTime = Time.time;
        speed = CalculateSpeed();
        OnEndDragAction?.Invoke(speed);
        //gameObject.SetActive(false);
    }

    public float CalculateSpeed()
    {
        float distance = Vector3.Distance(startDragPosition, endDragPosition) *
            (startDragPosition.x - endDragPosition.x) / Mathf.Abs((startDragPosition.x - endDragPosition.x));
        float timeElapsed = finalTime - initialTime;
        return distance / timeElapsed / 30;
    }
}