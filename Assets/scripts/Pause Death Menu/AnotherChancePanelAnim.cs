using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;
using static PlayerManager;

public class AnotherChancePanelAnim : MonoBehaviour
{
    private PauseLvlMan PauseMan;
    private LvFinStarsCou StarsMan;
    private LevelCounter LvlItemsMan;

    [Header("AnotherChanceSec")]
    [SerializeField] private ObjsAnimManager AnotherChanPanelAnim;
    [SerializeField] private TextMeshProUGUI AnoChanTimerText, AddHpXTimeCostText;
    [SerializeField] TranslatorText DeathTypeNoticeText, MissNeedsText;
    [SerializeField] private Button AddHpXTimeButt, AddWatchAddButt, SkipAnothChanButt;
    [SerializeField] TextMeshProUGUI AddHpCostText;
    [SerializeField] private ObjsAnimManager CloseAnothChanPanAnim;
    [SerializeField] private TranslatorText ReviveText;
    [SerializeField] private float AnotherChanceTimer;
    [SerializeField] int AddHpXTimeGemsCost;
    [SerializeField] private EnemuAttData AddTimeHpEff;
    Animator AnoChanTimeAnim;
    public bool Death;

    [Header("Hp Add Section")]
    [SerializeField] private Color AddHpCol;
    public bool HpDeath;


    [Header("Time Section")]
    [SerializeField] private TextMeshProUGUI LevelTimeText, AddTimeText;
    Animator LvlTimeTextAnim;
    private bool TimeCount;
    private bool TimeDeath;

    public int AddingTime = 1;

     PlayerManager PlaMan;

    public static AnotherChancePanelAnim instance;
    private void Awake()
    {
        instance = this;
        StarsMan = FindObjectOfType<LvFinStarsCou>();
        PlaMan = FindObjectOfType<PlayerManager>();
        StarsMan = FindObjectOfType<LvFinStarsCou>();

        PauseMan = FindObjectOfType<PauseLvlMan>();
        LvlItemsMan = FindObjectOfType<LevelCounter>();
        AnoChanTimeAnim = AnoChanTimerText.GetComponent<Animator>();
        LvlTimeTextAnim = LevelTimeText.GetComponent<Animator>();
        AddTimeTextAnim = AddTimeText.GetComponent<Animator>();

        StartAnim(CloseAnothChanPanAnim);
    }

    private void Start()
    {
        AddTimeHpEff.Initialize(PlaMan.GetMC(), "AddTimeEff", null);
        AddHpXTimeButt.onClick.RemoveAllListeners();
        AddHpXTimeButt.onClick.AddListener(() => AddHpXTime());

        AddWatchAddButt.onClick.RemoveAllListeners();
        SkipAnothChanButt.onClick.RemoveAllListeners();

        SkipAnothChanButt.onClick.AddListener(IsDeath);
        AddWatchAddButt.onClick.AddListener(WatchAddFonct);

        GemCost = AddHpXTimeGemsCost;

    }

    private void Update()
    {
        LevelTimeChecker();
    }

    public void LevelFinished()
    {
        TimeCount = false;
        HpDeath = false;
        Death = false;
        StartAnim(CloseAnothChanPanAnim);
        StarsMan.SetStarVal(Timing);
    }

    bool OnDomain;
    public void IsOnDomain(bool OnDom)
    {
        OnDomain = OnDom;
    }

    private void TextTranslate(TranslatorText Text, string Key)
    {
        Text.ReadTextFile(null, Key);
    }

    private void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    private void UpBarAnim(bool StartAnim)
    {
        LvlItemsMan.ItemsUpBarAnim(StartAnim);
    }

    //---------------------------Time Death System Check-------------------

    UnityEvent FinTimeEvent;
    float startTime, Timing;
    public void StartingTimeCount(bool IsStartCount, float StartTime, UnityEvent FinishTimeEvent)
    {
        TimeCount = IsStartCount;

        if (IsStartCount)
        {
            startTime = StartTime;
            Timing = StartTime;
            FinTimeEvent = FinishTimeEvent;
            TimeCount = true;
            LevelTimeText.gameObject.SetActive(true);
        }
        else
            FinTimeEvent = null;
    }

    private Health Hp;
    LevelData LevData;
    public void Initialize(LevelData levData, Transform Startpos)
    {
        LevData = levData;
    }

    //========End System===========

    private void LevelTimeChecker()
    {
        float PopUpTime = 30;

        GameObject MC = PlaMan.GetMC();

        if (MC != null)
            Hp = PlaMan.GetPoolObjectInGameData(MC).Hp;

        if (TimeCount)
        {
            Timing -= Time.deltaTime;

            if (Timing <= 0)
            {
                Timing = 0;
                LevelTimeText.gameObject.SetActive(false);
                TimeCount = false;
            }
            else
            {
                if (Timing >= PopUpTime)
                {
                    LevelTimeText.text = Timing.ToString("F2");
                }
                else if (Timing < PopUpTime)
                {
                    LevelTimeText.text = Timing.ToString("F0");
                    LvlTimeTextAnim.SetTrigger("Blink Eff");
                }
                TimeDeath = false;

               // StarsMan.SetTimeVal(LevelTime);
            }
        }
        else 
            LevelTimeText.gameObject.SetActive(false);
    }

