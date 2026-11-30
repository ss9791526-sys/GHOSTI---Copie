using Pathfinding;
using SpawnEneSys;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Xml.Linq;
using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using static EnemuAttData;
using static HealthBar;
using static InGameMiss;

public class PlayerManager : MonoBehaviour
{
    private GameObject MainPlayer, MainCamera;
    private PlayerData MainCharaData;  // For Kill and dam Quest Progress
    public bool StopGameBool;
    public int CharaLvl = 1;

    [SerializeField] private LevelData levelData;
    [SerializeField] GameObject LvlGrid;
    [SerializeField] private ActLvlsHolderScrObj ActData;
    [SerializeField] private CharactersDataHolder charactersDatas;
    [SerializeField] InGameItemsDataMan ItemsMan;
    [SerializeField] private EnemiesDataHolder EnemiesHolder;
    [SerializeField] private Transform StartPosition, CamStartPos;
    [SerializeField] private AudioClip BackGroundSFX, OnAttBackGSFX;
    [SerializeField] Vector2 LevelGraphSize;
    [SerializeField] private LayerMask ObstLayer, GrassLayer;
    [SerializeField]
    private float StartLvlDel;


   [Header("Start CutScn")]
    [SerializeField] PlayableDirector StartCutScn;

    [Header("Necc Scripts")]
    private AnotherChancePanelAnim AnothChanAnim;
    private PauseLvlMan PauseMan;
    private LvlCamManager CamMan;
    private LevelCounter LvlItemsMan;
    private DailyQuestSys InGameMissionMan;

    [Header("Normal X Mission Level Only X Boss Type")]
    private FinishingScreenAnimation FinishScrMan;
    private InGameMissionsMan MissMan;
    // Call Finish Lvl Dialogues Here

    [Header("Only Normal Level")]
    [SerializeField] EnemyHealth[] EnemiesXObjectsInGameHold;
     [SerializeField] GameObject[] InGameEffObjs;
    [SerializeField] private Transform FinishLvlPos;
    [Space]
    [SerializeField] private List<GameObject> LvlChestRewsHolder = new List<GameObject>();
    [SerializeField] private List<GameObject> LvlInGameQuestsHold = new List<GameObject>(), StarsHold = new List<GameObject>();


    [Header("Only For Mission Level")]
    [SerializeField] private InGameMiss[] MissionData;
    [SerializeField] LevelData[] AbyssLvlsData;

    [Header("Only For Boss Level")]
    [SerializeField] private InGameMiss[] BossesData;

    [Header("Only For Domain Level")]
    [SerializeField] private InGameMiss[] DomainLvlsData;

    private Transform CheckPoi;

   // [Header("Only Boss Level")]
   // [SerializeField] private InGameDungeonsMan.LvlTypeData BossData;

    [Header("Only For Survive Lvl Type")]
    [SerializeField] private SpawnEnemiesSystem EnemiesSpawnData;
    [SerializeField] LvFinStarsCou.SurvLvlData lvlData;

    [Header("For Terminator Lvl Type")]
    [SerializeField] SpawnEnemiesSystem TerSpawnData;
    [SerializeField] Transform[] DropItemsPos;

    [Header("Cut Scn Section")]
    [SerializeField] private bool IsStartCutScn;
    [SerializeField] private DialoguesManager.DialogueInfos StartLvlCutScn;
    [SerializeField] private bool IsFinCutScn;
    [SerializeField] private DialoguesManager.DialogueInfos FinLvlCutScn;

    [Header("Player On att Sec")]
    public List<GameObject> EnemiesOnAtt;
    public int EnemiesKilled;

    [Header("Cam Data")]
    private float NorCamSize;
    //For Idle Effect Cam Val
    public float IdleRate;

    public void Pass()
    {
        // For In Game Missions Sys
        if (levelData.Leveltype == LevelData.LevelType.BossLevel || levelData.Leveltype == LevelData.LevelType.NormalLevel ||
            levelData.Leveltype == LevelData.LevelType.MissionTypeLevel)
        {
            LevelData.LevelType Type = LevelData.LevelType.NormalLevel;

            if (levelData.Leveltype == LevelData.LevelType.NormalLevel || levelData.Leveltype == LevelData.LevelType.BossLevel)
                Type = LevelData.LevelType.NormalLevel;
            else
                Type = LevelData.LevelType.MissionTypeLevel;

            if (levelData.levelNum >= DailyQuestSys.instance.PrefLvlNum(ActData, Type, false))
            {
                DailyQuestSys.instance.PrefLvlNum(ActData, Type, true);
                InGameMissionMan.ReachLvlManager(Type, ActData);
            }
            else
            {
                if (levelData.Leveltype == LevelData.LevelType.BossLevel)
                {
                    //int BossLvlKey = PlayerPrefs.GetInt(levelData.Leveltype.ToString() + levelData.BossLvlData.LvlDataName);
                   // PlayerPrefs.SetInt(levelData.Leveltype.ToString() + levelData.BossLvlData.LvlDataName, BossLvlKey + 1);
                }
            }

            if (levelData.Leveltype == LevelData.LevelType.BossLevel)
            {
                InGameMissionMan.KillBoss(levelData);
                LvFinStarsCou.instance.SetExplorationObj(this.gameObject, true);
            }
        }
        else if (levelData.Leveltype == LevelData.LevelType.DomainLvlType)
        {
            DailyQuestSys.instance.PrefDomainLvlTypeNum(levelData.domainData.LvlDataName, true);
        }

            bool StartFinScriptFon = true;
        if (IsFinCutScn)
        {
            if (levelData.levelNum >= DailyQuestSys.instance.PrefLvlNum(ActData, levelData.Leveltype, false))
            {
                UnityEvent StartCutScnEvent = new UnityEvent();
                StartCutScnEvent.AddListener(IsFinishingLvl);
                DialoguesManager.instance.SetDialogue(FinLvlCutScn, null, StartCutScnEvent);
                StartFinScriptFon = false;
            }
        }

        if (StartFinScriptFon)
        {
            IsFinishingLvl();
        }
        InGameMissionMan.FinishLvlQuestManager(levelData.Leveltype);

    }

    private void IsFinishingLvl()
    {
        if (levelData.Leveltype == LevelData.LevelType.TutoLvlType)
        {
            DailyQuestSys.instance.PrefTutoLvlKey(true);
            LevelCounter.instance.GoToMainMenu();
        }
        else
        {
            LevelFinished();
            AnothChanAnim.LevelFinished();
            if (levelData.Leveltype != LevelData.LevelType.TerminatorLevel)
            {
                if (levelData.Leveltype == LevelData.LevelType.NormalLevel)
                {
                    IsTalkingPause(true);
                    GetPoolObjectInGameData(MainPlayer).Hp.FinishLvl();       // To Initialize The Fin Lvl Dialogue
                }
                else
                {
                    PauseMan.PauseSys(true, true);
                }
            }
        }
    }

    public void LevelFinished()
    {
        FinishScrMan.FinishLvl(EnemiesKilled, false);
    }

    //For In Lvl Dialogue System
    public bool GetLvlLockBool()
    {
        bool LvlLocked = false;
        if (levelData.levelNum > PlayerPrefs.GetInt(levelData.Leveltype.ToString()))
            LvlLocked = true;
        return LvlLocked;
    }

    //================= Check Point System ============

    public void SetCheckPoint(Transform CheckPoint)
    {
        CheckPoi = CheckPoint;
    }

    public void CheckPointsDam(GameObject Target)                    // Called if the Player Is Damaged By Spikes or Air Death Situation
    {
        StartCoroutine(CheckPointDam(Target, CheckPoi));
    }

    private IEnumerator CheckPointDam(GameObject Target, Transform CheckPoi)
    {
        ObjectData ObjData = GetPoolObjectInGameData(Target);

        if(ObjData != null)
        {
            if(ObjData.Mov != null)
                ObjData.Mov.CantMove(true, true);
            if(ObjData.Hp != null)
                ObjData.Hp.StopScrSys(true);
        }

        yield return new WaitForSeconds(.6f);
        if (Target == MainPlayer)
        {
          //  LvlAudioManagement.instance.DoSlowMotion(1, MainPlayer);
            LvlItemsMan.BlinkPanelEff();
            PauseMan.TransToPoseff(CheckPoi.position, Target);

            //If The Player Has Started a Challenge and hit a spike The Challenge Will be Failed
            MissMan.ChallengeFailed();
        }
      //  ObjData.Hp.TakeDamage(0, Target.transform.position, Color.white, 0, .05f, EffRateType.PerPor);
        ObjData.Hp.StopScrSys(false);
        ObjData.Mov.CantMove(false, false);
    }

    public void SetRoomEnterColl(Collider2D Coll)
    {
        Coll.transform.parent = this.transform;
    }

    public void SetRoomData(RoomCamSwitch Room)
    {
        Room.PlayerInRoom();
        if (roomData != null)
        {
            if (roomData != Room)
            {
                LvlItemsMan.BlinkPanelEff();
                roomData.DisableRoom();
                MissMan.MissOutOfRoomDet();
            }
        }
        else
            LvlItemsMan.BlinkPanelEff();

        roomData = Room;
    }

    public RoomCamSwitch roomData;
    public RoomCamSwitch GetRoomData()
    {
        return roomData;
    }

    public static PlayerManager instance;
    private void Awake()
    {
        AnothChanAnim = FindObjectOfType<AnotherChancePanelAnim>();
        PauseMan = FindObjectOfType<PauseLvlMan>();
        CamMan = FindObjectOfType<LvlCamManager>();
        LvlItemsMan = FindObjectOfType<LevelCounter>();
        InGameMissionMan = FindObjectOfType<DailyQuestSys>();
        FinishScrMan = FindObjectOfType<FinishingScreenAnimation>();
        MissMan = FindObjectOfType<InGameMissionsMan>();

        instance = this;

       if(LvlGrid != null)
       {
            GameObject LvlGridObj = Instantiate(LvlGrid, transform.position, Quaternion.identity);
            LvlGridObj.transform.position = Vector2.zero;
       }

        EnemiesHold = new GameObject("EnemiesData Hold");
        VFXHold = new GameObject("VFX Hold");
        SFXHold = new GameObject("SFX Hold");
        AttacksHold = new GameObject("InGameAttacks Hold");
        PlayerXGadgXNpcHold = new GameObject("PlayersXGadg Hold");
        TextsHold = new GameObject("Texts Hold");
        InGameObjHold = new GameObject("InGameObjects Hold");
        OthersObjTypeHold = new GameObject("OthersObjType Hold");

        LvFinStarsCou StarsMan = FindObjectOfType<LvFinStarsCou>();
        StarsMan.InitializeScr(levelData, ActData, DropItemsPos, lvlData);

        for (int i = 0; i < ItemsMan.inGameSFX.Length; i++)
            if(ItemsMan.inGameSFX[i].InterEff != null) 
                 AddPoolObject(ItemsMan.inGameSFX[i].SFXType.ToString(), ItemsMan.inGameSFX[i].InterEff.gameObject, 30, true);

        PlayerData MCData = null;
        string CharaKey = "";
        if (levelData.Leveltype == LevelData.LevelType.MissionTypeLevel)
        {
            int MissLvlNum = FindObjectOfType<DailyQuestSys>().PrefLvlNum(ActData, LevelData.LevelType.MissionTypeLevel, false);
            levelData = AbyssLvlsData[MissLvlNum];
        }
        DailyQuestSys QuestsMan = FindObjectOfType<DailyQuestSys>();
        if (levelData.Leveltype != LevelData.LevelType.TestCharaRoom)
            CharaKey = QuestsMan.PrefSelPlayer();
        else
            CharaKey = QuestsMan.PrefSelDemoPlayer();

        for (int i = 0; i < charactersDatas.CharactersData.Length; i++)
        {
            if (CharaKey == charactersDatas.CharactersData[i].CharaData.ObjNameKey)
            {
                AddPoolObject(charactersDatas.CharactersData[i].CharaData.ObjNameKey, charactersDatas.CharactersData[i].CharaData.ObjData.gameObject, 5);
                MCData = charactersDatas.CharactersData[i];
                break;
            }
        }
        SetMainObj(MCData, StartPosition.transform, MCData);

        if (StarsHold.Count > 0)
            for (int i = 0; i < StarsHold.Count; i++)
                StarsHold[i].name = "Star" + i;
    }

