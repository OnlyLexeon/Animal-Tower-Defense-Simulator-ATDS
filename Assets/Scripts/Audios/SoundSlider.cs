using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundSlider : MonoBehaviour
{
    [SerializeField] private Slider _slider;

    void Start()
    {
        _slider.value = PlayerPrefs.GetFloat("SoundVolume");
        _slider.onValueChanged.AddListener(val => SoundManager.Instance.ChangeSoundVolume(val));
    }

    private void Update()
    {
        PlayerPrefs.SetFloat("SoundVolume", _slider.value);
    }
}
