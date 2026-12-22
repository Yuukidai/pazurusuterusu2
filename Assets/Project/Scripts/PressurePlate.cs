using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PressurePlate : MonoBehaviour
{
    public enum Operator { Projection, Body }
    [SerializeField] Operator reactsTo;
    [SerializeField] HologramController hologram;
    [SerializeField] Transform player;
    [SerializeField] float radius = 0.9f;
    [SerializeField] Transform indicator;

    public bool IsPressed { get; private set; }

    void Update()
    {
        if (!StageFlow.Playing) return;
        bool body = reactsTo == Operator.Body;
        Vector3 offset = (body ? player.position : hologram.Position) - transform.position;
        offset.y = 0;
        bool pressed = (body || hologram.IsVisible) && offset.magnitude <= radius;
        if (pressed == IsPressed) return;
        IsPressed = pressed;
        indicator.gameObject.SetActive(pressed);
        StageAudio.Play(pressed ? Cue.Press : Cue.Release);
    }
}
