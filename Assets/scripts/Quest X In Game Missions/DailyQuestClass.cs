using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "DailyQuest", fileName = "DailyQuest")]
[System.Serializable]
public class DailyQuestClass : ScriptableObject
{
    [System.Serializable]
    public class DataLists
    {
        public int requiredAmount;

        public List<LevelCounter.RewData> Rewards;

        public bool IsReachQuest;
    }

    public List<DataLists> QuestData;

    public QuestType questType;

    public TypesToMakeData TypesForBelowData;

    public enum TypesToMakeData
    {
        KillEnemy,
        DamageEne,
        UnLockChara,
        FinishingLvls,
        ReachLvls,
        TalkToNpc,
        FinishWrldMiss,
    }

    [Space]

    [Header("ONLY Kill Enemies Type")]
    public KillType killType;
    public EnemyData EnemyToKillData;
    public PlayerData PlayerToKillWithData;
    public bool IsKillInLvlType;
    public LevelData.LevelType KillLvlType;
    public ActLvlsHolderScrObj KillActData;

    public enum KillType
    {
        OnlyKill, KillEne,
        KillEneWithSpeChara,
        KillSpeEneWithSpeChara,
    }

    [Header("ONLY Damaging Enemies Type")]
    public DamType damType;
    public PlayerData CharaToDamWith;
    public EnemyData EneToMakeDamData;

    public bool IsDamInLvlType;
    public LevelData.LevelType DamLvlType;
    public ActLvlsHolderScrObj DamActData;

    public enum DamType
    {
        OnlyDam, DamEne,
        DamEneWithSpeChara,
        DamSpeEneWithSpeChara,
    }

    [Header("Only For UnlockChara Type")]
    public PlayerData CharaToUnLockData;

    [Header("For Reach CharaExp Type")]
    public PlayerData CharaExpData;

    [Header("ONLY For Finishing Lvl Type")]
    public LevelData.LevelType LvlToFinishType;

    [Header("Only For Reach Lvls Type")]
    public LevelData.LevelType LvlTypeToReach;
    public ActLvlsHolderScrObj ActData;

    [Header("Only For Talk To Npc Type")]
    public ObjsDataScrObj NpcData;
    public LevelData NpcTalkLvData;

    [Header("Only For FiniWrld Miss")]
    public QuestDataScrObj MissData;
    public LevelData MissLvlData;

    [Header("Upg Chara Type")]
    public PlayerData UpgCharaData;

    [Header("Boss X Dom Type")]
    public LevelData lvlData;

    [Header("Don't Touch These")]
    public bool IsReached;
    public bool ClaimedRew;
    public int CurrProg, ClaimQuestNum;

    public enum QuestType
    {
        Log,
        KillEnemy,
        DamageEne,
        UnLockChara,
        FinishingLvls,
        KillBoss, FinDom, UpgChara,
        ReachLvls,
        ReachExpLvl,
        ReachCharaExpLvl,
        ReachInGameWrldLvl,
        TalkToNpc,
        FinishWrldMiss,
        WatchAds
    }
}
