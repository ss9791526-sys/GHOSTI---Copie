using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;


public class DailyQuestHandler : MonoBehaviour
{
    public DailyQuestClass Quest;         // called From Daily Quest Manager Scr

    [Header("For Quest Data Imgs Sys")]
    [SerializeField] private InGameItemsDataMan QuestsImgsData;
    [SerializeField] private Image[] QuestImg;
    [SerializeField] private GridLayoutGroup FirstgridLayout, SecgridLayout;
    [SerializeField] private Vector2 OneImgCellSize, PlusOneImgCellSize;

    [SerializeField] private Button ClaimRewButton;
    [SerializeField] private GameObject DoneMissMark;
    public int CurrentPro, SelQuest;

    [SerializeField] private TranslatorText QuestDescText;
    [SerializeField] private Button[] RewImgs;

    [SerializeField] private Button NextQuestTypeButt, PrevQuestTypeButt;
    List<InGameItemsMan.RewButtCheckList> RewButtData = new List<InGameItemsMan.RewButtCheckList>();

    [System.Serializable]
    public class RandomQuest
    {
        public string RandomQuestsName;
        public DailyQuestClass[] Quests;
    }

    private void NextQuestTypeFonct()
    {
        SelQuest++;
        CheckButts();
    }

    private void PrevQuestTypeFonct()
    {
        SelQuest--;
        CheckButts();
    }

    private void CheckButts()
    {
        int NextNum = SelQuest;
        int nextNum = NextNum + 1;
        if (nextNum >= Quest.QuestData.Count)
            NextQuestTypeButt.gameObject.SetActive(false);
        else
            NextQuestTypeButt.gameObject.SetActive(true);

        int PrevNum = SelQuest;
        int prevNum = PrevNum - 1;
        if (prevNum < 0)
            PrevQuestTypeButt.gameObject.SetActive(false);
        else
            PrevQuestTypeButt.gameObject.SetActive(true);

        if(SelQuest == Quest.ClaimQuestNum && Quest.IsReached)
        {
            if (Quest.ClaimedRew)
            {
                if (ClaimRewButton != null)
                    ClaimRewButton.gameObject.SetActive(false);

                if (DoneMissMark != null)
                    DoneMissMark.SetActive(true);
            }
            else
            {
                if (DoneMissMark != null)
                    DoneMissMark.SetActive(false);

                if (ClaimRewButton != null)
                {
                    ClaimRewButton.gameObject.SetActive(true);
                    ClaimRewButton.onClick.RemoveAllListeners();
                    ClaimRewButton.onClick.AddListener(() => ClaimRewards());
                }
            }
        }
        else
        {
            if (ClaimRewButton != null)
                ClaimRewButton.gameObject.SetActive(false);

            if (DoneMissMark != null)
                DoneMissMark.SetActive(false);
        }

        QuestTypeDesc();
        QuestImgsSys();
    }

    public void Initialize()
    {
        RewButtData = InGameItemsMan.instance.GetRewButtData(RewImgs);
        GetComponent<Button>().onClick.RemoveAllListeners();
        GetComponent<Button>().onClick.AddListener(ButtFonct);
    }

    public void SetQuest(DailyQuestClass quest, bool IsNorQuest = false, string QuestString = "", Sprite questImg = null)
    {
        if (!IsNorQuest)
        {
            Quest = quest;
            SelQuest = quest.ClaimQuestNum;
            QuestManaging();
        }
        else
        {
            QuestImg[0].sprite = questImg;
            QuestDescText.ReadTextFile(null, QuestString);

            for (int i = 1; i < QuestImg.Length; i++)
                QuestImg[i].gameObject.SetActive(false);
            FirstgridLayout.cellSize = OneImgCellSize;
        }
    }

    private void QuestManaging()
    {
        if(NextQuestTypeButt != null && PrevQuestTypeButt != null)
        {
            CheckButts();

            NextQuestTypeButt.onClick.RemoveAllListeners();
            NextQuestTypeButt.onClick.AddListener(NextQuestTypeFonct);

            PrevQuestTypeButt.onClick.RemoveAllListeners();
            PrevQuestTypeButt.onClick.AddListener(PrevQuestTypeFonct);
        }

        if (Quest.IsReached)
        {
            InGameItemsMan.instance.CloseQuestData(Quest);

            if (Quest.ClaimedRew)
            {
                if (ClaimRewButton != null)
                    ClaimRewButton.gameObject.SetActive(false);

                if(DoneMissMark != null)
                    DoneMissMark.SetActive(true);
            }
            else
            {
                if (DoneMissMark != null)
                    DoneMissMark.SetActive(false);

                if(ClaimRewButton != null)
                {
                    ClaimRewButton.gameObject.SetActive(true);
                    ClaimRewButton.onClick.RemoveAllListeners();
                    ClaimRewButton.onClick.AddListener(() => ClaimRewards());
                }
            }
        }
        else
        {
            if (ClaimRewButton != null)
                ClaimRewButton.gameObject.SetActive(false);
            if (DoneMissMark != null)
                DoneMissMark.SetActive(false);
        }
        QuestTypeDesc();
        QuestImgsSys();
    }

