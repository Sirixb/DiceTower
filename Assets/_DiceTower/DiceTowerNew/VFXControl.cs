using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace DiceTowerNew
{
    public class VFXControl : PoolManagedBehavior
    {
        [Header("Particlesystem")]
        [SerializeField] private float size = 1f;
        [SerializeField] private bool autoDestroy = false;
        [SerializeField] private float timeToDestroy = 3f;

        [Header("Render component in particlesystem")]
        [SerializeField] private string sortingLayer = "Game";
        [SerializeField] private int orderInLayer = 20;
        Transform parentTransform;

        public float Size { get { return size; } set {  size = value; } }
        private void Start()
        {
            parentTransform = transform;
            Vector3 parentScale = parentTransform.localScale;

            ChangeZiseAndParticlesOptions(parentTransform);

            if (autoDestroy)
                StartCoroutine(Destroy());
        }

        private void ChangeZiseAndParticlesOptions(Transform parentTransform)
        {
            parentTransform.localScale = new Vector3(size, size, size);

            for (int i = 0; i < parentTransform.childCount; i++)
            {
                Transform childTransform = parentTransform.GetChild(i);

                Vector3 childScale = childTransform.localScale;

                //childTransform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

                ParticleSystem particleSystem = childTransform.GetComponent<ParticleSystem>();

                if (particleSystem != null)
                {
                    Renderer renderer = particleSystem.GetComponent<Renderer>();

                    if (renderer != null)
                    {
                        // Modificar el sorting layer ID y el order in layer del Renderer
                        renderer.sortingLayerID = SortingLayer.NameToID(sortingLayer);
                        renderer.sortingOrder = orderInLayer;
                    }
                }

                ChangeZiseAndParticlesOptions(childTransform);
            }
        }

        private IEnumerator Destroy()
        {
            yield return new WaitForSeconds(timeToDestroy);
            GameObject.Destroy(gameObject);
        }

        //private void Update()
        //{
        //    Debug.Log(":::::::::<color=red>Delete</color> this ");
        //    if (Input.GetKeyDown(KeyCode.Space))
        //    {
        //        ChangeZiseAndParticlesOptions(parentTransform);
        //        Debug.Log("space");
        //    }
        //}
    }
}
