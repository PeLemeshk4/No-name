using UnityEngine;

public class StaminaController : Controller
{
    private TagStamina tagStamina;

    private bool isRegenActive = true;

    public override float MaxValue { get { return tagStamina.MaxValue; } }

    public void Init(TagStamina tagStamina)
    {
        this.tagStamina = tagStamina;
        Value = tagStamina.MaxValue;

        enabled = true;
    }

    private void FixedUpdate()
    {
        if (isRegenActive)
        {
            if (Value < tagStamina.MaxValue)
            {
                if (Value + tagStamina.RegenRate * Time.fixedDeltaTime <= tagStamina.MaxValue)
                {
                    Value += tagStamina.RegenRate * Time.fixedDeltaTime;
                }
                else
                {
                    Value = tagStamina.MaxValue;
                }
            }            
        }
        else
        {
            isRegenActive = true;
        }         
    }

    public override bool TryConsume(float amount)
    {
        if (tagStamina.IsEndless) return true;

        isRegenActive = false;
        if (Value <= amount) return false;
        Value -= amount;
        return true;
    }
}
