using SpawnEneSys;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static PlayerManager;

public class LvFinStarsCou : MonoBehaviour
{
    private PlayerManager PlayerMan;

    public int LevelNum;
    private LevelData LevData;
    private ActLvlsHolderScrObj ActData;

    [Header("Stars Details Sec")]
    [SerializeField] private GameObject StarsMissPnl;

    [Header("For NorXMiss Lvl Type")]
    [SerializeField] private GameObject StarsHolder;
    [SerializeField] private Image[] StrsImgs;
    [SerializeField] private Sprite FullStar, EmpStar;

    [Header("Other Stars Mission")]
    [SerializeField] private GameObject StarsMissHolder;
    [SerializeField] private TranslatorText FirstStarMissText, SecStarMissText, ThirStarMissText;

    [Header("SpawNEne System UI Sec")]
    [SerializeField] private ObjsAnimManager CloseSpawnSysAnim;
    [SerializeField] GameObject SpawnManSec;
    [SerializeField] private TranslatorText NextWaveInTimeText, WaveNumText, MissProgrText;
    SpawnEnemiesSystem WaveData;

    [Header("Exploration Sys")]
    [SerializeField] private TranslatorText ExploRateText;
    private Dictionary<GameObject, bool> ExploObjs = new Dictionary<GameObject, bool>();
    public List<GameObject> ExplorationObjs = new List<GameObject>();

    [Header("For Terminator Lvl Type")]
    [SerializeField] private TranslatorText NextDropInTimeText;
    [SerializeField] private TranslatorText HighKillsText, KillsText;
    [SerializeField] private GameObject DropAvailableText;
    [SerializeField] GameObject ItemDropObj;
    Transform[] DropPos;
    public float NextDropTime, DropCountTime;

    [Header("For Survive Lvl Type")]
    [SerializeField] InGameItemsDataMan DataMan;
    [SerializeField] private GameObject SurviveModePnl;
    [SerializeField] Slider ExpSlider;
    [SerializeField] private float MultiNum;
    [SerializeField] private float PowMultip;
    [SerializeField] private float DivNum;
    [SerializeField] TranslatorText GlobalLvlText, StageLvlText;
    [SerializeField] float InGameEffObjsTime;
    public int CurrentExp, StageLvlNum = 1;
    GameObject MC;
    Health MCHp;
    Movements2D MCMov;
    bool CantCount;

    [Header("Effect Section")]
    [SerializeField] ObjsAnimManager MysteEffDoneAnim;
    [SerializeField] TranslatorText NextMysteEffMissText;
    [SerializeField] InGameMiss[] MissionsData;
    [SerializeField] float ChestMaxTime;
    float ChestTime;
    int EffObjNum;

    [Header("Teleport Obj Section")]
    [SerializeField] GameObject TeleBlackScr;
    [SerializeField] TranslatorText TeleportObjInText;
    [SerializeField] private TextMeshProUGUI TeleportToNextStageText;
    [SerializeField] private GameObject TeleportObjPref;
    [SerializeField] float TeleObjMaxTime;
    GameObject TeleportObj;
    Transform TelePos;
    public float NextTeleportTime;
    bool IsTeleport, CanTeleport;

    [Header("InGame Obj Eff Section")]
    [SerializeField] private GameObject ShrineObjPref;
    [SerializeField] private GameObject EffObjPref;
    public float ShrineTime;

    [Header("One Choice Sec")]
    [SerializeField] private Button OneChoiceData;
    bool SetOneChoice;
    EffectData OneData;

    [Header("Tome Sec")]
    [SerializeField] TomesTextType[] TomesTexts;
    [SerializeField] GameObject[] TomesImgs;
    [SerializeField] GameObject TomesEffDataPnl;
    [SerializeField] Button OpenTomesEffButt, CloseTomesEffButt;
    public List<TomeData> TomesData = new List<TomeData>();
    List<TranslatorText> TomesLvl = new List<TranslatorText>();

    [Header("Choices Sec")]
    [SerializeField] private ObjsAnimManager OpenChoicesAnim;
    [SerializeField] private ObjsAnimManager CloseChoicesAnim;
    [SerializeField] private Button[] ChoicesButt;
    [SerializeField] private Button SetChoiceButt, DismisChoicesButt;

    [Header("InG")]
    public List<ItemXTomeData> InGameItems = new List<ItemXTomeData>();

    [System.Serializable]
    public class ItemXTomeData
    {
        public string TomeXEffName;
        public EnemuAttData EffData;
    }

    [System.Serializable]
    public class TomesTextType 
    {
        public TranslatorText EffText;
        public TextMeshProUGUI ValText;
        public TomeTypeName TomeEffName;
        public float Value = 0;
        public int TomeLvl = 1;
    }

    [System.Serializable]
    public class TomeData
    {
        public InGameItemsDataMan.InGameItems tomeData;
        public int TomeLvl = 1;
    }

    //-----------Normal Level Section
    [Header("HpVal Section")]
    private string HpStarMissText = "Finish the level with";

    [Header("Time Section")]
    private string TimeStarMissText = "Finish the level in";


    [Header("Kill Enemies Section")]
    private string KillMissText = "Finish the level with";

    private int StarsNum;
    private float StarVal;


    public void PauseSystem(bool IsPause, bool IsPausePnls)
    {
       if(IsPausePnls)
       { 
            bool Close = false;
            if(!IsPause) Close = true;

            if(WaveData != null) SpawnManSec.SetActive(Close);


            if (LevData.Leveltype == LevelData.LevelType.SurviveType)
            {
               SurviveModePnl.SetActive(Close);
               StageLvlText.gameObject.SetActive(Close);
               OpenTomesEffButt.gameObject.SetActive(Close);
               CloseTomesEffButt.gameObject.SetActive(Close);
            }

        if (LevData.Leveltype == LevelData.LevelType.SurviveType || LevData.Leveltype == LevelData.LevelType.TerminatorLevel)
        {
            int HighKills = QuestsMan.PrefHighKills(LevData, false);
            KillsText.gameObject.SetActive(Close);
            if (HighKills > 0)
            {
                HighKillsText.gameObject.SetActive(Close);
            }

            if (LevData.Leveltype == LevelData.LevelType.TerminatorLevel)
                NextDropInTimeText.gameObject.SetActive(Close);
        }


        if (LevData.Leveltype == LevelData.LevelType.NormalLevel || LevData.Leveltype == LevelData.LevelType.MissionTypeLevel ||
            LevData.Leveltype == LevelData.LevelType.DomainLvlType)
        {
           if (LevData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.CollectStarsType ||
                LevData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.none)  StarsHolder.SetActive(Close);

            if (LevData.Leveltype == LevelData.LevelType.NormalLevel)
            {
                ExploRateText.gameObject.SetActive(Close);
            }
            else
                ExploRateText.gameObject.SetActive(false);

            if (LevData.Leveltype == LevelData.LevelType.DomainLvlType)
            {
                HighKillsText.gameObject.SetActive(Close);
            }

            if (LevData.Leveltype == LevelData.LevelType.MissionTypeLevel)
            {
                StarsMissHolder.SetActive(Close);
            }
        
         }
      }

        CantCount = IsPause;
    }

