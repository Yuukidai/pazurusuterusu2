using UnityEngine;

[RequireComponent(typeof(EnemyController))]
public class VisionField : MonoBehaviour
{
    [SerializeField] Material field;
    const int Rays = 64;
    readonly Vector3[] points = new Vector3[Rays + 2];
    EnemyController enemy;
    Mesh mesh;
    Material tint;

    public static Color ColorFor(EnemyController.Mode mode) => mode switch
    {
        EnemyController.Mode.Alert => new Color(1f, .61f, .1f),
        EnemyController.Mode.Chase => new Color(1f, .12f, .22f),
        EnemyController.Mode.Search => new Color(.88f, .48f, 1f),
        _ => new Color(1f, .82f, .42f)
    };

    void Awake()
    {
        enemy = GetComponent<EnemyController>();
        var fan = new GameObject("Sight");
        fan.transform.SetParent(transform, false);
        mesh = new Mesh { name = "Sight" };
        int[] triangles = new int[Rays * 3];
        for (int i = 0; i < Rays; i++)
        {
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }
        mesh.vertices = points;
        mesh.triangles = triangles;
        fan.AddComponent<MeshFilter>().sharedMesh = mesh;
        tint = new Material(field);
        fan.AddComponent<MeshRenderer>().sharedMaterial = tint;
    }

    void LateUpdate()
    {
        Vector3 origin = transform.position;
        points[0] = Vector3.up * (.075f - origin.y);
        for (int i = 0; i <= Rays; i++)
        {
            float angle = Mathf.Lerp(-enemy.HalfAngle, enemy.HalfAngle, i / (float)Rays);
            Vector3 dir = Quaternion.Euler(0, angle, 0) * Vector3.forward;
            float length = Physics.Raycast(origin, transform.TransformDirection(dir), out var hit,
                enemy.Range, enemy.Walls) ? hit.distance : enemy.Range;
            points[i + 1] = points[0] + dir * length;
        }
        mesh.vertices = points;
        mesh.RecalculateBounds();
        Color color = ColorFor(enemy.State);
        color.a = .36f;
        tint.color = color;
    }

    void OnDestroy()
    {
        Destroy(mesh);
        Destroy(tint);
    }
}