    private void Start()
    {
        FindObjectOfType<LevelCounter>().ItemsUpBarAnim(false);
        AddPoolObject("EffText", PauseMan.GetEffText().gameObject, 30);
        AddPoolObject("SFX", null, 30, true, true);

        foreach (EnemyData Data in EnemiesHolder.EnemiesData)
            SetCharaPoolObject(Data.ObjData, 30, false);

        MainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        FindObjectOfType<FinishingScreenAnimation>().InitializeScr(ActData, levelData);
        FindObjectOfType<LvlCamManager>().SetLvlData(levelData);
        AudioSource CamSrc = MainCamera.GetComponent<AudioSource>();
        if (CamSrc == null)
        {
            MainCamera.AddComponent<AudioSource>();
        }

        LvlItemsMan.SetLvlType(levelData);
        AnotherChancePanelAnim AnothMan = FindObjectOfType<AnotherChancePanelAnim>();
        AnothMan.Initialize(levelData, StartPosition);

        if (LvlChestRewsHolder.Count > 0)
            for (int i = 0; i < LvlChestRewsHolder.Count; i++)
                if(LvlChestRewsHolder[i].GetComponent<RewChest>() != null) LvlChestRewsHolder[i].GetComponent<RewChest>().SetChestKey("Chest" + levelData.levelNum
                    + levelData.Leveltype + i);

        if (LvlInGameQuestsHold.Count > 0)
            for (int i = 0; i < LvlInGameQuestsHold.Count; i++)
                LvlInGameQuestsHold[i].GetComponent<InGameSmallMissSys>().SetKey("SmallQuest" + levelData.levelNum
                    + levelData.Leveltype + i);

        if (levelData.Leveltype == LevelData.LevelType.NormalLevel || levelData.Leveltype == LevelData.LevelType.TutoLvlType)
            FinishLvlPos.gameObject.AddComponent<FinishLvlPos>();
       
        if (InGameEffObjs.Length > 0)
            for (int i = 0; i < InGameEffObjs.Length; i++)
            {
                AddObjData(InGameEffObjs[i].gameObject, false, false, "");
                AddObjScrSys(InGameEffObjs[i].gameObject);
            }
        if(StartCutScn != null) StartCutScn.gameObject.SetActive(false);
        UnityEvent StartDel = new UnityEvent();

        bool IsStartWithDel = true;
        if (IsStartCutScn)
        {
           // bool StartCutScn = PlayerPrefs.GetInt("StartCutScn" + levelData.levelNum, 0) == 0 ? false : true;
            if (levelData.levelNum >= FindObjectOfType<DailyQuestSys>().PrefLvlNum(ActData, levelData.Leveltype, false))
            {
                DialoguesManager DiaMan = FindObjectOfType<DialoguesManager>();
                UnityEvent StartCutScnEvent = new UnityEvent();

                StartCutScnEvent.AddListener(InitializeScrp);
                //StartCutScnEvent.AddListener(() => PlayerPrefs.SetInt("StartCutScn" + levelData.levelNum, 1));

                StartDel.AddListener(() => DiaMan.SetDialogue(StartLvlCutScn, null, StartCutScnEvent));
                IsStartWithDel = false;
            }
        }
        else
        {
            if (StartCutScn != null)
                StartDel.AddListener(() => StartCutScn.gameObject.SetActive(true));
        }

        LevelCounter LvlMan = FindObjectOfType<LevelCounter>();
        StartDel.AddListener(() => PauseMan.InitializeScr(levelData, IsStartWithDel));
        LvlMan.StartDelSystem(StartDel);

        RespawnEffData.Initialize(this.gameObject, "RespawnEff", MainCharaData.CharaData);

        PauseMan.PauseSys(false, true);

        BackGroundSFX = levelData.LvlMusic;
        OnAttBackGSFX = levelData.OnAttLvlMusic;

        StartCoroutine(SpawnEneSys());

        // Dans Start(), remplacez les InvokeRepeating par ceci (remplace les lignes InvokeRepeating)
        _shortDelay = new WaitForSeconds(0.01f);
        _sweepDelay = new WaitForSeconds(3f);
        GrassDel = new WaitForSeconds(.5f);
        StartCoroutine(SearchForTargLoop());
        StartCoroutine(UpdPathLoop());
         StartCoroutine(GrassDetSysLoop());
    }

  public EnemySpawnData Data = new EnemySpawnData();
    IEnumerator SpawnEneSys()
    {
        yield return new WaitForSeconds(1);
        if (EnemiesXObjectsInGameHold.Length > 0)
        {
            GameObject EnemiesInGame = new GameObject("EnemiesInGame");
            EnemiesInGame.transform.parent = this.transform;
            EnemiesInGame.transform.localPosition = Vector2.zero;
            SpawnEnemiesSystem SpawnData = EnemiesInGame.AddComponent<SpawnEnemiesSystem>();
         
            foreach (EnemyHealth EneHp in EnemiesXObjectsInGameHold)
            {
                EnemySpawnDetail Detail = new EnemySpawnDetail();
                Detail.EnePos = EneHp.transform;
                Detail.enemyData = EneHp.GetEneData();
                Data.enemiesDetails.Add(Detail);
            }

            SpawnData.Wave.enemiesDetails.Add(Data);
            SpawnData.Wave.finishSpawnType = FinishSpawnType.SpawnInEneDeath;
            SpawnData.Wave.InDeathSpawnRate = 30f;
            SpawnData.InitializeScr(false, 0);
        }
    }

    
    private WaitForSeconds _shortDelay;
    private WaitForSeconds _sweepDelay;
    private Coroutine _searchCoroutine;
    private Coroutine _pathCoroutine;
    private Coroutine _grassCoroutine;

    public PlayerData SetChara(string CharaKey)
    {
        PlayerData Data = null;
        for (int i = 0; i < charactersDatas.CharactersData.Length; i++)
        {
            if (CharaKey == charactersDatas.CharactersData[i].CharaData.ObjNameKey)
            {
                Data = charactersDatas.CharactersData[i];
                break;
            }
        }
        return Data;
    }


    //=====================Cam Values System========================

    public void SetCamSett(float NorCamVal, float OnAttCamVal)
    {
        NorCamSize = NorCamVal;
        CamMan.SetCamData(NorCamVal, OnAttCamVal);
    }

    private bool OnIdle;
    public void PlayerOnIdleCamEff(bool IsIdle)
    {
        OnIdle = IsIdle;
    }

    private void CamManager()
    {
        if (!IsTalking)
        {
            if (EnemiesOnAtt.Count > 0)
            {
                if (!OnAtt)
                {
                    LvlAudioManagement.instance.PlayBackGMusic(true, OnAttBackGSFX);
                    CamMan.OnAttCam();
                    OnAtt = true;
                }
            }
            else
            {
                if (OnAtt)
                {
                    LvlAudioManagement.instance.PlayBackGMusic(false, OnAttBackGSFX);
                    CamMan.NorCamValSys();
                    OnAtt = false;
                }
            }

            //For ilde Zoom Eff
            if (OnIdle)
            {
                if (EnemiesOnAtt.Count <= 0)
                {
                    float CamSize = NorCamSize;
                    float MaxRate = CamSize * .7f;

                    IdleRate += Time.deltaTime / 10;
                    float Size = NorCamSize;
                    float CheckSize = Size - IdleRate;

                    if ( (NorCamSize - IdleRate) > MaxRate)
                    {
                        float CamSize0 = NorCamSize;
                        CamMan.CamZoomEff(CamSize0 - IdleRate);
                    }
                    else
                    {
                        CamMan.CamZoomEff(MaxRate);
                    }
                }
                else
                    OnIdle = false;
            }
            else
            {
                CamMan.CamZoomEff(NorCamSize);
                IdleRate = 0;
            }
        }
    }

    bool OnAtt;
    private void Update()
    {
        CamManager();

        if(IsAttData) AttDataMan();
    }

    public GameObject SetMainObj(PlayerData MC, Transform Pos, PlayerData Maindata = null)   // Called When The Obj is Transformed To another Obj
    {
        if (MainPlayer != null)
        {
            StopMainChara(true);
            StopCharaEff();
        }
        Vector2 Position = Vector2.zero;
        if(Pos != null)
            Position = Pos.transform.position;
        else
            Position = StartPosition.transform.position;

        if (levelData.Leveltype != LevelData.LevelType.SurviveType)
            CharaLvl = FindObjectOfType<DailyQuestSys>().PrefPlayerLvl(MC, false);

        MainPlayer = CallPoolObject(MC.CharaData.ObjNameKey, Position, Quaternion.identity);
        CamMan.InitializeScr(MainPlayer);

        if (Maindata != null)
            MainCharaData = Maindata;
        PauseMan.SetMC(MainPlayer, MainCharaData, CharaLvl);
        DialoguesManager DiaMan = FindObjectOfType<DialoguesManager>();
        DiaMan.SetMainPlayer(MainPlayer);

        return MainPlayer;
    }

    public GameObject GetMC()
    {
        return MainPlayer;
    }

    EnemuAttData RespawnEffData;
    public void SetRespawnEff(EnemuAttData RespawnEff)
    {
        RespawnEffData = RespawnEff;
    }


    public void RespawnChara()
    {   
        GetPoolObjectInGameData(MainPlayer).PlaAtt.CallAttack(RespawnEffData);
        SetMainObj(MainCharaData, CheckPoi);
        LevelCounter.instance.BlinkPanelEff();
    }

