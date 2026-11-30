using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;
using static InGameItemsMan;

public class DailyQuestsManager : MonoBehaviour
{
    [SerializeField] Button OpenSecButt, CloseSecButt;
    [SerializeField] private Image NotifImg;
    [SerializeField] ObjsAnimManager OpenSecPnl, CloseSecPnl;
    [SerializeField] MissionsDataHolder QuestsMan;

    [Space]
    [Header("Dally Quest Section")]
    private GameObject DailyQuestPanel;
    private Button DailyQuestButt;
    private TextMeshProUGUI NextQuestTime;

    private TimeSpan timeLeft;
    private double totalSecondsLeft;

    private List<QuestsTypeHolder> DailyQuestsList = new List<QuestsTypeHolder>();

    [Space]
    [Header("InGame Missions")]
    [SerializeField] private DailyQuestHandler QuestHandlerPrefab;
    [SerializeField] private GameObject QuestsTypeClassHandl, HandlerContent;
    [SerializeField] Button[] MissTypeButts;

    [Header("Rewards Section")]
    [SerializeField] GameObject RewardsSec;
    [SerializeField] Button[] FinLvlTypeSecRewButts;
    [SerializeField] Button ClaimQuestRewTypeButt;
    [SerializeField] GameObject AllQuestsTypeRewDoneObj;
    [SerializeField] private TranslatorText FinQuestsPorText;
    List<RewButtCheckList> FinLvlTypeButtData = new List<RewButtCheckList>();

    public List<DailyQuestHandler> QuestsHandlers;
    public List<QuestsTypeHolder> MissQuestsList = new List<QuestsTypeHolder>();
    private List<DailyQuestClass> ClaimedQuest = new List<DailyQuestClass>(), ReachedQuest = new List<DailyQuestClass>(),
        NoClaimedQuest = new List<DailyQuestClass>();

    List<DailyQuestClass> SortedQuests = new List<DailyQuestClass>();

    List<QuestsDataButts> ActQuestsList = new List<QuestsDataButts>();

    [System.Serializable]
    public class QuestsDataButts
    {
        public Button OpenQuestsButt;
        public List<DailyQuestHandler> QuestsData = new List<DailyQuestHandler>();
        public Image NotifImg;
    }

    public void Start()
    {
        OpenFirstMissDataType();

        for (int Num = 0; Num < QuestsMan.Missions.Count; Num++)
        {
            MissTypeButts[Num].gameObject.SetActive(true);
            SetQuestDataData(QuestsMan.Missions[Num], Num);
            SetQuestData(MissTypeButts[Num], QuestsMan.Missions[Num], QuestsMan.Missions[Num].Quests);
        }
        for (int RestNum = QuestsMan.Missions.Count; RestNum < MissTypeButts.Length; RestNum++)
            MissTypeButts[RestNum].gameObject.SetActive(false);

        CloseSecPnl.StartAnim();

        OpenSecButt.onClick.AddListener(OpenFirstMissDataType);
        CloseSecButt.onClick.AddListener(() => CloseSecPnl.StartAnim());

        bool IsNotif = false;
        for (int Num = 0; Num < QuestsMan.Missions.Count; Num++)
            for (int i = 0; i < QuestsMan.Missions[Num].Quests.Count; i++)
                if (!QuestsMan.Missions[Num].Quests[i].IsReached)
                    if (!QuestsMan.Missions[Num].Quests[i].ClaimedRew && !GetAllRewBool(QuestsMan.Missions[Num].QuestsSecName))
                        IsNotif = true;

        if(IsNotif)
            NotifImg.gameObject.SetActive(true);
        else
            NotifImg.gameObject.SetActive(false);

        FinLvlTypeButtData = InGameItemsMan.instance.GetRewButtData(FinLvlTypeSecRewButts);
    }

    private void OpenFirstMissDataType()
    {
        OpenSecPnl.StartAnim();
        //TRo Set Handlers To the Start Butt
        HandlerContent.transform.localPosition = Vector2.zero;
        QuestsTypeClassHandl.transform.localPosition = Vector2.zero;
        QuestsList = QuestsMan.Missions[0].Quests;

        DailyQuestSys.instance.CheckQuests();
        MissTypeButts[0].Select();
        SetQuestData(MissTypeButts[0], QuestsMan.Missions[0], QuestsMan.Missions[0].Quests);
        SortRechQuests();
    }