    private void QuestTypeDesc()
    {
        string QuestDesc = "";

        if (Quest.questType == DailyQuestClass.QuestType.Log)
        {
            QuestDesc = "<_Log in to the game>";
        }
        else if (Quest.questType == DailyQuestClass.QuestType.DamageEne)
        {
            if(Quest.damType == DailyQuestClass.DamType.OnlyDam)
                QuestDesc = "<_Deal>" + "< " + Quest.QuestData[SelQuest].requiredAmount + " > " + "<_Damage>";

            else if(Quest.damType == DailyQuestClass.DamType.DamEne)
                QuestDesc = "<_Deal> " + " <" + Quest.QuestData[SelQuest].requiredAmount + "> < >" + "<_damage>" + 
                        "< > <_to> < > <" + Quest.EnemyToKillData.name +">";

            else if(Quest.damType == DailyQuestClass.DamType.DamEneWithSpeChara)
                QuestDesc = "<_Deal >" + "< "+ Quest.QuestData[SelQuest].requiredAmount + " > < > " + "<_damage with>" + "< > <_"+ 
                    Quest.CharaToDamWith.CharaData.ObjNameKey +">";

            else if (Quest.damType == DailyQuestClass.DamType.DamSpeEneWithSpeChara)
                QuestDesc = "<_Deal> " + " <" + Quest.QuestData[SelQuest].requiredAmount + "> < >" + "<_damage with>" +  "< > <_" + 
                    Quest.CharaToDamWith.CharaData.ObjNameKey + "> < > <_to> < > <" + Quest.EnemyToKillData.name +">";

            if (Quest.IsDamInLvlType)
                QuestDesc += "< > <_in> < > <_" + Quest.DamLvlType.ToString() + ">";
        }
        else if(Quest.questType == DailyQuestClass.QuestType.KillEnemy)
        {
            if (Quest.killType == DailyQuestClass.KillType.OnlyKill)
                QuestDesc = "<_Kill> < >" + "<" + Quest.QuestData[SelQuest].requiredAmount + "> < > " + "<_enemies>";

            else if (Quest.killType == DailyQuestClass.KillType.KillEne)
                QuestDesc = "<_Kill> < >" + "<" + Quest.QuestData[SelQuest].requiredAmount + ">" +
                    "< > <_" + Quest.EnemyToKillData.ObjData.ObjNameKey + ">";

            else if (Quest.killType == DailyQuestClass.KillType.KillEneWithSpeChara)
                QuestDesc = "<_Kill> < >" + "<" + Quest.QuestData[SelQuest].requiredAmount + "> < > <_enemies with>" + "< > <_" + 
                    Quest.PlayerToKillWithData.CharaData.ObjNameKey + ">";

            else if (Quest.killType == DailyQuestClass.KillType.KillSpeEneWithSpeChara)
                QuestDesc = "<_Kill> < >" + "<" + Quest.QuestData[SelQuest].requiredAmount + ">" +
                    "< > <_" + Quest.EnemyToKillData.ObjData.ObjNameKey + "> < > <_with>" +  "< > <_" + Quest.PlayerToKillWithData.CharaData.ObjNameKey + ">";

            if (Quest.IsKillInLvlType)
                QuestDesc += "< > <_in> < > <_" + Quest.KillLvlType.ToString() + ">";
        }
        else if (Quest.questType == DailyQuestClass.QuestType.UnLockChara)
        {
            QuestDesc = "<_Unlock> < >" + "<" + Quest.CharaToUnLockData.CharaData.ObjNameKey + ">";
        }
        else if (Quest.questType == DailyQuestClass.QuestType.FinishingLvls)
        {
            QuestDesc = "<_Finish> < >" + "<" + Quest.QuestData[SelQuest].requiredAmount + "> < > <_levels in> < > <_" 
                + Quest.LvlToFinishType.ToString() + ">";
        }
        else if (Quest.questType == DailyQuestClass.QuestType.ReachLvls)
        {
            QuestDesc = "<_Reach level> < >" + "<" + Quest.QuestData[SelQuest].requiredAmount + "> < > <_in> < >" + "<_" + Quest.LvlTypeToReach.ToString() +">";
        }
        else if (Quest.questType == DailyQuestClass.QuestType.ReachExpLvl)
        {
            QuestDesc = "<_Reach level> < >" + " <" + Quest.QuestData[SelQuest].requiredAmount + ">";
        }
        else if (Quest.questType == DailyQuestClass.QuestType.ReachCharaExpLvl)
        {
            QuestDesc = "<_Reach >" + "< > <_" + Quest.CharaExpData.CharaData.ObjNameKey + "> <_to level > < > <" + Quest.QuestData[SelQuest].requiredAmount + ">";
        }
        else if (Quest.questType == DailyQuestClass.QuestType.WatchAds)
        {
            QuestDesc = "<_Watch> < >" + " <" + Quest.QuestData[SelQuest].requiredAmount + "> < > <_Ads>";
        }
        else if (Quest.questType == DailyQuestClass.QuestType.TalkToNpc)
        {
            QuestDesc = "<_Talk to> < >" + "<" + Quest.NpcData.ObjNameKey + ">";
        }
        else if (Quest.questType == DailyQuestClass.QuestType.FinishWrldMiss)
        {
            QuestDesc = "<_Finish the> < >" + "<" + Quest.MissData.MissName + ">";
        }

        InGameItemsMan.instance.ItemDataCheck(Quest.QuestData[SelQuest].Rewards, RewButtData);
        QuestDesc += "< > <(" + Quest.CurrProg + " / " + Quest.QuestData[SelQuest].requiredAmount + ")>";

        QuestDescText.ReadTextFile(null, QuestDesc);
    }

