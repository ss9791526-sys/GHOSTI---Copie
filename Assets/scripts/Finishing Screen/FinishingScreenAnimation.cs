using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class FinishingScreenAnimation : MonoBehaviour
{
    bool LvlFinished;
    LevelData LvlData;
    [SerializeField] private LvlTypeAnimClass LvlTypeAnimData;
    [SerializeField] private ObjsAnimManager CloseFinScrAnim, OpenFinScrAnim;
    [SerializeField] private Image BackGColImg;
    [SerializeField] private InGameItemsDataMan ItemsMan;

    [Header("For Lvl Failed Anim")]
    [SerializeField] private ObjsAnimManager LvlFailedTypeAnimData;

    [Header("Stars Elements")]
    [SerializeField] private StarsAnimClass StarsAnim;
    [SerializeField] GameObject StarsHold;
    [SerializeField] private Image[] tableStars;
    [SerializeField] private Sprite FStars, EmStars;
    public int Starsal, StarsValPref;

    [Header("Buttons Section")]
    [SerializeField] Button GetRewardsButt;
    [SerializeField] private Button NextLevelButton;
    [SerializeField] private Button MainMenuButt, RestartLvlButt;
    [SerializeField] TranslatorText NextLvlButtText;

    List<EnemyData> EnemiesDataList = new List<EnemyData>();
    Dictionary<EnemyData, int> EnemiesDatas = new Dictionary<EnemyData, int>();

    [Header("Level Items Count")]
    [SerializeField] GameObject ItemsHoldObj;
    [SerializeField] private RewTypesButtData[] ButtDatas;
    [SerializeField] private InGameItemsDataMan Itemsdatas;
    [SerializeField] private Button X2EnemyKillRew;

    [Header("Terminator Sec")]
    [SerializeField] private GameObject HighKillNumObj;
    [SerializeField] private TranslatorText KillText;
    [SerializeField] private TranslatorText HighScrKillText;
    [SerializeField] private ObjsAnimManager NewHighKillAnim;

    [Header("Exploration Rate Section")]
    [SerializeField] private TranslatorText ExploRateText;
    public float LvlExploRate;

    [System.Serializable]
    public class RewTypesButtData
    {
        public RewType Type;
        public Button[] RewButt;
        public GameObject ObjToSetActive;
        public RewTypeData Rews;

        public List<InGameItemsMan.RewButtCheckList> ButtList = new List<InGameItemsMan.RewButtCheckList>();
    }
    [System.Serializable]
    public class RewTypeData
    {
        public List<LevelCounter.RewData> Rews = new List<LevelCounter.RewData>();
    }
    public enum RewType
    {
       none, Enemy, Boss, Chest, Domain, InGameQuest, SideQuest, StoryQuest, Stars
    }

    [System.Serializable]
    public class StarsAnimDet
    {
        public StarNumType StarAnimType;
        public ObjsAnimManager StarAnim;
    }

    [System.Serializable]
    public class StarsAnimClass
    {
        public StarsAnimDet[] StarsAnims;
    }

    [System.Serializable]
    public class LvlTypeAnimClass
    {
        public LvlTypeColDet[] Anims;
    }

    [System.Serializable]
    public class LvlTypeColDet
    {
        public LevelData.LevelType AnimType;
        public Gradient BackGCol;
    }

    public enum StarNumType
    {
        Star0Anim,
        Star1Anim,
        Star2Anim,
        Star3Anim
    }

    [System.Serializable]
    public class ItemsSFXData
    {
        public LevelCounter.RewData RewData;
        public AudioClip ItemAddSFX;
    }

    PauseLvlMan PauseMan;
    LevelCounter LvlMan;
    InGameItemsMan inGameItemsMan;
    DailyQuestSys QuestsMan;
    public static FinishingScreenAnimation instance;
    public void Awake()
    {
        StartAnim(CloseFinScrAnim);
        PauseMan = FindObjectOfType<PauseLvlMan>();
        LvlMan = FindObjectOfType<LevelCounter>();
        inGameItemsMan = FindObjectOfType<InGameItemsMan>();
       QuestsMan = FindObjectOfType<DailyQuestSys>();
        instance = this;
    }

    void Start()
    {
        for (int i = 0; i < ButtDatas.Length; i++)
            ButtDatas[i].ButtList = inGameItemsMan.GetRewButtData(ButtDatas[i].RewButt);
    }
    ActLvlsHolderScrObj ActData;
    public void InitializeScr(ActLvlsHolderScrObj actData, LevelData lvlData)
    {
        LvlData = lvlData;
        ActData = actData;
    }

    public void FinishLvl(int EnemiesKilled, bool IsDeath)
    {

        NextLevelButton.gameObject.SetActive(false);
        RestartLvlButt.gameObject.SetActive(false);
        MainMenuButt.gameObject.SetActive(false);

        LvlExploRate = QuestsMan.PrefLvlExploRate(ActData, LvlData, false);
        //GetRewardsButt.onClick.AddListener(() => GetRewardsEvent(IsDeath, ActData));

        for (int i = 0; i < LvlTypeAnimData.Anims.Length; i++)
        {
            if(LvlData.Leveltype == LvlTypeAnimData.Anims[i].AnimType)
            {
                BackGColImg.color = LvlTypeAnimData.Anims[i].BackGCol.Evaluate(1);
                PauseMan.OpenLvlTypeBar(true);
                break;
            }
        }

        if (LvlData.Leveltype == LevelData.LevelType.TerminatorLevel || LvlData.Leveltype == LevelData.LevelType.SurviveType)
        {
            int HighKills = QuestsMan.PrefHighKills(LvlData, false);
            if (EnemiesKilled <= HighKills)
            {
                KillText.gameObject.SetActive(true);
                HighScrKillText.gameObject.SetActive(true);
                ReadTextData(KillText, "<_Your kills : > <" + EnemiesKilled.ToString() + ">");
                ReadTextData(HighScrKillText, "<_Your high kills : > <" + HighKills.ToString() + ">");
            }
            else
            {
                StartAnim(NewHighKillAnim);
            }
        }
        else
        {
            KillText.gameObject.SetActive(false);
            HighScrKillText.gameObject.SetActive(false);

            if (LvlData.Leveltype == LevelData.LevelType.NormalLevel)
            {
                ReadTextData(ExploRateText, "<_Exploration rate > <_" + LvlExploRate.ToString("F0") + ">");
                ExploRateText.gameObject.SetActive(true);

                if (LvlData.levelNum < ActData.NormalLvls.Length)
                {
                    NextLvlButtText.ReadTextFile(null, "<_Level > <" +
                        LvlData.levelNum++);
                }
            }
            else 
                ExploRateText.gameObject.SetActive(false);


            // if (LvlData.Leveltype == LevelData.LevelType.NormalLevel || LvlData.Leveltype == LevelData.LevelType.MissionTypeLevel)
              //  StartStarsCount(ActData, lvlData);
        }

        for (int i = 0; i < ButtDatas.Length; i++)
        {
            if (ButtDatas[i].Rews.Rews.Count <= 0)
                ButtDatas[i].ObjToSetActive.SetActive(false);
            else
            {
                ButtDatas[i].ObjToSetActive.SetActive(true);
                
                inGameItemsMan.ItemDataCheck(ButtDatas[i].Rews.Rews, ButtDatas[i].ButtList);

                //Only Enemy Rewards Can Be Doubled
                if (ButtDatas[i].Type == RewType.Enemy)
                    X2EnemyKillRew.onClick.AddListener(() => DoubleRewEvent(ButtDatas[i].Rews.Rews, ButtDatas[i]));
            }
        }

        if(IsDeath)
            StartAnim(LvlFailedTypeAnimData);
        else
            StartAnim(OpenFinScrAnim);
    }

    private void GetRewardsEvent(bool IsDeath, ActLvlsHolderScrObj ActData)
    {
        GetRewardsButt.gameObject.SetActive(false);
        NextLevelButton.gameObject.SetActive(true);
        RestartLvlButt.gameObject.SetActive(true);
        MainMenuButt.gameObject.SetActive(true);

        if (LvlData.Leveltype == LevelData.LevelType.TerminatorLevel || LvlData.Leveltype == LevelData.LevelType.SurviveType)
        {
            NextLevelButton.gameObject.SetActive(false);
        }
        else
        {
            if (!IsDeath)
                LvlButtFonct(ActData);
        }

        RestartLvlButt.onClick.RemoveAllListeners();
        MainMenuButt.onClick.RemoveAllListeners();
        RestartLvlButt.onClick.AddListener(() => LvlMan.RestartLvl());
        MainMenuButt.onClick.AddListener(() => LvlMan.GoToMainMenu());

    }

    public void ShowItemsPnl(bool IsShow)
    {
        ItemsHoldObj.SetActive(IsShow);
    }

    private void LvlButtFonct(ActLvlsHolderScrObj ActData)
    {
        int LvlNum = LvlData.levelNum;
        bool ShowNextButt = false;
        LevelData NextLvlName = null;

        if (LvlData.Leveltype == LevelData.LevelType.NormalLevel)
        {
            if (LvlData.levelNum < ActData.NormalLvls.Length)
            {
                NextLevelButton.gameObject.SetActive(true);
                ShowNextButt = true;
                NextLvlButtText.ReadTextFile(null, "<_Level > <" + LvlNum++);
                NextLvlName = ActData.NormalLvls[LvlNum++];

            }
            else
                NextLevelButton.gameObject.SetActive(false);
        }
        if (LvlData.Leveltype == LevelData.LevelType.MissionTypeLevel)
        {
            if (LvlData.levelNum < ActData.AbyssLvls.Length)
            {
                NextLevelButton.gameObject.SetActive(true);
                ShowNextButt = true;
                NextLevelButton.GetComponentInChildren<TranslatorText>().ReadTextFile(null, "<_Abyss > <" + LvlNum++);
                NextLvlName = ActData.AbyssLvls[LvlNum++];

            }
            else
                NextLevelButton.gameObject.SetActive(false);
        }
        else if (LvlData.Leveltype == LevelData.LevelType.DomainLvlType)
        {
            int DomainNum = QuestsMan.PrefDomainLvlTypeNum(LvlData.domainData.LvlDataName, false);

            if (DomainNum <= LvlData.domainData.lvlsData.Length)
            {
                NextLevelButton.gameObject.SetActive(true);
                ShowNextButt = true;
                NextLevelButton.GetComponentInChildren<TranslatorText>().ReadTextFile(null,
                    LvlData.domainData.lvlsData[DomainNum].LvlName);
                NextLvlName = LvlData;
            }
            else
                NextLevelButton.gameObject.SetActive(false);
        }
        else
            NextLevelButton.gameObject.SetActive(false);

        if (ShowNextButt)
                NextLevelButton.onClick.AddListener(() => LvlMan.LoadLevel(NextLvlName));
    }

    private void ReadTextData(TranslatorText Text, string text)
    {
        Text.ReadTextFile(null, text);
    }

    private void DoubleRewEvent(List<LevelCounter.RewData> Rews, RewTypesButtData Buttdata)
    {
        LvlMan.SetRewards(Rews, null, false);
        X2EnemyKillRew.gameObject.SetActive(false);

        for(int i = 0; i < Buttdata.Rews.Rews.Count; i++)
        {
            int Val = Buttdata.Rews.Rews[i].RewVal;
            Buttdata.Rews.Rews[i].RewVal = Val;
        }
        inGameItemsMan.ItemDataCheck(Buttdata.Rews.Rews, Buttdata.ButtList);
    }

    private void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    //===============StarS Count System============

    public int StarVal;
    public void SetStarsVal(int StarsVal)
    {
        if (LvlData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.none)
        {
            StarsHold.SetActive(false);
        }
        else
        {
            StarVal = StarsVal;
            StarsHold.SetActive(true);
            foreach (Image img in tableStars)
            {
                img.sprite = EmStars;
            }
            for (int i = 0; i < StarsVal; i++)
            {
                tableStars[i].sprite = FStars;
            }
        }
    }

    //----------------Itesm Add Section --------------------

    public void AddItems(List<LevelCounter.RewData> Item, RewType Type)
    {
        if (!LvlFinished)
        {
            if(Type != RewType.none)
            {
                for (int item = 0; item < ButtDatas.Length; item++)
                {
                    if (Type == ButtDatas[item].Type)
                    {
                        if (ButtDatas[item].Rews.Rews.Count > 0)
                        {
                            for (int i = 0; i < Item.Count; i++)
                            {
                                for (int DataNum = 0; DataNum < ButtDatas[item].Rews.Rews.Count; DataNum++)
                                {
                                    if (ItemData(Item[i]) == ItemData(ButtDatas[item].Rews.Rews[DataNum]))
                                    {
                                        ButtDatas[item].Rews.Rews[i].RewVal += Item[i].RewVal;
                                    }
                                    else
                                        ButtDatas[item].Rews.Rews.Add(Item[i]);
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < Item.Count; i++)
                                ButtDatas[item].Rews.Rews.Add(Item[i]);
                        }
                        break;
                    }
                }
            }
        }
    }

    private string ItemData(LevelCounter.RewData Item)
    {
        string ItemData = "";
        if (Item.ItemDataType == LevelCounter.ItemTypeData.Items)
        {
            if (Item.rewItemType == LevelCounter.RewType.Item)
                ItemData += Item.ItemType;
            else if (Item.rewItemType == LevelCounter.RewType.RariItem)
                ItemData += Item.RariItemType;
        }
        else if (Item.ItemDataType == LevelCounter.ItemTypeData.Chests)
            ItemData += Item.ChestType;

        return ItemData;
    }

    //Enemies Killing Count System

    public void EnemyKilled(EnemyData enemyData)
    {
        bool CantAdd = false;
        if (EnemiesDatas.Count > 0)
        {
            for (int Num = 0; Num < EnemiesDatas.Count; Num++)
            {
                if (EnemiesDatas.ContainsKey(enemyData))
                {
                    EnemiesDatas[enemyData]++;
                    CantAdd = true;
                    break;
                }
            }
        }

        if (!CantAdd)
        {
            EnemiesDataList.Add(enemyData);
            EnemiesDatas.Add(enemyData, 1);
        }
    }
}
