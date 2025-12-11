using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MuteTower : MonoBehaviour
{
    public Button muteButton;
    public Sprite sr1;
    public Sprite sr2;
    public Image image;

    public bool mute = false;

    // Start is called before the first frame update
    void Start()
    {
        image.GetComponent<Image>().sprite = sr2;
        muteButton.onClick.AddListener(ToggleMute);
    }

    void ToggleMute()
    {
        mute = !mute;

        if (mute == false)
        {
            image.GetComponent<Image>().sprite = sr2;
        }
        if (mute == true)
        {
            image.GetComponent<Image>().sprite = sr1;
        }
    }

}