    public void InitializeScrp()
    {
        PauseMan.PauseSys(false, false);

        UnityEvent Event = new UnityEvent();
        Event.AddListener(Pass);
        if (levelData.Leveltype == LevelData.LevelType.BossLevel)
        {
            //Else The The Player Will Start a Spawn Sys With MultipleChoices Rewards Nad Levels
            if (levelData.levelNum <= PlayerPrefs.GetInt(levelData.Leveltype.ToString()))
            {
                //  int BossLvlKey = PlayerPrefs.GetInt(levelData.Leveltype.ToString() + levelData.BossLvlData.LvlDataName);
                //BossData.BossMan.StartSpawn(Event, false, levelData.BossLvlData.LvlDataName, true, levelData.BossLvlData.lvlsData[BossLvlKey].EnemiesLvl);
            }
            //If the The Boss Has been Not Killed the Spawn Will Start Auto
            else
            {
                //BossData.BossMan.StartSpawn(Event, false, levelData.BossLvlData.LvlDataName);
            }
        }
        else if (levelData.Leveltype == LevelData.LevelType.SurviveType)
        {
            EnemiesSpawnData.InitializeScr(false, 0, null);
        }
        else if (levelData.Leveltype == LevelData.LevelType.TerminatorLevel)
        {
            TerSpawnData.InitializeScr(false, 0, null);
        }
        else if (levelData.Leveltype == LevelData.LevelType.MissionTypeLevel)
        {
            int MissLvlNum = DailyQuestSys.instance.PrefLvlNum(ActData, LevelData.LevelType.MissionTypeLevel, false);
            MissionData[MissLvlNum].StartMiss(false, 0);
        }

        FindObjectOfType<LvlAudioManagement>().MusicPlaying(BackGroundSFX);
    }

    public void StartLvl()
    {
        if (levelData.Leveltype == LevelData.LevelType.DomainLvlType)
        {
            int DomLvlKey = DailyQuestSys.instance.PrefDomainLvlTypeNum(levelData.domainData.LvlDataName, false);
            DomainLvlsData[DomLvlKey].StartMiss(true, levelData.domainData.lvlsData[DomLvlKey].EnemiesLvl);
        }
        else if (levelData.Leveltype == LevelData.LevelType.BossLevel)
        {
            int BossLvlKey = DailyQuestSys.instance.PrefSelBossLvlType(levelData.BossData.LvlDataName, false);
            BossesData[BossLvlKey].StartMiss(true, levelData.BossData.lvlsData[BossLvlKey].EnemiesLvl);
        }
    }

    public void LevelFailed()
    {
        if (levelData.Leveltype != LevelData.LevelType.TestCharaRoom)
        {
            AnothChanAnim.LevelFinished();
            FinishScrMan.FinishLvl(EnemiesKilled, true);
        }
        else
        {
            LevelCounter.instance.GoToMainMenu();
        }
    }

    //===============Player Level Add Effect================

    public void AddCharaLvl()
    {
        CharaLvl++;
        PauseMan.SetMC(MainPlayer, MainCharaData, CharaLvl);
    }

    public PlayerData GetMCData()
    {
        return MainCharaData;
    }

    public int GetMCLvl()
    {
        return CharaLvl;
    }

    public LevelData GetLvlData()
    {
        return levelData;
    }

    //------------------Player On Attack section-----------------


    public void EnemyOnAtt(GameObject Enemy, GameObject Target)
    {
        bool InList = false;
        if (Target == MainPlayer)
        {
            foreach (GameObject Obj in EnemiesOnAtt)
            {
                if (Enemy == Obj)
                {
                    InList = true;
                    break;
                }
            }
        }
        else
            InList = true;

        if (!InList)
        {
            if(EnemiesOnAtt.Count <= 0)
            {
                DialoguesManager.instance.CharaSpeech(MainCharaData, DialoguesManager.SpeechType.FaceEnemy,
                    GetPoolObjectInGameData(MainPlayer).NpcContr);
            }
            EnemiesOnAtt.Add(Enemy);
        }
    }

    bool OnMiss;
    public void PlayerOnMiss(bool IsOnMiss)
    {
        OnMiss = IsOnMiss;
    }

    public void EnemyNotOnAtt(GameObject Enemy)
    {
        if (EnemiesOnAtt.Count > 0)
        {
            foreach(GameObject Obj in EnemiesOnAtt)
            {
                if (Enemy == Obj)
                {
                    EnemiesOnAtt.Remove(Enemy);
                    break;
                }
            }
        }
    }

    public void RespawnEne(float Rate, ObjsDataScrObj Data, Vector3 Pos)
    {
        StartCoroutine(StartRespawnEne(Rate, Data, Pos));
    }

    private IEnumerator StartRespawnEne(float Rate, ObjsDataScrObj Data, Vector3 Pos)
    {
        yield return new WaitForSeconds(Rate);
        CallPoolObject(Data.ObjNameKey, Pos, Quaternion.identity);
    }

    public void EnemyKilled(GameObject EnemyObj, EnemyData Data, PlayerData CharaData)                  // Called in Enemy Health Scr If He Died
    {
        if(CharaData != null)     // The Kill Has Made By a Player Not InGameEff
        {
            DailyQuestSys.instance.Kill(Data, CharaData, levelData.Leveltype);
            EnemiesKilled++;
            LvFinStarsCou.instance.SetKillNum(EnemiesKilled);
        }

        LvFinStarsCou.instance.SpawnEneKilledCheck(EnemyObj);
        MissMan.ObjectKilled(EnemyObj, Data);
    }

    public void PlayerModeCheck(UnityEvent Action, bool EnemiesCheck, bool OnMissCheck)               // Called if The Action Called need to be done in SAFE mode (Exp = Dailogues...
    {
        if (EnemiesCheck)
        {
            if (EnemiesOnAtt.Count > 0)
                LvlItemsMan.NoticeTextAction("_Kill all enemies first");
            else
            {
                if (OnMissCheck)
                {
                    if (OnMiss)
                        LvlItemsMan.NoticeTextAction("_Finish The current quest");
                    else
                        Action.Invoke();
                }
                else
                    Action.Invoke();
            }
        }
        else
        {
            if (OnMissCheck)
            {
                if (OnMiss)
                    LvlItemsMan.NoticeTextAction("_Finish The current quest");
                else
                    Action.Invoke();
            }
            else
                Action.Invoke();
        }
    }

    //--------------Pause X Resume Sys Section---------

    bool IsTalking;
    public void IsTalkingPause(bool Istalking)
    {
        //To Enable The Idle Zoom Cam Effect
        PauseMan.PauseSys(false, Istalking);
        StopCharaEff();
        IsTalking = Istalking;

        CamMan.NorCamValSys();
        OnAtt = Istalking;
        OnIdle = Istalking;
    }

    public void StopMainChara(bool IsStop)
    {
        if(MainPlayer != null)
        {
            ObjectData Data = GetPoolObjectInGameData(MainPlayer);
            Data.Mov.CantMove(IsStop, false);
            Data.PlaAtt.CantAttack(IsStop);
        }
    }


    private void StopCharaEff()
    {
        ObjectData Data = GetPoolObjectInGameData(MainPlayer);
        if (Data.Mov != null)
            Data.Mov.ResetInGameEff();
        if (Data.PlaAtt != null)
            Data.PlaAtt.InDiaPauseSys(true);

        Data.Hp.InDiaStopHealth();
    }

    //-----------------------------------Add PathFinding Graph System------------------

    public List<string> GraphObjs = new List<string>();
    public int AddGraph(float Diametre, string ObjName)
    {
        bool Addgraph = false;
        int GraphhNum = 0;

        if (GraphObjs.Count > 0)
        {
            bool MoveOn = true;
            for (int i = 0; i < GraphObjs.Count; i++)
            {
                if (GraphObjs[i] == ObjName)
                {
                    GraphhNum = i;
                    MoveOn = false;
                    break;
                }
            }
            //if The name Is not On The List The System Will Stop
            if (MoveOn)
                Addgraph = true;
        }
        else
            Addgraph = true;

        if (Addgraph)
        {
            AstarData data = AstarPath.active.data;

            GridGraph gg = data.AddGraph(typeof(GridGraph)) as GridGraph;
            gg.is2D = true;
            gg.name = ObjName;

            gg.SetDimensions((int)LevelGraphSize.x, (int)LevelGraphSize.y, 1);

            gg.collision.use2D = true;
            gg.collision.diameter = Diametre;
            gg.collision.mask = ObstLayer;
            gg.drawGizmos = false;
            AstarPath.active.Scan();

            GraphObjs.Add(ObjName);
            GraphhNum = GraphObjs.Count - 1;
        }
        return GraphhNum;
    }


    //===========================Pooling System======================

    private void SetCharaPoolObject(ObjsDataScrObj MainObjData, int PoolObjNum, bool IsCharaFonct = false)
    {
        //Main Player Pooling
        string ObjName = MainObjData.ObjNameKey;
        Queue<GameObject> Objs = AddPoolObject(ObjName, MainObjData.ObjData, PoolObjNum);

        for (int i = 0; i < Objs.Count; i++)
        {
            ObjectData Data = GetPoolObjectInGameData(Objs.ElementAt(i));
            Data.StarChallSys = Objs.ElementAt(i).AddComponent<StarGetSys>();
        }
    }

    public void AttDataSetKey(string DataName, EnemuAttData.AttackTypeDet attDataClass)
    {
        foreach(EnemuAttData.AttDataClass AttData in attDataClass.AttDatas)
        {
            string Key = DataName;
            int PoolObjNum = 30;

            if (AttData.attackType == EnemuAttData.AttackType.ShootAttack)
            {
                PoolObjNum = 100;
                AddPoolObject(DataName, AttData.bulletPrefab.gameObject, PoolObjNum);
            }
            else if (AttData.attackType == EnemuAttData.AttackType.ZoneEffect)
            {
                AddPoolObject(DataName, AttData.ZoneEffects.gameObject, PoolObjNum);
            }
            else if (AttData.attackType == EnemuAttData.AttackType.PhysicalDamage)
                AddPoolObjectSelfEffVers(AttData.PhyDamDetails.DamDet, DataName);
            else if (AttData.attackType == EnemuAttData.AttackType.DashingAttack)
                AddPoolObjectSelfEffVers(AttData.DashDet.InterEffDet, DataName);

            else if (AttData.attackType == EnemuAttData.AttackType.SelfEffectSys)
                AddPoolObjectSelfEffVers(AttData.EffSys, DataName);
            else
            {
                if (AttData.attackType == EnemuAttData.AttackType.BuildingEff)
                {
                    SetCharaPoolObject(AttData.BuildObj, 15, false);
                    Key = AttData.BuildObj.ObjNameKey;
                }
                else if (AttData.attackType == EnemuAttData.AttackType.TransformToObAtt)
                {
                    SetCharaPoolObject(AttData.TransObj, 15);
                    Key = AttData.TransObj.ObjNameKey;
                }
            }
            AttData.AttKeyData = Key;

            string EffName = DataName + "VFX";
            if (AttData.AttackEff != null)
                AddPoolObject(EffName, AttData.AttackEff.gameObject, PoolObjNum, true);

            string HitEffName = DataName + "HitVFX";
            if (AttData.HitEff != null)
                AddPoolObject(HitEffName, AttData.HitEff.gameObject, PoolObjNum, true);
        }
    }

