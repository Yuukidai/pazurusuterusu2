using UnityEngine;

[DefaultExecutionOrder(-80)]
[RequireComponent(typeof(BoxCollider))]
public class Door : MonoBehaviour
{
    [SerializeField] PressurePlate plate;
    [SerializeField] PressurePlate secondPlate;
    [SerializeField] float openDepth = 2.2f;
    [SerializeField] float speed = 4f;
    [SerializeField] CharacterController[] occupants;

    BoxCollider barrier;
    Vector3 closedPos;
    Bounds doorway;
    bool opening;
    public bool Passable => !barrier.enabled;

    void Awake()
    {
        closedPos = transform.position;
        barrier = GetComponent<BoxCollider>();
        doorway = barrier.bounds;
        doorway.Expand(0.18f);
    }

    bool Occupied()
    {
        foreach (var actor in occupants)
            if (actor && doorway.Intersects(actor.bounds)) return true;
        return false;
    }

    void Update()
    {
        if (!StageFlow.Playing) return;
        bool requested = plate.IsPressed && (!secondPlate || secondPlate.IsPressed);
        // Only a previously opened doorway can be held by an occupant.
        bool open = requested || (Passable && Occupied());
        if (open != opening)
        {
            opening = open;
            StageAudio.Play(open ? Cue.Open : Cue.Close);
        }
        Vector3 target = open ? closedPos - Vector3.up * openDepth : closedPos;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        // Keep the barrier full height until the entire panel is below the floor.
        barrier.center = transform.InverseTransformPoint(closedPos);
        barrier.enabled = transform.position.y > closedPos.y - openDepth + 0.04f;
        Physics.SyncTransforms();
    }
}
