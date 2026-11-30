using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static InGameItemsMan;
using static LevelData;

public class LevelsSecManager : MonoBehaviour
{
    [System.Serializable]
    public class BackGTypeData
    {
        public GameObject BackObj;
        public ActLvlsHolderScrObj ActData;
    }

    [Header("TestMode Sec") ]
    public Button IsTestModeButt, IsNorModeButt;
     public TextMeshProUGUI TextModeText;

    [Header("Levels Section Details")]
    [SerializeField] LevelData TutoLvlScene;
    [SerializeField] private Button OpenSecButt;
    [SerializeField] private TranslatorText ReachActNameText,ReachActNumText, ReachLvlNumText;
    [SerializeField] private Image ActImg;
    [SerializeField] private BackGTypeData[] backGTypeData;
    [SerializeField] InGameItemsDataMan ItemsMan;
    [SerializeField] Button CloseSecButt;
    [SerializeField] private ObjsAnimManager OpenSecAnim;
    [SerializeField] private ObjsAnimManager CloseSecAnim;
    [SerializeField] AudioClip MainMenuBackGSFX;

    [Header("Levels Info Pnl Sec")]
    [SerializeField] private ObjsAnimManager OpenLvlDataAnim;
    [SerializeField] private ObjsAnimManager CloseLvlDataAnim;
    [SerializeField] Image LvlTypeIcon;
    [SerializeField] TranslatorText LvlTypeText;
    [SerializeField] private TranslatorText LevelNumText;
    [SerializeField] private TranslatorText DataText;
    [SerializeField] private RectTransform ScrollHandler;
    [SerializeField] private LevelsHandlerMan[] LvlsHandlers;
    [SerializeField] private Button StartLvlButt, CloseLvlnfoButt;
    [SerializeField] private TranslatorText ExploRateXHighKillsScr;

    [Header("Strs Manager")]
    [SerializeField] GameObject StarsHold;
    [SerializeField] private Image Star1Img;
    [SerializeField] private Image Star2Img, Star3Img;
    [SerializeField] private Sprite FullStarImg, EmpStarImg;
    [SerializeField] private GameObject StarsMissTextHol;
    [SerializeField] private TranslatorText Star1MissText, Star2MissText, Star3MissText;

    [Header("Change Character Sec")]
    [SerializeField] private Button ChangeCharaButt;

    [Header("Terminator Sec")]
  //  [SerializeField] private TextMeshProUGUI TermiLvlTimeText;
   // [SerializeField] private TranslatorText LvlAvaiText;

    [Header("DomanXBoss UI Panel Data")]
    [SerializeField] GameObject DomXBossLvlsTypesPnl;
    [SerializeField] private TranslatorText DomXBossNameText;
    [SerializeField] private TranslatorText DomXBossDescText;
    [SerializeField] private Image DomXBossImg;
    // [SerializeField] private TextMeshProUGUI DungTimeText;
    // [SerializeField] private TranslatorText DungRewAvaiText;
    // [SerializeField] private Button CloseDungDataButt;

    [Header("Domain LvlType Section")]
    [SerializeField] InLvlEnemiesPhasesData[] DomEnemiesPhasesData;
    [SerializeField] GameObject DomTypePnlHold, DomEneHold;
    [SerializeField] private DomDataButt[] domXBossButtData;
    [SerializeField] GameObject BossXDomRewPnl;
    [SerializeField] Button[] KillBossXDomRew;
    [SerializeField] private List<EnemiesImgsClass> EnemiesImgs = new List<EnemiesImgsClass>();
    List<InGameItemsMan.RewButtCheckList> KillBossXDowRewData = new List<InGameItemsMan.RewButtCheckList>();

    [System.Serializable]
    public class EnemiesImgsClass
    {
        public List<Image> Imgs = new List<Image>();
    }

    public bool IsTestGameMode()
    {
        return PlayerPrefs.GetInt("IsTestMode", 0) == 0 ? false : true;
     }


    [System.Serializable]
    public class DomDataButt
    {
        public Button DomDataObj;
        public Button[] DomTypeRews;
        public TranslatorText DomTypeName;
        public GameObject DomTypeDoneSec;

        [HideInInspector] public List<RewButtCheckList> RewButtsData = new List<RewButtCheckList>();
    }

    [System.Serializable]
    public class InLvlEnemiesPhasesData
    {
        public GameObject EnemyPhaseObj;
        public Image[] EnemiesImgs;
    }