    private void ClaimRewards()
    {
        LevelCounter.instance.SetRewards(Quest.QuestData[Quest.ClaimQuestNum].Rewards, null, false);
        if (ClaimRewButton != null)
            ClaimRewButton.gameObject.SetActive(false);

        if (DoneMissMark != null)
            DoneMissMark.SetActive(true);

        DailyQuestSys.instance.ClaimedQuestMan(Quest);
        SetQuest(Quest);
    }

    private void QuestImgsSys()
    {
        int Num = 1;

        for (int i = 0; i < QuestsImgsData.questsData.Length; i++)
        {
            if (Quest.questType == QuestsImgsData.questsData[i].questType)
            {
                QuestImg[0].sprite = QuestsImgsData.questsData[i].QuestTypeImage;
                FirstgridLayout.cellSize = OneImgCellSize;
                SecgridLayout.cellSize = OneImgCellSize;
            }
        }

        if (Quest.questType == DailyQuestClass.QuestType.KillEnemy)
        {
            if (Quest.killType == DailyQuestClass.KillType.KillEne)
            {
                QuestImg[0].sprite = Quest.EnemyToKillData.ObjData.ObjImg;
                QuestImg[0].gameObject.SetActive(true);
            }
            if (Quest.killType == DailyQuestClass.KillType.KillEneWithSpeChara)
            {
                QuestImg[0].sprite = Quest.PlayerToKillWithData.CharaData.ObjAvatar;
                QuestImg[0].gameObject.SetActive(true);
            }
            else if (Quest.killType == DailyQuestClass.KillType.KillSpeEneWithSpeChara)
            {
                QuestImg[0].sprite = Quest.EnemyToKillData.ObjData.ObjAvatar;
                QuestImg[1].sprite = Quest.PlayerToKillWithData.CharaData.ObjAvatar;
                QuestImg[0].gameObject.SetActive(true);
                QuestImg[1].gameObject.SetActive(true);
                Num = 2;
            }
        }
        if (Quest.questType == DailyQuestClass.QuestType.DamageEne)
        {
            if (Quest.damType == DailyQuestClass.DamType.DamEne)
            {
                QuestImg[0].sprite = Quest.EneToMakeDamData.ObjData.ObjAvatar;
                QuestImg[0].gameObject.SetActive(true);
            }
            if (Quest.damType == DailyQuestClass.DamType.DamEneWithSpeChara)
            {
                QuestImg[0].sprite = Quest.CharaToDamWith.CharaData.ObjAvatar;
                QuestImg[0].gameObject.SetActive(true);
            }
            else if (Quest.damType == DailyQuestClass.DamType.DamSpeEneWithSpeChara)
            {
                QuestImg[0].sprite = Quest.EneToMakeDamData.ObjData.ObjAvatar;
                QuestImg[1].sprite = Quest.CharaToDamWith.CharaData.ObjAvatar;
                QuestImg[0].gameObject.SetActive(true);
                QuestImg[1].gameObject.SetActive(true);
                Num = 2;
            }
            FirstgridLayout.cellSize = PlusOneImgCellSize;
            SecgridLayout.cellSize = PlusOneImgCellSize;
        }
        if (Quest.questType == DailyQuestClass.QuestType.UnLockChara)
        {
            QuestImg[0].sprite = Quest.CharaToUnLockData.CharaData.ObjAvatar;
            QuestImg[0].gameObject.SetActive(true);
            Num = 1;
        }
        if (Quest.questType == DailyQuestClass.QuestType.ReachCharaExpLvl)
        {
            QuestImg[0].sprite = Quest.CharaExpData.CharaData.ObjAvatar;
            QuestImg[0].gameObject.SetActive(true);
            Num = 1;
        }

        if(Num <= 1) FirstgridLayout.cellSize = OneImgCellSize;
        else
        {
             FirstgridLayout.cellSize = PlusOneImgCellSize;
             SecgridLayout.cellSize = PlusOneImgCellSize;
        }

        for (int i = Num; i < QuestImg.Length; i++)
        {
            QuestImg[i].gameObject.SetActive(false);
        }
    }

