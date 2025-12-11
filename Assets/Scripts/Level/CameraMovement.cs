using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [Header("(Auto)")]
    [SerializeField] GameObject anchorToLevelManager;

    [Header("Attributes")]
    [SerializeField] public float horizontalLeeway = 50;
    [SerializeField] public float verticalLeeway = 50;
    [SerializeField] static private float cameraSpeed = 4f;
    [SerializeField] static private float baseSpeed = 4f;
    [SerializeField] static private float scrollSpeed = 2f;


    private Camera ZoomCamera;
    public static CameraMovement main;

    public float x_pos, y_pos;

    private void Awake()
    {
        main = this;
    }
    private void Start()
    {
        ZoomCamera = Camera.main;

        anchorToLevelManager = GameObject.Find("LevelManager");
        if (anchorToLevelManager == null) anchorToLevelManager = GameObject.Find("EndlessLevelManager");
    }

    public IEnumerator Shake(float duration, float magnitude)
    {
        Vector3 orignalPosition = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.position = orignalPosition + new Vector3(x, y, -10f);
            elapsed += Time.unscaledDeltaTime;
            yield return 0;
        }
        transform.position = orignalPosition;
    }

    public IEnumerator PanToTarget(Transform target, float panDuration)
    {
        Vector3 originalPosition = transform.position;
        Vector3 targetPosition = new Vector3(target.position.x, target.position.y, -10f); ;

        float elapsedTime = 0f;

        while (elapsedTime < panDuration)
        {
            transform.position = Vector3.Lerp(originalPosition, targetPosition, elapsedTime / panDuration);
            elapsedTime += Time.unscaledDeltaTime;

            yield return null; // Wait for the next frame
        }

        transform.position = targetPosition; // Ensure we reach the exact target position
    }

    public void BossEntrance(Transform target)
    {
        StartCoroutine(DoBossEntrance(target));
    }

    private IEnumerator DoBossEntrance(Transform target)
    {
        //camera shake
        StartCoroutine(Shake(2f, 0.5f));
        yield return new WaitForSeconds(2f);
        //cutscene (camera pan to boss)
        StartCoroutine(PanToTarget(target, 2f));
    }

    private void Update()
    {
        //if holding shift, increase speed
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) 
        {
            cameraSpeed = baseSpeed * 4;
        }
        else
        {
            cameraSpeed = baseSpeed;
        }

        //check distance from Anchor(Levelmanager)
        x_pos = Mathf.Abs(anchorToLevelManager.transform.position.x - transform.position.x);
        y_pos = Mathf.Abs(anchorToLevelManager.transform.position.y - transform.position.y);
        // teleports them back
        if (x_pos >= horizontalLeeway || y_pos >= verticalLeeway)
        {
            transform.position = new Vector3(anchorToLevelManager.transform.position.x, anchorToLevelManager.transform.position.y, -10);
        }

        //camera move
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            transform.position += new Vector3(cameraSpeed * Time.unscaledDeltaTime, 0, 0);
        }
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            transform.position -= new Vector3(cameraSpeed * Time.unscaledDeltaTime, 0, 0);
        }
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
        {
            transform.position -= new Vector3(0, cameraSpeed * Time.unscaledDeltaTime, 0);
        }
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            transform.position += new Vector3(0, cameraSpeed * Time.unscaledDeltaTime, 0);
        }

        //make sure player isnt on UI in order to zoom
        if (!UIManager.main.IsHoveringUI())
        {
            // Smooth camera zoom
            float zoomInput = -Input.GetAxis("Mouse ScrollWheel");
            float targetSize = Mathf.Clamp(ZoomCamera.orthographicSize + zoomInput * scrollSpeed, 1f, 14f); // 2 to 15
            ZoomCamera.orthographicSize = Mathf.Lerp(ZoomCamera.orthographicSize, targetSize, Time.unscaledDeltaTime * 360f); // <- speed
        }
    }
}