    private void TranslateText(TranslatorText Text, string text)
    {
        Text.ReadTextFile(null, text);
    }

    private void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    public static LvFinStarsCou instance;

    private void Awake()
    {
        instance = this;
    }

    SpawnEnemiesSystem SpawnMan;
    PauseLvlMan PauseMan;
    InGameSpeItemsMan ItemsMan;
    DailyQuestSys QuestsMan;
    PlayerManager PlaMan;
    InGameMissionsMan MissMan;
    LevelCounter LvlMan;
    FinishingScreenAnimation FinScr;

    private void Start()
    {
        PlayerMan = FindObjectOfType<PlayerManager>();
        PauseMan = FindObjectOfType<PauseLvlMan>();
        InGameSpeItemsMan ItemsMan = FindObjectOfType<InGameSpeItemsMan>();
        QuestsMan = FindObjectOfType<DailyQuestSys>();
        PlaMan = FindObjectOfType<PlayerManager>();
        MissMan = FindObjectOfType<InGameMissionsMan>();
        LvlMan = FindObjectOfType<LevelCounter>();
        FinScr = FindObjectOfType<FinishingScreenAnimation>();

        ExpSlider.value = CurrentExp;
        ExpSlider.maxValue = RequiredXpCalcule(GlobalLevel);


        for (int Num = 0; Num < TomesTexts.Length; Num++)
            TomesTexts[Num].ValText.text = "0%";

        for (int i = 0; i < TomesImgs.Length; i++)
        {
            TomesLvl.Add(TomesImgs[i].GetComponentInChildren<TranslatorText>());
            TomesImgs[i].gameObject.SetActive(false);
        }

        ChestTime = ChestMaxTime;

        SetChoicesButtData();

        TranslateText(StageLvlText, "<_Stage> <" + StageLvlNum + ">");
        TranslateText(GlobalLvlText, "<_Level> < > <" + GlobalLevel + ">");
        StartAnim(CloseChoicesAnim);

        GameObject ItemXTomeHold = new GameObject("ItemsX Tomes");
        for (int i = 0; i < DataMan.InGameItemsData.Length; i++)
        {
            ItemXTomeData Data = new ItemXTomeData();
            Data.TomeXEffName = DataMan.InGameItemsData[i].ItemName;

            if (DataMan.InGameItemsData[i].ItemEffData != null)
            {
                GameObject EffObj = null;
                EffObj = Instantiate(DataMan.InGameItemsData[i].ItemEffData.gameObject, Vector3.zero, Quaternion.identity);

                EnemuAttData AttData = EffObj.GetComponent<EnemuAttData>();
                AttData.Initialize(null, DataMan.tomesData[i].ItemName, null);
                Data.EffData = AttData;
                EffObj.transform.parent = ItemXTomeHold.transform;
            }

            InGameItems.Add(Data);
        }

        for (int i = 0; i < DataMan.tomesData.Length; i++)
        {
            ItemXTomeData Data = new ItemXTomeData();
            Data.TomeXEffName = DataMan.tomesData[i].ItemName; 
            
            if (DataMan.tomesData[i].ItemEffData != null)
            {
                GameObject EffObj = null;
                EffObj = Instantiate(DataMan.tomesData[i].ItemEffData.gameObject, Vector3.zero, Quaternion.identity);
                EnemuAttData AttData = EffObj.GetComponent<EnemuAttData>();
                AttData.Initialize(null, DataMan.tomesData[i].ItemName, null);
                Data.EffData = AttData;
                EffObj.transform.parent = ItemXTomeHold.transform;
            }
            InGameItems.Add(Data);
        }

        StartAnim(CloseSpawnSysAnim);
        TomesEffDataPnl.SetActive(false);
    }

    public void CallItemXTomeEff(string EffData)
    {
        foreach(ItemXTomeData Data in InGameItems)
        {
            if(Data.TomeXEffName == EffData)
            {
                GameObject Player = PlaMan.GetMC();
                Data.EffData.transform.parent = Player.transform;
                PlayerData PlaData = PlaMan.GetMCData();
                Data.EffData.StartAttacking(0, PlaMan.GetMCLvl(), PlaData.CharaData, Player, Player);
                break;
            }
        }
    }

    private void Update()
    {
        // cache player + objectData pour éviter l'appel coûteux chaque frame
        GameObject currentPlayer = PlayerMan.GetMC();
        if (currentPlayer != _cachedPlayer)
        {
            _cachedPlayer = currentPlayer;
            _cachedPlayerData = _cachedPlayer != null ? PlaMan.GetPoolObjectInGameData(_cachedPlayer) : null;
            if (_cachedPlayerData != null)
            {
                MCHp = _cachedPlayerData.Hp;
                MCMov = _cachedPlayerData.Mov;
            }
        }

        // Si pas de joueur, sortir tôt
        if (_cachedPlayer == null)
            return;

        // Gestion de l'UI du système de spawn (optimisée)
        SpawnWaveMan();

        // SURVIVE TYPE : actualiser l'affichage du chest seulement si la seconde change
        if (LevData.Leveltype == LevelData.LevelType.SurviveType)
        {
            TranslateText(GlobalLvlText, "<_Level> < > <" + GlobalLevel + ">");
            if (IsTeleportToNextStage)
                TeleportManger();

            if (SelEffObj == null)
            {
                EffObjTimeCount += Time.deltaTime;
                if (EffObjTimeCount > InGameEffObjsTime)
                {
                    EffObjTimeCount = 0;
                    SelEffObj = OpenInGameEffObjs(InGameEffObjs);
                }
            }

            if (SelShrine == null)
            {
                ShrineTimeCount += Time.deltaTime;
                if(ShrineTimeCount > InGameEffObjsTime)
                {
                    ShrineTimeCount = 0;
                    SelShrine = OpenInGameEffObjs(InGameShrines);
                }
            }

            if (MissionsData.Length > 0)
            {
                if (!NextChestQuestSearch)
                {
                    if (!CantCount)
                        ChestMaxTime -= Time.deltaTime;

                    // n'actualise le texte que si la seconde entière a changé
                    int chestSec = Mathf.CeilToInt(ChestMaxTime);
                    if (chestSec != _prevChestSec)
                    {
                        _prevChestSec = chestSec;
                        NextMysteEffMissText.gameObject.SetActive(true);

                        string TimeText = FormatTimeText(ChestMaxTime);
                        TranslateText(NextMysteEffMissText, "<_Next quest in > < > <" + TimeText + ">");
                    }

                    if (ChestMaxTime <= 0)
                    {
                        NextChestQuestSearch = true;
                        MissMan.SetInGameMiss(MissionsData[(int)Random.Range(0, MissionsData.Length)]);
                        NextMysteEffMissText.gameObject.SetActive(false);
                        ChestMaxTime = ChestTime;
                        _prevChestSec = -1;
                    }
                }
            }
        }

        // TERMINATOR TYPE : idem, n'update que si la seconde change
        if (LevData.Leveltype == LevelData.LevelType.TerminatorLevel)
        {
            if (!CantCount)
                NextDropTime -= Time.deltaTime;

            int nextDropSec = Mathf.CeilToInt(NextDropTime);
            if (nextDropSec != _prevNextDropSec)
            {
                _prevNextDropSec = nextDropSec;
                string TimeText = FormatTimeText(NextDropTime);
                NextDropInTimeText.ReadTextFile(null, "<_Drop in > < > <" + TimeText + ">");
            }

            if (NextDropTime <= 0)
            {
                if (ItemDropObj != null)
                {
                    int idx = Mathf.Clamp((int)Mathf.Ceil(Random.Range(0, DropPos.Length - 1)), 0, DropPos.Length - 1);
                    PlaMan.CallPoolObject("Drop Item", DropPos[idx].position, Quaternion.identity);
                    if(DropAvailableText != null) StartCoroutine(DropObjTextEff());
                }
                NextDropTime = DropCountTime;
                _prevNextDropSec = -1;
            }
        }
    }