    public void AddPoolObjectSelfEffVers(ZoneEffectsSys ZoneData, string EffKey, int PoolObjNum = 20)
    {
        InGameEffectData Data = ZoneData.GetData();
        Data.EffectNameKey = EffKey;
        if (Data.Effect != null)
        {
            AddPoolObject(EffKey, Data.Effect.gameObject, PoolObjNum);
        }

        for(int i = 0; i < Data.EffDet.Length; i++)
        {
            Data.EffDet[i].ZoneKey = EffKey + i;
            if (Data.EffDet[i].EffType == EffectSystem.ZoneEff)
                AddPoolObject(EffKey + i.ToString(), Data.EffDet[i].ZoneEffData.gameObject, PoolObjNum);
        }
    }

    GameObject VFXHold, SFXHold, AttacksHold, EnemiesHold, PlayerXGadgXNpcHold, TextsHold, InGameObjHold, OthersObjTypeHold;

    Dictionary<string, Queue<GameObject>> poolDict = new Dictionary<string, Queue<GameObject>>();
   public List<GameObject> PlayersInGame = new List<GameObject>(), EnemiesInGame = new List<GameObject>();
    List<InGameEffObjSys> InGameObjs = new List<InGameEffObjSys>();

    Dictionary<GameObject, Queue<GameObject>> InGameObjsData = new Dictionary<GameObject, Queue<GameObject>>();

    public Queue<GameObject> AddPoolObject(string tag, GameObject Prefab, int ObjPoolNum, bool IsSFXXVFXObj = false, bool IsSFXObj = false)
    {
        Queue<GameObject> ObjectPool = new Queue<GameObject>();

        if (!poolDict.ContainsKey(tag))
        {
            bool CanAdd = true;
            if (Prefab != null)
            {
                if (InGameObjsData.ContainsKey(Prefab))
                {
                    ObjectPool = InGameObjsData[Prefab];
                    CanAdd = false;
                }
            }

            if (CanAdd)
            {
                for (int i = 0; i < ObjPoolNum; i++)
                {
                    GameObject DataObj;
                    if (Prefab != null)
                        DataObj = Instantiate(Prefab);
                    else
                        DataObj = new GameObject(tag);

                    if (IsSFXXVFXObj)
                        DataObj.AddComponent<StartSpawnVFX>();
                    if (IsSFXObj)
                    {
                        AudioSource Src = DataObj.AddComponent<AudioSource>();
                        Src.spatialBlend = 1;
                        DataObj.GetComponent<StartSpawnVFX>().SetData(true);
                    }

                    ObjectPool.Enqueue(DataObj);

                    DataObj.SetActive(false);
                }
                if (Prefab != null)
                    InGameObjsData.Add(Prefab, ObjectPool);
                poolDict.Add(tag, AddObjectData(ObjectPool, tag, IsSFXObj));
            }
            else
            {
                poolDict.Add(tag, InGameObjsData[Prefab]);
            }
        }
        else ObjectPool = poolDict[tag];
        return ObjectPool;
    }

    private Queue<GameObject> AddObjectData(Queue<GameObject> objects, string ObjNameKey, bool IsSFXObj = false)
    {
      if(objects != null)
         if(objects.Count > 0)
            for(int i = 0; i < objects.Count; i++)
            {
               GameObject DataObj = objects.ElementAt(i);

               if(DataObj != null) AddObjData(DataObj, IsSFXObj, true, ObjNameKey);
  
            }

      return objects;
    }

