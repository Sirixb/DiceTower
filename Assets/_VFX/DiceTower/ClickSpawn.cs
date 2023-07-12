using DiceTowerNew;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ClickSpawn : MonoBehaviour
{
    public Camera[] cameras;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            foreach (var item in cameras)
            {
                Debug.Log(item.name +" is active: "+item.isActiveAndEnabled);
                if (item.isActiveAndEnabled)
                {
                    Vector3 clickPosition = item.ScreenToWorldPoint(Input.mousePosition);
                    clickPosition.z = 0f;
                    VFXManager.SpawnVFX(Consts.VFX.IDs.ClickButtom, clickPosition, transform);
                    //VFXManager.SpawnVFXPool(Consts.VFX.IDs.ClickButtom, clickPosition, transform);
                }
            }
        }
    }
    //private void Update()
    //    {
    //        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
    //        {
    //            Vector2 touchPosition = Input.GetTouch(0).position;
    //            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(touchPosition), Vector2.zero);
    //            Debug.Log("touch");
    //            if (hit.collider != null && hit.collider.CompareTag("UI"))
    //            {
    //                Vector3 spawnPosition = Camera.main.ScreenToWorldPoint(touchPosition);
    //                spawnPosition.z = 0f;
    //                //Instantiate(particlePrefab, spawnPosition, Quaternion.identity);
    //                VFXManager.SpawnVFX(Consts.VFX.IDs.ClickButtom, spawnPosition, transform);


    //            }
    //        }
    //    }
}