    private void TeleportObjMan()
    {
        if (!IsTeleport)
        {
            if (!CantCount)
                NextTeleportTime -= Time.deltaTime;

            string TimeText = "";
            float MinTime = Mathf.Floor(NextTeleportTime / 60);
            float SecTime = NextTeleportTime;
            if (MinTime >= 1)
            {
                TimeText += MinTime.ToString() + "m ";
                SecTime -= MinTime * 60;
                TimeText += SecTime.ToString("F0") + "s";
            }
            else
                TimeText += SecTime.ToString("F2") + "s";

            TranslateText(TeleportObjInText, "<_Teleport object in > <" + TimeText + ">");

            if (NextTeleportTime <= 0)
            {
                TeleportObj = Instantiate(TeleportObjPref, TelePos.position, Quaternion.identity);
                TeleportObj.AddComponent<SurviveObjSys>();
                TeleportObj.GetComponent<SurviveObjSys>().SetData(TeleObjMaxTime, SurviveObjSys.Type.TeleportObj);
                IsTeleport = true;
            }
        }
        else
        {
            Canvas Canva = TeleportObj.GetComponentInChildren<Canvas>();
            if (Canva != null && !CanTeleport)
            {
                GameObject Obj = Canva.gameObject;
                Slider slider = Obj.GetComponentInChildren<Slider>();

                float Val = slider.value;
                float MaxVal = slider.maxValue;
                float SliderValue = (Val / MaxVal) * 100;

                if (SliderValue >= 100)
                {
                    TranslateText(TeleportObjInText, "<_Teleport>");
                    slider.gameObject.SetActive(false);
                    CanTeleport = true;
                }
                else
                {
                    TranslateText(TeleportObjInText, "<_Open teleport object: > <" + SliderValue.ToString("F0") + "%>");
                }
            }
        }
    }

    private IEnumerator DropObjTextEff()
    {
        DropAvailableText.SetActive(true);
        yield return new WaitForSeconds(10);
        DropAvailableText.SetActive(false);
    }

    private void TextTransl(TranslatorText Text, string Key)
    {
        Text.ReadTextFile(null, Key);
    }

    [System.Serializable]
    public class SurvLvlData
    {
        public Transform[] ShrinesPos, EffObjs, TeleportObjPos, ChestsPos;
        public int MaxShrineObj, MaxEffObjs;

        [Space]
        public InGameMiss[] LvlMiss;
    }

    List<GameObject> InGameShrines = new List<GameObject>(), InGameEffObjs = new List<GameObject>();
    GameObject SelShrine, SelEffObj;
    float ShrineTimeCount, EffObjTimeCount;

    public void InitializeScr(LevelData levData, ActLvlsHolderScrObj actData, Transform[] DropitemsPos = null, SurvLvlData survLvldata = null)
    {
        LevData = levData;
        ActData = actData;

        if (levData.Leveltype == LevelData.LevelType.SurviveType)
        {
            int MaxShrineObj = (int)Mathf.Ceil(Random.Range(survLvldata.MaxShrineObj - 1, (survLvldata.MaxShrineObj)));
   
            for (int i = 0; i < survLvldata.ShrinesPos.Length; i++)
            {
                GameObject Shrine = survLvldata.ShrinesPos[i].gameObject;
                Shrine.AddComponent<SurviveObjSys>();
                Shrine.GetComponent<SurviveObjSys>().SetData(ShrineTime, SurviveObjSys.Type.Shrine);
                Shrine.transform.GetChild(0).GetComponent<Canvas>().gameObject.SetActive(true);
                InGameShrines.Add(Shrine);
            }

            int MaxEffObj = (int)Mathf.Ceil(Random.Range(survLvldata.MaxEffObjs - 1, (survLvldata.MaxEffObjs)));
            List<int> EffObjMaxInt = RandomPos(MaxEffObj);
            for (int i = 0; i < survLvldata.EffObjs.Length; i++)
            {
                GameObject EffObj = survLvldata.EffObjs[i].gameObject;
                EffObj.AddComponent<SurviveObjSys>();
                EffObj.GetComponent<SurviveObjSys>().SetData(0, SurviveObjSys.Type.EffObj);
                InGameEffObjs.Add(EffObj);
            }

            List<int> TeleMaxInt = RandomPos(survLvldata.TeleportObjPos.Length);
            int RanNum = TeleMaxInt[(int)Random.Range(0, TeleMaxInt.Count)];
            TelePos = survLvldata.TeleportObjPos[RanNum];
        }
        else if (levData.Leveltype == LevelData.LevelType.TerminatorLevel)
        {
            DropPos = DropitemsPos;
            if (ItemDropObj != null)
                PlaMan.AddPoolObject("Drop Item", ItemDropObj, 10);
        }

        MissionsData = survLvldata.LvlMiss;
       TranslateText(KillsText, "<_Kills:>");
        StarsMissionsUI();
    }

    private GameObject OpenInGameEffObjs(List<GameObject> Objs)
    {
        List<GameObject> List = Objs;

        int RanRange = (int)Random.Range(0, List.Count);
        List[RanRange].SetActive(true);
        return List[RanRange];
    }

