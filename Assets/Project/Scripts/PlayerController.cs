using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 4f;
    [SerializeField] float turnSpeed = 12f;
    CharacterController cc;
    InputAction move;
    Transform cam;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        cam = Camera.main.transform;

        move = new InputAction("Move", InputActionType.Value);
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        move.AddBinding("<Gamepad>/leftStick");
    }

    void OnEnable() { move.Enable(); }
    void OnDisable() { move.Disable(); }

    void Update()
    {
        Vector2 v = move.ReadValue<Vector2>();

        // カメラの向きを水平に直して、それを基準に動く
        Vector3 f = cam.forward; f.y = 0; f.Normalize();
        Vector3 r = cam.right; r.y = 0; r.Normalize();
        Vector3 dir = Vector3.ClampMagnitude(f * v.y + r * v.x, 1f);

        cc.Move(dir * speed * Time.deltaTime);

        // 進む方向を向く
        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion want = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, want, turnSpeed * Time.deltaTime);
        }
    }
}