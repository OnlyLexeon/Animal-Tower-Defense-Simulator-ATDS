using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleWithCamera : MonoBehaviour
{
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = GameObject.FindObjectOfType<Camera>();
        transform.localScale = new Vector3(0.01f * mainCamera.orthographicSize, 0.01f * mainCamera.orthographicSize, 1f);
    }
}