    public void ObjsDestroyed(SurviveObjSys.Type type)
    {
        if (type == SurviveObjSys.Type.Shrine)
        {
            SelShrine = null;
        }
        else if (type == SurviveObjSys.Type.EffObj)
        {
            SelEffObj = null;
        }
    }

    //==========Stars System Section=====

    private void StarsMissionsUI()
    {
        if (LevData.Leveltype == LevelData.LevelType.SurviveType)
        {
            SurviveModePnl.SetActive(true);
            StageLvlText.gameObject.SetActive(true);
            StartAnim(CloseChoicesAnim);

            for (int i = 0; i < TomesTexts.Length; i++)
            {
                TomesTexts[i].EffText.ReadTextFile(null, TomesTexts[i].TomeEffName.ToString());
            }
            OpenTomesEffButt.gameObject.SetActive(true);
            CloseTomesEffButt.gameObject.SetActive(true);
            OpenTomesEffButt.onClick.RemoveAllListeners();
            OpenTomesEffButt.onClick.AddListener(() => TomesEffDataPnl.SetActive(true));
            CloseTomesEffButt.onClick.RemoveAllListeners();
            CloseTomesEffButt.onClick.AddListener(() => TomesEffDataPnl.SetActive(false));
        }
        else
        {
            SurviveModePnl.SetActive(false);
            StageLvlText.gameObject.SetActive(false);
            OpenTomesEffButt.gameObject.SetActive(false);
            CloseTomesEffButt.gameObject.SetActive(false);
        }

        if (LevData.Leveltype == LevelData.LevelType.SurviveType || LevData.Leveltype == LevelData.LevelType.TerminatorLevel)
        {
            if(QuestsMan == null) QuestsMan = FindObjectOfType<DailyQuestSys>();
            int HighKills = QuestsMan.PrefHighKills(LevData, false);
            KillsText.gameObject.SetActive(true);
            if (HighKills > 0)
            {
                HighKillsText.gameObject.SetActive(true);
                KillsText.gameObject.SetActive(true);
                TranslateText(HighKillsText, "<_High Kills:> < " + HighKills.ToString() + ">");
            }
            else
            {
                HighKillsText.gameObject.SetActive(false);
            }

            if (LevData.Leveltype == LevelData.LevelType.SurviveType)
            {
                NextDropInTimeText.gameObject.SetActive(false);
            }
            else
                NextDropInTimeText.gameObject.SetActive(true);
        }
        else
        {
            HighKillsText.gameObject.SetActive(false);
            KillsText.gameObject.SetActive(false);
        }

        if (LevData.Leveltype == LevelData.LevelType.NormalLevel || LevData.Leveltype == LevelData.LevelType.MissionTypeLevel ||
            LevData.Leveltype == LevelData.LevelType.DomainLvlType)
        {
            string Miss1 = "";
            string Miss2 = "";
            string Miss3 = "";

            if (LevData.Leveltype == LevelData.LevelType.NormalLevel)
            {
                ExploRateText.gameObject.SetActive(true);
            }
            else
                ExploRateText.gameObject.SetActive(false);

            if (LevData.Leveltype == LevelData.LevelType.DomainLvlType)
            {
                HighKillsText.gameObject.SetActive(true);
                TranslateText(HighKillsText, 
                    "_" + LevData.domainData.lvlsData[QuestsMan.PrefDomainLvlTypeNum(LevData.domainData.LvlDataName, false)].LvlName);
            }

            if (LevData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.CollectStarsType ||
                LevData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.none)
            {
                StarsMissHolder.SetActive(false);
            }
            else
            {
                if (LevData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.HpValType)
                {
                    LevelData.HpLevelDet HpVals = LevData.LevStarsDetails.HpLeveldet;

                    Miss1 = "<_" + HpStarMissText + "> <" + HpVals.Star1HpVal * 100 + "%>";
                    Miss2 = "<_" + HpStarMissText + "> <" + HpVals.Star2HpVal * 100 + "%>";
                    Miss3 = "<_" + HpStarMissText + "> <" + HpVals.Star3HpVal * 100 + "%>";
                }
                else if (LevData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.TimeType)
                {
                    LevelData.TimeLevelDet TimeVals = LevData.LevStarsDetails.TimeLevelDet;

                    Miss1 = "<_" + TimeStarMissText + "> <" + TimeVals.Star1Time + "s>";
                    Miss2 = "<_" + TimeStarMissText + "> <" + TimeVals.Star2Time + "s>";
                    Miss3 = "<_" + TimeStarMissText + "> <" + TimeVals.Star3Time + "s>";

                }
                else if (LevData.LevStarsDetails.StarslevelType == LevelData.StarsLevelType.KillEnemiesType)
                {
                    LevelData.KillingModeDetails KillVals = LevData.LevStarsDetails.KillModeDet;

                    Miss1 = "<_" + KillMissText + "> <" + KillVals.Star1KillVal + "_kills>";
                    Miss2 = "<_" + TimeStarMissText + "> <" + KillVals.Star2KillVal + "_kills>";
                    Miss3 = "<_" + TimeStarMissText + "> <" + KillVals.Star3KillVal + "_kills>";
                }

                StarsMissHolder.SetActive(true);
                TextTransl(FirstStarMissText, Miss1);
                TextTransl(SecStarMissText, Miss2);
                TextTransl(ThirStarMissText, Miss3);
            }
        }
        else
        {
            ExploRateText.gameObject.SetActive(false);
            StarsMissHolder.SetActive(false);
            StarsMissPnl.SetActive(false);
            StarsHolder.SetActive(false);
        }
    }

    //=========For Stars Count System Level Type System===================

    public void AddStar(int AddVal = 1)
    {
        StarsNum = QuestsMan.PrefStars(ActData, LevData, false);
        QuestsMan.PrefStars(ActData, LevData, true, StarsNum += AddVal);
        List <LevelCounter.RewData> StarsRewData = new List<LevelCounter.RewData>();

        LevelCounter.RewData Data = new LevelCounter.RewData();

        Data.RewVal = AddVal;
        Data.ItemDataType = LevelCounter.ItemTypeData.Chests;
        Data.ChestType = LevelCounter.RariItem.DropItems;
        StarsRewData.Add(Data);

        LvlMan.SetRewards(StarsRewData, null, true, FinishingScreenAnimation.RewType.Stars);
    }

    public int Kills;
    public void SetKillNum(int KillVal)             // For Kill Stars Miss
    {
        Kills = KillVal;
        if (LevData.Leveltype == LevelData.LevelType.SurviveType || LevData.Leveltype == LevelData.LevelType.TerminatorLevel)
        {
            TranslateText(KillsText, "<_Kills:> < > <" + KillVal + ">");

            HighKillsText.gameObject.SetActive(true);

            int HighKills = QuestsMan.PrefHighKills(LevData, false);
            if (Kills >= HighKills)
            {
                TranslateText(HighKillsText, "<_High kills>" + Kills);
                QuestsMan.PrefHighKills(LevData, true, Kills);
            }
        }
    }

