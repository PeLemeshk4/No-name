using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public enum DataTypes
{
    TotalRunTime,
    AverageSpeed,
    AverageDash,
    StealthTime,
    IdleTime,
    AverageAttack,
    AverageParry,
    KilledEnemies,
    DestroyedObjects,
}

public class PlayerRunData
{
    private List<float> data = new List<float>();

    public List<float> Data {  get { return data; } }
    public float EnemyCount { get; set; } = 1;
    public float ObjectsCount { get; set; } = 1;

    public PlayerRunData()
    {
        for (int i = 0; i < Enum.GetValues(typeof(DataTypes)).Length; i++)
        {
            data.Add(0.0f);
        }
    }

    public float this[DataTypes dataType]
    {
        get 
        { 
            if (dataType == DataTypes.KilledEnemies)
            {
                return data[(int)dataType] / EnemyCount;
            }
            if (dataType == DataTypes.DestroyedObjects)
            {
                return data[(int)dataType] / ObjectsCount;
            }
            return data[(int)dataType];
        }
        set { data[(int)dataType] = value; }
    }

    public void ResetData()
    {
        for (int i = 0; i < data.Count; i++)
        {
            data[i] = 0.0f;
        }
    }

    public string GetDataString()
    {
        string dataString = "";
        foreach (DataTypes type in Enum.GetValues(typeof(DataTypes)))
        {
            dataString += this[type].ToString() + ";";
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

}
public class PlayerActionTracker : MonoBehaviour
{
    private string filePath;
    private string fileName = "Data.txt";

    private bool isTracking = false;
    private States state;

    public PlayerRunData RunData { get; private set; }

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

        RunData = new PlayerRunData();

        filePath = Application.dataPath + "/" + fileName;
        if (!File.Exists(filePath))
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
                RunData[DataTypes.IdleTime] += Time.deltaTime;
                break;
            case States.StealthRun:
                RunData[DataTypes.StealthTime] += Time.deltaTime;
                break;
            case States.Stealth:
                RunData[DataTypes.StealthTime] += Time.deltaTime;
                break;
        }
        RunData[DataTypes.TotalRunTime] += Time.deltaTime;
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

    public List<float> GetData()
    {
        return RunData.Data;
    }

    public void ResetData()
    {
        RunData.ResetData();

        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void SaveData(int enemiesCount, int boxesCount)
    {
        RunData.EnemyCount = enemiesCount;
        RunData.ObjectsCount = boxesCount;
        File.AppendAllText(filePath, RunData.GetDataString() + "\n");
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

        RunData[DataTypes.AverageDash]++;
    }

    private void Attack(object o, EventArgs e)
    {
        if (!isTracking) return;

        RunData[DataTypes.AverageAttack]++;
    }

    public void EnemyDead(object o, EventArgs e)
    {
        if (!isTracking) return;

        RunData[DataTypes.KilledEnemies]++;
    }
    
    public void BoxDestroyed(object o, EventArgs e)
    {
        if (!isTracking) return;

        RunData[DataTypes.DestroyedObjects]++;
    }

    private void StateChanged(object o, ValueChangedEventArgs<States> e)
    {
        state = e.Value;
    }

}
