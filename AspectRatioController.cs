using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AspectRatioController : MonoBehaviour
{
     [Tooltip("Target aspect ratio (e.g. 16:9)")]
    public Vector2 targetAspectRatio = new Vector2(16.0f, 9.0f);

    private Camera mainCamera;
    private Camera blackBarCamera;
    private int lastScreenWidth;
    private int lastScreenHeight;

    void Awake()
    {
        mainCamera = GetComponent<Camera>();

        // Create black bar camera once
        blackBarCamera = new GameObject("BlackBar Camera").AddComponent<Camera>();
        blackBarCamera.clearFlags = CameraClearFlags.SolidColor;
        blackBarCamera.backgroundColor = Color.black;
        blackBarCamera.cullingMask = 0; // render nothing
        blackBarCamera.depth = -100;    // always behind main camera
        blackBarCamera.transform.SetParent(mainCamera.transform);
        blackBarCamera.transform.localPosition = Vector3.zero;
        blackBarCamera.transform.localRotation = Quaternion.identity;

        ApplyAspect();
    }

    void Update()
    {
        // Recalculate if resolution changes
        if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
        {
            ApplyAspect();
        }
    }

    private void ApplyAspect()
    {
        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;

        float targetRatio = targetAspectRatio.x / targetAspectRatio.y;
        float windowRatio = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowRatio / targetRatio;

        if (scaleHeight < 1.0f) // Letterbox
        {
            float height = scaleHeight;
            mainCamera.rect = new Rect(0, (1.0f - height) / 2.0f, 1.0f, height);
        }
        else // Pillarbox
        {
            float width = 1.0f / scaleHeight;
            mainCamera.rect = new Rect((1.0f - width) / 2.0f, 0, width, 1.0f);
        }
    }
}

