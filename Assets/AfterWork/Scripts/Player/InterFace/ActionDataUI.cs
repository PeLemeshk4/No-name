using System;
using TMPro;
using UnityEngine;

public class ActionDataUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textMeshPro;

    private PlayerRunData runData;

    void Awake()
    {
        enabled = false;
    }
    public void Init(PlayerActionTracker aT)
    {
        textMeshPro = GetComponent<TextMeshProUGUI>();

        runData = aT.RunData;
        aT.Changed += DataChanged;
        UpdateInterface();

        enabled = true;
    }

    private void DataChanged(object o, EventArgs e)
    {
        UpdateInterface();
    }

    private void UpdateInterface()
    {
        textMeshPro.text = "Total Time: " + runData[DataTypes.TotalRunTime].ToString() + "\n"
            + "Dash Count: " + runData[DataTypes.AverageDash].ToString() + "\n"
            + "Attack Count: " + runData[DataTypes.AverageAttack].ToString() + "\n"
            + "Idle Time: " + runData[DataTypes.IdleTime].ToString() + "\n"
            + "Stealth Time: " + runData[DataTypes.StealthTime].ToString() + "\n"
            + "Killed Enemies: " + runData[DataTypes.KilledEnemies].ToString() + "\n"
            + "Destroyed Boxes : " + runData[DataTypes.DestroyedObjects].ToString();

    }
}
