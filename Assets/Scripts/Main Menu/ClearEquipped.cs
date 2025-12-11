using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearEquipped : MonoBehaviour
{
    [SerializeField] public int[] towersEquipped;

    public void CallClearEquip()
    {
        EquipSystem.Instance.ClearEquipped();
    }
}
