using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Version : MonoBehaviour
{
    public TextMeshProUGUI version;

    // Start is called before the first frame update
    void Start()
    {
        version.text = " Version " + Application.version;
    }

}
