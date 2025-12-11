using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class LevelButtons : MonoBehaviour
{
    public Image image;
    public Sprite sr1;
    public Sprite sr2;

    private void Awake()
    {
        image.GetComponent<Image>().sprite = sr2;
        image.GetComponent<Image>().sprite = sr1;

    }
}
