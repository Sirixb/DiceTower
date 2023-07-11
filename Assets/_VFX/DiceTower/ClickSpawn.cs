using DiceTowerNew;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ClickSpawn : MonoBehaviour
{
    public GameObject effectPrefab;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            //Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            //RaycastHit hit;

            //Vector3 screenPos = Camera.main.WorldToScreenPoint(Input.mousePosition);
            //Debug.Log("target is " + screenPos.x + " pixels from the left");
            //VFXManager.SpawnVFX(Consts.VFX.IDs.ClickButtom, screenPos, transform);

            //if (Physics.Raycast(ray, out hit))
            //{
            //    Debug.Log(hit.transform.name);
            //    Vector3 spawnPosition = hit.point;

            //    //Instantiate(effectPrefab, spawnPosition, Quaternion.identity);
            //    VFXManager.SpawnVFX(Consts.VFX.IDs.ClickButtom, spawnPosition, transform);
            //}
        }
    }
}