    private void SetQuestDataData(QuestsTypeHolder QuestsData, int Num)
    {
        List<DailyQuestClass> Quests = QuestsData.Quests;

        QuestsDataButts Data = new QuestsDataButts();
        Data.OpenQuestsButt = MissTypeButts[Num];
        Data.NotifImg = MissTypeButts[Num].GetComponentInChildren<Image>();

        MissTypeButts[Num].GetComponentInChildren<TranslatorText>().ReadTextFile(null, QuestsData.QuestsSecName);
        MissTypeButts[Num].GetComponent<Button>().onClick.AddListener(() => SetQuestData(MissTypeButts[Num], QuestsData, Quests));

        for (int i = 0; i < Quests.Capacity; i++)
        {
            GameObject QuestHold = Instantiate(QuestHandlerPrefab.gameObject, transform.position, Quaternion.identity);
            QuestHold.transform.SetParent(HandlerContent.transform);
            QuestHold.transform.localScale = Vector3.one;

            Data.QuestsData.Add(QuestHold.GetComponent<DailyQuestHandler>());
            QuestHold.GetComponent<DailyQuestHandler>().Initialize();
            QuestHold.gameObject.SetActive(false);
        }
        ActQuestsList.Add(Data);
    }

    //Tp Restart Quests Condition When The Player Collect The Quest Rewards;
    public void ResetQuestsFilter()
    {
        SortRechQuests();
    }

    private void Update()
    {
        //if(Initialize) 
        //   CheckForNewQuests();
    }

    public void CheckQuests(List<QuestsTypeHolder> inGameQuests, string DailyKey)
    {
        MissQuestsList = inGameQuests;
        //  DailyQuestsList = DailyQuests;
        //  DailyQuestKey = DailyKey; 
        // InMissQuestNotifImg.gameObject.SetActive(false);
        //   DailyQuestNotifImg.gameObject.SetActive(false);

        //  for (int i = 0; i < inGameQuests.Count; i++)
        // {
        //    UnityEvent Event = new UnityEvent();
        //   Event.AddListener(() => InMissQuestNotifImg.gameObject.SetActive(true));
        //  Event.AddListener(() => NotifImg.gameObject.SetActive(true));
        //  CheckForReachQuests(inGameQuests[i].Quests, Event);
        //  }

        // for (int i = 0; i < DailyQuests.Count; i++)
        // {
        //     UnityEvent Event = new UnityEvent();
        //   Event.AddListener(() => DailyQuestNotifImg.gameObject.SetActive(true));
        //  Event.AddListener(() => NotifImg.gameObject.SetActive(true));
        //   CheckForReachQuests(DailyQuests[i].Quests, Event);
        //   }

        // DailyQuestButt.onClick.RemoveAllListeners();
        //  InMissionButt.onClick.RemoveAllListeners();

        //  DailyQuestButt.onClick.AddListener(OpenDailyQuests);
        // InMissionButt.onClick.AddListener(OpenMissFonct);

        // OpenSecButt.onClick.RemoveAllListeners();
        // OpenSecButt.onClick.AddListener(OpenMissFonct);


        //For First Open Sec Notif Img Butt System
        bool IsNotif = false;
        for (int Num = 0; Num < QuestsMan.Missions.Count; Num++)
            for (int i = 0; i < QuestsMan.Missions[Num].Quests.Count; i++)
                if (!QuestsMan.Missions[Num].Quests[i].IsReached)
                    if (!QuestsMan.Missions[Num].Quests[i].ClaimedRew && !GetAllRewBool(QuestsMan.Missions[Num].QuestsSecName))
                        NotifImg.gameObject.SetActive(true);

        if (IsNotif)
            NotifImg.gameObject.SetActive(true);
        else
            NotifImg.gameObject.SetActive(false);
    }

    public List<DailyQuestClass> QuestsList = new List<DailyQuestClass>();
    private void SetQuestData(Button OpenQuestsButt, QuestsTypeHolder ListHold, List<DailyQuestClass> Quests)
    {
        List<DailyQuestHandler> Handlers = new List<DailyQuestHandler>();
        CheckAllQuestsRew(ListHold, OpenQuestsButt);

       for(int i = 0; i < ActQuestsList.Count; i++)
        {
            if(OpenQuestsButt == ActQuestsList[i].OpenQuestsButt)
            {
                Handlers = ActQuestsList[i].QuestsData;
            }
            else
                for (int Data = 0; Data < ActQuestsList[i].QuestsData.Count; Data++)
                    ActQuestsList[i].QuestsData[Data].gameObject.SetActive(false);
        }
        for (int i = 0; i < Handlers.Count; i++)
        {
            Handlers[i].gameObject.SetActive(true);
        }
        InGameItemsMan.instance.ItemDataCheck(ListHold.FinishAllQuestRews, FinLvlTypeButtData);
        RewardsSec.SetActive(ListHold.FinishAllQuestRews.Count > 0);
        QuestsHandlers = Handlers;
        QuestsList = Quests;
        SortRechQuests();
    }


