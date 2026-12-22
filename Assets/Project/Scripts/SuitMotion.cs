using UnityEngine;

public class SuitMotion : MonoBehaviour
{
    [SerializeField] Transform[] legs;
    [SerializeField] Transform[] arms;
    float cycle;
    Vector3 previous;

    void OnEnable() => previous = transform.position;

    void LateUpdate()
    {
        float distance = Vector3.Distance(previous, transform.position);
        previous = transform.position;
        cycle += distance * Mathf.PI / 1.45f;
        float stride = distance > .001f && StageFlow.Playing ? Mathf.Sin(cycle) : 0;
        for (int i = 0; i < legs.Length; i++)
        {
            float amount = i == 0 ? stride : -stride;
            legs[i].localRotation = Quaternion.Euler(amount * 29, 0, 0);
            arms[i].localRotation = Quaternion.Euler(-amount * 34, 0, 0);
        }
    }
}
