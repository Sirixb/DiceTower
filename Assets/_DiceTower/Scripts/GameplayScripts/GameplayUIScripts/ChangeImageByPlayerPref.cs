using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeImageByPlayerPref : MonoBehaviour
{
    [SerializeField] string id;
    [SerializeField] List<Sprite> sprites = new List<Sprite>();
    [SerializeField] Image backgroundImage;

    private void OnEnable()
    {
        ChangeBackgroundById(PlayerPrefs.GetInt(id, 0));
    }

    public void ChangeBackgroundById(int id)
    {
        backgroundImage.sprite = sprites[id];
    }

}
