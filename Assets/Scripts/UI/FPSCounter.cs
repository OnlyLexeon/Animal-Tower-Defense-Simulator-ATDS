using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FpsCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _fpsText;
    [SerializeField] private float _hudRefreshRate = 1f;
    public int fpsRate = 60;

    private float _timer;

    private void Start()
    {
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = fpsRate;
    }

    private void Update()
    {
        if (Time.unscaledTime > _timer)
        {
            int fps = (int)(1f / Time.unscaledDeltaTime);
            _fpsText.text = " FPS: " + fps;
            _timer = Time.unscaledTime + _hudRefreshRate;
        }
    }
}