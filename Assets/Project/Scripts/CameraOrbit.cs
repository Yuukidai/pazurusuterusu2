using UnityEngine;
using UnityEngine.InputSystem;

public class CameraOrbit : MonoBehaviour
{
    [SerializeField] Transform target;          // 追いかける相手(Player)
    [SerializeField] float height = 1.5f;       // 見る位置(足元からの高さ)
    [SerializeField] float distance = 8f;
    [SerializeField] float minDistance = 3f;
    [SerializeField] float maxDistance = 15f;
    [SerializeField] float mouseSensitivity = 0.15f;
    [SerializeField] float stickSensitivity = 120f;
    [SerializeField] float zoomStep = 1f;
    [SerializeField] float minPitch = 10f;      // 低い角度
    [SerializeField] float maxPitch = 80f;      // 高い角度(80でほぼ見下ろし)

    float yaw, pitch = 45f;
    InputAction lookMouse, lookStick, zoom;

    void Awake()
    {
        lookMouse = new InputAction("LookMouse", InputActionType.Value, "<Mouse>/delta");
        lookStick = new InputAction("LookStick", InputActionType.Value, "<Gamepad>/rightStick");
        zoom = new InputAction("Zoom", InputActionType.Value, "<Mouse>/scroll/y");
    }

    void OnEnable()
    {
        lookMouse.Enable(); lookStick.Enable(); zoom.Enable();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnDisable()
    {
        lookMouse.Disable(); lookStick.Disable(); zoom.Disable();
        Cursor.lockState = CursorLockMode.None;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Escでカーソルを解放、画面クリックで再ロック
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.None;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.Locked;

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 m = lookMouse.ReadValue<Vector2>() * mouseSensitivity;
            Vector2 s = lookStick.ReadValue<Vector2>() * stickSensitivity * Time.deltaTime;
            yaw += m.x + s.x;
            pitch -= m.y + s.y;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            float z = zoom.ReadValue<float>();
            if (z != 0f) distance -= Mathf.Sign(z) * zoomStep;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + Vector3.up * height;
        transform.position = pivot - rot * Vector3.forward * distance;
        transform.rotation = rot;
    }
}