    //-----------------------------Mission Level Type Section-------------------------
    GameObject Player;
    public float levTime, HpVal;
    public void SetStarVal(float LevTime)
    {
        levTime = LevTime;
        LevelData.StarsLevelType LevStarType = LevData.LevStarsDetails.StarslevelType;
        if (LevStarType == LevelData.StarsLevelType.CollectStarsType)
        {
            StarsNum = QuestsMan.PrefStars(ActData, LevData, false);
        }
        else if (LevStarType == LevelData.StarsLevelType.HpValType)
        {
            LevelData.HpLevelDet HpVals = LevData.LevStarsDetails.HpLeveldet;

            HpVal = MCHp.GetCurrHp() / MCHp.GetMaxHp();
            if (HpVal >= HpVals.Star3HpVal)
            {
                StarsNum = 3;
            }
            if (HpVal < HpVals.Star3HpVal && HpVal >= HpVals.Star2HpVal)
            {
                StarsNum = 2;
            }
            if (HpVal < HpVals.Star2HpVal && HpVal >= HpVals.Star1HpVal)
            {
                StarsNum = 1;
            }
            if (HpVal < HpVals.Star1HpVal)
                StarsNum = 0;
        }

        else if (LevStarType == LevelData.StarsLevelType.TimeType)
        {
            LevelData.TimeLevelDet TimeVals = LevData.LevStarsDetails.TimeLevelDet;

            if (LevTime >= TimeVals.Star3Time)
                StarsNum = 3;
            else if (LevTime < TimeVals.Star3Time && LevTime >= TimeVals.Star2Time)
                StarsNum = 2;
            else if (LevTime < TimeVals.Star2Time && LevTime >= TimeVals.Star1Time)
                StarsNum = 1;
            else StarsNum = 0;
        }
        else if (LevStarType == LevelData.StarsLevelType.none)
            StarsNum = 3;
         int LevStars = QuestsMan.PrefStars(ActData, LevData, false);

        FinScr.SetStarsVal(StarsNum);

          if (StarsNum > LevStars)
         { 
            AddStar(StarsNum - LevStars);
         }
    }

    //=================Exploration Section=========================

    public float explorate;
    public float Rate;
    public void SetExplorationObj(GameObject Obj, bool IsExplo)
    {
        if(ExploObjs.Count > 0)
        {
            if (ExploObjs.ContainsKey(Obj))
            {
                ExploObjs[Obj] = IsExplo;
            }
            else
            {
                ExploObjs.Add(Obj, IsExplo);
                ExplorationObjs.Add(Obj);
            }
        }
        else
        {
            ExploObjs.Add(Obj, IsExplo);
            ExplorationObjs.Add(Obj);
        }

        int ExploRate = 0;
        if (ExploObjs.Count > 0)
        {
            for (int i = 0; i < ExploObjs.Count; i++)
            {
                if (ExploObjs[ExplorationObjs[i]])
                    ExploRate++;
            }
        }
        explorate = ExploRate;

        if (LevData.Leveltype == LevelData.LevelType.NormalLevel)
        {
            Rate = (explorate / LevData.ExploRateCount) * 100;

            TranslateText(ExploRateText, "<_Exploration Rate :> < > <" + Rate.ToString("F0") + "> <%>");
            ExploRateText.gameObject.SetActive(true);
            QuestsMan.PrefLvlExploRate(ActData, LevData, true, (int)Mathf.Floor(Rate));
        }
        else
            ExploRateText.gameObject.SetActive(false);
    }

    //=============================Spawn System UI Sec====================

    private void SpawnWaveMan()
    {
        if (WaveData == null)
            return;

        // limiter les allocations : construire les valeurs et n'appeler TranslateText que si changement
        int enemiesKilled = WaveData.EnemiesKilled;
        int waveNum = WaveData.WaveNum;
        float nextWaveCount = WaveData.NextWaveTimeCount;

        // MissProgrText
        if (enemiesKilled != _prevEnemiesKilled)
        {
            _prevEnemiesKilled = enemiesKilled;
            string Text;
            if (WaveData.Wave.finishSpawnType != FinishSpawnType.NormalFin)
                Text = "<_Enemies killed> <" + enemiesKilled.ToString() + ">";
            else
                Text = "<_Enemies killed> <" + enemiesKilled.ToString() + " / " + WaveData.MaxEnemies.ToString() + ">";
            TranslateText(MissProgrText, Text);
        }

        // Next wave in (mettre à jour si le compteur a changé significativement)
        if (WaveData.Wave.IsNextWaveWithTime)
        {
            // tolérance pour éviter micro-changements chaque frame
            if (Mathf.Abs(nextWaveCount - _prevWaveNextCount) > 0.05f)
            {
                _prevWaveNextCount = nextWaveCount;
                NextWaveInTimeText.gameObject.SetActive(true);
                TranslateText(NextWaveInTimeText, "<_Wave in> < > <" + nextWaveCount.ToString("F2") + ">");
            }
        }
        else
        {
            if (NextWaveInTimeText.gameObject.activeSelf)
                NextWaveInTimeText.gameObject.SetActive(false);
            _prevWaveNextCount = -1f;
        }

        // Wave number
        if (waveNum != _prevWaveNum)
        {
            _prevWaveNum = waveNum;
            TranslateText(WaveNumText, "<_Wave> < > <" + waveNum.ToString() + ">");
        }
    }

    public void StartSpawnSys(SpawnEnemiesSystem Data)
    {
        if(Data.Wave.IsShowTexts)
            WaveData = Data;
        InGameSpawnSys.Add(Data);
    }

    public void CloseSpawnSys(SpawnEnemiesSystem Data)
    {
        InGameSpawnSys.Remove(Data);
        if(WaveData != null)
            if(WaveData == Data)
            {
                StartAnim(CloseSpawnSysAnim);
                MissProgrText.gameObject.SetActive(false);
                NextWaveInTimeText.gameObject.SetActive(false);
                WaveNumText.gameObject.SetActive(false);
                WaveData = null;
            }
    }

    public void SpawnEneKilledCheck(GameObject Enemy)
    {
        if(InGameSpawnSys.Count > 0)
            foreach (SpawnEnemiesSystem Data in InGameSpawnSys)
                Data.EnemyKilled(Enemy);
    }

    List<SpawnEnemiesSystem> InGameSpawnSys = new List<SpawnEnemiesSystem>();


    //==================Survive Lvl Type================

    public int GlobalLevel = 1, MaxLvl = 60, MaxEffSpots = 3;
    public bool NextRew;

