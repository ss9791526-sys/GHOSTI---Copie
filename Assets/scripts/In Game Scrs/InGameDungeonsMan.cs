using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using static EnemyPhasesMan;
using static LevelData;
using UnityEngine.SocialPlatforms;
using SpawnEneSys;

public class InGameDungeonsMan : MonoBehaviour
{
    GameObject Player, InDomainPla;
    PauseLvlMan PauseMan;

    PlayerManager PlaMan;
    AnotherChancePanelAnim TimeCountMan;

   [SerializeField] private ObjsAnimManager ClosePnlAnim;
    [SerializeField] private GameObject DomainInfosPnl;

    public bool DungAvailable;
   

    [Header("UI Panel Data")]
    [SerializeField] private TranslatorText LvlNameText;
    [SerializeField] private TranslatorText LvlDescText;
    [SerializeField] private TextMeshProUGUI LvlDurText;
    [SerializeField] private Button[] Lvls;
    [SerializeField] private TextMeshProUGUI LvlTimeText;
    [SerializeField] private Image DomainImg;

    [Space]
    [SerializeField] private GameObject RightSidePnl;
    [SerializeField] private Image[] LvlEne;
    [SerializeField] private Button[] LvlRews;
    [SerializeField] private TranslatorText SelLvlNameText;
    [SerializeField] private Button StartLvlButt, CloseLvlDataButt;


    [Header("Domain Section")]
    [SerializeField] private Button PauseLvlButt;
    [SerializeField] private GameObject PauseLvlPnl;
    [SerializeField] AudioClip TranspSFX;
    [SerializeField] private ObjsAnimManager DomSuccAnim, DomFailedAnim, CloseAnim;
    [SerializeField] private Button ContiDomButt, RestartDomButt, QuitLvlButt;
    float DelTime = 10;

    [Header("Finish Dom Sec")]
    [SerializeField] private GameObject LeaveDomEff;
    [SerializeField] private TranslatorText LeaveDomTimeText;
    [SerializeField] Button LeaveDomButt;
    bool DomFinshed;
    private float LeaveDomDel;


    [System.Serializable]
    public class LvlTypeData
    {
        public  LvlType lvlType;
        public GameObject StartObjPos;
        public GameObject StartSpawnEff;

        [Header("For Domain Type")]
        public WavesDetails WaveData;
        public GameObject StartPos, StartDomPos, TranspToDomEff;

        [Header("For Boss Type")]
        public EnemyPhasesMan BossMan;
    }
    public enum LvlType
    {
        Domain, Boss
    }

    private void Start()
    {
        CloseLvlDataButt.onClick.AddListener(CloseDungDataPnl);
        PlaMan = FindObjectOfType<PlayerManager>();
        TimeCountMan = FindObjectOfType<AnotherChancePanelAnim>();
        PauseMan = FindObjectOfType<PauseLvlMan>();
        StartAnim(ClosePnlAnim);

        PauseLvlButt.onClick.AddListener(() => ConfirQuitDung(true));
        ContiDomButt.onClick.AddListener(() => ConfirQuitDung(false));
        CloseScr();
    }

    private void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    private void CloseScr()
    {
        DomainInfosPnl.SetActive(false);
        RightSidePnl.SetActive(false);
        PauseLvlPnl.SetActive(false);
    }

    private IEnumerator TransportMC(GameObject MC, Transform Pos)
    {
        GameObject Eff = Instantiate(EnterDomEff, MC.transform.position, Quaternion.identity);
        LvlAudioManagement AudioMan = FindObjectOfType<LvlAudioManagement>();
        //AudioMan.PlaySFX(TranspSFX, MC.transform.position);
        yield return new WaitForSecondsRealtime(2);
        MC.transform.position = Pos.position;
    }

    private void Update()
    {
        if (SelData != null)
            LvlTimeMan();

        if (DomFinshed)
        {
            LeaveDomDel -= Time.deltaTime;
            LeaveDomTimeText.ReadTextFile(null, "<_Leave domain in : >" + "<" + LeaveDomDel.ToString("F0") + ">");
            if(LeaveDomDel <= 0)
            {
                LeaveDomTimeText.gameObject.SetActive(false);
                QuitDung(startDomObj);
            }
        }
    }

    private void ReadText(TranslatorText Text, string text)
    {
        Text.ReadTextFile(null, text);
    }