    public void AddObjData(GameObject DataObj, bool IsSFXObj, bool AddObjParent = false, string ObjTag = "")
    {
        foreach (ObjectData ObjData in objectsData)
        {
            if (ObjData.ObjData == DataObj)
            {
                return;
            }
        }

        ObjectData Data = new ObjectData();
      if(DataObj != null)
      {
        if (DataObj.TryGetComponent<EnemyHealth>(out EnemyHealth EneHp))
        {
            if (AddObjParent)
                DataObj.transform.parent = EnemiesHold.transform;
            Data.EneHp = EneHp;

            // CircleCollider2D Cir = GrassDet.AddComponent<CircleCollider2D>();
            //  Cir.isTrigger = true;
            // Cir.radius = 10;
        }
        if (DataObj.TryGetComponent<EnemiesDetection>(out EnemiesDetection EneDet))
        {
            Data.EneDet = EneDet;
            if(AddObjParent)
                DataObj.transform.parent = EnemiesHold.transform;
        }
        if (DataObj.TryGetComponent<EnemyAttack>(out EnemyAttack EneAtt))
        {
            Data.EneAtt = EneAtt;
            if (AddObjParent)
                DataObj.transform.parent = EnemiesHold.transform;
        }
        if (DataObj.TryGetComponent<Animator>(out Animator Anim))
            Data.Anim = Anim;

        if (DataObj.TryGetComponent<EnemyFollow>(out EnemyFollow EneFoll))
        {
            Data.EneFoll = EneFoll;
            if (AddObjParent)
                DataObj.transform.parent = EnemiesHold.transform;
        }
         if (DataObj.TryGetComponent<Movements2D>(out Movements2D PlaMov))
        {
            Data.Mov = PlaMov;
            if (AddObjParent)
                DataObj.transform.parent = PlayerXGadgXNpcHold.transform;
        }
        if (DataObj.TryGetComponent<AttJoyStickSys>(out AttJoyStickSys joyData))
        {
            if (AddObjParent)
                DataObj.transform.parent = PlayerXGadgXNpcHold.transform;
            Data.JoyData = joyData;
        }
        if (DataObj.TryGetComponent<PlayerAttack>(out PlayerAttack PlaAtt))
        {
            Data.PlaAtt = PlaAtt;
            if (AddObjParent)
                DataObj.transform.parent = PlayerXGadgXNpcHold.transform;
        }
      
        if (DataObj.TryGetComponent<Health>(out Health Hp))
        {
            Data.Hp = Hp;
            GameObject GrassObj = new GameObject("Grass Dete");

            GrassObj.transform.position = DataObj.transform.position;
            GrassObj.transform.parent = DataObj.transform;

            // CircleCollider2D Cir = GrassDet.AddComponent<CircleCollider2D>();
            //  Cir.isTrigger = true;
            // Cir.radius = 10;

            GrassDetector Grass = GrassObj.AddComponent<GrassDetector>(); 
            Data.GrassDet = Grass;
          
            Grass.Initialize(GrassLayer, ObstLayer, 15);
            DataObj.transform.parent = PlayerXGadgXNpcHold.transform;
        }
        if (DataObj.TryGetComponent<GadgetsXNpcsBehav>(out GadgetsXNpcsBehav GadgObj))
        {
            Data.GadgData = GadgObj;
            if (AddObjParent)
                DataObj.transform.parent = PlayerXGadgXNpcHold.transform;
        }
        if (DataObj.TryGetComponent<InGameEffObjSys>(out InGameEffObjSys effData))
        {
            Data.EffData = effData;
        }

        if (DataObj.TryGetComponent<ParticleSystem>(out ParticleSystem EffSys))
        {
            Data.VFXData = EffSys;
            if (AddObjParent)
                DataObj.transform.parent = VFXHold.transform;
        }
        if (DataObj.TryGetComponent<EffValText>(out EffValText Text))
        {
            DataObj.transform.SetParent(TextsHold.transform);
            Data.TextData = Text;
        }
        if (DataObj.TryGetComponent<Projectile>(out Projectile Proj))
        {
            Data.Proj = Proj;
            if (AddObjParent)
                DataObj.transform.parent = AttacksHold.transform;
        }
        if (DataObj.TryGetComponent<ZoneEffectsSys>(out ZoneEffectsSys ZoneData))
        {
            Data.ZoneAttData = ZoneData;
            if (AddObjParent)
                DataObj.transform.parent = AttacksHold.transform;
        }

        if (DataObj.TryGetComponent<InGamePointerObjData>(out InGamePointerObjData PointerObj))
            Data.PointerData = PointerObj;

        if (DataObj.TryGetComponent<InGameEffObjSys>(out InGameEffObjSys EffObj))
        {
            if (AddObjParent)
                DataObj.transform.parent = InGameObjHold.transform;
            Data.InGameEffsys = EffObj;
        }
        if (DataObj.TryGetComponent<SpriteRenderer>(out SpriteRenderer Sprite))
            Data.ObjSprite = Sprite;
        if (DataObj.TryGetComponent<BoxCollider2D>(out BoxCollider2D BoxCol))
            Data.BoxCol = BoxCol;
        if (DataObj.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
            Data.rb = rb;
        if (DataObj.TryGetComponent<CircleCollider2D>(out CircleCollider2D CirCol))
            Data.CirCol = CirCol;
        if (DataObj.TryGetComponent<InGameMiss>(out InGameMiss MissData))
            Data.MissData = MissData;

        if (DataObj.TryGetComponent<NPCContr>(out NPCContr NpcContr))
            Data.NpcContr = NpcContr;

        if (IsSFXObj)
        {
            Data.AudSrc = DataObj.GetComponent<AudioSource>();
            DataObj.transform.parent = SFXHold.transform;
        }

        Data.ObjData = DataObj;
        if (EneHp == null && EneDet == null && EneAtt == null && EneFoll == null && PlaMov == null && PlaAtt == null &&
            Hp == null && EffSys == null && !IsSFXObj && Text == null && EffSys == null)
            if (AddObjParent)
                DataObj.transform.parent = OthersObjTypeHold.transform;

        objectsData.Add(Data);

        if (DataObj.TryGetComponent<EnemyHealth>(out EnemyHealth eneHp))
            eneHp.SetObjData();
        if (DataObj.TryGetComponent<EnemiesDetection>(out EnemiesDetection eneDet))
            eneDet.SetData();
        if (DataObj.TryGetComponent<EnemyAttack>(out EnemyAttack eneAtt))
            eneAtt.SetData();
        if (DataObj.TryGetComponent<EnemyFollow>(out EnemyFollow eneFoll))
            eneFoll.SetData();

        if (DataObj.TryGetComponent<Movements2D>(out Movements2D plaMov))
            if(plaMov != null) plaMov.SetObjData();
        if (DataObj.TryGetComponent<PlayerAttack>(out PlayerAttack plaAtt))
            plaAtt.SetObjData();
        if (DataObj.TryGetComponent<Health>(out Health hp))
            hp.SetData();
        if (DataObj.TryGetComponent<Projectile>(out Projectile proj))
            proj.SetData(ObjTag);
        if (DataObj.TryGetComponent<ZoneEffectsSys>(out ZoneEffectsSys zoneEff))
            zoneEff.SetScrData(ObjTag);
      }
    }

    List<GameObject> CalledObjects = new List<GameObject>();    //This List To Make The MissObjs Not Go ToParent and Scale.zero
    public GameObject CallPoolObject(string Tag, Vector2 Pos, Quaternion Rot, bool IsSFXObj = false, AudioClip Clip = null, 
        bool IsRepSFX = false, bool IsTextObj = false, int TextVal = 0, float TextScale = 0, Color TextCol = new Color(), 
        bool IsDamXAddEff = false)
    {
        if (!poolDict.ContainsKey(Tag))
            return null;
        else
        {
            GameObject ObjectToSpawn = null;
            if(poolDict[Tag] != null)
            {
                ObjectToSpawn = poolDict[Tag].Dequeue();

                if(ObjectToSpawn != null)
                {
                    ObjectToSpawn.transform.position = Pos;
                    ObjectToSpawn.transform.localRotation = Rot;
                    ObjectToSpawn.SetActive(true);

                    ObjectData ObjData = GetPoolObjectInGameData(ObjectToSpawn);
                    if (IsTextObj)
                    {
                        if (ObjData != null)
                            ObjData.TextData.SetTextVal(TextCol, TextVal, TextScale, IsDamXAddEff);
                    }
                    else if (IsSFXObj)
                    {
                        if(Clip != null)
                        {
                            if (ObjData != null)
                            {
                                AudioSource audioSource = ObjData.AudSrc;
                                if (IsRepSFX)
                                {
                                    audioSource.pitch = Random.Range(0.8f, 1.3f);
                                    audioSource.volume = Random.Range(.8f, 1.3f);
                                }
                                audioSource.mute = LvlAudioManagement.instance.GetMuteSFXbool();
                                audioSource.clip = Clip;
                                audioSource.outputAudioMixerGroup = LvlAudioManagement.instance.GetMixer(true);
                                audioSource.PlayOneShot(Clip);
                            }
                        }
                    }
                    AddObjScrSys(ObjectToSpawn);
                    CalledObjects.Add(ObjectToSpawn);

                    poolDict[Tag].Enqueue(ObjectToSpawn);
                }
            }

            return ObjectToSpawn;
        }
    }
List<GameObject> InGameObjectList = new List<GameObject>();
    public void AddObjScrSys(GameObject Object)
    {
        ObjectData ObjData = GetPoolObjectInGameData(Object);
bool CanAdd = true;
if(ObjData == null) CanAdd = false;
if(InGameObjectList.Count > 0) if(InGameObjectList.Contains(Object)) CanAdd = false;
if(CanAdd)
{
        if (ObjData.EneHp != null || ObjData.EneAtt != null || ObjData.EneFoll != null || ObjData.EneDet != null)
            EnemiesInGame.Add(Object);

        if (ObjData.EneDet != null)
        {
            EneDets.Add(ObjData.EneDet);
        }
        if (ObjData.EneFoll != null)
        {
            EneFolls.Add(ObjData.EneFoll);
        }
        if (ObjData.GrassDet != null) GrassDet.Add(ObjData.GrassDet);

        if (ObjData.InGameEffsys != null)
            InGameObjs.Add(ObjData.InGameEffsys);
        if (ObjData.Mov != null || ObjData.PlaAtt != null || ObjData.Hp != null)
            PlayersInGame.Add(Object);
        InGameObjectList.Add(Object);
}
    }

    public void AddObjectInGame(GameObject Object, bool AddXRem = false)
    {
        ObjectData ObjData = GetPoolObjectInGameData(Object);
        if(!AddXRem)
        {
            if (ObjData.EneHp != null || ObjData.EneAtt != null || ObjData.EneFoll != null || ObjData.EneDet != null)
                EnemiesInGame.Add(Object);
            if (ObjData.InGameEffsys != null)
                InGameObjs.Add(ObjData.InGameEffsys);
            if (ObjData.Mov != null || ObjData.PlaAtt != null || ObjData.Hp != null)
                PlayersInGame.Add(Object);
        }
        else
        {
            if (ObjData.EneHp != null || ObjData.EneAtt != null || ObjData.EneFoll != null || ObjData.EneDet != null)
                EnemiesInGame.Remove(Object);
            if (ObjData.InGameEffsys != null)
                InGameObjs.Remove(ObjData.InGameEffsys);
            if (ObjData.Mov != null || ObjData.PlaAtt != null || ObjData.Hp != null)
                PlayersInGame.Remove(Object);
        }
    }

    public void DisableObject(GameObject Obj, bool IsSFXObj)
    {
        ObjectData ObjData = GetPoolObjectInGameData(Obj);
        bool CanRem = true;
        if(ObjData != null)  CanRem = false;
        if(InGameObjectList.Count > 0) if(!InGameObjectList.Contains(Obj)) CanRem = false;
         else CanRem = false;
if(CanRem)
{
        if (ObjData.EneHp != null || ObjData.EneAtt != null || ObjData.EneFoll != null || ObjData.EneDet != null)
            EnemiesInGame.Remove(Obj);
        if (ObjData.InGameEffsys != null)
            InGameObjs.Remove(ObjData.InGameEffsys);
        if (ObjData.Mov != null || ObjData.PlaAtt != null || ObjData.Hp != null || ObjData.GadgData != null)
            PlayersInGame.Remove(Obj);

        if (ObjData.EneDet != null)
        {
            EneDets.Remove(ObjData.EneDet);
        }
        if (ObjData.EneFoll != null)
        {
            EneFolls.Remove(ObjData.EneFoll);
        }
       if (ObjData.GrassDet != null) GrassDet.Remove(ObjData.GrassDet);

        if (CalledObjects.Count > 0)
        {
            foreach (GameObject CallObj in CalledObjects)
            {
                if(CallObj == Obj)
                {
                   if (ObjData.EneHp != null) Obj.transform.parent = EnemiesHold.transform;
                   if (ObjData.EneDet != null) Obj.transform.parent = EnemiesHold.transform;
                    if (ObjData.EneAtt != null) Obj.transform.parent = EnemiesHold.transform;
                    if (ObjData.EneFoll != null) Obj.transform.parent = EnemiesHold.transform;

                    if (ObjData.TextData != null || ObjData.Proj != null || IsSFXObj)
                        Obj.transform.SetParent(OthersObjTypeHold.transform);

                    if (ObjData.Mov != null)
                        Obj.transform.parent = PlayerXGadgXNpcHold.transform;
                    if (ObjData.PlaAtt != null)
                        Obj.transform.parent = PlayerXGadgXNpcHold.transform;
                    if (ObjData.Hp != null)
                        Obj.transform.parent = PlayerXGadgXNpcHold.transform;
                    if (ObjData.GadgData != null)
                        Obj.transform.parent = PlayerXGadgXNpcHold.transform;

                    if (ObjData.VFXData != null)
                        Obj.transform.parent = VFXHold.transform;
                    if (ObjData.TextData != null)
                        Obj.transform.parent = TextsHold.transform;
                    if (ObjData.Proj != null)
                        Obj.transform.parent = AttacksHold.transform;

                    if (IsSFXObj)
                        Obj.transform.parent = SFXHold.transform;
                    CalledObjects.Remove(CallObj);

                    break;
                }

            }
        }
        InGameObjectList.Remove(Obj);
}
        Obj.SetActive(false);
    }

    public List<GameObject> GetPlayersInGame()
    {
        return PlayersInGame;
    }

    public List<GameObject> GetEnemiesInGame()
    {
        return EnemiesInGame;
    }

    public List<InGameEffObjSys> GetInGameObjs()
    {
        return InGameObjs;
    }

    public ObjectData GetPoolObjectInGameData(GameObject ObjData)
    {
        ObjectData Data = null;
        if(objectsData.Count > 0)
        {
            for (int i = 0; i < objectsData.Count; i++)
                if (objectsData[i].ObjData == ObjData)
                {
                    Data = objectsData[i];
                }
        }
        return Data;
    }

    //For Object With InGameComponents Such as (Health / Mov / PlayerAttack / EneMov...

    List<ObjectData> objectsData = new List<ObjectData>();
    [System.Serializable]
    public class ObjectData
    {
        public GameObject ObjData;
        public NPCContr NpcContr;

        public Health Hp;
        public Movements2D Mov;
        public PlayerAttack PlaAtt;
        public StarGetSys StarChallSys;

        public AttJoyStickSys JoyData;

        public EnemyHealth EneHp;
        public EnemiesDetection EneDet;
        public EnemyAttack EneAtt;
        public EnemyFollow EneFoll;

        public InGameEffObjSys EffData;

        public BoxCollider2D BoxCol;
        public CircleCollider2D CirCol;
        public Rigidbody2D rb;

        public GrassDetector GrassDet;

        //For SFX Obj Type
        public AudioSource AudSrc;

        //For Text Obj Type
        public EffValText TextData;

        public InGamePointerObjData PointerData;

        public InGameEffObjSys InGameEffsys;

        public GadgetsXNpcsBehav GadgData;

        public Projectile Proj;
        public ZoneEffectsSys ZoneAttData;

        public SpriteRenderer ObjSprite;

        public InGameMiss MissData;

        public ParticleSystem VFXData;

        public Animator Anim;
    }

    //===========================In Game Effect Sys=============================

    public void StartEff(ZoneEffectsSys data, int DamVal, GameObject MC, GameObject HitObj, Vector2 HitPos,
        PlayerData playerData = null, PlayerData MainObjData = null, PlayerAttack PlaAtt = null, float SpeAttval = 0)
    {
        InGameEffectData Data = data.GetData();
        Data.ObjKey = data.gameObject;

        //if the MC Is Player and The Hit Target Is Enemy The AttackDetTarget Will be Called
        if (playerData != null)
            if(GetPoolObjectInGameData(HitObj) != null)
                if(GetPoolObjectInGameData(HitObj).EneDet != null)
                    GetPoolObjectInGameData(HitObj).EneDet.SetAttack(PlaAtt.gameObject);

        Data.SpeAttVal = SpeAttval;
        Data.EffVal = DamVal;
        Data.playerData = MainObjData;
        Data.HitPos = HitPos;

        if(HitObj != null)
        {
            if (playerData != null)
            {
                if (Data.AttackType == EnemuAttData.AttackSys.NormalAttack)
                    Data.MaxBullNum = 1 / playerData.CharaInfo.attackInfodet.OnHitdet.BullNum;
                else if (Data.AttackType == EnemuAttData.AttackSys.SpecialAttack)
                    Data.MaxBullNum = 1 / playerData.CharaInfo.SpeAttDet.OnHitdet.BullNum;
            }

            if (data.GetData().IsKnockEff)
            {
                if(GetPoolObjectInGameData(HitObj) != null)
                {
                    if (GetPoolObjectInGameData(HitObj).Hp != null) GetPoolObjectInGameData(HitObj).Hp.KnockEffect(data.GetData().KnockData,
                        data.gameObject.transform);

                    if (GetPoolObjectInGameData(HitObj).EneHp != null) GetPoolObjectInGameData(HitObj).EneHp.KnockEffect(data.GetData().KnockData,
                        data.gameObject.transform);
                }
            }


            for (int i = 0; i < data.GetData().EffDet.Length; i++)
            {
                data.GetData().EffDet[i].MovToPosData.playerData = playerData;
                data.GetData().EffDet[i].MovToPosData.PlaAtt = PlaAtt;
                data.GetData().EffDet[i].MovToPosData.MC = MC;
                //  EffSys.GetData().EffDet[i].MovToPosData.MC = MC;
                //  EffSys.GetData().EffDet[i].MovToPosData.AttSys = AttSys;
            }

            Data.PlaMCAtt = PlaAtt;

            EffCheck(Data, HitObj);
        }
    }

    private void EffCheck(InGameEffectData Data, GameObject ObjData)
    {
        ObjectData DataObj = GetPoolObjectInGameData(ObjData);
        EnemyHealth Enemies = null;
        if (DataObj != null) Enemies = DataObj.EneHp;

        if (Enemies != null)
            if (Data.PlaMCAtt != null)
                Data.PlaMCAtt.TargetHit(Data.AttackType);

        PlayerEffectList(Data, Data.EffDet, ObjData);
    }


    private void TranXMovToEff(ReachMovToPosData MovData, InGameEffectData Data, Vector2 HitPos, GameObject hitObj,
        EffectData data, EffType DurType)
    {
        EffectData NewData = data;

        Vector2 Hitpos = Vector2.zero;
        GameObject mc = null;
        GameObject HitObj = null;
        MovData.effDurType = DurType;
        MovData.Data = data;

        bool IsEffByMC = false;
        if(MovData.effType == MovToPosType.MovToPos || MovData.effType == MovToPosType.TransfToPos)
        {
            Hitpos = HitPos;
            HitObj = hitObj;
            mc = MovData.MC;
        }
        else if (MovData.effType == MovToPosType.GetObjToPos|| MovData.effType == MovToPosType.GetObjTransfToPos)
        {
            Hitpos = MovData.MC.transform.position;
            HitObj = MovData.MC;
            mc = hitObj;
            IsEffByMC = true;
        }
        MovData.HitPos = Hitpos;
        data.MovData = MovData;

        if (GetPoolObjectInGameData(mc) != null)
        {
            ObjectData ObjData = GetPoolObjectInGameData(mc);

            Movements2D PlaMove = ObjData.Mov;
            EnemyFollow Enemy = ObjData.EneFoll;
            if (PlaMove != null)
            {
                if (MovData.effType == MovToPosType.MovToPos || MovData.effType == MovToPosType.GetObjToPos)
                    PlaMove.TransfEffMovType(Hitpos, MovData, HitObj, Data.EffVal, Data.EffectNameKey, IsEffByMC);
                else
                    PlaMove.TransfEffGhostType(Hitpos, MovData, HitObj, Data.EffVal, Data.EffectNameKey, IsEffByMC);
            }

            if (Enemy != null)
            {
                if (MovData.effType == MovToPosType.MovToPos || MovData.effType == MovToPosType.GetObjToPos)
                    Enemy.TransfEffMovType(Hitpos, MovData, HitObj, Data.EffVal, Data.EffectNameKey, IsEffByMC);
                else
                    Enemy.TransfEffGhostType(Hitpos, MovData, HitObj, Data.EffVal, Data.EffectNameKey, IsEffByMC);
            }
        }
    }

    private void PlayerEffectList(InGameEffectData Data, EffectsDetails[] EffDet,GameObject ObjTag)
    {
        GameObject Effect = CallPoolObject(Data.EffectNameKey, ObjTag.transform.position, ObjTag.transform.rotation);
        if(Effect != null)
        {
            Effect.transform.parent = ObjTag.transform;
            Effect.transform.localPosition = Vector3.zero;
        }

        if (EffDet.Length > 0 && EffDet != null)
        {
            for (int i = 0; i < EffDet.Length; i++)
            {
                EffectsDetails Effdet = EffDet[i];
                EffectData EffData = new EffectData();

                int effVal = 0;
                if (EffDet[i].valEffType == EffectsDetails.ValEffType.InGameEff)
                    effVal = Data.EffVal;
                else if (EffDet[i].valEffType == EffectsDetails.ValEffType.SetEffVal)
                    effVal = EffDet[i].BaseVal;
                EffData.EffVal = (int)effVal;

                EffData.effectType = Effdet.effSysType;
                EffData.IsTakeDamWithPerEff = Effdet.IsTakeDamWithPerEff;
                EffData.effectSystem = Effdet.EffType;
                EffData.EffMul = Effdet.EffMul;
                EffData.EffTime = Effdet.EffectDur;
                EffData.CloseEffObj = Data.ObjKey;
                EffData.EffCol = Data.EffCol;
                EffData.EffVFX = Effect;
                EffData.EffSys = Effdet.EffType;
                EffData.IsOneEffValEff = Data.IsOneTimeEffVal;
                EffData.ValType = Effdet.ValType;

                EffData.IsAddValEffType = Data.IsAddValEffType;
                EffData.IsNotShowEff = Data.IsNotShowEffData;
                EffData.EffHoldKey = Data.EffectNameKey;
                EffData.EffRate = Effdet.EffRate;
                EffData.PlaAttMC = Data.PlaMCAtt;
                EffData.IsCollEff = Data.IsColEff;
                EffData.IsDestObjEff = Effdet.IsKillObjEffData;
                EffData.DestObjEffData = Effdet.EffData;
                EffData.SpeAttVal = Data.SpeAttVal;


                if (!Data.IsEffWithStartDel)
                    EffData.RateCount = Effdet.EffRate;

                EffData.IsCantGetEff = Effdet.IsCantGetEff;
                EffData.IsCloseEffSys = Effdet.IsCloseEff;
                EffData.IsPauseEffSys = Effdet.IsPauseEffSys;

             //  if (MovToPos != null)
                //   Data.MovToPos = MovToPos.transform.position;

                HealthBar.EffectType effType = HealthBar.EffectType.EffPerTime;

                if (effType == EffectType.EffPerTime)
                {
                    string KeyName = effType.ToString() + "/" + Effdet.EffType.ToString() + "/" + Effdet.EffMul.ToString() + "/" + EffData.EffTime.ToString() + Time.time.ToString();
                    EffData.EffectObjKey = KeyName;
                }

                float TextScale = 0;
                if (Data.MaxBullNum <= 0)
                    TextScale = Effdet.EffMul;
                else
                    TextScale = 1 / Data.MaxBullNum;
                ObjectData ObjData = GetPoolObjectInGameData(ObjTag);

                if(ObjData != null)
                {
                    if (EffDet[i].EffTarget == EffectTarget.Player)
                    {
                        Health PlaHp = ObjData.Hp;
                        Movements2D PlaMov = ObjData.Mov;
                        PlayerAttack PlaAtt = ObjData.PlaAtt;

                        if (EffDet[i].effSysType == EffType.Onehit)
                        {
                            if (PlaHp != null)
                            {
                                if (EffDet[i].HitEffType == OneHitEffType.Healing)
                                {
                                    PlaHp.AddHpNor((int)effVal, Effdet.EffMul, Data.HitPos, Data.EffCol, TextScale, Effdet.ValType);
                                }
                                else if (EffDet[i].HitEffType == OneHitEffType.Damaging)
                                {
                                    EffData.effectType = EffType.EffPerSec;
                                    PlaHp.AddEff(EffData);
                                    //PlaHp.TakeDamage((int)effVal, Data.HitPos, Data.EffCol, TextScale, Effdet.EffMul, Effdet.ValType);
                                }
                                else if (EffDet[i].HitEffType == OneHitEffType.AddFreezeVal)
                                {
                                    PlaHp.FreezeEffSys(effVal, Effdet.ValType, Effdet.EffMul);
                                }
                            }
                        }
                        else
                        {
                            if (PlaHp != null)
                                PlaHp.AddEff(EffData);
                            if (PlaMov != null)
                                PlaMov.AddEff(EffData);
                            if (PlaAtt != null)
                                PlaAtt.AddEff(EffData);
                        }
                    }
                    else if (EffDet[i].EffTarget == EffectTarget.Enemy)
                    {
                        EnemyHealth EneHp = ObjData.EneHp;
                        EnemyFollow EneFol = ObjData.EneFoll;
                        EnemyAttack EneAtt = ObjData.EneAtt;

                        if (EffDet[i].effSysType == EffType.Onehit)
                        {
                            if (EneHp != null)
                            {
                                if (EffDet[i].HitEffType == OneHitEffType.Healing)
                                {
                                    EneHp.AddHp((int)effVal, Data.HitPos, Data.EffCol, Effdet.EffMul, Effdet.ValType, TextScale);
                                }
                                else if (EffDet[i].HitEffType == OneHitEffType.Damaging)
                                {
                                    EffData.effectType = EffType.EffPerSec;
                                    EneHp.AddEff(EffData);
                                   // EneHp.TakeDamage((int)effVal, Data.SpeAttVal, Data.HitPos, Data.EffCol, Data.PlaMCAtt.gameObject, Data.playerData
                                   //     , Effdet.IsTakeDamWithPerEff, Effdet.EffMul, TextScale, Effdet.ValType
                                   //     , Effdet.IsKillObjEffData, Effdet.EffData);
                                }
                                else if (EffDet[i].HitEffType == OneHitEffType.AddFreezeVal)
                                {
                                    EneHp.FreezeEffSys((int)effVal, Effdet.ValType, Effdet.EffMul);
                                }
                                else if (EffDet[i].HitEffType == OneHitEffType.MovXTranType)
                                    TranXMovToEff(Effdet.MovToPosData, Data, Data.HitPos, ObjTag, EffData, Effdet.effSysType);
                            }
                        }
                        else
                        {
                            if (EffData.effectSystem == EffectSystem.MovXTranType)
                                TranXMovToEff(Effdet.MovToPosData, Data, Data.HitPos, ObjTag, EffData, Effdet.effSysType);
                            if (EneHp != null)
                                EneHp.AddEff(EffData);

                            if (EneFol != null)
                                EneFol.AddEff(EffData);

                            if (EneAtt != null)
                                EneAtt.AddEff(EffData);
                        }
                    }
              
                }
            }
        }
    }

    public List<EffectData> TestDataList = new List<EffectData>();
    public EffectData TestData;
    public HealthBar TestHP;
    GameObject TestObjectTag;
    public bool AddCloseEffSys(List<EffectData> effectData, EffectData Data, GameObject ObjectTag, HealthBar HpBar)
    {
        ObjectData objectData = GetPoolObjectInGameData(ObjectTag);

        bool CanAddEff = true;
        TestDataList = effectData;
        TestData = Data;
        TestHP = HpBar;
        TestObjectTag = ObjectTag;

        //Checking CantGetEff System
        bool CantAddEff = false;
        if (effectData.Count > 0)
            foreach (EffectData data in effectData)
            {
                if (data.IsCantGetEff)
                    if (data.effectSystem == Data.effectSystem)
                    {
                        CantAddEff = true;
                        CanAddEff = false;
                        break;
                    }
            }

        if (!CantAddEff)
        {
            bool CantGetEff = false;
            if (Data.IsCantGetEff)
                Data.IsPauseEff = true;

            //Check IsPause And Close Eff System
            if (Data.IsCloseEffSys || Data.IsPauseEffSys)
            {
                Data.IsPauseEff = true;

                if(effectData.Count > 0)
                {
                    foreach (EffectData CheckData in effectData)
                    {
                        bool CloseData = false;
                        if (!CheckData.IsPauseEff && CheckData.effectSystem == Data.effectSystem)
                        {
                            if (CheckData.effectType == EffType.EffPerSec)
                            {
                                if (Data.IsPauseEffSys)
                                {
                                    CloseData = true;
                                }
                                else
                                {
                                    if (objectData.EneHp != null) objectData.EneHp.CloseEffSys(CheckData.EffectObjKey);
                                    if (objectData.EneFoll != null) objectData.EneFoll.CloseEffSys(CheckData.EffectObjKey);
                                    if (objectData.EneAtt != null) objectData.EneAtt.CloseEffSys(CheckData.EffectObjKey);
                                    if (objectData.Hp != null) objectData.Hp.CloseEffSys(CheckData.EffectObjKey);
                                    if (objectData.Mov != null) objectData.Mov.CloseEffSys(CheckData.EffectObjKey);
                                    if (objectData.PlaAtt != null) objectData.PlaAtt.CloseEffSys(CheckData.EffectObjKey);
                                }
                            }
                            if (CheckData.effectType == EffType.EffWithUnlDur)
                            {
                                CloseData = true;
                            }

                            if (CloseData)
                            {
                                if (objectData.EneHp != null) objectData.EneHp.AddCloseEffSys(Data, true);
                                if (objectData.EneFoll != null) objectData.EneFoll.AddCloseEffSys(Data, true);
                                if (objectData.EneAtt != null) objectData.EneAtt.AddCloseEffSys(Data, true);
                                if (objectData.Hp != null) objectData.Hp.AddCloseEffSys(Data, true);
                                if (objectData.Mov != null) objectData.Mov.AddCloseEffSys(Data, true);
                                if (objectData.PlaAtt != null) objectData.PlaAtt.AddCloseEffSys(Data, true);
                            }
                            CheckData.IsPauseEff = true;
                        }
                    }
                }
            }
            else
            {
                if(effectData.Count > 0)
                {
                    foreach (EffectData CheckData in effectData)
                    {
                        if (CheckData.EffSys == Data.EffSys)
                        {
                            if (CheckData.IsCloseEffSys)
                                CantGetEff = true;
                            if (CheckData.IsPauseEffSys)
                                Data.IsPauseEff = true;
                            break;
                        }
                    }
                }
            }

            if (!CantGetEff)
            {
                if (Data.effectType == EffType.EffPerSec)
                {
                    if (effectData.Count > 0)
                    {
                        if (Data.IsOneEffValEff)
                        {
                            foreach (EffectData EffData in effectData)
                                if (Data.EffHoldKey == EffData.EffHoldKey)
                                {
                                    if (objectData.EneHp != null) objectData.EneHp.CloseEffSys(EffData.EffectObjKey);
                                    if (objectData.EneFoll != null) objectData.EneFoll.CloseEffSys(EffData.EffectObjKey);
                                    if (objectData.EneAtt != null) objectData.EneAtt.CloseEffSys(EffData.EffectObjKey);
                                    if (objectData.Hp != null) objectData.Hp.CloseEffSys(EffData.EffectObjKey);
                                    if (objectData.Mov != null) objectData.Mov.CloseEffSys(EffData.EffectObjKey);
                                    if (objectData.PlaAtt != null) objectData.PlaAtt.CloseEffSys(EffData.EffectObjKey);

                                    HpBar.CloseEff(EffData.EffectObjKey);
                                    break;
                                }
                        }
                    }
                }

                if (effectData.Count > 0)
                {
                    if (Data.IsAddValEffType)
                    {
                        foreach (EffectData EffData in effectData)
                            if (Data.EffHoldKey == EffData.EffHoldKey)
                            {
                                EffData.EffMul += Data.EffMul;
                                CanAddEff = false;
                                break;
                            }
                    }
                }
            }
        }
        return CanAddEff;
    }

    public void CloseEffMul(List<EffectData> effectData, EffectData Data, GameObject ObjectTag)
    {
        ObjectData objectData = GetPoolObjectInGameData(ObjectTag);

        if (!Data.IsPauseEff)
        {
            if (objectData.EneHp != null) objectData.EneHp.AddCloseEffSys(Data, true);
            if (objectData.EneFoll != null) objectData.EneFoll.AddCloseEffSys(Data, true);
            if (objectData.EneAtt != null) objectData.EneAtt.AddCloseEffSys(Data, true);
            if (objectData.Hp != null) objectData.Hp.AddCloseEffSys(Data, true);
            if (objectData.Mov != null) objectData.Mov.AddCloseEffSys(Data, true);
            if (objectData.PlaAtt != null) objectData.PlaAtt.AddCloseEffSys(Data, true);
        }

        if (Data.IsCloseEffSys || Data.IsPauseEffSys)
        {
            //Checking If Is Already a Data That Make Effects In Puase System If no The Effect Will Leave The PauseEff System
            bool CloseEffectSystem = true;

            if(effectData.Count > 0)
            {
                for (int i = 0; i < effectData.Count; i++)
                {
                    if (effectData[i].IsPauseEffSys)
                    {
                        if (effectData[i].effectSystem == Data.effectSystem)
                        {
                            CloseEffectSystem = false;
                            break;
                        }
                    }
                    if (effectData[i].IsCloseEffSys)
                    {
                        if (effectData[i].effectSystem == Data.effectSystem)
                        {
                            CloseEffectSystem = false;
                            break;
                        }
                    }
                }
                if (CloseEffectSystem)
                {
                    for (int i = 0; i < effectData.Count; i++)
                        if (effectData[i].effectSystem == Data.effectSystem)
                        {
                            if (objectData.EneHp != null) objectData.EneHp.AddCloseEffSys(effectData[i], false);
                            if (objectData.EneFoll != null) objectData.EneFoll.AddCloseEffSys(Data, false);
                            if (objectData.EneAtt != null) objectData.EneAtt.AddCloseEffSys(Data, false);

                            if (objectData.Hp != null) objectData.Hp.AddCloseEffSys(effectData[i], false);
                            if (objectData.Mov != null) objectData.Mov.AddCloseEffSys(effectData[i], false);
                            if (objectData.PlaAtt != null) objectData.PlaAtt.AddCloseEffSys(effectData[i], false);
                        }
                }
            }
        }
    }

    //================ InGame Att Eff System===================

    public List<AttData> AttDatas = new List<AttData>();

    [System.Serializable]
    public class AttData
    {
        public EnemuAttData attData;
        public EnemuAttData.AttackDetailsSys AttDetail;
        public ObjsDataScrObj ObjData;
        public GameObject ObjectTag;

        public bool IsPauseAtt;

        public float AttDur, AttackTime, AttNumDur, DemoScale;
        public int AttNum;
    }

    public bool IsAttData;

    public void SetAttData(EnemuAttData AttData, EnemuAttData.AttackDetailsSys AttSys, ObjsDataScrObj objData, GameObject ObjectTag)
    {
        IsAttData = false;
        AttData Data = new AttData();
        Data.attData = AttData;
        Data.AttDetail = AttSys;
        Data.ObjData = objData;
        Data.ObjectTag = ObjectTag;

        AttDatas.Add(Data);
        IsAttData = true;
    }

    public void CloseAttData(EnemuAttData Data)
    {
        foreach(AttData data in AttDatas)
        {
            if(data.attData == Data)
            {
                data.attData.CloseAttData();
                AttDatas.Remove(data);
                break;
            }
        }
    }

    public void RemoveAttData(EnemuAttData Data)
    {
        foreach (AttData data in AttDatas)
        {
            if (data.attData == Data)
            {
                AttDatas.Remove(data);
                break;
            }
        }
    }

    public void PauseAttData(EnemuAttData AttData, bool IsPauseAtt)
    {
        if(AttDatas.Count > 0)
            foreach (AttData Data in AttDatas)
            {
                if(Data.attData == AttData)
                {
                    Data.IsPauseAtt = IsPauseAtt;
                    break;
                }
            }
    }

    private void AttDataMan()
    {
        foreach(AttData Data in AttDatas)
        {
            if (!Data.IsPauseAtt)
            {
                AttackTypeDet[] attackDet = Data.AttDetail.attackDet;
                //Instead of Checking Att Length, Check attack Dur Called In the Player Data
                if (Data.AttNum >= attackDet.Length)
                {
                    Data.AttackTime = 0;
                }
                else
                {
                    if(attackDet[Data.AttNum].attackMovSys == AttackMovSys.CantMoveAtt)
                    {
                        if (GetPoolObjectInGameData(Data.ObjectTag).Mov != null) GetPoolObjectInGameData(Data.ObjectTag).Mov.CantMove(true);
                    }
                    Data.AttackTime += Time.deltaTime;

                   // Data.attData.AttackSysType(attackDet[Data.AttNum].DemoData.demoClass.faceTargType);

                    float Del = attackDet[Data.AttNum].AttDelay;

                    float SpeedVal = 0;
                    if(Data.ObjData != null)
                        SpeedVal = Data.ObjData.AddAttSpeed;

                    ObjectData objectData = GetPoolObjectInGameData(Data.ObjectTag);
                    if(objectData.Mov != null) objectData.Mov.SetAnimSpeed(SpeedVal);
                    if (objectData.EneFoll != null) objectData.EneFoll.SetAnimSpeed(SpeedVal);

                    float DelCount = Del * (1 - SpeedVal);
                    if (Data.AttackTime >= DelCount * 1.5f)
                    {
                        bool CantFaceTarg = false;
                        Data.attData.FacingDone();
                        if (Data.AttackTime >= DelCount)
                        {
                            if (Data.AttNumDur <= 0)
                            {
                                float AttDel = attackDet[Data.AttNum].AttDelay;
                                float AttTime = Data.AttackTime;
                                float SlowMotRate = AttDel - AttTime;
                                LvlAudioManagement.instance.DoSlowMotion(SlowMotRate, this.gameObject, attackDet[Data.AttNum].slowMotData);
                                Data.attData.StartEffSFX(attackDet[Data.AttNum], Data.AttDetail);
                                foreach (AttDataClass Class in attackDet[Data.AttNum].AttDatas)
                                {
                                    Data.attData.CallAttEvents(Class);
                                    Data.attData.ShakeEff(Class);
                                }
                            }

                            float RanRate = Random.Range(1, 3);
                            Data.AttNumDur += Time.deltaTime / RanRate;

                            //Attack Will be Called when The Curr Att Dur Time Is Over To Stop Facing Tar In Att Event
                            float SpeedVal1 = 0;
                            if (Data.ObjData != null)
                                SpeedVal1 = Data.ObjData.AddAttSpeed;
                            
                            float AttDemoDur = attackDet[Data.AttNum].AttDur;
                            if (Data.AttNumDur >= AttDemoDur * (1 - SpeedVal1))
                            {
                                foreach (AimDemoData Demo in attackDet[Data.AttNum].DemoData.DemoData)
                                    if (Demo.DemoObj != null)
                                        Demo.DemoObj.gameObject.SetActive(false);
                                Data.AttNum++;
                                Data.AttNumDur = 0;
                                return;
                            }
                            else
                                CantFaceTarg = true;
                        }


                        if (!CantFaceTarg)
                        {
                            Data.AttackTime += Time.deltaTime;
                            float AttTime = Data.AttackTime;
                            if (Data.ObjData != null)
                                SpeedVal = Data.ObjData.AddAttSpeed;
                            Data.DemoScale = AttTime / attackDet[Data.AttNum].AttDelay * (1 - SpeedVal);

                            Data.attData.DemoAimSys(attackDet[Data.AttNum].DemoData, true);
                        }
                    }
                }

                    Data.AttDur += Time.deltaTime;
                    float AttDur = Data.AttDetail.AttDur;

                    if (Data.AttDur >= AttDur * 1.5f)
                    {
                        IsAttData = false;
                       // Data.AttDetail.AttFinished = true;
                        Data.attData.AttFinished();
                        if (!Data.AttDetail.AttWithNoDur)
                        {
                            AttDatas.Remove(Data);
                        }
                        else Data.AttDur = 0;

                        if(AttDatas.Count > 0) IsAttData = true;

                        return;
                    }

               // if (!Data.AttDetail.AttFinished)
            }
        }
    }

    //=======================InGame Enemies System==========================

    public List<EnemiesDetection> EneDets = new List<EnemiesDetection>();
    public List<EnemyFollow> EneFolls = new List<EnemyFollow>();
  

    public List<GrassDetector> GrassDet = new List<GrassDetector>();

    public void CloseEff(GameObject Target, ZoneEffectsSys ObjKey)
    {
        if((GetPoolObjectInGameData(Target) != null))
        {
            ObjectData ObjData = GetPoolObjectInGameData(Target);

            EnemyHealth EnemyHp = ObjData.EneHp;
            EnemyFollow EnemyFol = ObjData.EneFoll;
            EnemyAttack EnemyAtt = ObjData.EneAtt;

            Health PlaHp = ObjData.Hp;
            Movements2D PlaMov = ObjData.Mov;
            PlayerAttack PlaAtt = ObjData.PlaAtt;

            if (EnemyHp != null)
                EnemyHp.CloseEff(ObjKey.gameObject);
            if (EnemyAtt != null)
                EnemyAtt.CloseEff(ObjKey.gameObject);
            if (EnemyFol != null)
              EnemyFol.CloseEff(ObjKey.gameObject);

            if (PlaHp != null)
                PlaHp.CloseEff(ObjKey.gameObject);
            if (PlaAtt != null)
                PlaAtt.CloseEff(ObjKey.gameObject);
            if (PlaMov != null)
                PlaMov.CloseEff(ObjKey.gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, new Vector2(LevelGraphSize.x, LevelGraphSize.y));
    }
    public bool StartDetect;
    private IEnumerator SearchForTargLoop()
    {
        int index = 0;
        const int batchSize = 6; // ajuster : plus petit = plus lisse, plus lent
        while (true)
        {
            if (EneDets.Count > 0)
            {
                int processed = 0;
                while (processed < batchSize && EneDets.Count > 0)
                {
                    if (index >= EneDets.Count) index = 0;
                    var det = EneDets[index];
                    if (det != null)
                    {
                        // appel direct, sans création d'énumérateur
                        det.SearchForTargetSystem();
                    }
                    index++;
                    processed++;
                }
            }
            // court délai réutilisé (déclarez _shortDelay = new WaitForSeconds(0.01f) dans Start)
            yield return _shortDelay;
        }
    }

    private IEnumerator UpdPathLoop()
    {
        while (true)
        {
            if (EneFolls.Count > 0)
            {
                for (int i = 0; i < EneFolls.Count; i++)
                {
                    var fol = EneFolls[i];
                    if (fol != null)
                        fol.InGameChecks();
                    yield return _shortDelay;
                }
            }
            StartDetect = true;
            yield return _sweepDelay;
        }
    }

    WaitForSeconds GrassDel;
    private IEnumerator GrassDetSysLoop()
    {
        while (true)
        {
            if (GrassDet.Count > 0)
            {
                for (int i = 0; i < GrassDet.Count; i++)
                {
                    var g = GrassDet[i];
                    if (g != null)
                        g.GrassDet();
                    yield return _shortDelay;
                }
            }
            yield return GrassDel;
        }
    }
}

public class StartSpawnVFX : MonoBehaviour
{
    ParticleSystem VFX;
    bool IsSFXObj;

    public void SetData(bool isSFXObj)
    {
        if (TryGetComponent<ParticleSystem>(out ParticleSystem SFX))
            VFX = SFX;
        IsSFXObj = isSFXObj;
    }

    private void OnEnable()
    {
        if (IsSFXObj)
        {
            StartCoroutine(SFXDone());
        }

        if (VFX != null)
            VFX.Play();
    }

    private void OnParticleSystemStopped()
    {
        PlayerManager.instance.DisableObject(this.gameObject, false);
    }

    private IEnumerator SFXDone()
    {
        yield return new WaitForSeconds(1);
        PlayerManager.instance.DisableObject(this.gameObject, true);
    }
}


public class FinishLvlPos : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D Coll)
    {
        if (Coll.gameObject == PlayerManager.instance.GetMC())
            PlayerManager.instance.Pass();
    }
}


