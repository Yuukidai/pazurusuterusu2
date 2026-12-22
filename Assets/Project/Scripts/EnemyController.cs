using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyController : MonoBehaviour
{
    public enum Mode { Patrol, Alert, Chase, Search }
    enum Target { None, Body, Projection }

    [Header("参照")]
    [SerializeField] Transform player;
    [SerializeField] HologramController hologram;
    [SerializeField] Transform[] waypoints;
    [SerializeField] LayerMask wallMask;

    [Header("視界")]
    [SerializeField, Min(1)] float viewRange = 7f;
    [SerializeField, Range(10, 90)] float viewHalfAngle = 35f;
    [SerializeField, Min(1)] float maxAlert = 100;
    [SerializeField, Min(1)] float riseRate = 80;
    [SerializeField, Min(1)] float fallRate = 40;
    [SerializeField, Min(0)] float lossGrace = 0.35f;
    [SerializeField, Min(0)] float loseTime = 1f;
    [SerializeField, Min(0)] float searchLimit = 4f;
    [SerializeField, Min(0)] float inspectTime = 1.8f;

    [Header("移動")]
    [SerializeField] float patrolSpeed = 2f;
    [SerializeField] float chaseSpeed = 4f;
    [SerializeField] float searchSpeed = 2.5f;
    [SerializeField] float turnSpeed = 8f;
    [SerializeField] float catchDistance = 1.1f;

    public Mode State { get; private set; }
    public float AlertFraction => alert / maxAlert;
    public float Range => viewRange;
    public float HalfAngle => viewHalfAngle;
    public LayerMask Walls => wallMask;

    CharacterController cc;
    int wpIndex;
    Target tracked;
    Vector3 lastSeen;
    float alert, lostTimer, searchTime, inspecting;
    UnityEngine.AI.NavMeshPath path;
    readonly Vector3[] corners = new Vector3[24];
    int corner, cornerCount;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        path = new UnityEngine.AI.NavMeshPath();
    }

    void Update()
    {
        if (!StageFlow.Playing) return;
        Target visible = SelectTarget();
        if (visible != Target.None)
        {
            tracked = visible;
            lastSeen = visible == Target.Body ? player.position : hologram.Position;
            lostTimer = 0;
            if (State == Mode.Patrol) Enter(Mode.Alert);
            else if (State == Mode.Search) Enter(Mode.Chase);
        }
        else
        {
            lostTimer += Time.deltaTime;
            alert = Mathf.Max(0, alert - fallRate * Time.deltaTime);
        }

        switch (State)
        {
            case Mode.Patrol:
                Patrol();
                break;
            case Mode.Alert:
                if (visible != Target.None)
                {
                    Face(lastSeen);
                    alert = Mathf.Min(maxAlert, alert + riseRate * Time.deltaTime);
                    if (alert >= maxAlert) Enter(Mode.Chase);
                }
                else if (alert <= 0) Enter(Mode.Patrol);
                else if (lostTimer >= lossGrace) Enter(Mode.Search);
                break;
            case Mode.Chase:
                if (visible != Target.None) alert = maxAlert;
                MoveToward(lastSeen, chaseSpeed);
                if (visible == Target.None && lostTimer >= loseTime) Enter(Mode.Search);
                break;
            case Mode.Search:
                searchTime += Time.deltaTime;
                if (FlatDist(lastSeen) > 0.32f) MoveToward(lastSeen, searchSpeed);
                else
                {
                    inspecting += Time.deltaTime;
                    transform.Rotate(0, 150 * Time.deltaTime, 0);
                }
                if (searchTime >= searchLimit || inspecting >= inspectTime) Enter(Mode.Patrol);
                break;
        }

        if (CanCatch(player.position)) StageFlow.Capture(false);
        else if (hologram.IsVisible && CanCatch(hologram.Position)) StageFlow.Capture(true);
    }

    void Enter(Mode mode)
    {
        State = mode;
        switch (mode)
        {
            case Mode.Alert:
                StageAudio.Play(Cue.Alert);
                break;
            case Mode.Chase:
                alert = maxAlert;
                StageAudio.Play(Cue.Chase);
                break;
            case Mode.Search:
                searchTime = inspecting = 0;
                break;
            case Mode.Patrol:
                tracked = Target.None;
                alert = 0;
                PlanReturn();
                break;
        }
    }

    Target SelectTarget()
    {
        bool body = CanSee(player.position);
        bool projection = hologram.IsVisible && CanSee(hologram.Position);
        if (body && projection)
        {
            if (tracked != Target.None) return tracked;
            return FlatDist(player.position) <= FlatDist(hologram.Position) ? Target.Body : Target.Projection;
        }
        if (body) return Target.Body;
        return projection ? Target.Projection : Target.None;
    }

    float FlatDist(Vector3 p)
    {
        p.y = transform.position.y;
        return Vector3.Distance(p, transform.position);
    }

    bool CanCatch(Vector3 p) => FlatDist(p) < catchDistance &&
        !Physics.Linecast(transform.position, p, wallMask);

    bool CanSee(Vector3 p)
    {
        Vector3 delta = p - transform.position;
        delta.y = 0;
        return delta.magnitude <= viewRange && Vector3.Angle(transform.forward, delta) <= viewHalfAngle
            && !Physics.Linecast(transform.position, p, wallMask);
    }

    // Plan only when returning from an investigation, never through cover during sight checks.
    void PlanReturn()
    {
        corner = cornerCount = 0;
        if (waypoints.Length == 0) return;
        if (UnityEngine.AI.NavMesh.CalculatePath(transform.position, waypoints[wpIndex].position,
            UnityEngine.AI.NavMesh.AllAreas, path))
            cornerCount = path.GetCornersNonAlloc(corners);
    }

    void Patrol()
    {
        if (waypoints.Length == 0) return;
        while (corner < cornerCount && FlatDist(corners[corner]) < 0.22f) corner++;
        Vector3 point = corner < cornerCount ? corners[corner] : waypoints[wpIndex].position;
        if (FlatDist(point) < 0.22f) wpIndex = (wpIndex + 1) % waypoints.Length;
        else MoveToward(point, patrolSpeed);
    }

    void Face(Vector3 target)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
    }

    void MoveToward(Vector3 target, float speed)
    {
        Face(target);
        target.y = transform.position.y;
        cc.Move(Vector3.ClampMagnitude(target - transform.position, speed * Time.deltaTime));
    }
}
