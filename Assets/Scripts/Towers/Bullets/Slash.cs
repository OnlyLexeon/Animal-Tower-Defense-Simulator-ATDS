using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slash : MonoBehaviour
{
    private void Awake()
    {
        transform.position += new Vector3(0.5f, 0.5f, 0f);
        Destroy(gameObject, 0.5f);
    }
}
