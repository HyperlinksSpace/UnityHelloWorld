using UnityEngine;
public static class HelloWorldText
{
    // Called automatically when the first scene is loaded
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        EnsureCamera();
        EnsureLight();
        CreateMovableHelloWorldText();
    }

    private static void EnsureCamera()
    {
        var cam = Camera.main;

        if (cam == null)
        {
            var cameraGO = new GameObject("Main Camera");
            cam = cameraGO.AddComponent<Camera>();
            cameraGO.tag = "MainCamera";
            cameraGO.transform.position = new Vector3(0f, 0f, -10f);
            cameraGO.transform.LookAt(Vector3.zero);
        }

        // Use a solid dark background
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(0x11, 0x11, 0x11, 0xFF);

        // Use orthographic projection so the text fills the viewport nicely
        cam.orthographic = true;
        cam.orthographicSize = 5f;

        // Add zoom controller so W/S zoom in and out
        if (cam.GetComponent<CameraZoomController>() == null)
        {
            cam.gameObject.AddComponent<CameraZoomController>();
        }
    }

    private static void EnsureLight()
    {
        if (Object.FindFirstObjectByType<Light>() != null)
            return;

        var lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    private static void CreateMovableHelloWorldText()
    {
        // Create a new GameObject to hold the 3D text
        var textObject = new GameObject("HelloWorld3DText");

        // Position it in front of the camera so it's visible
        var camera = Camera.main;
        if (camera == null)
        {
            textObject.transform.position = new Vector3(0f, 0f, 5f);
        }
        else
        {
            // Place slightly in front of the camera
            textObject.transform.position = camera.transform.position + camera.transform.forward * 5f;
        }

        // Add TextMesh (built-in 3D text) component
        var tmp = textObject.AddComponent<TextMesh>();
        tmp.text = "https://hyperlinks.space/";
        tmp.fontSize = 130;
        tmp.anchor = TextAnchor.MiddleCenter;
        tmp.color = new Color32(0xFA, 0xFA, 0xFA, 0xFF);

        // Add scaler that will resize text after rendering so it fits the viewport
        var scaler = textObject.AddComponent<HelloWorldScaler>();
        scaler.targetCamera = camera;

        // Attach the mover so we can move it with WASD
        var mover = textObject.AddComponent<PlayerMover>();
        mover.moveSpeed = 5f;
    }

    // Helper MonoBehaviour that runs after the first frame so bounds are valid,
    // then scales the text to fit the viewport width.
    private class HelloWorldScaler : MonoBehaviour
    {
        public Camera targetCamera;

        private void Start()
        {
            if (targetCamera == null)
                targetCamera = Camera.main;

            var renderer = GetComponent<Renderer>();
            if (renderer == null || targetCamera == null)
                return;

            float textWidth = renderer.bounds.size.x;
            if (textWidth <= 0.0001f)
                return;

            float halfHeight = targetCamera.orthographicSize;
            float halfWidth = halfHeight * targetCamera.aspect;
            float targetWidth = halfWidth * 2f * 0.9f; // 90% of viewport width
            float scaleFactor = targetWidth / textWidth;
            transform.localScale *= scaleFactor;
        }
    }

    // Handles zooming the orthographic camera in and out with W/S keys.
    private class CameraZoomController : MonoBehaviour
    {
        public float zoomSpeed = 5f;
        public float minSize = 1f;
        public float maxSize = 20f;

        private Camera cam;

        private void Awake()
        {
            cam = GetComponent<Camera>();
        }

        private void Update()
        {
            if (cam == null)
                return;

            float input = Input.GetAxisRaw("Vertical"); // W/S or Up/Down
            if (Mathf.Abs(input) < 0.0001f)
                return;

            cam.orthographicSize = Mathf.Clamp(
                cam.orthographicSize - input * zoomSpeed * Time.deltaTime,
                minSize,
                maxSize
            );
        }
    }
}

