using Doozy.Runtime.UIManager;
using Doozy.Runtime.UIManager.Components;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GlowController : MonoBehaviour
{
    [SerializeField] private float offsetX = 0.2f;
    [SerializeField] private float offsetY = 0.2f;

    public void OnButtonHighlighted()
    {
        transform.localScale += new Vector3(offsetX,offsetY);
    }

    public void OnButtonUnhighlighted()
    {
        transform.localScale = new Vector3(1,1,1);
    }

    private void OnDisable()
    {
        OnButtonUnhighlighted();
    }


}
