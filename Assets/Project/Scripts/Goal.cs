using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float radius = 1.2f;

    void Update()
    {
        if (!StageFlow.Playing) return;
        Vector3 delta = player.position - transform.position;
        delta.y = 0;
        if (delta.magnitude < radius) StageFlow.ReachGoal();
    }
}
