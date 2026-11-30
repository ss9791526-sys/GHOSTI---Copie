using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class QuestsTypeHolder
{
    public List<DailyQuestClass> Quests;
    public string QuestsSecName;
    public List<LevelCounter.RewData> FinishAllQuestRews;
}

[CreateAssetMenu(menuName = "MissionsDataHolder", fileName = "MissionsDataHolder")]
public class MissionsDataHolder : ScriptableObject
{
    public List<QuestsTypeHolder> Missions;
}
