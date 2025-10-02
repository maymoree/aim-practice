using UnityEngine;

public class MouseLookSimple : MonoBehaviour
{
    [Header("Refs")]
    public Camera cam;                 // drag your Camera here

    [Header("Look")]
    public float baseSensitivity = 3.0f;  // overall scale multiplier
    public bool invertY = false;
    public float minPitch = -85f;
    public float maxPitch =  85f;

    float yaw;   // around Y (rig)
    float pitch; // around X (camera)

    void Start()
    {
        if (!cam) cam = Camera.main;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // initialize from current transforms (in case you rotated in editor)
        yaw   = transform.eulerAngles.y;
        pitch = cam.transform.localEulerAngles.x;
        if (pitch > 180f) pitch -= 360f; // remap to [-180,180] for clamping
    }

    void Update()
    {
        // Prefer GameSettings; fallback to PlayerPrefs with the SAME key used by the menu
        float sens = 1.0f;
        if (GameSettings.Instance != null)
            sens = GameSettings.Instance.MouseSensitivity;     // live value from slider
        else
            sens = PlayerPrefs.GetFloat("mouse_sens", 1.0f);   // fallback if settings singleton missing

        float dx = Input.GetAxis("Mouse X");
        float dy = Input.GetAxis("Mouse Y");

        yaw   += dx * sens * baseSensitivity;
        pitch += (invertY ? dy : -dy) * sens * baseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // apply: yaw on rig, pitch on camera; roll forced to zero
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // handy in-editor unlock
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
