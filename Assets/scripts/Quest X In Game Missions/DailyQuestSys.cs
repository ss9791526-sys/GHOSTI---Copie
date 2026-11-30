using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using static LevelData;
using static InGameDungeonsMan;

public class DailyQuestSys : MonoBehaviour
{
    public static DailyQuestSys instance;

    [SerializeField] private CharactersDataHolder PlayerDatas;

    [SerializeField] private EnemiesDataHolder EnemiesData;
    [SerializeField] InGameItemsDataMan inGameItemsMan;

    [SerializeField] private MissionsDataHolder InGameMissions;

    private MissionsDataHolder DailyQuests;

    public List<DailyQuestClass> InGameQuest = new List<DailyQuestClass>();
    public List<DailyQuestClass>  DailyQuest = new List<DailyQuestClass>();
    string DailyQuestsKey;
    private DailyQuestsManager QuestsMan;


    LvFinStarsCou StarsMan;

    private void Awake()
    {
        instance = this;

        for (int i = 0; i < InGameMissions.Missions.Count; i++) 
            for (int Num = 0; Num < InGameMissions.Missions[i].Quests.Count; Num++)
                InGameQuest.Add(InGameMissions.Missions[i].Quests[Num]); 
        if(DailyQuests != null)
        {
            if (DailyQuests.Missions.Count > 0)
                for (int i = 0; i < DailyQuests.Missions.Count; i++)
                    for (int Num = 0; Num < DailyQuests.Missions[i].Quests.Count; Num++)
                        DailyQuest.Add(DailyQuests.Missions[i].Quests[Num]);
        }
        StarsMan = FindObjectOfType<LvFinStarsCou>();
        QuestsMan = FindObjectOfType<DailyQuestsManager>();
    }

    private void Start()
    {
        LogInQuest();
    }

    private void Update()
    {
        //DailyQuestManager();
    }

    public void CheckQuests()   //Called When The Quest Pnl Is Disabled To ReInitailize The Quests Data 
    {
        CheckQuest(InGameQuest);
    }

    private void AddQuestVal(int AddValue, string QuestKey)
    {
        if (!DisableQuests)
        {
            if (DailyQuest.Count > 0)
            {
                string DailyKey = DailyQuestsKey;
                CheckQuest(DailyQuest);
            }
            if (InGameQuest.Count > 0)
            {
                CheckQuest(InGameQuest);
            }
            PrefQuestProg(QuestKey, true, AddValue);
            CheckForNewQuestReach(InGameQuest);

            if (QuestsMan != null)
                QuestsMan.CheckQuests(InGameMissions.Missions, DailyQuestsKey);
        }
    }