    List<ChoicesButtData> ButtDatas = new List<ChoicesButtData>();
    public class ChoicesButtData
    {
        public Image ButtImg;
        public TranslatorText Text0, Text1, Text2;

        public Button ButtData;
    }

    private void SetChoicesButtData()
    {
        for(int i =0; i < ChoicesButt.Length; i++)
        {
            ChoicesButtData NewData = new ChoicesButtData();
            NewData.ButtImg = ChoicesButt[i].transform.GetChild(0).GetComponent<Image>();
            NewData.ButtData = ChoicesButt[i];
            NewData.Text0 = ChoicesButt[i].transform.GetChild(1).GetComponent<TranslatorText>();
            NewData.Text1 = ChoicesButt[i].transform.GetChild(2).GetComponent<TranslatorText>();
            NewData.Text2 = ChoicesButt[i].transform.GetChild(3).GetComponent<TranslatorText>();

            ButtDatas.Add(NewData);
        }

        ChoicesButtData Data = new ChoicesButtData();
        Data.ButtImg = OneChoiceData.transform.GetChild(0).GetComponent<Image>();
        Data.ButtData = OneChoiceData;
        Data.Text0 = OneChoiceData.transform.GetChild(1).GetComponent<TranslatorText>();
        Data.Text1 = OneChoiceData.transform.GetChild(2).GetComponent<TranslatorText>();
        Data.Text2 = OneChoiceData.transform.GetChild(3).GetComponent<TranslatorText>();
        ButtDatas.Add(Data);
    }

    private int RequiredXpCalcule(int Lvl)
    {
        int TotalReq = 0;

        for (int GloLevel = 1; GloLevel <= Lvl; GloLevel++)
        {
            TotalReq += (int)Mathf.Floor(GloLevel + MultiNum * Mathf.Pow(PowMultip, GloLevel / DivNum));
        }
        return TotalReq / 4;
    }

    public int NextNum;
    public void AddExp(int Val)
    {
        CurrentExp += Val;
        ExpSlider.value = CurrentExp;

        if (CurrentExp >= RequiredXpCalcule(GlobalLevel))
        {
            StartCoroutine(LvlUpCheck());
        }
    }

    private void PauseGame(bool Pause)
    {
        PauseMan.PauseSys(Pause, Pause, false);
    }

    public List<EffectData> Datas = new List<EffectData>();
    private IEnumerator LvlUpCheck()
    {
        for (int i = GlobalLevel; i < MaxLvl; i++)
        {
            if(CurrentExp >= RequiredXpCalcule(i))
            {
                StartAnim(OpenChoicesAnim);
                StartSearch = true;
                NextLvlRew = true;
                StartCoroutine(StartSearching());
                StartCoroutine(SetChoicesSys());

                yield return new WaitUntil(() => NextLvlRew);
            }
            else
            {
                GlobalLevel = i;
                int NextNum = i;
                NextNum = GlobalLevel;

                ExpSlider.value = CurrentExp;
                ExpSlider.maxValue = RequiredXpCalcule(NextNum);

                LvlMan.SetEnemiesWrldSurLvlType(GlobalLevel);

                int AddVal = 5;
                int WrldLvl = (int)Mathf.Ceil(NextNum / AddVal);

                StartSearch = false;
                Datas.Clear();

                StartAnim(CloseChoicesAnim);
                PauseGame(false);

                yield break;
            }
        }
    }

    bool NextLvlRew;
    private IEnumerator SetChoicesSys()
    {
        NextRew = false;
        yield return new WaitUntil(() => !StartSearch);
        PauseGame(true);

        yield return new WaitUntil(() => NextRew);

        Datas.Clear();
        StartSearch = false;
         if(!NextLvlRew)
            PauseGame(false);
        NextLvlRew = false;
        Datas.Clear();
        NextRew = false;
        StartAnim(CloseChoicesAnim);
    }

    public void CallShrineEff()
    {
        StartAnim(OpenChoicesAnim);
        StartSearch = true;
        StartCoroutine(StartSearching());
        StartCoroutine(SetChoicesSys());
    }

    public void CallEffObj()
    {
        SetOneChoice = true;
        StartAnim(OpenChoicesAnim);
        StartCoroutine(StartSearching());
        StartCoroutine(CallOneChoice());
    }

    private IEnumerator CallOneChoice()
    {
        yield return new WaitUntil(() => !SetOneChoice);
        PauseGame(true);

        yield return new WaitUntil(() => NextRew);

        NextRew = false;
        StartAnim(CloseChoicesAnim);
        PauseGame(false);
    }

    private IEnumerator StartSearching()
    {
        for(float i = 0; i < 2; i+= .1f)
        {
            SetChoices();
            yield return new WaitForSecondsRealtime(.1f);
        }
    }

    public bool StartSearch;
    private void SetChoices()
    {
        if (StartSearch)
        {
            if (Datas.Count > 0)
            {
                for (int i = 0; i < Datas.Count; i++)
                    if (Datas[i] == null)
                        Datas[i] = new EffectData();

                bool StopSearch = true;
                for (int i = 0; i < Datas.Count; i++)
                {
                    if (!Datas[i].IsAdd)
                    {
                        Datas[i] = SetDataEffects(ChoicesButt[i]);
                        StopSearch = false;
                        break;
                    }
                }
                if (StopSearch)
                {
                    StartSearch = false;
                    DismisChoicesButt.gameObject.SetActive(true);
                    DismisChoicesButt.onClick.RemoveAllListeners();
                    DismisChoicesButt.onClick.AddListener(() => NextRew = true);

                    OpenChoiceButt(Datas[0]);
                    ButtDatas[0].ButtData.Select();
                }
            }
            else
            {
                for (int i = 0; i < MaxEffSpots; i++)
                    Datas.Add(new EffectData());

                for(int i = 0; i < MaxEffSpots; i++)
                {
                    ChoicesButt[i].gameObject.SetActive(true);
                }
                for (int i = MaxEffSpots; i < ChoicesButt.Length; i++)
                {
                    ChoicesButt[i].gameObject.SetActive(false);
                }
            }
        }

        if (SetOneChoice)
        {
            if (OneData == null)
                OneData = new EffectData();
            if (!OneData.IsAdd)
            {
                OneData = SetDataEffects(OneChoiceData);
            }
            else
            {
                DismisChoicesButt.gameObject.SetActive(false);
                SetOneChoice = false;
            }
        }
    }

    private List<int> RandomPos(int MaxCount)
    {
        HashSet<int> Num = new HashSet<int>();
        System.Random Ran = new System.Random();

        while(Num.Count  < MaxCount)
        {
            Num.Add(Ran.Next(0, MaxCount));
        }
        return new List<int>(Num);
    }

