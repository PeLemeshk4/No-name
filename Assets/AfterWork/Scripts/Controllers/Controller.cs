using System;
using UnityEngine;

public abstract class Controller : MonoBehaviour 
{
    private float val;
    public float Value
    {
        get { return val; }
        protected set
        {
            ValueChanged?.Invoke(this, new ValueChangedEventArgs<float>(val, value));
            val = value;
        }
    }

    public event EventHandler<ValueChangedEventArgs<float>> ValueChanged;

    public abstract float MaxValue { get; }

    private void Awake()
    {
        enabled = false;
    }

    public abstract bool TryConsume(float amount);

    public void OnTryConsume(float amount)
    {
        TryConsume(amount);
    }
}
