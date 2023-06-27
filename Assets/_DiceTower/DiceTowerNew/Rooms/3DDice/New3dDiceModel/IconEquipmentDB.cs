using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "DiceIcons", menuName = "ScriptableObjects/DiceIcons", order = 1)]
public class IconEquipmentDB : ScriptableObject
{
	[SerializeField] private string[] idIcon;
	[SerializeField] private Sprite[] faceIcon;

	public Dictionary<string, Sprite> diceIconsDB = new Dictionary<string, Sprite>();

	private void OnEnable()
	{
		// Debug.Log("onEnable");
		if (idIcon.Length != faceIcon.Length)
		{
			Debug.LogError("Los arrays idIcon y faceIcon no tienen la misma longitud.");
			return;
		}

		for (int i = 0; i < idIcon.Length; i++)
		{
			if (faceIcon[i] != null)
			{
				Sprite sprite = faceIcon[i];
				diceIconsDB[idIcon[i]] = sprite;
			}
			else
			{
				Debug.LogWarning("El elemento faceIcon en el índice " + i + " está vacío.");
			}
		}

		// ShowDictionaryContent();
	}
	
	public void ShowDictionaryContent()
	{
		foreach (KeyValuePair<string, Sprite> entry in diceIconsDB)
		{
			string id = entry.Key;
			Sprite sprite = entry.Value;

			Debug.Log("ID: " + id + ", Sprite: " + sprite.name);
		}
	}

	public Sprite GetSpriteById(string id)
	{
		if (diceIconsDB.ContainsKey(id))
		{
			return diceIconsDB[id];
		}
		else
		{
			Debug.LogWarning("Sprite with ID " + id + " not found.");
			return null;
		}
	}

}