    [System.Serializable]
    public class EffectData
    {
        public string Effname;
        public ItemType effType;

        public InGameItemsDataMan.InGameItems TomeData;
        public int TomeLvl;

        public float EffVal;
        public bool IsAdd;
    }

    private EffectData SetDataEffects(Button ChoiceButt)
    {
        EffectData Data = new EffectData();
        float RandomType = (int)Mathf.Ceil(Random.Range(0, 2));
        bool IsAdd = false;
        if (RandomType == 0)
        {
            //ItemsSec
            int ItemNum = (int)Mathf.Ceil(Random.Range(0, DataMan.InGameItemsData.Length - 1));

            if (ItemsMan.IsCanAddItem(DataMan.InGameItemsData[ItemNum]) && 
                !CheckForTakenItem(DataMan.InGameItemsData[ItemNum].ItemName))
            {
                Data.Effname = DataMan.InGameItemsData[ItemNum].ItemName;
                Data.effType = ItemType.SpeEffItem; 
                Data.EffVal++;
                IsAdd = true;
            }
        }
        if (RandomType == 1)
        {
            int TomeType = (int)Mathf.Ceil(Random.Range(0, DataMan.tomesData.Length - 1));

            //Adding New Tome Data If The Tome Count Is Less Than Max 4
            if (TomesData.Count <= 4 && !CheckForTakenItem(DataMan.tomesData[TomeType].ItemName) && 
                !CheckForMaxTomeLvl(DataMan.tomesData[TomeType].ItemName))
            {
                Data.Effname = DataMan.tomesData[TomeType].ItemName;
                Data.effType = ItemType.TomeEff;
                Data.TomeData = DataMan.tomesData[TomeType];
                Data.TomeLvl++;
                IsAdd = true;
            }
        }
        if (IsAdd)
            AddButtEvent(ChoiceButt, Data);
        else Data = null;

        return Data;
    }
    
    private bool CheckForTakenItem(string ItemName)
    {
        bool IsTaken = false;
        for (int i= 0; i < Datas.Count; i++)
        {
            if (ItemName == Datas[i].Effname)
            {
                IsTaken = true;
            }
        }
        return IsTaken;
    }

    private bool CheckForMaxTomeLvl(string TomeName)
    {
        bool MaxLvl = false;

        if(TomesData.Count > 0)
        {
            for (int i = 0; i < TomesData.Count; i++)
            {
                if (TomesData[i].tomeData.ItemName == TomeName)
                {
                    if (TomesData[i].tomeData.MaxTomeLvl <= TomesData[i].TomeLvl)
                    {
                        MaxLvl = true;
                    }
                }
            }
        }
        return MaxLvl;
    }

    private void AddButtEvent(Button Butt, EffectData Data)
    {
        Butt.onClick.RemoveAllListeners();
        Butt.onClick.AddListener(() => OpenChoiceButt(Data));

        Data.IsAdd = true;

        ChoicesButtData NewData = new ChoicesButtData();

        for (int i = 0; i < ButtDatas.Count; i++)
            if (ButtDatas[i].ButtData == Butt)
                NewData = ButtDatas[i];

        if(Data.effType == ItemType.TomeEff)
        {
            for (int i = 0; i < DataMan.tomesData.Length; i++)
            {
                if (Data.Effname == DataMan.tomesData[i].ItemName)
                {
                    NewData.ButtImg.sprite = DataMan.tomesData[i].Itemimg;

                    TranslatingText(NewData.Text0, "_" + DataMan.tomesData[i].ItemName);
                    TranslatingText(NewData.Text1, DataMan.tomesData[i].ItemName + ".desc");
                    TranslatingText(NewData.Text2, "<_LVL>" + Data.TomeLvl);
                }
            }
        }
        else if (Data.effType == ItemType.SpeEffItem)
        {
            for (int i = 0; i < DataMan.InGameItemsData.Length; i++)
            {
                if (Data.Effname == DataMan.InGameItemsData[i].ItemName)
                {
                    NewData.ButtImg.sprite = DataMan.InGameItemsData[i].Itemimg;

                    TranslatingText(NewData.Text0, "_" + DataMan.InGameItemsData[i].ItemName);
                    TranslatingText(NewData.Text1, DataMan.InGameItemsData[i].ItemName + ".desc");
                    TranslatingText(NewData.Text2, "X " + Data.EffVal.ToString());
                }
            }
        }
    }

    private void TranslatingText(TranslatorText Text, string Key)
    {
        Text.ReadTextFile(null, Key);
    }

    private void OpenChoiceButt(EffectData Data)
    {
        SetChoiceButt.gameObject.SetActive(true);
        SetChoiceButt.onClick.RemoveAllListeners();
        SetChoiceButt.onClick.AddListener(() => InitializeEffect(Data));
    }

    private void InitializeEffect(EffectData effData)
    {
        if(effData.effType == ItemType.SpeEffItem)
        {
            ItemsMan.AddItem(effData.Effname);
        }
        else if(effData.effType == ItemType.TomeEff)
        {
            bool CantAdd = false;
            if(TomesData.Count > 0)
            {
                for (int Num = 0; Num < TomesData.Count; Num++)
                {
                    if (TomesData[Num].tomeData == effData.TomeData)
                    {
                        TomesData[Num].TomeLvl++;
                        CantAdd = true;
                        break;
                    }
                }
            }
            if (!CantAdd)
            {
                TomeData tomeData = new TomeData();
                tomeData.tomeData = effData.TomeData;
                TomesData.Add(tomeData);
            }

            for (int i = 0; i < TomesTexts.Length; i++)
            {
                for(int Num = 0; Num < effData.TomeData.TomeEffDatas.Length; Num++)
                {
                    if (effData.TomeData.TomeEffDatas[Num].TomeName == TomesTexts[i].TomeEffName)
                    {
                        TomesTexts[i].Value += effData.TomeData.TomeEffDatas[Num].AddValPor;
                    }
                }
                TomesTexts[i].ValText.text = TomesTexts[i].Value.ToString() + "%";
            }

            for(int Num = 0; Num < TomesData.Count; Num++)
            {
                TomesImgs[Num].gameObject.SetActive(true);
                TomesLvl[Num].ReadTextFile(null, "<_LVL> <" 
                    + TomesData[Num].TomeLvl + "< / > <" + TomesData[Num].tomeData.MaxTomeLvl.ToString() + ">");
                TomesImgs[Num].GetComponentInChildren<Image>().sprite = TomesData[Num].tomeData.Itemimg;
            }
            for (int RestTomes = TomesData.Count; RestTomes < TomesImgs.Length; RestTomes++)
            {
                TomesImgs[RestTomes].gameObject.SetActive(false);
            }
            CallTomeEffect(effData.TomeData);
        }

        NextRew = true;
    }