    public string GetTypeKey(DailyQuestClass Quest)
    {
        string Key = "";
        DailyQuestClass.QuestType Type = Quest.questType;

        if (Type == DailyQuestClass.QuestType.DamageEne)
        {
            if (Quest.damType == DailyQuestClass.DamType.OnlyDam)
                Key = Type.ToString();
            else if (Quest.damType == DailyQuestClass.DamType.DamEne)
                Key = Type.ToString() + Quest.EneToMakeDamData.ObjData.ObjNameKey;
            else if (Quest.damType == DailyQuestClass.DamType.DamEneWithSpeChara)
                Key = Type.ToString() + Quest.CharaToDamWith.CharaData.ObjNameKey;
            else if (Quest.damType == DailyQuestClass.DamType.DamSpeEneWithSpeChara)
                Key = Type.ToString() + Quest.CharaToDamWith.CharaData.ObjNameKey + Quest.EneToMakeDamData.ObjData.ObjNameKey;

            if (Quest.IsDamInLvlType)
                Key += Quest.DamLvlType.ToString();
        }

        else if (Quest.questType == DailyQuestClass.QuestType.KillEnemy)
        {
            if (Quest.killType == DailyQuestClass.KillType.OnlyKill)
                Key = Type.ToString();
            else if (Quest.killType == DailyQuestClass.KillType.KillEne)
                Key = Type.ToString() + Quest.EnemyToKillData.ObjData.ObjNameKey;
            else if (Quest.killType == DailyQuestClass.KillType.KillEneWithSpeChara)
                Key = Type.ToString() + Quest.PlayerToKillWithData.CharaData.ObjNameKey;
            else if (Quest.killType == DailyQuestClass.KillType.KillSpeEneWithSpeChara)
                Key = Type.ToString() + Quest.PlayerToKillWithData.CharaData.ObjNameKey + Quest.EnemyToKillData.ObjData.ObjNameKey;

            if (Quest.IsKillInLvlType)
                Key += Quest.KillLvlType.ToString();
        }
        else if (Quest.questType == DailyQuestClass.QuestType.TalkToNpc)
            Key = Type.ToString() + Quest.NpcData.ObjNameKey;

        else if (Quest.questType == DailyQuestClass.QuestType.FinishWrldMiss)
            Key = Type.ToString() + Quest.MissData;

        else if (Quest.questType == DailyQuestClass.QuestType.FinDom)
            Key = Type.ToString() + Quest.lvlData.domainData.LvlDataName;

        else if (Quest.questType == DailyQuestClass.QuestType.KillBoss)
            Key = Type.ToString() + Quest.lvlData.BossData.LvlDataName;
        else if (Quest.questType == DailyQuestClass.QuestType.UnLockChara)
            Key = Type.ToString() + Quest.CharaToUnLockData.CharaData.ObjNameKey;
        else if (Quest.questType == DailyQuestClass.QuestType.ReachCharaExpLvl)
            Key = Type.ToString() + Quest.CharaExpData.CharaData.ObjNameKey;
        else if (Quest.questType == DailyQuestClass.QuestType.UpgChara)
            Key = Type.ToString() + Quest.UpgCharaData.CharaData.ObjNameKey;
        else if (Quest.questType == DailyQuestClass.QuestType.FinishingLvls)
            Key = Type.ToString() + Quest.LvlToFinishType.ToString();
        else if (Quest.questType == DailyQuestClass.QuestType.ReachLvls)
            Key = Type.ToString() + Quest.LvlTypeToReach.ToString() + Quest.ActData.ActName;
        else if (Quest.questType == DailyQuestClass.QuestType.ReachExpLvl || Quest.questType == DailyQuestClass.QuestType.ReachInGameWrldLvl
            || Quest.questType == DailyQuestClass.QuestType.Log || Quest.questType == DailyQuestClass.QuestType.WatchAds)
            Key = Type.ToString();

        return Key;
    }

    private void DailyQuestManager()
    {
        DateTime currentTime = DateTime.Parse(PlayerPrefs.GetString(DateTime.Now.ToString(),
            DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        if (string.IsNullOrEmpty(PlayerPrefs.GetString("DailyQuests", DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"))))
            PlayerPrefs.SetString("DailyQuests", DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));

        DateTime NewOffers = DateTime.Parse(PlayerPrefs.GetString("DailyQuests", DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        DateTime Time1 = new DateTime(NewOffers.Year, NewOffers.Month, NewOffers.Day, NewOffers.Hour, NewOffers.Minute, NewOffers.Second);
        TimeSpan timeLeft = Time1 - currentTime;
        double TotalTime = timeLeft.TotalSeconds;


        if(TotalTime < 1)
        {
            DateTime currenttime = DateTime.Now;
            TimeSpan Add1Day = new TimeSpan(1, 0, 0, 0);
            DateTime AddDaytime = currenttime.Add(Add1Day);

            DateTime NewTime = DateTime.Now;
            if (currenttime.Hour > 22)
            {
                NewTime = new DateTime(AddDaytime.Year, AddDaytime.Month, AddDaytime.Day, 22, 00, 00);
            }
            else NewTime = new DateTime(currenttime.Year, currenttime.Month, currenttime.Day, 22, 00, 00);

            PlayerPrefs.SetString("DailyQuests", NewTime.ToString("yyyy/MM/dd hh:mm:ss"));

            LogInQuest();
            DailyQuestsKey = PlayerPrefs.GetString("DailyQuests");

            if (QuestsMan != null)
                QuestsMan.CheckQuests(InGameMissions.Missions, DailyQuestsKey);
        }
    }

    //For Miss Like Battle Pass Sys
    public void GetMissKey()
    {

    }

    bool DisableQuests;
    public void DisableQuestsMan(bool DisableQuest)   //Called In The Try Chara Scene To Disable Quests Cal Sys
    {
        DisableQuests = DisableQuest;
    }

    private void LogInQuest()
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.Log;
        AddQuestVal(1, Type.ToString());
    }

    public void Kill(EnemyData Enemydata = null, PlayerData Character = null, LevelData.LevelType LvlType = LevelData.LevelType.NormalLevel)
    {
        if (!DisableQuests)
        {
            DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.KillEnemy;
            AddQuestVal(1, Type.ToString());
            AddQuestVal(1, Type.ToString() + Enemydata.ObjData.ObjNameKey);
            AddQuestVal(1, Type.ToString() + Character.CharaData.ObjNameKey);
            AddQuestVal(1, Type.ToString() + Character.CharaData.ObjNameKey + Enemydata.ObjData.ObjNameKey);
            AddQuestVal(1, Type.ToString() + Character.CharaData.ObjNameKey + Enemydata.ObjData.ObjNameKey + LvlType.ToString());
        }
    }

    public void DamageEnemies(int Damage, PlayerData Character = null, EnemyData enemyData = null, LevelData.LevelType LvlType = LevelData.LevelType.NormalLevel)
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.DamageEne;
        AddQuestVal(Damage, Type.ToString());
        AddQuestVal(Damage, Type.ToString() + enemyData.ObjData.ObjNameKey);
        AddQuestVal(Damage, Type.ToString() + Character.CharaData.ObjNameKey);
        AddQuestVal(Damage, Type.ToString() + Character.CharaData.ObjNameKey + enemyData.ObjData.ObjNameKey);
        AddQuestVal(Damage, Type.ToString() + Character.CharaData.ObjNameKey + enemyData.ObjData.ObjNameKey + LvlType.ToString());
    }

    public void InGameMissManager(string MissData)
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.FinishWrldMiss;
        AddQuestVal(1, Type.ToString() + MissData);
    }


    public void KillBoss(LevelData BossLvl)
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.KillBoss;
        AddQuestVal(1, Type.ToString() + BossLvl.BossData.LvlDataName);
    }

    public void TalkToNpcManager(ObjsDataScrObj NpcData)
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.TalkToNpc;
        AddQuestVal(1, Type.ToString() + NpcData.ObjNameKey);
    }

    public void UnLockCharacter(PlayerData CharaData)
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.UnLockChara;
        AddQuestVal(1, Type.ToString() + CharaData.CharaData.ObjNameKey);
    }

