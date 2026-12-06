using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class EnemyTest : MonoBehaviour
{
    public event EventHandler<EventArgs> EnemyDead;

    private void Awake()
    {
        enabled = false;
    }
    public void Init(HealthController hC)
    {
        hC.HealthIsNull += EnemyDeath;

        enabled = true;
    }

    private void EnemyDeath(object sender, EventArgs e)
    {
        EnemyDead?.Invoke(this, e);
        GameObject.Destroy(gameObject);
    }
}
