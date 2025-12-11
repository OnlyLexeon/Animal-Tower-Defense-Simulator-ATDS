using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicSlider : MonoBehaviour
{
    [SerializeField] private Slider _slider;

    void Start()
    {
        _slider.value = PlayerPrefs.GetFloat("MusicVolume");
        _slider.onValueChanged.AddListener(val => SoundManager.Instance.ChangeMusicVolume(val));
    }

    private void Update()
    {
        PlayerPrefs.SetFloat("MusicVolume", _slider.value);
    }
}
