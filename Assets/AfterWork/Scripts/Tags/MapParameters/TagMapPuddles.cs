using System;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class TagMapPuddles : EntityComponentDefinition
{
    public int StandartDistanceBetween;
    public Vector2Int MinMaxLength;
}
