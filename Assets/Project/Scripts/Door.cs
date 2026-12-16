using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] PressurePlate plate;
    [SerializeField] float openDepth = 2.2f;
    [SerializeField] float speed = 4f;

    Vector3 closedPos;
    Collider col;

    void Awake()
    {
        closedPos = transform.position;
        col = GetComponent<Collider>();
    }

    void Update()
    {
        bool open = plate != null && plate.IsPressed;
        Vector3 target = open ? closedPos + Vector3.down * openDepth : closedPos;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        // 半分以上沈んだら通れる(敵の視線も通る)
        col.enabled = transform.position.y > closedPos.y - openDepth * 0.5f;
    }
}