public class StarGetSys : MonoBehaviour
{
    InGameEffObjSys StarObj;

    public void StartEff(InGameEffObjSys starObj)
    {
        StarObj = starObj;
    }

    public void StarNotCollected()
    {
        if(StarObj != null)
            StarObj.StarNotColl();
        StarObj = null;
    }
}

[System.Serializable]
public class InGameEffectData
{
    public EnemuAttData.AttackSys AttackType;
    public ParticleSystem Effect;

    public bool IsColEff;
    public Color EffCol;
    public bool IsNotShowEffData;
    public bool IsOneTimeEffVal, IsAddValEffType;

    [Header("KnockEffect")]
    public bool IsKnockEff;
    public EnemyData.KnockingDet KnockData;

    [Space]
    public EffectsDetails[] EffDet;
    [Header("For AddHp X DamType")]
    public bool IsEffWithStartDel;

    [Header("Dont Touch These")]
    [HideInInspector] public float MaxBullNum;
    [HideInInspector] public int EffVal;
    [HideInInspector] public float SpeAttVal;
    [HideInInspector] public Vector2 HitPos;
    [HideInInspector] public PlayerAttack PlaMCAtt;
    [HideInInspector] public PlayerData playerData;
    [HideInInspector] public GameObject EffInst;
    [HideInInspector] public GameObject ObjKey;
    [HideInInspector] public ParticleSystem EffVFX;

