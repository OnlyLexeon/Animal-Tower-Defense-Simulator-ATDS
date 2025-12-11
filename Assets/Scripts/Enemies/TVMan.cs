using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TVMan : MonoBehaviour
{
    [Header("!")]
    public GameObject adPrefab;
    public Sprite image1;
    public Sprite image2;
    public Sprite image3;
    [Space(10f)]
    public SpriteRenderer sr;
    public GameObject uiTtoDisplayOn;

    void Start()
    {
        uiTtoDisplayOn = GameObject.Find("LevelUI");
        sr = adPrefab.GetComponent<SpriteRenderer>();

        if (uiTtoDisplayOn == null || sr == null)
        {
            Debug.Log("Null reference!");
        }
    }


}