    private void ButtFonct()
    {
        LevelsSecManager LvlsMan = LevelsSecManager.instance;
        CharactersSecManager CharaMan = CharactersSecManager.instance;
        InGameItemsMan ItemsMan = InGameItemsMan.instance;

        UnityEvent Event = new UnityEvent();

        if (Quest.questType == DailyQuestClass.QuestType.KillEnemy)
        {
            if (Quest.killType == DailyQuestClass.KillType.KillEneWithSpeChara)
            {
                Event.AddListener(() => CharaMan.SetQuestData(Quest.PlayerToKillWithData));

                CharaMan.SetQuestData(Quest.PlayerToKillWithData);    // If The Character Is Not Locked Yet RETURN
                LvlsMan.OpenPnl();
            }
            else if (Quest.killType == DailyQuestClass.KillType.KillSpeEneWithSpeChara)
            {
                Event.AddListener(() => CharaMan.SetQuestData(Quest.PlayerToKillWithData));

                CharaMan.SetQuestData(Quest.PlayerToKillWithData);
            }
            else if (Quest.killType == DailyQuestClass.KillType.OnlyKill)
            {
                LvlsMan.OpenPnl();
                Event.AddListener(() => LvlsMan.OpenPnl());
            }
            if (Quest.IsKillInLvlType)
            {
                 Event.AddListener(() => LvlsMan.QuestSetLvlType(Quest.KillLvlType));
            }
            ItemsMan.SelectedQuestMan(Quest, Event);
        }
        else if (Quest.questType == DailyQuestClass.QuestType.DamageEne)
        {
            if (Quest.damType == DailyQuestClass.DamType.DamEneWithSpeChara)
            {
                Event.AddListener(() => LvlsMan.OpenPnl());
                Event.AddListener(() => CharaMan.SetQuestData(Quest.CharaToDamWith));

                CharaMan.SetQuestData(Quest.CharaToDamWith);
                LvlsMan.OpenPnl();

            }
            else if (Quest.damType == DailyQuestClass.DamType.DamSpeEneWithSpeChara)
            {
                Event.AddListener(() => CharaMan.SetQuestData(Quest.CharaToDamWith));

                CharaMan.SetQuestData(Quest.CharaToDamWith);
            }
            else if (Quest.damType == DailyQuestClass.DamType.OnlyDam)
            {
                LvlsMan.OpenPnl();
                Event.AddListener(() => LvlsMan.OpenPnl());
            }
            if (Quest.IsDamInLvlType)
            {
                Event.AddListener(() => LvlsMan.QuestSetLvlType(Quest.DamLvlType));
            }
            ItemsMan.SelectedQuestMan(Quest, Event);
        }
        else if (Quest.questType == DailyQuestClass.QuestType.UnLockChara)
        {
            CharaMan.SetQuestData(Quest.CharaToUnLockData);
            Event.AddListener(() => CharaMan.SetQuestData(Quest.CharaToUnLockData));
        }
        else if(Quest.questType == DailyQuestClass.QuestType.TalkToNpc)
        {
            LvlsMan.QuestSetLvl(Quest.NpcTalkLvData);

            Event.AddListener(() => LvlsMan.QuestSetLvl(Quest.NpcTalkLvData));
        }
        else if(Quest.questType == DailyQuestClass.QuestType.FinishWrldMiss)
        {
            LvlsMan.QuestSetLvl(Quest.MissLvlData);

            Event.AddListener(() => LvlsMan.QuestSetLvl(Quest.MissLvlData));
        }
        else
        {
            return;
        }

        ItemsMan.SelectedQuestMan(Quest, Event);

    }
}
