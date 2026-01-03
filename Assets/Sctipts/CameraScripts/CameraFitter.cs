using UnityEngine;

[ExecuteInEditMode]
public class UniversalCameraFitter : MonoBehaviour
{
    [Header("Настройки фона")]
    public SpriteRenderer background;

    private Camera _cam;

    void Awake()
    {
        _cam = GetComponent<Camera>();
    }
    void LateUpdate()
    {
        if (background == null || _cam == null) return;
        float boundsWidth = background.bounds.size.x;
        float boundsHeight = background.bounds.size.y;
        float screenAspect = (float)Screen.width / (float)Screen.height;
        float targetAspect = boundsWidth / boundsHeight;
        if (screenAspect >= targetAspect)
        {
            _cam.orthographicSize = boundsHeight / 2f;
        }
        else
        {
            _cam.orthographicSize = (boundsWidth / 2f) / screenAspect;
        }
    }
} 