    bool PnlOpened;
    public LevelData levelData;


    public void SetLvlsHandler(RectTransform LvlsHand)           // Called From The Act Levels Holder To Make The Scroll Face The Current Lvl Act
    {
        ScrollHandler.transform.localPosition = LvlsHand.localPosition;
    }

    public void IsChangeAct()
    {
        StartAnim(OpenSecAnim);
    }

    private void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    public static LevelsSecManager instance;
    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        DailyQuestSys QuestsMan = FindObjectOfType<DailyQuestSys>();
        LevelCounter LvlMan = FindObjectOfType<LevelCounter>();
        if (!QuestsMan.PrefTutoLvlKey(false))
        {
            LvlMan.LoadLevel(TutoLvlScene);
        }

        CloseLvlnfoButt.onClick.AddListener(() => StartAnim(CloseLvlDataAnim));
        OpenSecButt.onClick.RemoveAllListeners();
        OpenSecButt.onClick.AddListener(() => StartButtFonct());

//Test Mode Section
        IsTestModeButt.onClick.RemoveAllListeners();
        IsTestModeButt.onClick.AddListener(() => TestModeFonct(true) );

        IsNorModeButt.onClick.RemoveAllListeners();
        IsNorModeButt.onClick.AddListener(() => TestModeFonct(false) );

        SetReachLvlData();

        StartAnim(CloseSecAnim);
        CloseSecButt.onClick.RemoveAllListeners();
        CloseSecButt.onClick.AddListener(() => StartAnim(CloseSecAnim));

        for(int i = 0; i < DomEnemiesPhasesData.Length; i++)
        {
            EnemiesImgsClass Class = new EnemiesImgsClass();
            for (int Num = 0; Num < DomEnemiesPhasesData[i].EnemiesImgs.Length; Num++)
                Class.Imgs.Add(DomEnemiesPhasesData[i].EnemiesImgs[Num].GetComponentInChildren<Image>());

            EnemiesImgs.Add(Class);
        }

        KillBossXDowRewData = InGameItemsMan.instance.GetRewButtData(KillBossXDomRew);

        for(int i = 0; i < domXBossButtData.Length; i++)
            domXBossButtData[i].RewButtsData = InGameItemsMan.instance.GetRewButtData(domXBossButtData[i].DomTypeRews);

