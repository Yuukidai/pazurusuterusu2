using UnityEngine;
using UnityEngine.InputSystem;

public class CameraOrbit : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 focus;
    [SerializeField] float height = .45f;
    [SerializeField] float distance = 32;
    [SerializeField] float minDistance = 20;
    [SerializeField] float maxDistance = 42;
    [SerializeField] float zoomStep = 2;
    [SerializeField, Range(25, 75)] float pitch = 52;
    [SerializeField] float yaw = -18;
    [SerializeField, Range(0, 1)] float follow = .15f;
    [SerializeField] float followSpeed = 6;
    Camera view;
    Vector3 pivot;
    float offset;

    void Awake()
    {
        view = GetComponent<Camera>();
        Place(true);
    }

    void LateUpdate()
    {
        if (StageFlow.Playing)
        {
            var mouse = Mouse.current;
            if (mouse != null)
            {
                float scroll = mouse.scroll.y.ReadValue();
                if (scroll != 0)
                    distance = Mathf.Clamp(distance - Mathf.Sign(scroll) * zoomStep, minDistance, maxDistance);
                if (mouse.rightButton.isPressed) offset += mouse.delta.x.ReadValue() * .15f;
            }
            if (Gamepad.current != null) offset += Gamepad.current.rightStick.x.ReadValue() * Time.deltaTime * 65;
            offset = Mathf.Clamp(offset, -25, 25);
        }
        Place(false);
    }

    void Place(bool snap)
    {
        float zoom = Mathf.InverseLerp(maxDistance, minDistance, distance);
        float weight = StageFlow.Playing ? Mathf.Lerp(follow, 1, zoom * zoom) : 0;
        Vector3 center = Vector3.Lerp(focus, target.position, weight);
        center.y = height;
        Quaternion angle = Quaternion.Euler(pitch, yaw + offset, 0);
        float fit = Mathf.Max(1, 1.65f / view.aspect);
        float depth = distance * fit;
        if (StageFlow.State == StageFlow.Phase.Title)
        {
            float halfWidth = depth * Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad / 2) * view.aspect;
            center -= angle * Vector3.right * (halfWidth * .355f);
        }
        pivot = snap ? center : Vector3.Lerp(pivot, center, 1 - Mathf.Exp(-followSpeed * Time.deltaTime));
        transform.SetPositionAndRotation(pivot - angle * Vector3.forward * depth, angle);
    }
}
