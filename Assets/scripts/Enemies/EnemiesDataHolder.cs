using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "EnemiesDataHolder", fileName = "EnemiesDataHolder")]
public class EnemiesDataHolder : ScriptableObject
{
    public EnemyData[] EnemiesData;
}