    private void CheckAllQuestsRew(QuestsTypeHolder QuestHold, Button OpenQuestsButt)
    {
        List<DailyQuestClass> QuestsData = QuestHold.Quests;
        int MaxQuests = QuestsData.Count;
        int QuestNum = 0;

        int ReachQuests = 0;
        int MaxReachQuests = 0;

        for(int i = 0; i < QuestsData.Count; i++)
        {
            if (QuestsData[i].ClaimQuestNum > QuestsData[i].QuestData.Count)
                QuestNum++;

            ReachQuests += QuestsData[i].ClaimQuestNum;
            MaxReachQuests += QuestsData[i].QuestData.Count;
        }

        for (int i = 0; i < ActQuestsList.Count; i++)
        {
            if (OpenQuestsButt == ActQuestsList[i].OpenQuestsButt)
            {
                if (MaxQuests >= QuestNum)
                {
                    GetQuestTypeRew(QuestHold, ActQuestsList[i].NotifImg);
                }
                else
                {
                    ActQuestsList[i].NotifImg.gameObject.SetActive(false);
                    ClaimQuestRewTypeButt.gameObject.SetActive(false);
                    AllQuestsTypeRewDoneObj.gameObject.SetActive(false);
                }
                break;
            }
        }

        float Por = Mathf.Floor(ReachQuests / MaxReachQuests * 100);
        FinQuestsPorText.ReadTextFile(null, "<_Finish all quests> " + Por + "%");
    }

    private void GetQuestTypeRew(QuestsTypeHolder QuestHold, Image NotImg)
    {
        InGameItemsMan.instance.ItemDataCheck(QuestHold.FinishAllQuestRews, FinLvlTypeButtData);
        if (!GetAllRewBool(QuestHold.QuestsSecName))
        {
            ClaimQuestRewTypeButt.gameObject.SetActive(true);
            AllQuestsTypeRewDoneObj.gameObject.SetActive(false);

            ClaimQuestRewTypeButt.onClick.RemoveAllListeners();
            UnityEvent ClaimTypeRew = new UnityEvent();
            ClaimTypeRew.AddListener(() => PlayerPrefs.SetInt(QuestHold.QuestsSecName, 1));
            ClaimTypeRew.AddListener(() => LevelCounter.instance.SetRewards(QuestHold.FinishAllQuestRews, null, false));
            ClaimQuestRewTypeButt.onClick.AddListener(() => ClaimTypeRew.Invoke());
            NotImg.gameObject.SetActive(true);
        }
        else
        {
            ClaimQuestRewTypeButt.gameObject.SetActive(false);
            AllQuestsTypeRewDoneObj.gameObject.SetActive(true);
        }
    }

    private bool GetAllRewBool(string Tag)
    {
        return PlayerPrefs.GetInt(Tag) == 0 ? false : true;
    }

    // =======================Daily quest Manager ========================

    private void  CheckForNewQuests()
    {
        DateTime currentTime = DateTime.Now;
        DateTime currenttime = DateTime.Now;
        TimeSpan Add1Day = new TimeSpan(1, 0, 0, 0);
        DateTime AddDaytime = currenttime.Add(Add1Day);

        DateTime NewTime = DateTime.Now;
        if (currenttime.Hour > 22)
        {
            NewTime = new DateTime(AddDaytime.Year, AddDaytime.Month, AddDaytime.Day, 22, 00, 00);
        }
        else NewTime = new DateTime(currenttime.Year, currenttime.Month, currenttime.Day, 22, 00, 00);

        timeLeft = NewTime - currentTime;
        totalSecondsLeft = timeLeft.TotalSeconds;

        string text;
        text = "";
        if (totalSecondsLeft > 1)
        {
            if (timeLeft.Days != 0)
            {
                text += timeLeft.Days + "d ";
                text += timeLeft.Hours + "h";
            }
            else if (timeLeft.Hours != 0)
            {
                text += timeLeft.Hours + "h ";
                text += timeLeft.Minutes + "m";
            }
            else if (timeLeft.Minutes != 0)
            {
                TimeSpan ts = TimeSpan.FromSeconds(totalSecondsLeft);
                text += ts.Minutes + "m ";
                text += ts.Seconds + "s";
            }
            else
            {
                text += Mathf.FloorToInt((float)totalSecondsLeft) + "s";
            }
            totalSecondsLeft -= Time.deltaTime;
            NextQuestTime.text = text;
        }
        NextQuestTime.text = text;
    }