    private void CallTomeEffect(InGameItemsDataMan.InGameItems TomeEffData)
    {
        bool CantDoEff = false;
        for (int i = 0; i < TomeEffData.TomeEffDatas.Length; i++)
        {
            if (TomeEffData.TomeEffDatas[i].TomeName == TomeTypeName.SpawnRate)
            {
                SpawnMan.AddSpawnRateEff(TomeEffData.EffVal);
                CantDoEff = true;
            }
            else if (TomeEffData.TomeEffDatas[i].TomeName == TomeTypeName.AddCharaLvl)
            {
                PlaMan.AddCharaLvl();
                CantDoEff = true;
            }
            else if (TomeEffData.TomeEffDatas[i].TomeName == TomeTypeName.AddEffSpot)
            {
                MaxEffSpots++;
                CantDoEff = true;
            }
        }
        if (!CantDoEff)
            CallItemXTomeEff(TomeEffData.ItemName);
    }


    //===========================Chest Quests Manager===================

    public InGameMiss ChestQuest;
    bool NextChestQuestSearch;

    bool IsTeleportToNextStage;
    public void TeleportToNextStage()
    {
        TeleportToNextStageText.gameObject.SetActive(true);
        TeleBlackScr.SetActive(true);

        MC = PlayerMan.GetMC();
        MCHp.StopScrSys(true);
        MCMov.CantMove(true, true);
        DontDestroyOnLoad(MC);
        DontDestroyOnLoad(this);

        StageLvlNum++;
        IsTeleportToNextStage = true;
    }

    private void TeleportManger()
    {
        int Val = (int)Mathf.Floor(Random.Range(0, 3));
        string LvlName = "Survive Level" + Val;

        if (SceneManager.GetActiveScene() != SceneManager.GetSceneByName(LvlName))
        {
            IsTeleportToNextStage = false;
            StartCoroutine(StartTeleporting(LvlName));
        }
    }

    private IEnumerator StartTeleporting(string LvlName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(LvlName);
        Time.timeScale = 1;

        while (!operation.isDone)
        {
            LvFinStarsCou[] Mans = FindObjectsOfType<LvFinStarsCou>();
            for (int i = 0; i < Mans.Length; i++)
                if (Mans[i] != this)
                    Mans[i].SetSurvLvlData(CurrentExp, GlobalLevel, TomesData, Kills);

            MCHp.StopScrSys(false);
            MCMov.CantMove(false, false);

           // PlayerManager.instance.SetMainObj(MC, MC.transform);
            Destroy(this);
            yield return null;
        }
    }

    public void SetSurvLvlData(int currentExp, int globaleLvl, List<TomeData> Tomes, int kills)
    {
        CurrentExp = currentExp;
        GlobalLevel = globaleLvl;
        TomesData = Tomes;
        Kills = kills;
    }

    // cache pour réduire les recherches et les mises à jour UI inutiles
    private GameObject _cachedPlayer;
    private PlayerManager.ObjectData _cachedPlayerData;
    private int _prevChestSec = -1;
    private int _prevNextDropSec = -1;
    private int _prevTeleportSec = -1;
    private float _prevWaveNextCount = -1f;
    private int _prevEnemiesKilled = -1;
    private int _prevWaveNum = -1;

    private string FormatTimeText(float seconds)
    {
        // retourne un texte succinct sans allocations inutiles répétées (appelé seulement quand nécessaire)
        int min = (int)Mathf.Floor(seconds / 60f);
        float secF = seconds - (min * 60);
        if (min >= 1)
        {
            int sec = Mathf.FloorToInt(secF);
            return min.ToString() + "m " + sec.ToString() + "s";
        }
        else
        {
            return secF.ToString("F0") + "s";
        }
    }
}

public class SurviveObjSys : MonoBehaviour
{
    bool StartEff;
    public float Por, Timing;
    Type _type;
    Slider PorSlider;
    PauseLvlMan PauseMan;
    InGameEffObjSys ObjSys;
    LvFinStarsCou StarsMan;
    PlayerManager PlaMan;

    public enum Type
    {
        Shrine, TeleportObj, EffObj
    }

    public void SetData(float Time, Type type)
    {
        _type = type;
        Timing = Time;
        ObjSys = GetComponent<InGameEffObjSys>();
        StarsMan = FindObjectOfType<LvFinStarsCou>();
        PlaMan = FindObjectOfType<PlayerManager>();
        PauseMan = FindObjectOfType<PauseLvlMan>();

        for(int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(true);
        }

        if (type == Type.EffObj)
            StartEff = true;
        else
        {
            Canvas Canva = GetComponentInChildren<Canvas>();
            if (Canva != null)
            {
                GameObject Obj = Canva.gameObject;
                PorSlider = Obj.GetComponentInChildren<Slider>();

                if(PorSlider != null)
                {
                    PorSlider.value = 0;
                    PorSlider.maxValue = Timing;
                }
            }
        }
        if (_type == Type.EffObj)
        {
            EffObjEvent.AddListener( () => StarsMan.CallEffObj() );
            EffObjEvent.AddListener(() => ObjSys.DestroyObj());
            EffObjEvent.AddListener(() => StarsMan.ObjsDestroyed(_type));
        }
    }

    UnityEvent EffObjEvent = new UnityEvent();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!StartEff)
        {
            if (collision.gameObject == PlaMan.GetMC())
            {
                OnRange = true;
            }
        }
        else
        {
            if(_type == Type.TeleportObj)
            {
                //Event.AddListener(Scr.TeleportToNextStage);
               // PauseMan.ActionButtSet(Event, "_Teleport", "Teleport", false, collision.gameObject, false, null);
            }
            else if (_type == Type.Shrine)
            {
                StarsMan.CallShrineEff();
                StarsMan.ObjsDestroyed(Type.Shrine);
                ObjSys.DestroyObj();
            }
            else if (_type == Type.EffObj)
                PauseMan.ActionButtSet(EffObjEvent, "_Call effect", "Call effect", false, collision.gameObject, false, null);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == PlaMan.GetMC())
        {
            OnRange = false;
            if (StartEff)
            {
                if (_type == Type.TeleportObj)
                    PauseMan.ActionButtClose("Teleport", collision.gameObject);
                else if (_type == Type.EffObj)
                    PauseMan.ActionButtClose("Call effect", collision.gameObject);
            }
        }
    }

    bool OnRange;
    private void Update()
    {
        if (OnRange)
        {
            if (!StartEff)
            {
                if (PorSlider != null)
                {
                    PorSlider.gameObject.SetActive(true);
                    Por += Time.deltaTime;
                    PorSlider.value = Por;
                    PorSlider.maxValue = Timing;

                    if (Por >= Timing)
                    {
                        StartEff = true;
                        return;
                    }
                }
            }
        }
    }
}
