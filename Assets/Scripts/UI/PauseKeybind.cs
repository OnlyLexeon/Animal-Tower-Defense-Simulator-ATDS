using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseKeybind : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseMenu.main.TogglePause();
        }
    }
}