    string BossKey;
    public void SetLvlData(LevelData.LvlData Data, LvlTypeData LvlData, string ScrKey = "")
    {
        BossKey = ScrKey;
        LvlData.StartObjPos.AddComponent<OpenDomainObjSys>();
        LvlData.StartObjPos.GetComponent<OpenDomainObjSys>().Initialize(LvlData, Data);
    }

    public void OpenDungData(LvlTypeData LvlData, LevelData.LvlData Data, GameObject player)
    {
        PauseMan.PauseSys(false, true);

        Player = player;
        SelData = Data;

        DomainInfosPnl.SetActive(true);

        ReadText(LvlNameText, "<_" + Data.LvlDataName + ">");
        ReadText(LvlDescText, Data.LvlDataName + ".desc");
        DomainImg.sprite = Data.LvlDataImg;

        for (int i = 0; i < Data.lvlsData.Length; i++)
        {
            Lvls[i].gameObject.SetActive(true);
            Lvls[i].onClick.RemoveAllListeners();
            SetButtFonct(LvlData, Data.lvlsData[i], Data, Data.lvlsData[i].EnemiesLvl, i);

           // ReadText(Lvls[i].GetComponentInChildren<TranslatorText>(), Data.lvlsData[i].LvlName.SceneName);
        }
        for(int i = Data.lvlsData.Length; i < Lvls.Length; i++)
            Lvls[i].gameObject.SetActive(false);

    }

    private void SetButtFonct(LvlTypeData LvlData, LevelData.LvlsData Data, LevelData.LvlData MainData, int EneBaseLvl, int i)
    {
        Lvls[i].onClick.AddListener(() => OpenDomLvlData(MainData, Data, EneBaseLvl, LvlData));
    }

    private void OpenDomLvlData(LevelData.LvlData MainData, LevelData.LvlsData Data, int EneBaseLvl, LvlTypeData LvlData)
    {
       // LevelCounter ItemsMan = FindObjectOfType<LevelCounter>();
       // ItemsMan.ItemDataCheck(Data.LvlRew, LvlRews);
        RightSidePnl.SetActive(true);
     //   ReadText(SelLvlNameText, Data.LvlName.SceneName);

     //   for (int i = 0; i < Data.InGameEnemies.Count; i++)
      //  {
      //      LvlEne[i].gameObject.SetActive(true);
       //     LvlEne[i].GetComponentInChildren<Image>().sprite = Data.InGameEnemies[i].ObjData.ObjImg;
        //    string LvlKey = "<_Lvl> + " + Data.EnemiesLvl.ToString();
         //   ReadText(LvlEne[i].GetComponentInChildren<TranslatorText>(), LvlKey);
       // }
       // for (int i = Data.InGameEnemies.Count; i < LvlEne.Length; i++)
        //    LvlEne[i].gameObject.SetActive(false);

        StartLvlButt.onClick.RemoveAllListeners();
        StartLvlButt.onClick.AddListener(() => StartDung(LvlData, EneBaseLvl, MainData, Data));
    }

    GameObject EnterDomEff, StartSpawnEff;
    public GameObject StartPos, startDomObj;
    Transform OpenDomPos;
    private void StartDung(LvlTypeData LvlTypeData, int LvlNum, LevelData.LvlData Data, LevelData.LvlsData LvlData)
    {
        CloseDungDataPnl();

        EnterDomEff = LvlTypeData.TranspToDomEff;
        StartSpawnEff = LvlTypeData.StartSpawnEff;

        if (LvlTypeData.lvlType == LvlType.Boss)
        {
            UnityEvent Event = new UnityEvent();
            Event.AddListener(() => DungComplete(Data, LvlData, null));
            PlayerManager PlaMan = FindObjectOfType<PlayerManager>();
            Event.AddListener(() => PlaMan.Pass());
           // LvlTypeData.BossMan.StartSpawn(Event, true, BossKey, true, LvlNum);
            LvlTypeData.StartObjPos.SetActive(false);
            GameObject Eff = Instantiate(StartSpawnEff, LvlTypeData.StartObjPos.transform.position, Quaternion.identity);
        }
        else
        {
            if (LvlTypeData.lvlType == LvlType.Domain)
            {
                LvlTypeData.StartDomPos.gameObject.AddComponent<StartDomainObjSys>();

                LvlTypeData.StartDomPos.gameObject.GetComponent<StartDomainObjSys>().Initialize(LvlTypeData.WaveData, LvlData, Data,
                     LvlTypeData.StartDomPos);
            }

            ContiDomButt.gameObject.SetActive(true);

            OpenDomPos = Player.transform;
            StartCoroutine(TransportMC(Player, LvlTypeData.StartPos.transform));

            RestartDomButt.onClick.RemoveAllListeners();
            RestartDomButt.onClick.AddListener(() => StartDung(LvlTypeData, LvlNum, Data, LvlData));

            QuitLvlButt.onClick.RemoveAllListeners();
            QuitLvlButt.onClick.AddListener(() => QuitDung(LvlTypeData.StartDomPos));

            Player.SetActive(false);

            SpawnEnemiesSystem SpawnMan = FindObjectOfType<SpawnEnemiesSystem>();
            SpawnMan.FinishSpawn();

            LvlTypeData.StartDomPos.SetActive(true);

            if (InDomainPla != null)
                Destroy(InDomainPla);

           // InDomainPla = PlaMan.SetChara(LvlTypeData.StartPos.transform);
            TimeCountMan.IsOnDomain(true);


            StartPos = LvlTypeData.StartPos;
            startDomObj = LvlTypeData.StartDomPos;
        }
    }


