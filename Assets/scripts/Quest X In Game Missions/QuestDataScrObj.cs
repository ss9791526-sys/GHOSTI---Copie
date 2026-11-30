using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestDataScrObj", menuName = "QuestDataScrObj")]
public class QuestDataScrObj : ScriptableObject
{
    public string MissName;
    public List<LevelCounter.RewData> Rewards = new List<LevelCounter.RewData>();
}