    //=====================Quests Management ==============

    private void SortRechQuests()
    {
        for(int i = 0; i < QuestsList.Count; i++)
        {
            DailyQuestClass Quest = QuestsList[i];
            if (Quest.IsReached)
            {
                if (Quest.ClaimedRew)
                    ClaimedQuest.Add(Quest);
                else
                {
                    ReachedQuest.Add(Quest);
                    //NotifImg.gameObject.SetActive(true);
                }
            }

            else
                NoClaimedQuest.Add(Quest);
        }
        SortingQuest();
    }


    private void SortingQuest()
    {
        SetQuests(ReachedQuest, SortedQuests);
        SetQuests(NoClaimedQuest, SortedQuests);
        SetQuests(ClaimedQuest, SortedQuests);

        for (int i = 0; i < QuestsHandlers.Count; i++)
            QuestsHandlers[i].SetQuest(SortedQuests[i]);
    }

    private void SetQuests(List<DailyQuestClass> Missions, List<DailyQuestClass> AddList)
    {
        if (Missions.Count > 0) 
            for (int i = 0; i < Missions.Count; i++)
                AddList.Add(Missions[i]);
    }

    //=================================== Sorting Quests=============================

    private void goaReach(string Key, MissionsDataHolder MissHold, DailyQuestClass Quest)
    {
        int CurrentPro = 0;

        if (Quest.questType == DailyQuestClass.QuestType.KillEnemy)
        {
            CurrentPro = PlayerPrefs.GetInt("QuestProgression" + Quest.questType + Quest.EnemyToKillData +
                Quest.PlayerToKillWithData + Key, 0);

            PlayerPrefs.SetInt("QuestProgression" + Quest.questType + Quest.EnemyToKillData + Quest.PlayerToKillWithData + Key, CurrentPro);
            Quest.IsReached = PlayerPrefs.GetInt("QuestReach" + Quest.questType + Quest.EnemyToKillData + Quest.PlayerToKillWithData + Key) == 0 ? false : true;
            Quest.ClaimedRew = PlayerPrefs.GetInt("QuestClaimed" + Quest.questType + Quest.EnemyToKillData + Quest.PlayerToKillWithData + Key) == 0 ? false : true;
        }
        else if (Quest.questType == DailyQuestClass.QuestType.DamageEne)
        {
            CurrentPro = PlayerPrefs.GetInt("QuestProgression" + Quest.questType + Quest.EneToMakeDamData + Quest.CharaToDamWith + Key, 0);
         ;

            PlayerPrefs.SetInt("QuestProgression" + Quest.questType + Quest.EnemyToKillData + Quest.PlayerToKillWithData + Key, CurrentPro);
            Quest.IsReached = PlayerPrefs.GetInt("QuestReach" + Quest.questType + Quest.EnemyToKillData + Quest.PlayerToKillWithData + Key) == 0 ? false : true;
            Quest.ClaimedRew = PlayerPrefs.GetInt("QuestClaimed" + Quest.questType + Quest.EnemyToKillData + Quest.PlayerToKillWithData + Key) == 0 ? false : true;
        }
        else if (Quest.questType == DailyQuestClass.QuestType.FinishingLvls)
        {
            int AddVal = PlayerPrefs.GetInt("QuestProgr" + Quest.questType + Quest.EneToMakeDamData + Quest.CharaToDamWith, 0);

            CurrentPro = PlayerPrefs.GetInt("QuestProgression" + Quest.questType + Quest.LvlToFinishType + Key, 0);
            CurrentPro += AddVal;

            PlayerPrefs.SetInt("QuestProgression" + Quest.questType + Quest.LvlToFinishType + Key, CurrentPro);
            Quest.IsReached = PlayerPrefs.GetInt("QuestReach" + Quest.questType + Quest.LvlToFinishType + Key) == 0 ? false : true;
            Quest.ClaimedRew = PlayerPrefs.GetInt("QuestClaimed" + Quest.questType + Quest.LvlToFinishType + Key) == 0 ? false : true;
        }
        else if (Quest.questType == DailyQuestClass.QuestType.Log)
        {
            int AddVal = PlayerPrefs.GetInt("QuestProgr" + Quest.questType, 0);

            CurrentPro = PlayerPrefs.GetInt("QuestProgression" + Quest.questType + Key, 0);
            CurrentPro += AddVal;

            PlayerPrefs.SetInt("QuestProgression" + Quest.questType + Key, CurrentPro);
            Quest.IsReached = PlayerPrefs.GetInt("QuestReach" + Quest.questType + Key) == 0 ? false : true;
            Quest.ClaimedRew = PlayerPrefs.GetInt("QuestClaimed" + Quest.questType + Key) == 0 ? false : true;
        }
        else if (Quest.questType == DailyQuestClass.QuestType.UnLockChara)
        {
            int AddVal = PlayerPrefs.GetInt("QuestProgr" + Quest.questType + Quest.CharaToUnLockData, 0);

            CurrentPro = PlayerPrefs.GetInt("QuestProgression" + Quest.questType + Quest.CharaToUnLockData + Key, 0);
            CurrentPro += AddVal;

            PlayerPrefs.SetInt("QuestProgression" + Quest.questType + Quest.CharaToUnLockData + Key, CurrentPro);
            Quest.IsReached = PlayerPrefs.GetInt("QuestReach" + Quest.questType + Quest.CharaToUnLockData + Key) == 0 ? false : true;
            Quest.ClaimedRew = PlayerPrefs.GetInt("QuestClaimed" + Quest.questType + Quest.CharaToUnLockData + Key) == 0 ? false : true;
        }
        else if (Quest.questType == DailyQuestClass.QuestType.WatchAds)
        {
            int AddVal = PlayerPrefs.GetInt("QuestProgr" + Quest.questType, 0);

            CurrentPro = PlayerPrefs.GetInt("QuestProgression" + Quest.questType + Key, 0);
            CurrentPro += AddVal;

            PlayerPrefs.SetInt("QuestProgression" + Quest.questType + Key, CurrentPro);
            Quest.IsReached = PlayerPrefs.GetInt("QuestReach" + Quest.questType + Key) == 0 ? false : true;
            Quest.ClaimedRew = PlayerPrefs.GetInt("QuestClaimed" + Quest.questType + Key) == 0 ? false : true;
        }
        else if (Quest.questType == DailyQuestClass.QuestType.TalkToNpc)
        {
            int AddVal = PlayerPrefs.GetInt("QuestProgr" + Quest.questType + Quest.NpcData, 0);

            CurrentPro = PlayerPrefs.GetInt("QuestProgression" + Quest.questType + Quest.NpcData + Key, 0);
            CurrentPro += AddVal;

            PlayerPrefs.SetInt("QuestProgression" + Quest.questType + Quest.NpcData + Key, CurrentPro);
            Quest.IsReached = PlayerPrefs.GetInt("QuestReach" + Quest.questType + Quest.NpcData + Key) == 0 ? false : true;
            Quest.ClaimedRew = PlayerPrefs.GetInt("QuestClaimed" + Quest.questType + Quest.NpcData + Key) == 0 ? false : true;
        }
        else if (Quest.questType == DailyQuestClass.QuestType.FinishWrldMiss)
        {
            int AddVal = PlayerPrefs.GetInt("QuestProgr" + Quest.questType + Quest.MissData, 0);

            CurrentPro = PlayerPrefs.GetInt("QuestProgression" + Quest.questType + Quest.MissData + Key, 0);

            Quest.IsReached = PlayerPrefs.GetInt("QuestReach" + Quest.questType + Quest.MissData + Key) == 0 ? false : true;
            Quest.ClaimedRew = PlayerPrefs.GetInt("QuestClaimed" + Quest.questType + Quest.MissData + Key) == 0 ? false : true;
        }
        else     // For Other Types such As Reach Lvls and Glo Lvl
        {
            int AddVal = PlayerPrefs.GetInt("QuestProgr" + Quest.questType, 0);

            CurrentPro = PlayerPrefs.GetInt("QuestProgression" + Quest.questType + Key, 0);
            CurrentPro = AddVal;

            PlayerPrefs.SetInt("QuestProgression" + Quest.questType + Key, CurrentPro);
            Quest.IsReached = PlayerPrefs.GetInt("QuestReach" + Quest.questType + Key) == 0 ? false : true;
            Quest.ClaimedRew = PlayerPrefs.GetInt("QuestClaimed" + Quest.questType + Key) == 0 ? false : true;
        }
        Quest.CurrProg = CurrentPro;


        if (Quest.IsReached)
        {
            InGameItemsMan ItemsMan = FindObjectOfType<InGameItemsMan>();
            ItemsMan.CloseQuestData(Quest);
        }
    }

}