    public void UpgradeCharaToLvl(PlayerData CharaData)
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.UpgChara;
        AddQuestVal(1, Type.ToString() + CharaData.CharaData.ObjNameKey);
    }

    public void AdQuestmanager()
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.WatchAds; 
        AddQuestVal(1, Type.ToString());
    }

    public void FinishLvlQuestManager(LevelData.LevelType Leveltype)
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.FinishingLvls;
        AddQuestVal(1, Type.ToString() + Leveltype.ToString());
    }

    public void ReachLvlManager(LevelData.LevelType Leveltype, ActLvlsHolderScrObj ActData)
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.ReachLvls;
        AddQuestVal(1, Type.ToString() + Leveltype.ToString() + ActData.ActName.ToString());
    }

    public void AddInGameCharaExpLvl(PlayerData CharaData)
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.ReachCharaExpLvl;
        AddQuestVal(1, Type.ToString() + CharaData.CharaData.ObjNameKey);
    }

    public void ReachExpLvl()
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.ReachExpLvl;
        AddQuestVal(1, Type.ToString());
    }

    public void ReachWrldLvl()
    {
        DailyQuestClass.QuestType Type = DailyQuestClass.QuestType.ReachLvls;
        AddQuestVal(1, Type.ToString());
    }


    private void CheckQuest(List<DailyQuestClass> List)
    {
        if (List.Count > 0)
        {
            for (int i = 0; i < List.Count; i++)
            {
                string Key = GetTypeKey(List[i]);

                List[i].CurrProg = PrefQuestProg(Key, false);
                for (int Num = 0; Num < List[i].QuestData.Count; Num++)
                {
                    if (List[i].CurrProg >= List[i].QuestData[Num].requiredAmount)
                    {
                        List[i].IsReached = true;
                        PrefIsQuestReached(Key, true);
                        List[i].QuestData[Num].IsReachQuest = true;
                    }
                    else
                    {
                        break;
                    }
                }

                if (List[i].CurrProg >= List[i].QuestData[List[i].QuestData.Count - 1].requiredAmount)
                    List[i].CurrProg = List[i].QuestData[List[i].QuestData.Count - 1].requiredAmount;

                List[i].ClaimQuestNum = PrefQuestClaimedNum(Key, false);
                List[i].IsReached = PrefIsQuestReached(Key, false);
                List[i].ClaimedRew = PrefIsQuestClaimed(Key, false);
            }
        }
    }

    private void CheckForNewQuestReach(List<DailyQuestClass> List)
    {
        if (List.Count > 0)
        {
            for (int i = 0; i < List.Count; i++)
            {
                string Key = GetTypeKey(List[i]);

                List[i].CurrProg = PrefQuestProg(Key, false);
                for (int Num = 0; Num < List[i].QuestData.Count; Num++)
                {
                    if (List[i].CurrProg >= List[i].QuestData[Num].requiredAmount)
                    {
                        if (!List[i].QuestData[Num].IsReachQuest)
                            InGameItemsMan.instance.QuestReached(List[i]);
                        List[i].QuestData[Num].IsReachQuest = true;
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }
    }

    public void ClaimedQuestMan(DailyQuestClass Quest)
    {
        int ClaimNum = PrefQuestClaimedNum(GetTypeKey(Quest), true);
        ClaimNum++;
        if(ClaimNum >= Quest.QuestData.Count)
        {
            PrefIsQuestClaimed(GetTypeKey(Quest), true);
        }
        else
        {
            PrefQuestClaimedNum(GetTypeKey(Quest), true);
        }
        if (QuestsMan != null)
            QuestsMan.CheckQuests(InGameMissions.Missions, DailyQuestsKey);
    }


    //===========================InGame Pref Section==========================


    [Header("InGame PrefabsData")]
    public string InGameItemsTestKey, InGameLvlTestKey, SelCharaTestKey, StarsTestKey, TutoLvlKey;

    public bool PrefTutoLvlKey(bool IsReach = false)
    {
        if (IsReach)
            PlayerPrefs.SetInt("Tuto" + TutoLvlKey, 1);

        return PlayerPrefs.GetInt("Tuto" + TutoLvlKey) == 0 ? false : true;
    }

    public int PrefCoins(bool IsGetXSet, int AddVal = 0)
    {
        int Val = PlayerPrefs.GetInt("Coins" + InGameItemsTestKey, 0);
        int NewVal = Val + AddVal;
        if (IsGetXSet)
            PlayerPrefs.SetInt("Coins" + InGameItemsTestKey, NewVal);
         return PlayerPrefs.GetInt("Coins" + InGameItemsTestKey, 0);
    }

    public int PrefUpgItems(bool IsGetXSet, int AddVal = 0)
    {
        int Val = PlayerPrefs.GetInt("UpgradeItems" + InGameItemsTestKey, 0);
        int NewVal = Val + AddVal;
        if (IsGetXSet)
            PlayerPrefs.SetInt("UpgradeItems" + InGameItemsTestKey, NewVal);

        return PlayerPrefs.GetInt("UpgradeItems" + InGameItemsTestKey, 0);
    }

    public int PrefGems(bool IsGetXSet, int AddVal = 0)
    {
        int Val = PlayerPrefs.GetInt("Gems" + InGameItemsTestKey, 0);
        int NewVal = Val + AddVal;
        if (IsGetXSet)
            PlayerPrefs.SetInt("Gems" + InGameItemsTestKey, NewVal);

        return PlayerPrefs.GetInt("Gems" + InGameItemsTestKey, 0);
    }

    public int PrefExp(bool IsGetXSet, int AddVal = 0)
    {
        int Val = PlayerPrefs.GetInt("Exp" + InGameItemsTestKey, 0);
        int NewVal = Val + AddVal;
        if (IsGetXSet)
            PlayerPrefs.SetInt("Exp" + InGameItemsTestKey, NewVal);

        return PlayerPrefs.GetInt("Exp" + InGameItemsTestKey, 0);
    }

    public int PrefSpeItems(LevelCounter.RariItem ItemType,bool IsGetXSet, int AddVal = 0)
    {
        int Val = PlayerPrefs.GetInt(ItemType.ToString() + InGameItemsTestKey, 0);
        int NewVal = Val + AddVal;
        if (IsGetXSet)
            PlayerPrefs.SetInt(ItemType.ToString() + InGameItemsTestKey, NewVal);

        return PlayerPrefs.GetInt(ItemType.ToString() + InGameItemsTestKey, 0);
    }


    public int PrefMystObjs(bool IsGetXSet, int Val = 0)
    {
        if (IsGetXSet)
            PlayerPrefs.SetInt("MystrObj" + InGameItemsTestKey, Val);

        return PlayerPrefs.GetInt("MystrObj" + InGameItemsTestKey, 0);

    }
    public int PrefChests(LevelCounter.RariItem ChestType, bool IsGetXSet, int AddVal = 0)
    {
        int Val = PlayerPrefs.GetInt(ChestType.ToString() + InGameItemsTestKey, 0);
        int NewVal = Val + AddVal;
        if (IsGetXSet)
            PlayerPrefs.SetInt(ChestType.ToString() + InGameItemsTestKey, NewVal);

        return PlayerPrefs.GetInt(ChestType.ToString() + InGameItemsTestKey, 0);
    }

    public int PrefChestNum(bool IsGetXSet, int SetVal = 0)
    {
        int Val = PlayerPrefs.GetInt("ChestNum" + InGameItemsTestKey, 0);
        if (IsGetXSet)
            PlayerPrefs.SetInt("ChestNum" + InGameItemsTestKey, SetVal);
         return PlayerPrefs.GetInt("ChestNum" + InGameItemsTestKey, 0);
    }

    public string PrefChestType(int ChestVal, bool IsGetXSet, string Type = "")
    {
         PlayerPrefs.GetString("ChestType" + ChestVal + InGameItemsTestKey, Type);
        if (IsGetXSet)
            PlayerPrefs.SetString("ChestType" + ChestVal + InGameItemsTestKey, Type);

        return PlayerPrefs.GetString("ChestType" + ChestVal + InGameItemsTestKey, Type);
    }

    public int PrefInGameLvl(bool IsGetXSet, int SetPrefVal = 1)
    {
        if (IsGetXSet)
            PlayerPrefs.SetInt("GlobalLevel" + InGameItemsTestKey, SetPrefVal);

        return PlayerPrefs.GetInt("GlobalLevel" + InGameItemsTestKey, 1);
    }

    public int PrefInGameWrldLvl(bool IsGetXSet, int SetPrefVal = 1)
    {
        if (IsGetXSet)
            PlayerPrefs.SetInt("WordlLevel" + InGameItemsTestKey, SetPrefVal);

        return PlayerPrefs.GetInt("WorldLevel" + InGameItemsTestKey, 1);
    }

    public int PrefLvlNum(ActLvlsHolderScrObj ActData, LevelType levelType, bool IsGetXSet)
    {
        if (IsGetXSet)
        {
            int Val = PlayerPrefs.GetInt(ActData.ActName + levelType + "LevelNum" + InGameLvlTestKey, 1);

            if(levelType == LevelType.NormalLevel)
            {
                int NextVal = Val;
                int NextValNum = NextVal + 1;
                if (NextValNum >= ActData.NormalLvls.Length && PrefActNum(false) >= ActData.ActNum
                    && inGameItemsMan.Acts.Length >= NextValNum)
                {
                    InGameItemsMan.EventData Data = new InGameItemsMan.EventData();
                    Data.EventDesc = "<_New act reached>";
                    Data.EventImg = GetLvlIcon(LevelType.NormalLevel);
                    InGameItemsMan.instance.NewEventLocked(Data);
                }
                for(int i = 0; i < ActData.OtherLvlTypeData.Length; i++)
                {
                    int NextLvlNum = Val;
                    if(NextLvlNum + 1 == ActData.OtherLvlTypeData[i].levelNum)
                    {
                        if (ActData.OtherLvlTypeData[i].Leveltype == LevelType.TerminatorLevel)
                        {
                            InGameItemsMan.EventData Data = new InGameItemsMan.EventData();
                            Data.EventDesc = "<_Act> " + ActData.ActNum + " - <_terminator level is locked>";
                            Data.EventImg = GetLvlIcon(LevelType.TerminatorLevel);
                            InGameItemsMan.instance.NewEventLocked(Data);
                        }
                        if (ActData.OtherLvlTypeData[i].Leveltype == LevelType.DomainLvlType)
                        {
                            InGameItemsMan.EventData Data = new InGameItemsMan.EventData();
                            Data.EventDesc = "<_Act> " + ActData.ActNum + " - <_" + ActData.OtherLvlTypeData[i].domainData.LvlDataName + ">";
                            Data.EventImg = GetLvlIcon(LevelType.DomainLvlType);
                            InGameItemsMan.instance.NewEventLocked(Data);
                        }
                    }
                }
                int ActNum = ActData.ActNum;
                int NextAct = ActNum + 1;
                if (NextAct > inGameItemsMan.Acts.Length)
                {
                    InGameItemsMan.EventData Data = new InGameItemsMan.EventData();
                    Data.EventDesc = "<_Act> " + NextAct + " <_reached>";
                    Data.EventImg = null;
                    InGameItemsMan.instance.NewEventLocked(Data);
                }
            }

            PlayerPrefs.SetInt(ActData.ActName + levelType + "LevelNum" + InGameLvlTestKey, Val++);
        }

        int NewVal = PlayerPrefs.GetInt(ActData.ActName + levelType + "LevelNum" + InGameLvlTestKey, 1);
        if (NewVal >= inGameItemsMan.Acts.Length)
            return inGameItemsMan.Acts.Length;
        else
            return NewVal;
    }

    Sprite GetLvlIcon(LevelData.LevelType Type)
    {
        Sprite Img = null;
        for(int i = 0; i < inGameItemsMan.LvlTypeIconsDatas.Length; i++)
        {
            if (inGameItemsMan.LvlTypeIconsDatas[i].LvlType == Type)
            {
                Img = inGameItemsMan.LvlTypeIconsDatas[i].LvlTypeIcon;
                break;
            }
        }
        return Img;
    }

    public int PrefStars(ActLvlsHolderScrObj ActData, LevelData LvlType, bool IsGetXSet, int SetPrefVal = 0)
    {
        if (IsGetXSet)
            PlayerPrefs.SetInt(LvlType.Leveltype.ToString() + LvlType.levelNum.ToString() + "Stars" + InGameLvlTestKey, SetPrefVal);

        PrefIsLockAbyssMode(ActData, true);
        return PlayerPrefs.GetInt(LvlType.Leveltype.ToString() + LvlType.levelNum.ToString() + "Stars" + InGameLvlTestKey, SetPrefVal);
    }

    public int PrefLvlExploRate(ActLvlsHolderScrObj ActData, LevelData LvlType, bool IsGetXSet, int SetPrefVal = 0)
    {
        if (IsGetXSet)
            PlayerPrefs.SetInt(LvlType.Leveltype.ToString() + LvlType.levelNum.ToString() + "Exploration" + InGameLvlTestKey, SetPrefVal);

        PrefIsLockAbyssMode(ActData, true);
        return PlayerPrefs.GetInt(LvlType.Leveltype.ToString() + LvlType.levelNum.ToString() + "Exploration" + InGameLvlTestKey, 0);
    }

    public int PrefActNum(bool IsGetXSet)
    {
        int CurrAct = PlayerPrefs.GetInt("ActReached" + InGameLvlTestKey, 1);

        if (IsGetXSet)
            PlayerPrefs.SetInt("ActReached" + InGameLvlTestKey, CurrAct++);

        return PlayerPrefs.GetInt("ActReached" + InGameLvlTestKey, 1);
    }

    public bool PrefIsLockAbyssMode(ActLvlsHolderScrObj LvlsHold, bool IsGetXSet = false)
    {
        if (IsGetXSet)
        {
            int TotalStars = 0;
            int MaxStars = 0;
            bool AllStarsColl = false;

            float TotalExploRate = 0;
            int MaxExploRate = LvlsHold.NormalLvls.Length * 100;
            bool AllExploRateReached = false;

            for (int i = 0; i < LvlsHold.NormalLvls.Length; i++)
            {
                if (LvlsHold.NormalLvls[i].Leveltype == LevelType.NormalLevel)
                {
                    int Total = TotalStars;
                    TotalStars = Total + PlayerPrefs.GetInt(LvlsHold.NormalLvls[i].Leveltype.ToString() + LvlsHold.NormalLvls[i].levelNum.ToString() + 
                        "Stars" + InGameLvlTestKey, 0);
                    MaxStars += 3;
                }
                float TotalExp = TotalExploRate;
                TotalExploRate = TotalExp + PlayerPrefs.GetInt(LvlsHold.NormalLvls[i].Leveltype.ToString() + LvlsHold.NormalLvls[i].levelNum.ToString() +
                        "Exploration" + InGameLvlTestKey, 0);
            }
            if (MaxStars >= TotalStars)
                AllStarsColl = true;
            if ((int)Mathf.Floor(TotalExploRate) >= MaxExploRate)
                AllExploRateReached = true;

            if (AllStarsColl && AllExploRateReached)
            {
                bool LockBool = PlayerPrefs.GetInt(LvlsHold.ActName + SelCharaTestKey) == 0 ? false : true;
                if (!LockBool)
                {
                    PlayerPrefs.SetInt(LvlsHold.ActName + SelCharaTestKey, 1);

                    InGameItemsMan.EventData Data = new InGameItemsMan.EventData();
                    Data.EventDesc = "<_Act>" + LvlsHold.ActNum + " - <_Abyss mode> <_is locked>";
                    Data.EventImg = GetLvlIcon(LevelType.MissionTypeLevel);
                }
            }
        }

        return PlayerPrefs.GetInt(LvlsHold.ActName + SelCharaTestKey) == 0 ? false : true;
    }

    public int PrefDomainLvlTypeNum(string DomainName, bool IsGetXSet)
    {
        int DomNum = PlayerPrefs.GetInt(DomainName + InGameLvlTestKey, 0);
        int Val = DomNum + 1;
        if (IsGetXSet)
            PlayerPrefs.SetInt(DomainName + InGameLvlTestKey, Val);

        return PlayerPrefs.GetInt(DomainName + InGameLvlTestKey);
    }


    public int PrefHighKills(LevelData LvlType, bool IsGetXSet, int SetPrefVal = 0)
    {
        if (IsGetXSet)
            PlayerPrefs.SetInt(LvlType.Leveltype.ToString() + LvlType.levelNum.ToString() + "High Kills" + InGameLvlTestKey, SetPrefVal);

        return PlayerPrefs.GetInt(LvlType.Leveltype.ToString() + LvlType.levelNum.ToString() + "High Kills" + InGameLvlTestKey, 0);
    }

    public bool PrefIsMissDone(string QuestKey, bool IsGetXSet)
    {
        if (IsGetXSet)
            PlayerPrefs.SetInt(QuestKey + InGameLvlTestKey, 1);

        return PlayerPrefs.GetInt(QuestKey + InGameLvlTestKey) == 0 ? false : true;
    }

    public int PrefSelBossLvlType(string BossName, bool IsGetXSet = false, int BossTypeNum = 0)
    {
        int DomNum = PlayerPrefs.GetInt(BossName + InGameLvlTestKey, 0);
        if (IsGetXSet)
            PlayerPrefs.SetInt(BossName + InGameLvlTestKey, BossTypeNum);

        return PlayerPrefs.GetInt(BossName + InGameLvlTestKey, 0);
    }

    //=======================Player Test Key====================================

    public string PrefSelPlayer(bool IsGetXSet = false, PlayerData playerData = null)
    {
        if (IsGetXSet)
            PlayerPrefs.SetString("SelectedCharacter" + SelCharaTestKey, playerData.CharaData.ObjNameKey);

        return PlayerPrefs.GetString("SelectedCharacter" + SelCharaTestKey, "Jack");
    }


    public string PrefSelDemoPlayer(bool IsGetXSet = false, PlayerData playerData = null)
    {
        if (IsGetXSet)
            PlayerPrefs.SetString("SelectedDemoCharacter" + SelCharaTestKey, playerData.CharaData.ObjNameKey);

        return PlayerPrefs.GetString("SelectedDemoCharacter" + SelCharaTestKey, "Jack");
    }

    public int PrefPlayerLvl(PlayerData playerData, bool IsGetXSet)
    {
        int Val = PlayerPrefs.GetInt(playerData.CharaData.ObjNameKey + "PlayerLevel" + SelCharaTestKey, 1);
        int NewVal = Val + 1;
        if (IsGetXSet)
            PlayerPrefs.SetInt(playerData.CharaData.ObjNameKey + "PlayerLevel" + SelCharaTestKey, NewVal);

        return PlayerPrefs.GetInt(playerData.CharaData.ObjNameKey + "PlayerLevel" + SelCharaTestKey, 1);
    }

    public int PrefInGamePlayerLvl(PlayerData playerData, bool IsGetXSet, int SetVal = 0)
    {
        int Val = PlayerPrefs.GetInt(playerData.CharaData.ObjNameKey + "InGamePlayerLevel" + SelCharaTestKey, 1);
        
        if (IsGetXSet)
        {
            PlayerPrefs.SetInt(playerData.CharaData.ObjNameKey + "InGamePlayerLevel" + SelCharaTestKey, SetVal);
            AddInGameCharaExpLvl(playerData);
        }

        return PlayerPrefs.GetInt(playerData.CharaData.ObjNameKey + "InGamePlayerLevel" + SelCharaTestKey, 1);
    }

    public int PrefInGamePlayerExp(PlayerData playerData, bool IsGetXSet, int AddVal = 0)
    {
        int Val = PlayerPrefs.GetInt(playerData.CharaData.ObjNameKey + "InGamePlayerLevelExp" + SelCharaTestKey, 1);
        int NewVal = Val + AddVal;
        if (IsGetXSet)
            PlayerPrefs.SetInt(playerData.CharaData.ObjNameKey + "InGamePlayerLevelExp" + SelCharaTestKey, NewVal);

        return PlayerPrefs.GetInt(playerData.CharaData.ObjNameKey + "InGamePlayerLevelExp" + SelCharaTestKey, 1);
    }


    public bool PrefIsLockPlayer(bool IsGetXSet, PlayerData playerData)
    {
        if (IsGetXSet)
        {
            PlayerPrefs.SetInt(playerData.CharaData.ObjNameKey + SelCharaTestKey, 1);

            InGameItemsMan.EventData Data = new InGameItemsMan.EventData();
            Data.EventDesc = "<_New character locked>";
            for(int i = 0; i < PlayerDatas.CharactersData.Length; i++)
            {
                if (PlayerDatas.CharactersData[i] == playerData)
                {
                    Data.EventImg = PlayerDatas.CharactersData[i].CharaData.ObjImg;
                    break;
                }
            }

            InGameItemsMan.instance.NewEventLocked(Data);
        }

        return PlayerPrefs.GetInt(playerData.CharaData.ObjNameKey + SelCharaTestKey) == 0 ? false : true;
    }

    //========================Quests Manager Section=================================

    public bool PrefIsQuestReached(string QuestKey, bool IsGetXSet)
    {
        if (IsGetXSet)
            PlayerPrefs.SetInt("QuestReached" + QuestKey + InGameLvlTestKey, 1);

        return PlayerPrefs.GetInt("QuestReached" + QuestKey + InGameLvlTestKey) == 0 ? false : true;
    }

    public int PrefQuestProg(string QuestKey, bool IsGetXSet, int SetPrefVal = 0)
    {
        int Val = PlayerPrefs.GetInt("QuestProg" + QuestKey + InGameLvlTestKey, 0);
        int NewVal = Val + SetPrefVal;
        if (IsGetXSet)
            PlayerPrefs.SetInt("QuestProg" + QuestKey + InGameLvlTestKey, NewVal);

        return PlayerPrefs.GetInt("QuestProg" + QuestKey + InGameLvlTestKey, 0);
    }

    public bool PrefIsQuestClaimed(string QuestKey, bool IsGetXSet)
    {
        if (IsGetXSet)
            PlayerPrefs.SetInt("QuestClaimed" + QuestKey + InGameLvlTestKey, 1);

        return PlayerPrefs.GetInt("QuestClaimed" + QuestKey + InGameLvlTestKey) == 0 ? false : true;
    }

    public int PrefQuestClaimedNum(string QuestKey, bool IsGetXSet)
    {
        int Val = PlayerPrefs.GetInt("QuestProg" + QuestKey + InGameLvlTestKey, 0);
        int NewVal = Val + 1;
        if (IsGetXSet)
            PlayerPrefs.SetInt("QuestReachNum" + QuestKey + InGameLvlTestKey, NewVal);

        return PlayerPrefs.GetInt("QuestReachNum" + QuestKey + InGameLvlTestKey, 0);
    }


    //========================= Player In Game Effects Sys======================

    public bool PrefPlayerInGameSpeEff(PlayerData Data, string EffNameKey, bool IsGetXSet = false)
    {
        if (IsGetXSet)
            PlayerPrefs.SetInt(EffNameKey + Data.CharaData.ObjNameKey + InGameLvlTestKey, 1);

        return PlayerPrefs.GetInt(EffNameKey + Data.CharaData.ObjNameKey + InGameLvlTestKey) == 0 ? false : true;
    }

    public bool PrefPlayerInGameSpeEffLock(PlayerData Data, string EffNameKey, bool IsGetXSet = false)
    {
        if (IsGetXSet)
            PlayerPrefs.SetInt("EffLock" + EffNameKey + Data.CharaData.ObjNameKey + InGameLvlTestKey, 1);

        return PlayerPrefs.GetInt("EffLock" + EffNameKey + Data.CharaData.ObjNameKey + InGameLvlTestKey) == 0 ? false : true;
    }
}
