using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.DebugUI;

public class HealthController : Controller
{
    private TagHealth tagHealth;

    public override float MaxValue { get { return tagHealth.MaxHealth; } }

    public EventHandler<EventArgs> HealthIsNull;

    public void Init(TagHealth tagHealth)
    {
        this.tagHealth = tagHealth;
        Value = tagHealth.MaxHealth;

        enabled = true;
    }

    public override bool TryConsume(float amount)
    {
        if (tagHealth.IsEndless) return true;
        if (Value <= 0) return false;

        Value -= amount;
        if (Value <= 0)
        {
            HealthIsNull?.Invoke(this, new EventArgs());
        }
        return true;
    }
}
