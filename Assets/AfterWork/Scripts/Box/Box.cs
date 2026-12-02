using System;
using UnityEngine;

public class Box : MonoBehaviour
{
    public EventHandler<EventArgs> IsDestroyed;

    private void Awake()
    {
        enabled = false;
    }
    public void Init(HealthController hC)
    {
        hC.HealthIsNull += Destroyed;

        enabled = true;
    }

    private void Destroyed(object o, EventArgs e)
    {
        IsDestroyed?.Invoke(this, e);
        GameObject.Destroy(gameObject);
    }
}
