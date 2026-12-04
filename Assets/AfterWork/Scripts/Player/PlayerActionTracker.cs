using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PlayerActionTracker : MonoBehaviour
{
    private string filePath;
    private string fileName;

    private bool isTracking = false;
    private States state;

    public float TotalTime { get; private set; } = 0.0f;
    public float TotalCoveredDistance { get; private set; } = 0.0f;
    public float AverageSpeed { get; private set; } = 0.0f;
    public int DashCount { get; private set; } = 0;
    public int AttackCount { get; private set; } = 0;
    public int ParryCount {  get; private set; } = 0;
    public float IdleTime { get; private set; } = 0.0f;
    public float StealthTime { get; private set; } = 0.0f;
    public int KilledEnemies { get; private set; } = 0;
    public int DestroyedBoxes { get; private set; } = 0;

    public event EventHandler<EventArgs> Changed;

    public void Awake()
    {
        enabled = false;
    }
    public void Init(DashAbility dashAbility, AttackAbility attackAbility, StateManager sM)
    {
        dashAbility.IsDashed += Dash;
        attackAbility.IsAttacked += Attack;
        sM.StateChanged += StateChanged;
        state = sM.CurrentState;

        fileName = "Data.txt";
        filePath = Application.dataPath + "/" + fileName;
        if (File.Exists(filePath))
        {
            File.Create(filePath).Close();
        }

        enabled = true;
    }

    private void Update()
    {
        if (!isTracking) return;

        switch (state)
        {
            case States.Idle:
                IdleTime += Time.deltaTime;
                break;
            case States.StealthRun:
                StealthTime += Time.deltaTime;
                break;
            case States.Stealth:
                StealthTime += Time.deltaTime;
                break;
        }
        TotalTime += Time.deltaTime;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void StartTracking()
    {
        isTracking = true;
    }

    public void StopTracking()
    {
        isTracking = false;
    }

    public void ResetData()
    {
        TotalTime = 0.0f;
        DashCount = 0;
        AttackCount = 0;
        IdleTime = 0.0f;
        StealthTime = 0.0f;
        KilledEnemies = 0;
        DestroyedBoxes = 0;

        Changed?.Invoke(this, EventArgs.Empty);
    }

    private string CreateDataString(List<object> data)
    {
        string dataString = "";
        foreach (object o in data)
        {
            dataString += o.ToString() + ";";
        }
        for (int i = 0; i < 3; i++)
        {
            dataString += "0";
            if (i != 2)
            {
                dataString += ";";
            }
        }
        return dataString;
    }

    private string GetDataString()
    {
        string dataString = CreateDataString(new List<object> { TotalTime, IdleTime,
            StealthTime, DashCount, AttackCount, KilledEnemies, DestroyedBoxes });
        return dataString;
    }

    public void SaveData()
    {
        File.AppendAllText(filePath, GetDataString() + "\n");
    }

    public void ClearDataFile()
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
        File.Create(filePath).Close();
    }

    private void Dash(object o, EventArgs e)
    {
        if (!isTracking) return;

        DashCount++;
    }

    private void Attack(object o, EventArgs e)
    {
        if (!isTracking) return;

        AttackCount++;
    }

    public void EnemyDead(object o, EventArgs e)
    {
        if (!isTracking) return;

        KilledEnemies++;
    }
    
    public void BoxDestroyed(object o, EventArgs e)
    {
        if (!isTracking) return;

        DestroyedBoxes++;
    }

    private void StateChanged(object o, ValueChangedEventArgs<States> e)
    {
        state = e.Value;
    }

}
