using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycasterDice : MonoBehaviour
{
	private void Update()
	{
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

		RaycastHit hit;
		if (Physics.Raycast(ray, out hit))
		{
			// Aquí se detectó una colisión con un collider
			// Puedes obtener información sobre el objeto golpeado y realizar acciones específicas en función de ello.
			GameObject objectHit = hit.collider.gameObject;

			Debug.Log(objectHit.name);
			// Por ejemplo, puedes verificar si el objeto golpeado es uno de los colliders de los lados del dado.
			// if (objectHit.CompareTag("LadoDado"))
			// {
			// 	// Aquí puedes realizar acciones específicas para ese lado del dado.
			// 	// Por ejemplo, cambiar el material, activar una animación, etc.
			// }
		}
	}


}
