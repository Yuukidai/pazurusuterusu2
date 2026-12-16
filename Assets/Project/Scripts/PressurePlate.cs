using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [SerializeField] HologramController hologram;
    [SerializeField] float radius = 0.9f;

    public bool IsPressed { get; private set; }

    void Update()
    {
        IsPressed = false;
        if (hologram != null && hologram.IsVisible)
        {
            Vector3 d = hologram.Position - transform.position;
            d.y = 0;
            IsPressed = d.magnitude < radius;
        }
    }
}