    //===================Domain Type System====================

    public void StartingSpawn(LevelData.LvlData Data, LevelData.LvlsData LvlData, WavesDetails WaveData, int EneBaseLvl)
    {
        SpawnEnemiesSystem SpawnMan = FindObjectOfType<SpawnEnemiesSystem>();
        SpawnMan.FinishSpawn();

        UnityEvent Event = new UnityEvent();
        Event.AddListener(() => DungComplete(Data, LvlData, StartPos));

       //LvFinStarsCou.instance.InitializeScr(true, EneBaseLvl, Event);

        GameObject Eff = Instantiate(StartSpawnEff, startDomObj.transform.position, Quaternion.identity);
        startDomObj.SetActive(false);
    }

    public void QuitDung(GameObject StartDomObj)
    {
        CloseDungDataPnl();

        Player.SetActive(true);
      //  PlaMan.SetMainObj(Player, Player.transform);
        Destroy(InDomainPla);

        StartCoroutine(TransportMC(Player, OpenDomPos.transform));

        Destroy(startDomObj.GetComponent<StartDomainObjSys>());
        startDomObj = null;

        SpawnEnemiesSystem SpawnMan = FindObjectOfType<SpawnEnemiesSystem>();
        SpawnMan.FinishSpawn();

        TimeCountMan.IsOnDomain(false);
        DomFailed(false);

        StartDomObj.SetActive(true);

        TimeCountMan.StartingTimeCount(false, 0, null);

        ClosePnlAnim.StartAnim();
    }

    // In Dung Systems

    private void CloseDungDataPnl()
    {
        CloseScr();
        PauseLvlMan PauseMan = FindObjectOfType<PauseLvlMan>();
        PauseMan.PauseSys(false, false);
        DomFailed(false);
    }

    private void ConfirQuitDung(bool IsClose)
    {
        PauseLvlPnl.SetActive(IsClose);

        PauseMan.PauseSys(IsClose, IsClose);
    }

    public void DomFailed(bool IsFailed)
    {
        PauseMan.PauseSys(IsFailed, IsFailed);
        if (!IsFailed)
        {
            StartAnim(CloseAnim);
        }
        else
            StartAnim(DomFailedAnim);
    }

