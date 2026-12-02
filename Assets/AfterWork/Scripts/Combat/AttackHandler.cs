using System;
using UnityEngine;

public class AttackHandler : MonoBehaviour
{
    private DamageHandler damageHandler;

    public event EventHandler<ValueChangedEventArgs<bool>> hasBeenAttacked;

    private void Awake()
    {
        enabled = false;
    }
    public void Init(DamageHandler dH)
    {
        damageHandler = dH;

        enabled = true;
    }

    public void TryProcessAttack(float damage, Transform attackTransform)
    {
        damageHandler.ProcessDamage(damage);

        hasBeenAttacked?.Invoke(this, new ValueChangedEventArgs<bool>(false, true));
    }
}
