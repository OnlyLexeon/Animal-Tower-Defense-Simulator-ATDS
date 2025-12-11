using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunSlider : MonoBehaviour
{
    [SerializeField] private Slider _slider;

    void Start()
    {
        _slider.value = PlayerPrefs.GetFloat("GunsVolume");
        _slider.onValueChanged.AddListener(val => SoundManager.Instance.ChangeGunsVolume(val));
    }

    private void Update()
    {
        PlayerPrefs.SetFloat("GunsVolume", _slider.value);
    }
}