    Coroutine DeathCoroutine;
    private IEnumerator DeathTimeCount()
    {
        int Time = (int)AnotherChanceTimer;
        for (int i = Time; i >= 0; i--)
        {
            if (i <= 3)
                AnoChanTimeAnim.SetTrigger("Blink Eff");
            AnoChanTimerText.text = i.ToString("F0");

            yield return new WaitForSecondsRealtime(1);
            AnoChanTimerText.text = i.ToString("F0");
        }
        IsDeath();
    }

    public void MCDeathCheck(GameObject player)
    {
        if(player == Hp.gameObject)
        {
            if (LevData.Leveltype != LevelData.LevelType.TestCharaRoom && LevData.Leveltype != LevelData.LevelType.TutoLvlType)
                MissTimeDeath(true);
            else
            {
                PlaMan.RespawnChara();
                Hp.DestroyObj();
            }
        }
        else Hp.DestroyObj();
    }

    private void MissTimeDeath(bool IsHpDeath = false)
    {
        AddingTime++;
        if (AddingTime >= MaxAddRate)                        // To Maximaize Another Chance Times
        {
            IsDeath();
            if (FinTimeEvent != null)
            {
                FinTimeEvent.Invoke();
                FinTimeEvent = null;
            }
        }
        else
        {
            if (!IsHpDeath)
                TimeDeath = true;
            HpDeath = IsHpDeath;

            StartAnim(AnotherChanPanelAnim);
            UpBarAnim(true);

            RateManager();

            Death = true;
            DeathCoroutine = StartCoroutine(DeathTimeCount());
            AnothChanNoticeTextSys();

            PauseMan.PauseSys(true, true);
        }
    }

    private void WatchAddFonct()
    {
        AddWatchAddButt.gameObject.SetActive(false);
    }

    //---------------Adding Sys-------------------

    int GemCost;
    public int MaxAddRate = 3;

    private void AddHpXTime()
    {
        UnityEvent Event = new UnityEvent();
        Event.AddListener(() => AddingEvent());
        LvlItemsMan.AddItemsMan(GemCost, LevelCounter.ItemType.Gems, Event);
    }

    private Animator AddTimeTextAnim;
    private void AddingEvent()
    {
        if (HpDeath)
        {
            AddTimeHpEff.StartAttacking(0, 0, null, Hp.gameObject, Hp.gameObject);
            HpDeath = false;

            ObjectData Data = PlaMan.GetPoolObjectInGameData(Hp.gameObject);
            if (Data.Mov != null)
                Data.Mov.ResetInGameEff();
            if (Data.PlaAtt != null)
                Data.PlaAtt.InDiaPauseSys(true);

            Data.Hp.InDiaStopHealth();
        }
        else if (TimeDeath)
        {
            float AddTimeVal = Mathf.Floor(startTime / 4);
            Timing += AddTimeVal;
            AddTimeTextAnim.SetTrigger("Show");
            AddTimeText.text = AddTimeVal.ToString();
            TimeDeath = false;
        }

        UpBarAnim(false);
        StopCoroutine(DeathCoroutine);
        Death = false;
        TimeCount = true;
        PlaMan.CallPoolObject("AnothChance Eff", Hp.gameObject.transform.position, Hp.gameObject.transform.rotation);
        StartAnim(CloseAnothChanPanAnim);
        PauseMan.PauseSys(false, false);
    }

    private void RateManager()
    {
        ReviveText.ReadTextFile(null, "<_Revive times> < > <" + AddingTime.ToString() + " / " + MaxAddRate.ToString());

        float AddHpVal = Mathf.Floor(Hp.GetMaxHp() / 4);
        float AddTimeVal = Mathf.Floor(startTime / 4);

        if (HpDeath)
        {
            AddHpXTimeCostText.text = AddTimeVal.ToString();
        }
        else if (TimeDeath)
            AddHpXTimeCostText.text = AddHpVal.ToString();

        int MainCost = AddHpXTimeGemsCost;
        GemCost = MainCost * AddingTime;
        LvlItemsMan.GemsCheckVal(GemCost, AddHpCostText);
    }

    private void IsDeath()
    {
        PauseMan.PauseSys(false, false);
        StartAnim(CloseAnothChanPanAnim);
        PlaMan.LevelFailed();

        UpBarAnim(false);
        AnothChanNoticeTextSys();

        Death = false;
        Hp.DestroyObj();
    }

    private void AnothChanNoticeTextSys()
    {
        //NoticeText.text = LevEnv
        if (TimeDeath)
        {
            TextTranslate(DeathTypeNoticeText, "_You're out of time");
        }
        else if (HpDeath)
        {
            TextTranslate(DeathTypeNoticeText, "_You're death");
        }
    }
}
