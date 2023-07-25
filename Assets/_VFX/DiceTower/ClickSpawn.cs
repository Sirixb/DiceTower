using DiceTowerNew;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ClickSpawn : MonoBehaviour
{
    public Camera mainCamera;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 clickPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            clickPosition.z = 0f;
            VFXManager.SpawnVFX(Consts.VFX.IDs.ClickButtom, clickPosition, transform);
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_BasicTap);

        }
    }
}