        // To Avoid The Cold Start Glitch While Preesing The Event Buttons
        StartButtFonct();
        for (int i = 0; i < ItemsMan.Acts.Length; i++)
        {
            for (int NorLvl = 0; NorLvl < ItemsMan.Acts[i].NormalLvls.Length; NorLvl++)
                SetLevelData(ItemsMan.Acts[i].NormalLvls[NorLvl], ItemsMan.Acts[i]);

            for (int AbyLvl = 0; AbyLvl < ItemsMan.Acts[i].AbyssLvls.Length; AbyLvl++)
                SetLevelData(ItemsMan.Acts[i].AbyssLvls[AbyLvl], ItemsMan.Acts[i]);

            for (int OthLvls = 0; OthLvls < ItemsMan.Acts[i].OtherLvlTypeData.Length; OthLvls++)
                SetLevelData(ItemsMan.Acts[i].OtherLvlTypeData[OthLvls], ItemsMan.Acts[i]);
        }
        StartAnim(CloseSecAnim);
        LvlAudioManagement.instance.MusicPlaying(MainMenuBackGSFX);
    }

    void TestModeFonct(bool IsTestMode)
    {
        if(IsTestMode) PlayerPrefs.SetInt("IsTestMode", 1);
        else PlayerPrefs.SetInt("IsTestMode", 0);
        StartButtFonct();
    }

    private void StartButtFonct()
    {
        StartAnim(OpenSecAnim);
        if(LvlsHandlers != null) if(LvlsHandlers.Length > 0) for (int i = 0; i < LvlsHandlers.Length; i++) LvlsHandlers[i].OpenSecFonct(LvlsHandlers);
    }

    private void SetItemsData(List<LevelCounter.RewData> Rew, List<RewButtCheckList> ButtsData)
    {
        InGameItemsMan.instance.ItemDataCheck(Rew, ButtsData);
    }

    private void SetReachLvlData()
    {
        int ActNumber = DailyQuestSys.instance.PrefActNum(false);

        for(int i = 0; i < ItemsMan.Acts.Length; i++)
        {
            if (ItemsMan.Acts[i].ActNum == ActNumber)
            {
                int ActNum = i;
                ReadText(ReachActNameText, "<_" + ItemsMan.Acts[ActNum].ActName.ToString() + ">");

                ReadText(ReachActNumText, "<_Act> < > <" + ItemsMan.Acts[ActNum].ActNum.ToString() + ">");
                ActImg.sprite = ItemsMan.Acts[ActNum].ActImg;

                int LvlNum = DailyQuestSys.instance.PrefLvlNum(ItemsMan.Acts[ActNum], LevelData.LevelType.NormalLevel, false);
                ReadText(ReachLvlNumText, "<_Level> < > <" + LvlNum.ToString() + ">");

                for (int Num = 0; Num < backGTypeData.Length; Num++)
                    backGTypeData[Num].BackObj.SetActive(false);


                backGTypeData[i].BackObj.SetActive(true);
                break;
            }
        }
    }

    private void Update()
    {
        if (PnlOpened)
        {
           // TimeText(levelData.BossLvlData.LvlDataName, BossRewTimeText, BossRewAvaiText, 
            //    "_Rewards not available", "_Rewards available");

           // TimeText(levelData.domainData.LvlDataName, DungTimeText, DungRewAvaiText, "_Dungeon not available", "_Dungeon available");

            //if (levelData.Leveltype == LevelData.LevelType.TerminatorLevel)
            {
              //  bool LvlAvai = TimeText(levelData.Leveltype.ToString() + levelData.PhaseNum, TermiLvlTimeText, LvlAvaiText, "_Level available in", "_Level available");
              //  if (!LvlAvai)
              //  {
               //     StartLvlButt.interactable = false;
               // }
              //  else
              //  {
                //    StartLvlButt.interactable = true;
               // }
            }
        }
    }

    public void OpenPnl()
    {
        StartAnim(OpenSecAnim);
    }

    public void QuestSetLvl(LevelData LvlData)
    {
        OpenPnl();
        for (int i = 0; i < LvlsHandlers.Length; i++)
        {
            LvlsHandlers[i].SetQuestLvlData(LvlData);
        }
    }

    public void QuestSetLvlType(LevelData.LevelType LvlType)
    {
        OpenPnl();
        for (int i = 0; i < LvlsHandlers.Length; i++)
        {
            LvlsHandlers[i].SetQuestLvlType(LvlType);
        }
    }

      public int BossNum;
    public void SetLevelData(LevelData levelData, ActLvlsHolderScrObj ActData)       // Called From Level Button Scr If The Player Pressed The Button To Start A level
    {
        LevelData LvlData = levelData;

        //if The System Is Each LvlType Has his own LevelScn
        //if (levelData.Leveltype == LevelData.LevelType.DomainLvlType)
       // {
         //   LvlData = levelData.domainData.lvlsData[DailyQuestSys.instance.PrefDomainLvlTypeNum(levelData.domainData.LvlDataName,
           //     false)].LvlName;
       // }
      //  else if (levelData.Leveltype == LevelData.LevelType.BossLevel)
         //   LvlData = levelData.BossData.lvlsData[0].LvlName;

        levelData = LvlData;
        PnlOpened = true;
        StartAnim(OpenLvlDataAnim);

        ReadText(DataText, "<_Act> <" + ActData.ActNum.ToString() + "> < - > > > <_" + ActData.ActName + ">");
        ReadText(LvlTypeText, LvlData.Leveltype.ToString());
        LvlTypeIcon.sprite = ItemsMan.GetLvlTypeIcon(LvlData);

        if (LvlData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.none)
        {
            StarsHold.SetActive(false);
            StarsMissTextHol.SetActive(false);
        }
        else
        {
            StarsHold.SetActive(true);
            if (LvlData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.CollectStarsType)
            {
                StarsMissTextHol.SetActive(false);
            }
            else
            {
                StarsMissTextHol.SetActive(true);

                SetCharaSecButtFonct();

                // Stars Manager
                int LvlNum = DailyQuestSys.instance.PrefStars(ActData, levelData, false);

                if (LvlNum >= 1)
                    Star1Img.sprite = FullStarImg;
                else
                    Star1Img.sprite = EmpStarImg;
                if (LvlNum >= 2)
                    Star2Img.sprite = FullStarImg;
                else
                    Star2Img.sprite = EmpStarImg;
                if (LvlNum >= 3)
                    Star3Img.sprite = FullStarImg;
                else
                    Star3Img.sprite = EmpStarImg;

                string Miss1 = "";
                string Miss2 = "";
                string Miss3 = "";

                string KillMissText = "<_Finish the level with> < >";
                string HpStarMissText = "<_Finish the level with> < >";
                string TimeStarMissText = "<_Finish the level in> < >";


                if (LvlData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.HpValType)
                {
                    LevelData.HpLevelDet HpVals = LvlData.LevStarsDetails.HpLeveldet;

                    Miss1 = HpStarMissText + "<" + HpVals.Star1HpVal * 100 + "%>";
                    Miss2 = HpStarMissText + "<" + HpVals.Star2HpVal * 100 + "%>";
                    Miss3 = HpStarMissText + "<" + HpVals.Star3HpVal * 100 + "%>";
                }
                else if (LvlData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.TimeType)
                {
                    LevelData.TimeLevelDet TimeVals = LvlData.LevStarsDetails.TimeLevelDet;

                    Miss1 = TimeStarMissText + "<" + TimeVals.Star1Time + "s>";
                    Miss2 = TimeStarMissText + "<" + TimeVals.Star2Time + "s>";
                    Miss3 = TimeStarMissText + "<" + TimeVals.Star3Time + "s>";

                }
                else if (LvlData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.KillEnemiesType)
                {
                    LevelData.KillingModeDetails KillVals = LvlData.LevStarsDetails.KillModeDet;

                    Miss1 = KillMissText + "<" + KillVals.Star1KillVal + " < > <_kills>";
                    Miss2 = KillMissText + "<" + KillVals.Star2KillVal + " < > <_kills>";
                    Miss3 = KillMissText + "<" + KillVals.Star3KillVal + " < > <_kills>";
                }
                else
                {
                    StarsMissTextHol.SetActive(false);
                }
                ReadText(Star1MissText, Miss1);
                ReadText(Star2MissText, Miss2);
                ReadText(Star3MissText, Miss3);
            }
        }


        //Domain LvlType Section
        bool CanShowStartLvl = true;
        if (levelData.Leveltype == LevelData.LevelType.DomainLvlType || levelData.Leveltype == LevelData.LevelType.BossLevel)
        {
            DomXBossLvlsTypesPnl.SetActive(true);
            BossXDomRewPnl.SetActive(false);
            DomXBossNameText.gameObject.SetActive(true);
            DomXBossDescText.gameObject.SetActive(true);
            LevelData.LvlData lvlData = null;
            List<LevelCounter.RewData> LvlRew = new List<LevelCounter.RewData>();

            if(levelData.Leveltype == LevelData.LevelType.DomainLvlType)
            {
                lvlData = levelData.domainData;
                int DomNum = DailyQuestSys.instance.PrefDomainLvlTypeNum(levelData.domainData.LvlDataName, false);
                if (DomNum >= levelData.domainData.lvlsData.Length)
                {
                    CanShowStartLvl = false;
                    ReadText(LevelNumText, "_" + lvlData.lvlsData[levelData.domainData.lvlsData.Length].LvlName);
                    ReadText(StartLvlButt.GetComponentInChildren<TranslatorText>(), "<_Domain claired>");
                    StartLvlButt.interactable = false;
                }
                else
                {
                    ReadText(LevelNumText, "_" + lvlData.lvlsData[DomNum].LvlName);
                    StartLvlButt.interactable = true;
                }

                for (int i = 0; i < levelData.domainData.lvlsData.Length; i++)
                {
                    domXBossButtData[i].DomDataObj.interactable = false;
                    if (DailyQuestSys.instance.PrefDomainLvlTypeNum(levelData.domainData.LvlDataName, false) < i)
                        domXBossButtData[i].DomTypeDoneSec.gameObject.SetActive(true);
                    else
                        domXBossButtData[i].DomTypeDoneSec.gameObject.SetActive(false);
                }

                if (CanShowStartLvl)
                {
                    SetItemsData(lvlData.lvlsData[DomNum].LvlRew, KillBossXDowRewData);

                    DomEneHold.gameObject.SetActive(true);
                    for (int i = 0; i < levelData.domainData.InDomEnemies.Count; i++)
                    {
                        DomEnemiesPhasesData[i].EnemyPhaseObj.gameObject.SetActive(true);
                        for (int Num = 0; Num < levelData.domainData.InDomEnemies[i].PhaseEnemies.Count; Num++)
                        {
                            DomEnemiesPhasesData[i].EnemiesImgs[Num].gameObject.SetActive(true);
                            EnemiesImgs[i].Imgs[Num].sprite = levelData.domainData.InDomEnemies[i].PhaseEnemies[Num].ObjData.
                              ObjImg;
                        }
                          
                        for(int Rest = levelData.domainData.InDomEnemies[i].PhaseEnemies.Count; Rest < DomEnemiesPhasesData[i].EnemiesImgs.Length; Rest++)
                            DomEnemiesPhasesData[i].EnemiesImgs[Rest].gameObject.SetActive(false);
                    }

                    for (int Rest = levelData.domainData.InDomEnemies.Count; Rest < DomEnemiesPhasesData.Length; Rest++)
                        DomEnemiesPhasesData[Rest].EnemyPhaseObj.SetActive(false);
                }
                else
                {
                    DomEneHold.gameObject.SetActive(false);
                }
            }
            else if (levelData.Leveltype == LevelData.LevelType.BossLevel)
            {
                lvlData = levelData.BossData;
                DomEneHold.gameObject.SetActive(false);

                BossNum = DailyQuestSys.instance.PrefSelBossLvlType(lvlData.LvlDataName, false);
                SetItemsData(lvlData.lvlsData[BossNum].LvlRew, KillBossXDowRewData);

                ReadText(LevelNumText, "_" + lvlData.lvlsData[BossNum].LvlName);

                for (int i = 0; i < levelData.BossData.lvlsData.Length; i++)
                {
                    domXBossButtData[i].DomTypeDoneSec.gameObject.SetActive(false);
                    domXBossButtData[i].DomDataObj.interactable = true;
                    domXBossButtData[i].DomDataObj.onClick.RemoveAllListeners();
                //    SetBossLvlType(lvlData, i, domXBossButtData[i].DomDataObj));
                    SetItemsData(levelData.BossData.lvlsData[i].LvlRew, domXBossButtData[i].RewButtsData);

                    ReadText(domXBossButtData[i].DomTypeName, "<_" + levelData.BossData.lvlsData[i].LvlName + ">");
                    // ReadText(domButtData[i].EneLvlNumText, "<_Lvl > <" + levelData.domainData.lvlsData[i].EnemiesLvl.ToString() + ">");

                }

                for (int Num = 0; Num < levelData.BossData.lvlsData.Length; Num++)
                {
                    SetBossLvlType(lvlData, Num, domXBossButtData[Num].DomDataObj);
                }
                domXBossButtData[BossNum].DomDataObj.Select();
            }

            DomTypePnlHold.SetActive(true);
            DomXBossImg.sprite = lvlData.LvlDataImg;

            ReadText(DomXBossNameText, "_" + lvlData.LvlDataName);
            ReadText(DomXBossDescText, "_" + lvlData.LvlDataName + ".desc");

            for (int i = 0; i < lvlData.lvlsData.Length; i++)
            {
                SetItemsData(lvlData.lvlsData[i].LvlRew, domXBossButtData[i].RewButtsData);

                ReadText(domXBossButtData[i].DomTypeName, "<_" + lvlData.lvlsData[i].LvlName + ">");
                // ReadText(domButtData[i].EneLvlNumText, "<_Lvl > <" + levelData.domainData.lvlsData[i].EnemiesLvl.ToString() + ">");

            }
            for (int Rest = lvlData.lvlsData.Length; Rest < domXBossButtData.Length; Rest++)
                domXBossButtData[Rest].DomDataObj.gameObject.SetActive(false);

        }
        else
        {
            LevelNumText.gameObject.SetActive(levelData.Leveltype == LevelData.LevelType.NormalLevel);
            if(levelData.Leveltype == LevelData.LevelType.NormalLevel)
               ReadText(LevelNumText, "<_Level> < > <" + LvlData.levelNum.ToString() + ">");

            BossXDomRewPnl.SetActive(false);
            DomXBossLvlsTypesPnl.SetActive(false);
            for (int Rest = 0; Rest < domXBossButtData.Length; Rest++)
                domXBossButtData[Rest].DomDataObj.gameObject.SetActive(false);
            DomEneHold.gameObject.SetActive(false);
        }

        if (CanShowStartLvl)
        {
            StartLvlButt.onClick.RemoveAllListeners();
            StartLvlButt.onClick.AddListener(() => LevelCounter.instance.LoadLevel(levelData) );
        }

        if (levelData.Leveltype == LevelData.LevelType.TerminatorLevel || levelData.Leveltype == LevelData.LevelType.SurviveType ||
            levelData.Leveltype == LevelData.LevelType.MissionTypeLevel || levelData.Leveltype == LevelData.LevelType.NormalLevel)
        {
            ExploRateXHighKillsScr.gameObject.SetActive(true);

            string Text = "";
            if (levelData.Leveltype == LevelData.LevelType.MissionTypeLevel)
                Text = levelData.LevStarsDetails.StarslevelType.ToString();
            else if (levelData.Leveltype == LevelData.LevelType.NormalLevel)
            {
                float Rate = DailyQuestSys.instance.PrefLvlExploRate(ActData, levelData, false) / levelData.ExploRateCount;
                Text = "<_Exploration rate> < > <" + Rate.ToString("F0") + "%>";
            }
            else
            {
                int HighKills = DailyQuestSys.instance.PrefHighKills(levelData, false);
                if (HighKills > 0)
                {
                    Text = "<_High Kills> < > < : " + DailyQuestSys.instance.PrefHighKills(levelData, false) + "> < > <_Kills>";
                }
                else
                    ExploRateXHighKillsScr.gameObject.SetActive(false);
            }

            ReadText(ExploRateXHighKillsScr, Text);
        }
        else
            ExploRateXHighKillsScr.gameObject.SetActive(false);
    }

    private void SetBossLvlType(LevelData.LvlData Data, int LvlTypeNum, Button Butt)
    {
        Butt.onClick.RemoveAllListeners();
        Butt.onClick.AddListener(() => ButtEvent(Data, LvlTypeNum, Butt) );
    }

        void ButtEvent(LevelData.LvlData Data, int LvlTypeNum, Button Butt)
        {
            DailyQuestSys.instance.PrefSelBossLvlType(Data.LvlDataName, true, LvlTypeNum);

            int BossNum = DailyQuestSys.instance.PrefSelBossLvlType(Data.LvlDataName, false);
            SetItemsData(Data.lvlsData[BossNum].LvlRew, KillBossXDowRewData);
            ReadText(LevelNumText, "_" + Data.lvlsData[BossNum].LvlName);

        }



    private void TerminatorLockBool()
    {
        DateTime currenttime = DateTime.Now;
        TimeSpan Add1Day = new TimeSpan(1, 0, 0, 0);
        DateTime Offerstime = currenttime.Add(Add1Day);
        DateTime NewTime = new DateTime(Offerstime.Year, Offerstime.Month, Offerstime.Day, 00, 00, 00);

        PlayerPrefs.SetString(levelData.Leveltype.ToString() + levelData.levelNum, NewTime.ToString("yyyy/MM/dd hh:mm:ss"));
    }

    //==============Level Domain Section===========================


    private bool TimeText(string Key, TextMeshProUGUI TimeText, TranslatorText AvailText, string NotAvaiText, string availText)
    {
        DateTime currentTime = DateTime.Parse(PlayerPrefs.GetString(DateTime.Now.ToString(),
           DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        if (string.IsNullOrEmpty(PlayerPrefs.GetString(Key, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"))))
            PlayerPrefs.SetString(Key, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));

        DateTime NewOffers = DateTime.Parse(PlayerPrefs.GetString(Key, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        DateTime Time1 = new DateTime(NewOffers.Year, NewOffers.Month, NewOffers.Day, NewOffers.Hour, NewOffers.Minute, NewOffers.Second);
        TimeSpan timeLeft = Time1 - currentTime;
        double TotalTime = timeLeft.TotalSeconds;

        if (TotalTime < 1)
        {
            ReadText(AvailText, availText);
            PlayerPrefs.SetInt(Key, 1);
            TimeText.gameObject.SetActive(false);
            return true;
        }
        else
        {
            string text = "";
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
                TimeSpan ts = TimeSpan.FromSeconds(TotalTime);
                text += ts.Minutes + "m ";
                text += ts.Seconds + "s";
            }
            else
            {
                text += Mathf.FloorToInt((float)TotalTime) + "s";
            }
            TimeText.text = text;
            ReadText(AvailText, NotAvaiText);
            PlayerPrefs.SetInt(Key, 0);
            return false;
        }

    }

    private void ReadText(TranslatorText Text, string Key)
    {
        Text.ReadTextFile(null, Key);
    }

    //==================Go To Characters Section=====================

    private void SetCharaSecButtFonct()
    {
        ChangeCharaButt.onClick.RemoveAllListeners();
        ChangeCharaButt.onClick.AddListener(() => CharactersSecManager.instance.InitializeScr());
    }
}
