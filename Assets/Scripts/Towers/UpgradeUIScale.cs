using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeUIScale : MonoBehaviour
{
    private void OnEnable()
    {
        Camera camera = Camera.main;

        Vector3 newScale = new Vector3(camera.orthographicSize / 5f, camera.orthographicSize / 5f, 1f);
        transform.localScale = newScale;
    }
}
