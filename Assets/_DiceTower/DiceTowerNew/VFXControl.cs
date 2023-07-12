using System;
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

        [Header("Render component in particlesystem")]
        [SerializeField] private string sortingLayer = "Game";
        [SerializeField] private int orderInLayer = 20;
        Transform parentTransform;

        private Vector3 initialScale;


        private void Start()
        {
            parentTransform = transform;
            // Acceder a la escala del GameObject padre
            Vector3 parentScale = parentTransform.localScale;

            ChangeZiseAndParticlesOptions(parentTransform);

        }

        private void ChangeZiseAndParticlesOptions(Transform parentTransform)
        {
            // Modificar la escala del GameObject padre
            parentTransform.localScale = new Vector3(size, size, size);

            // Acceder a la escala de los hijos del GameObject padre
            for (int i = 0; i < parentTransform.childCount; i++)
            {
                Transform childTransform = parentTransform.GetChild(i);

                // Acceder a la escala de cada hijo
                Vector3 childScale = childTransform.localScale;

                // Modificar la escala de cada hijo
                //childTransform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

                // Acceder al componente ParticleSystem del hijo
                ParticleSystem particleSystem = childTransform.GetComponent<ParticleSystem>();

                if (particleSystem != null)
                {
                    // Acceder al componente Renderer del ParticleSystem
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
