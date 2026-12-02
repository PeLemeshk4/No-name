using UnityEngine;

public class DamageHandler
{
    private HealthController healthController;

    public DamageHandler(HealthController hC)
    {
        healthController = hC;
    }

    public void ProcessDamage(float value)
    {
        healthController.TryConsume(value);
    }
}