    [Space]
    [HideInInspector] public string EffectNameKey;

}


[System.Serializable]
public class EffectsDetails
{
    public EffectTarget EffTarget;
    public EffectSystem EffType;
    public EffType effSysType;
    public bool IsTakeDamWithPerEff;
    public bool IsCantGetEff, IsPauseEffSys, IsCloseEff;

    [Space]
    public bool IsKillObjEffData;
    public string EffData;

    [Space]
    public ValEffType valEffType;
    [Header("For SetEffVal Type")]
    public int BaseVal;

    [Space]
    public EffRateType ValType;
    [Range(0f, 2f)]
    public float EffMul;

    [Header("Only For Effect Per Time Type")]
    public float EffRate;
    public float EffectDur;

    [Header("Only For On HitType")]
    public OneHitEffType HitEffType;

    [Header("OnHitType => Mov To Eff")]
    public ReachMovToPosData MovToPosData;

    [Header("ZoneEff Type")]
    public ZoneEffectsSys ZoneEffData;
    [HideInInspector] public string ZoneKey;


    public enum ValEffType
    {
        InGameEff, SetEffVal
    }
}

public enum EffRateType
{
    PerVal, PerPor, ToPorVal
}

public enum EffectSystem
{
    Damage, AddHp, GhostEffType, CloseGhostEff, ArmorEff, ShieldType, AddDealDamEff, AddMaxHp,

