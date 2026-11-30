using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static LevelData;
using static InGameDungeonsMan;

public class LevelsHandlerMan : MonoBehaviour
{
    [SerializeField] private GameObject LvlsHolderPnl;
    [SerializeField] private Vector2 OpenPnlCellSize, ClosePnlCellSize;
    [SerializeField] GridLayoutGroup Grid;
    [SerializeField] private GameObject FirstLockSec;
    [SerializeField] private ActLvlsHolderScrObj ActLvlsMan;
    [SerializeField] private Button OpenSecButt;
    [SerializeField] private TextMeshProUGUI ActName, ActNum;
    [SerializeField] private Image ActImg, ActBackGImg;
    [SerializeField] LvlButtHand[] ActLvlsButts;
    [SerializeField] RectTransform Rect;

    private LevelData[] NorLvlsData, AbyssLvlsData;

    [Space]
    [Header("Normal Levels Sec")]
    [SerializeField] private GameObject LevelsSec;
    [SerializeField] private Button GoToNormalModeButt;

    [Space]
    [Header("Abyss Mode Levels Section")]
    [SerializeField] private GameObject AbyssLevelsSec;
    [SerializeField] private Button GoToAbyssModeButt;

    [Space]
    [Header("Exploration Section")]
    [SerializeField] private Button AllLvlsExploredButt;
    [SerializeField] private Button[] ExploRewButts;
    [SerializeField] private TranslatorText ExplorationText;
    [SerializeField] private List<LevelCounter.RewData> ChestExploRew;
    List<InGameItemsMan.RewButtCheckList> RewButtData = new List<InGameItemsMan.RewButtCheckList>();

    LevelsHandlerMan[] LvlsHand;
    DailyQuestSys QuestsMan;
    InGameItemsMan ItemsMan;
    LevelsSecManager LevelsMan;
    LevelCounter LvlMan;

    public void OpenSecFonct(LevelsHandlerMan[] LvlsMan)
    {
        LvlsHand = LvlsMan;
        if(LvlMan == null) LvlMan = FindObjectOfType<LevelCounter>();
        if(QuestsMan == null) QuestsMan = FindObjectOfType<DailyQuestSys>();
        if(ItemsMan == null) ItemsMan = FindObjectOfType<InGameItemsMan>();
        if(LevelsMan == null) LevelsMan = FindObjectOfType<LevelsSecManager>();


        RewButtData = ItemsMan.GetRewButtData(ExploRewButts);
        SetScrData();

        if (QuestsMan.PrefActNum(false) == ActLvlsMan.ActNum)
        {
            InitializeScr(LevelsSec, NorLvlsData);
            // To Make The Rest Handler Close Their Panels
            for (int Num = 0; Num < LvlsHand.Length; Num++)
            {
                if (LvlsHand[Num] != this)
                    LvlsHand[Num].ClosePnl();
            }
            FirstLockSec.SetActive(false);
        }
        else
        {
            LevelsSec.SetActive(true);
            FirstLockSec.SetActive(true);
        }

        for (int i = 0; i < ActLvlsButts.Length; i++) ActLvlsButts[i].Initialize();

        AbyssLevelsSec.SetActive(false);
        OpenSecButt.onClick.RemoveAllListeners();
        OpenSecButt.onClick.AddListener(() => SetQuestLvlData(NorLvlsData[QuestsMan.PrefLvlNum(ActLvlsMan, LevelType.NormalLevel, false)]));
    }

    public void SetQuestLvlData(LevelData LvlData)
    {
        bool IsReachAct = false;
        if (QuestsMan.PrefActNum(false) == ActLvlsMan.ActNum)
        {
                InitializeScr(LevelsSec, NorLvlsData);
                // To Make The Rest Handler Close Their Panels
                for (int Num = 0; Num < LvlsHand.Length; Num++)
                {
                    if (LvlsHand[Num] != this)
                        LvlsHand[Num].ClosePnl();
                }
                OpenSecButt.gameObject.SetActive(false);
                LevelsMan.IsChangeAct();
                IsReachAct = true;
        }
        if(LevelsMan.IsTestGameMode() ) IsReachAct = true;
        if (!IsReachAct)
            LvlMan.NoticeTextAction("_Act not reached");
    }

    public void SetQuestLvlType(LevelType LvlType)
    {
        bool CantAdd = false;
        if (LvlType == LevelType.MissionTypeLevel)
        {
            if (QuestsMan.PrefIsLockAbyssMode(ActLvlsMan, false))
                SwitchPnls(AbyssLevelsSec);
            else
            {
                CantAdd = true;
            }
        }
        else
            SwitchPnls(LevelsSec);

        if (!CantAdd)
        {
            for (int i = 0; i < ActLvlsButts.Length; i++)
            {
                if (ActLvlsButts[i].SetLvlTypeReach(LvlType))
                {
                    LvlsHolderPnl.SetActive(true);
                    // To Make The Rest Handler Close Their Panels
                    for (int Num = 0; Num < LvlsHand.Length; Num++)
                    {
                        if (LvlsHand[Num] != this)
                            LvlsHand[Num].ClosePnl();
                    }
                }
            }
        }
    }