    LevelData.LvlData SelData;
    private void LvlTimeMan()
    {
        DateTime currentTime = DateTime.Parse(PlayerPrefs.GetString(DateTime.Now.ToString(),
           DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        if (string.IsNullOrEmpty(PlayerPrefs.GetString(SelData.LvlDataName, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"))))
            PlayerPrefs.SetString(SelData.LvlDataName, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));

        DateTime NewOffers = DateTime.Parse(PlayerPrefs.GetString(SelData.LvlDataName, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        DateTime Time1 = new DateTime(NewOffers.Year, NewOffers.Month, NewOffers.Day, NewOffers.Hour, NewOffers.Minute, NewOffers.Second);
        TimeSpan timeLeft = Time1 - currentTime;
        double TotalTime = timeLeft.TotalSeconds;

        if (TotalTime < 1)
        {
            DungAvailable = true;
            LvlTimeText.text = "<_Rewards availables>";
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
            LvlTimeText.text = "<_Rewards available in : > <" + text + ">";
            DungAvailable = false;
        }
    }

    private void DungComplete(LevelData.LvlData Data, LevelData.LvlsData LvlData, GameObject StartPos)
    {
        LevelCounter ItemsMan = FindObjectOfType<LevelCounter>();
        LvlTimeMan();

        if (DungAvailable)
        {
            if (StartPos != null)
            {
                ItemsMan.SetRewards(LvlData.LvlRew, null, true, FinishingScreenAnimation.RewType.Domain);
                LeaveDomTimeText.gameObject.SetActive(true);

                LeaveDomDel = DelTime;
                StartAnim(DomSuccAnim);
                TimeCountMan.IsOnDomain(false);
                DomFinshed = true;
            }
            else
                ItemsMan.SetRewards(LvlData.LvlRew, null, true, FinishingScreenAnimation.RewType.Boss);

            DateTime currenttime = DateTime.Now;
            TimeSpan Add1Day = new TimeSpan(1, 0, 0, 0);
            DateTime AddDaytime = currenttime.Add(Add1Day);

            DateTime NewTime = DateTime.Now;
            if(currenttime.Hour > 22)
            {
                NewTime = new DateTime(AddDaytime.Year, AddDaytime.Month, AddDaytime.Day, 22, 00, 00);
            }
            else NewTime = new DateTime(currenttime.Year, currenttime.Month, currenttime.Day, 22, 00, 00);

            PlayerPrefs.SetString(Data.LvlDataName, NewTime.ToString("yyyy/MM/dd hh:mm:ss"));
        }

        if (StartPos != null)
        {
            PlayerManager PlaMan = FindObjectOfType<PlayerManager>();
        }
    }
}

public class OpenDomainObjSys : MonoBehaviour
{
    bool isBossLvl;
    LevelData.LvlData data;
    InGameDungeonsMan.LvlTypeData LvlData;

    public void Initialize(InGameDungeonsMan.LvlTypeData lvlData, LevelData.LvlData Data)
    {
        LvlData = lvlData;
        data = Data;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PauseLvlMan PauseMan = FindObjectOfType<PauseLvlMan>();
        UnityEvent Event = new UnityEvent();
        string EventName = "";
        string EventData = "";
        InGameDungeonsMan DungMan = FindObjectOfType<InGameDungeonsMan>();

        Event.AddListener(() => DungMan.OpenDungData(LvlData, data, collision.gameObject));

        if (!isBossLvl)
        {
            EventName = "_Open dungeon";
            EventData = "Open Dungeon";
        }
        else
        {
            EventName = "_Start";
            EventData = "Start Kill Boss";
        }
        PauseMan.ActionButtSet(Event, EventName, EventData, true, collision.gameObject, false, null);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PauseLvlMan PauseMan = FindObjectOfType<PauseLvlMan>();
        string EventData = "";
        if (!isBossLvl)
        {
            EventData = "Open Dungeon";
        }
        else
        {
            EventData = "Start Kill Boss";
        }

        PauseMan.ActionButtClose(EventData, collision.gameObject);
    }
}


public class StartDomainObjSys : MonoBehaviour
{
    GameObject StartDomPos;
    LevelData.LvlData data;
    LevelData.LvlsData LvlData;
    WavesDetails waveData;
    int eneBaseLvl;

    public void Initialize(WavesDetails WaveData, LevelData.LvlsData lvlData, LevelData.LvlData Data, GameObject startDomPos)
    {
        data = Data;
        LvlData = lvlData;
        waveData = WaveData;
        eneBaseLvl = LvlData.EnemiesLvl;

        StartDomPos = startDomPos;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PauseLvlMan PauseMan = FindObjectOfType<PauseLvlMan>();
        UnityEvent Event = new UnityEvent();
        string EventName = "";
        string EventData = "";
        InGameDungeonsMan DungMan = FindObjectOfType<InGameDungeonsMan>();

        if (data != null)
        {
            Event.AddListener(() => DungMan.StartingSpawn(data, LvlData, waveData, eneBaseLvl));

            EventName = "_Start dungeon";
            EventData = "Start Dungeon";

            PauseMan.ActionButtSet(Event, EventName, EventData, true, collision.gameObject, false, null);
        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        PauseLvlMan PauseMan = FindObjectOfType<PauseLvlMan>();
        string EventData = "";

        if (data != null)
        {

            EventData = "Start Dungeon";
            PauseMan.ActionButtClose(EventData, collision.gameObject);
        }
    }
}