    AddDam, AddProjSpeed, AddAttSpeed, ReduceAttSpeed, AddProjectCount, AddAttXProjeDur, AddRechargeTime, AddAttXProjRangeEff, AddSpeAttVal,
    CanDoSpeAtt, ZoneEff, MovXTranType,

    SlowMov, AddSpeed, FreezeType, FreezeMovType, AddExpMul, AddSpeAttPor
}

public enum EffectTarget
{
    Enemy,
    Player
}

public enum EffType
{
    Onehit,
    EffPerSec, EffWithUnlDur
}


public enum OneHitEffType
{
    Healing, Damaging, AddFreezeVal, ShieldEff, AddSpeAttPor, MovXTranType
}

public enum MovToPosType
{
    MovToPos, GetObjToPos, TransfToPos, GetObjTransfToPos
}

[System.Serializable]
public class ReachMovToPosData
{
    [Space]
    public MovToPosType effType;

    [Header("For Mov To Pos Eff")]
    public float MovSpeed;
    [Header("Tranf ToObj Eff")]
    public float TransTime;
    [Space]
    public EnemuAttData ReachPosAttData;

    [HideInInspector] public PlayerData playerData;
    [HideInInspector] public PlayerAttack PlaAtt;
    [HideInInspector] public EffType effDurType;

    [HideInInspector] public Vector2 HitPos;
    [HideInInspector] public GameObject MC;

    public int BaseDam;
    //For Mov To Pos Chara Effect
    public Vector2 TranPos;

    //For Transform To Pos Eff
    public Vector2 TransformPos;
    public string TranEff;

    public EffectData Data;
}



//=======Characters Effect System========


[System.Serializable]
public class InGameEffData
{
    public string EffectNameKey;
    public bool IsEffPerTime;
    public float EffTime;
    [HideInInspector] public float EffCDCount;

    public bool IsAttackEffClose;
    public EnemuAttData.AttackSys CloseAttType;
    public int AttRate;
    [HideInInspector] public int AttRateCount;

    [Space]
    public bool IsCDEff;
    public bool IsJoyStickEff;

    [Header("Conditions")]
    public bool IsHpValCondi, IsInfXSupVal;
    [Range(0, 1f)]
    public float HpValCondi;

    [Space]
    public bool IsOnGrass;

    [Space]
    public bool IsOnMov;

    [Space]
    public bool IsCallGadgFirstCondi;
    public ObjsDataScrObj[] ObjsData;

    [Header("Effect Section")]
    public UnityEvent CondiEvent;

    [Space]
    public bool IsChangeAttData;
    public EnemuAttData NorAttData, SpeAttData;

    [Space]
    public bool IsCallAttack;
    public EnemuAttData CallAttData;

    [Space]
    public bool IsCancelAttEff;
    public EnemuAttData CancelAtt;

    [Space]
    public bool CallEffOnGadg;
    public string GadgCallAttData;

    public bool IsCalledEff;

    public InGameEffData Clone()
    {
        return (InGameEffData)this.MemberwiseClone();
    }
}