    private void SetScrData()
    {
        NorLvlsData = ActLvlsMan.NormalLvls;
        AbyssLvlsData = ActLvlsMan.AbyssLvls;

        ActImg.sprite = ActLvlsMan.ActImg;
        ActBackGImg.sprite = ActLvlsMan.ActBackGImg;
        ActName.text = ActLvlsMan.ActName;
        ActNum.text = ActLvlsMan.ActNum.ToString();
    }

    private void OpenPnl(bool IsOpen, GameObject Pnl)
    {
        Pnl.SetActive(IsOpen);
    }

    private void InitializeScr(GameObject ShowenPnl, LevelData[] LvlsData)
    {
        OpenSec(ShowenPnl, LvlsData);
    }

    private void OpenSec(GameObject Pnl, LevelData[] LvlButt)
    {
        Pnl.SetActive(true);
        LvlsHolderPnl.SetActive(true);
        LevelsSec.SetActive(true);
        AbyssLevelsSec.SetActive(false);

        Grid.cellSize = OpenPnlCellSize;

        // To Make The Rest Handler Close Their Panels
        for (int Num = 0; Num < LvlsHand.Length; Num++)
        {
            if (LvlsHand[Num] != this)
                LvlsHand[Num].ClosePnl();
        }

        ExplorationMan();

        SwitchModeMan(LvlButt, Pnl);
        LevelsMan.SetLvlsHandler(Rect);
    }

    public void ClosePnl()
    {
        LvlsHolderPnl.SetActive(false);
        Grid.cellSize = ClosePnlCellSize;
        OpenSecButt.gameObject.SetActive(true);
    }

    //================Switch To Abyss Mode Sections=================

    private void SwitchModeMan(LevelData[] LvlsData, GameObject Pnl)
    {
        Button ShowenButt = GoToNormalModeButt;
        Button HidenButt = GoToAbyssModeButt;
        if(Pnl == LevelsSec)
        {
            ShowenButt = GoToAbyssModeButt;
            HidenButt = GoToNormalModeButt;
        }
        else
        {
            ShowenButt = GoToNormalModeButt;
            HidenButt = GoToAbyssModeButt;
        }
        ShowenButt.gameObject.SetActive(true);
        HidenButt.gameObject.SetActive(false);

        ShowenButt.onClick.RemoveAllListeners();
        ShowenButt.onClick.AddListener(() => SwitchPnls(Pnl));

        int StarsNum = 0;
        for (int i = 0; i < LvlsData.Length; i++)
        {
            if (LvlsData[i].Leveltype == LevelType.NormalLevel)
            {
                StarsNum += QuestsMan.PrefStars(ActLvlsMan, LvlsData[i], false);
                StarsNum += 3;
            }
        }
    }

    private void SwitchPnls(GameObject Pnl)
    {
        if (Pnl == LevelsSec)
        {
            if (QuestsMan.PrefIsLockAbyssMode(ActLvlsMan, false))
            {
                InitializeScr(AbyssLevelsSec, AbyssLvlsData);
                OpenPnl(false, LevelsSec);
            }
            else
                LvlMan.NoticeTextAction("_Reach 100% of exploration rate");
        }
        else
        {
            OpenPnl(false, AbyssLevelsSec);
            InitializeScr(LevelsSec, NorLvlsData);
        }
    }

    private void GetRew(string BoolKey, List<LevelCounter.RewData> Rew)
    {
        PlayerPrefs.GetInt(BoolKey, 1);
        LvlMan.SetRewards(Rew, null, false);
        ExplorationMan();
    }

    //================================Section Exploration =========================

    private void ExplorationMan()
    {
        List<LevelData> ButtsData = new List<LevelData>();

        for (int i = 0; i < ActLvlsMan.NormalLvls.Length; i++)
            if (ActLvlsMan.NormalLvls[i].Leveltype == LevelType.NormalLevel || ActLvlsMan.NormalLvls[i].Leveltype == LevelType.BossLevel)
                ButtsData.Add(NorLvlsData[i]);

         ItemsMan.ItemDataCheck(ChestExploRew, RewButtData);
        int ExploPor = 0;
        for (int i = 0; i < ButtsData.Count; i++)
        {
            ExploPor += QuestsMan.PrefLvlExploRate(ActLvlsMan, ButtsData[i], false);
        }

        int Total = ((ExploPor / ButtsData.Count) * ButtsData.Count) / (100 * ButtsData.Count);
        if (Total >= 100)
        {
            bool AllLvlsExplo = PlayerPrefs.GetInt("All Lvls Explored" + ButtsData[0].levelNum, 0) == 0 ? false : true;
            if (AllLvlsExplo)
            {
                AllLvlsExploredButt.interactable = false;
                AllLvlsExploredButt.gameObject.SetActive(false);
            }
            else
            {
                AllLvlsExploredButt.interactable = true;
                AllLvlsExploredButt.gameObject.SetActive(true);
                AllLvlsExploredButt.onClick.RemoveAllListeners();
                AllLvlsExploredButt.onClick.AddListener(() => GetRew("All Lvls Explored" + ButtsData[0].levelNum + ButtsData[0].Leveltype,
                    ChestExploRew));
            }
        }
        else
        {
            AllLvlsExploredButt.interactable = false;
            AllLvlsExploredButt.gameObject.SetActive(false);
        }

        ExplorationText.ReadTextFile(null, "<_Exploration rate>" +  "< (" + Total + "/" + 100 + ")>" );
    }

}
