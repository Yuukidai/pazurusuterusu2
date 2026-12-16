using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class EnemyController : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] Transform player;
    [SerializeField] HologramController hologram;
    [SerializeField] Transform[] waypoints;
    [SerializeField] LayerMask wallMask;

    [Header("視界")]
    [SerializeField] float viewRange = 7f;
    [SerializeField, Range(10f, 90f)] float viewHalfAngle = 35f;

    [Header("動き")]
    [SerializeField] float patrolSpeed = 2f;
    [SerializeField] float chaseSpeed = 4f;
    [SerializeField] float turnSpeed = 8f;
    [SerializeField] float catchDistance = 1.3f;
    [SerializeField] float loseTime = 2f;

    CharacterController cc;
    LineRenderer line;
    int wpIndex;
    bool chasing;
    Vector3 lastSeen;
    float lostTimer;
    bool gameOver;
    float overTimer;
    string overText = "";
    GUIStyle bigStyle;

    void Awake()
    {
        cc = GetComponent<CharacterController>();

        // 視界の輪郭を線で表示する(仮の見た目)
        line = gameObject.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.loop = true;
        line.widthMultiplier = 0.08f;
        line.material = new Material(Shader.Find("Sprites/Default"));
    }

    void Update()
    {
        if (gameOver)
        {
            overTimer += Time.deltaTime;
            if (overTimer > 1.5f)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // 見えている相手を探す(本体は常に、ホログラムはONのときだけ)
        bool seesPlayer = CanSee(player.position);
        bool seesHolo = hologram != null && hologram.IsVisible && CanSee(hologram.Position);

        if (seesPlayer || seesHolo)
        {
            Vector3 target;
            if (seesPlayer && seesHolo)
                target = FlatDist(player.position) < FlatDist(hologram.Position) ? player.position : hologram.Position;
            else
                target = seesPlayer ? player.position : hologram.Position;

            lastSeen = target;
            chasing = true;
            lostTimer = 0f;
        }
        else if (chasing)
        {
            lostTimer += Time.deltaTime;
            if (lostTimer > loseTime) chasing = false;   // 見失ったので巡回に戻る
        }

        if (chasing)
        {
            MoveToward(lastSeen, chaseSpeed);
        }
        else if (waypoints != null && waypoints.Length > 0)
        {
            Vector3 wp = waypoints[wpIndex].position;
            if (FlatDist(wp) < 0.3f) wpIndex = (wpIndex + 1) % waypoints.Length;
            MoveToward(wp, patrolSpeed);
        }

        // 近づかれたらゲームオーバー
        if (FlatDist(player.position) < catchDistance)
            GameOver("本体が捕まった");
        else if (hologram != null && hologram.IsVisible && FlatDist(hologram.Position) < catchDistance)
            GameOver("ホログラムが消された");
    }

    void LateUpdate() { DrawCone(); }

    float FlatDist(Vector3 p)
    {
        Vector3 d = p - transform.position;
        d.y = 0;
        return d.magnitude;
    }

    bool CanSee(Vector3 p)
    {
        Vector3 to = p - transform.position;
        Vector3 flat = new Vector3(to.x, 0, to.z);
        if (flat.magnitude > viewRange) return false;
        if (Vector3.Angle(transform.forward, flat) > viewHalfAngle) return false;
        // 壁で遮られていないか
        return !Physics.Raycast(transform.position, to.normalized, to.magnitude, wallMask);
    }

    void MoveToward(Vector3 target, float speed)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude < 0.01f) return;
        dir.Normalize();
        cc.Move(dir * speed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
    }

    void GameOver(string text)
    {
        gameOver = true;
        overText = text;
    }

    void DrawCone()
    {
        int n = 16;
        line.positionCount = n + 2;
        Vector3 o = new Vector3(transform.position.x, 0.05f, transform.position.z);
        line.SetPosition(0, o);
        for (int i = 0; i <= n; i++)
        {
            float a = Mathf.Lerp(-viewHalfAngle, viewHalfAngle, i / (float)n);
            Vector3 d = Quaternion.Euler(0, a, 0) * transform.forward;
            d.y = 0;
            line.SetPosition(i + 1, o + d.normalized * viewRange);
        }
        Color c = chasing ? new Color(1f, 0.25f, 0.2f) : new Color(1f, 0.6f, 0.1f);
        line.startColor = c;
        line.endColor = c;
    }

    void OnGUI()
    {
        if (!gameOver) return;
        if (bigStyle == null)
        {
            bigStyle = new GUIStyle(GUI.skin.box);
            bigStyle.fontSize = 48;
            bigStyle.alignment = TextAnchor.MiddleCenter;
            bigStyle.normal.textColor = Color.white;
        }
        GUI.Box(new Rect(Screen.width / 2 - 300, Screen.height / 2 - 60, 600, 120), "GAME OVER\n" + overText, bigStyle);
    }
}