using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.UI;
using static InGameItemsDataMan;

public class PauseLvlMan : MonoBehaviour
{
    private PlayerManager PlaMan;
  
    private InGameMissionsMan MissMan;
    PauseLvlMan PauseMan;
    private bool PauseSystem;
    private GameObject Player;

    [Header("Player GamePlay Elements")]
    [SerializeField] private TextMeshProUGUI FrameText, FrameTextV2;
    [SerializeField] private GameObject GamePlaySection;
    [SerializeField] Button MovForButt, MovBackButt, TransToPosEffButt;
    [SerializeField] ParticleSystem InGameEffVFXPref;
    [SerializeField] InGameItemsDataMan InGameEffDataMan;
    [SerializeField] AudioClip GetSpeAttPorSFX;
    [SerializeField] private GameObject GetDamPnl;

    [Header("For TestChara LvlType")]
    [SerializeField] EnemuAttData RespawnEff;

    [Header("Attack JoyStck Sec")]
    [SerializeField] private GameObject NorAttJoy;
    [SerializeField] Joystick NorAttJoyStick;
    [SerializeField] private Button NorAutoAttButt, CloseNorAutoAttButt;
    [SerializeField] Button AutoAttButt;
    [SerializeField] Slider AutoAttSlider;
    [SerializeField] private Gradient AttDemoCol;
    [SerializeField] private Gradient CantAttCol;

    [Header("SpeAtt JoyStick")]
    [SerializeField] private GameObject  SpeAttJoy;
    [SerializeField] Joystick SpeAttJoyStick;
    [SerializeField] private ParticleSystem IsSpeAttEff;
    [SerializeField] Image SpeAttImg;
    [SerializeField] Slider SpeAttPorSlider;
    [SerializeField] Button SpeAutoAttButt;
    [SerializeField] private Gradient SpeAttDemoCol;
    [SerializeField] private GameObject GetSpeAttPorPnl;

    [Header("Jump Fonct Sec")]
    [SerializeField] Button JumpButt;
    [SerializeField] Slider JumpManaSlider;
    public float JumpDecreaseVal;
    public float AddJumpManaMul = 1, StartJumpManaAddRate;

    [SerializeField] HealthBar healthBar;
    [SerializeField] EffValText EffTextPref;
    [SerializeField] private ParticleSystem TransToPosEff;
    float JumpManaMaxVal = 100, JumpManaCount = 100;

    [Header("In Game Button Action")]
    [SerializeField] private GameObject ButtonsHolder;
    [SerializeField] private Button[] InGameActionButt;
    List<TranslatorText> ButtTexts = new List<TranslatorText>();
    List<Image> ButtImgs = new List<Image>();
    public List<ButtEventData> ActionsDesr = new List<ButtEventData>();

    [System.Serializable]
    public class ButtEventData
    {
        public UnityEvent Event;
        public Sprite ButtImg;
        public string EventDesc;
        public string EventData;
        public bool SafeModeEvent, IsOnMissEvent;
    }

    [Header("Player In Game EffSys")]
    [SerializeField] Button SpeEffButt;
    [SerializeField] Image EffImg;
    [SerializeField] TextMeshProUGUI EffCDTimeText;
    [SerializeField] Joystick InGameEffJoyStick;
    [SerializeField] Button InGameAutoAttButt;
    [SerializeField] ParticleSystem JoyStickSpeEffDemoSFX;
    [SerializeField] private Image MythicBuffImg;
    [SerializeField] private Gradient InGameEffDemoCol;
    string EffString;

    [Space]
    [SerializeField] Image[] BufferEffImgs;
    [SerializeField] private List<InGameEffData> InGameBuffersData;

    [Header("Level Data Up Bar Section")]
    [SerializeField] private GameObject LvlTypePnl;
    [SerializeField] private TranslatorText LevelTypeText, LevelNumText;
    [SerializeField] private Image LvlTypeIconImg;
    [SerializeField] InGameItemsDataMan ItemsManScrObj;

    [Header("Start Lvl Del Sec")]
    [SerializeField] private GameObject TapToStartObj, UpDownPnls;
    [SerializeField] private TranslatorText StartLevTimeText;

    [Header("Add Full Hp Effect Section")]
    [SerializeField] private AddFullHpSec AddFullHpSecData;
    public int FullHpEffNum;
    int PlaCurrHp, PlaMaxHp;

    [System.Serializable]
    public class AddFullHpSec
    {
        public Slider FullHpSlider;
        public Slider[] FullHpSliders;
        public Button AddFullHpButt;
        public GameObject AddFullHpPorPref;
        public AudioClip AddPorSFX, DestEffSFX;
        public ParticleSystem AddPorEff, AddFullHpEff;
    }

    [Header("Npc X Gadget Section")]
    [SerializeField] private GameObject BackToMCEff;
    [SerializeField] private Button CallNPCButt, CallGadgButt;

    [Header("Boss Section")]
    [SerializeField] private HealthBar[] BossHealthBar;
    List<EnemyHealth> BossDatas = new List<EnemyHealth>();
    private TranslatorText[] BossNameTexts;

    [Header("Low Hp Sec")]
    [SerializeField] private GameObject LowHpPnl;


    [Header("Pause Panel Sec")]
    [SerializeField] private ObjsAnimManager PauseAnim;
    [SerializeField] private AudioClip PauseBackGSFX;
    [SerializeField] private ObjsAnimManager ClosePauAnim;
    [SerializeField] private Button PauseButt, PlayButt, RestartButt, LeaveLvlButt;
    [SerializeField] private TextMeshProUGUI CoinsRew, ExpRew;

    [Header("Pointer Targets System")]
    [SerializeField] private RectTransform PointerPref;
    [SerializeField] GameObject PointerObjPref, PathFollObjPref;
    [SerializeField] private FaceObjsData[] ObjsData;
    public List<TargData> Targets = new List<TargData>();
    bool IsOnMission;
    public Camera MainCam;
    AudioSource CamAudSrc;
    public float borderSize = 100f;
    int GraphNum;

    public static PauseLvlMan instance;

    LvlCamManager CamMan;
    LvFinStarsCou StarsMan;
    InGameSpeItemsMan ItemsMan;
    LvlAudioManagement AudioMan;
    FinishingScreenAnimation FinScr;

    private void Awake()
    {
        instance = this;
        SetTargetData();

        AudioMan = FindObjectOfType<LvlAudioManagement>();
        PlaMan = FindObjectOfType<PlayerManager>();
        CamMan = FindObjectOfType<LvlCamManager>();
        StarsMan = FindObjectOfType<LvFinStarsCou>();
        MissMan = FindObjectOfType<InGameMissionsMan>();
        LvlMan = FindObjectOfType<LevelCounter>();
        ItemsMan = FindObjectOfType<InGameSpeItemsMan>();
        FinScr = FindObjectOfType<FinishingScreenAnimation>();
        AudioMan = FindObjectOfType<LvlAudioManagement>();

        PauseMan = FindObjectOfType<PauseLvlMan>();

        PlaMan.SetRespawnEff(RespawnEff);

        foreach (Button Butt in InGameActionButt)
        {
            Image[] Imgs = Butt.GetComponentsInChildren<Image>();
            Image Img = System.Array.Find(Imgs, img => img.gameObject != Butt.gameObject);

            ButtImgs.Add(Img);
            ButtTexts.Add(Butt.GetComponentInChildren<TranslatorText>());
        }

        GameObject Cam = GameObject.FindGameObjectWithTag("MainCamera");
        MainCam = Cam.GetComponent<Camera>();
        CamAudSrc = Cam.GetComponent<AudioSource>();
        JumpManaSlider.gameObject.SetActive(false);

        SetButtEven();

        StartAnim(ClosePauAnim);

        OpenLvlTypeBar(true);

        //ShowItemsButt.onClick.AddListener(OpenSpeItem);

        //For Add FullHp Effect
        AddFullHpSecData.AddFullHpButt.onClick.AddListener(AddFullHp);
        AddFullHpSecData.AddFullHpButt.gameObject.SetActive(false);
        AddFullHpSecData.FullHpSlider.maxValue = 100;

        foreach(Slider slider in AddFullHpSecData.FullHpSliders)
        {
            slider.value = 0;
            slider.maxValue = 100;
            slider.gameObject.SetActive(false);
        }

        BossNameTexts = new TranslatorText[BossHealthBar.Length];
        for(int Num = 0; Num < BossHealthBar.Length; Num++)
        {
            BossNameTexts[Num] = BossHealthBar[Num].GetComponentInChildren<TranslatorText>();
        }

        TransToPosEffButt.onClick.AddListener(TransportEvent);
        InGameEffObjSys[] Effs = FindObjectsOfType<InGameEffObjSys>(true);
        foreach (InGameEffObjSys Eff in Effs)
            if (Eff.GetobjType() == InGameEffObjSys.ObjType.TranspEff)
                InGameEff.Add(Eff);

        JumpSliderAnim = JumpManaSlider.gameObject.GetComponent<Animator>();
        JumpButt.onClick.AddListener(JumpAction);
        MovButtFonct ForMov = MovForButt.gameObject.AddComponent<MovButtFonct>();
        ForMov.SetMovDir(false);

        MovButtFonct BackMov = MovBackButt.gameObject.AddComponent<MovButtFonct>();
        BackMov.SetMovDir(true);

        LowHpPnlAnim = LowHpPnl.gameObject.GetComponent<Animator>();

    }


    public Queue<GameObject> TestPorPref = new Queue<GameObject>();
   public List<GameObject> TestPorPrefList = new List<GameObject>();
    private void Start()
    {
        // AddPoolObject("BackToMCEff", BackToMCEff);
        AddPoolObject("TransToPosEff", TransToPosEff.gameObject, true);
        AddPoolObject("AddPorEff", AddFullHpSecData.AddPorEff.gameObject, true);
        AddPoolObject("AddFullHpEff", AddFullHpSecData.AddFullHpEff.gameObject, true);

        TestPorPref = AddPoolObject("AddFullHpPorPref", AddFullHpSecData.AddFullHpPorPref, false);
        PauseLvlMan pauseMan =  FindObjectOfType<PauseLvlMan>();
        for (int Num = 0; Num < TestPorPref.Count; Num++)
        {
            KnockObjEff Eff = TestPorPref.ElementAt(Num).AddComponent<KnockObjEff>();
            TestPorPrefList.Add(TestPorPref.ElementAt(Num).gameObject);
            ObjList.Add(Eff);
            Eff.Initialize(true);
            IsOn = true;
        }

        foreach (FaceObjsData Data in ObjsData)
        {
            Queue<GameObject> Objs = PlaMan.AddPoolObject("FollPointer" + Data.objType.ToString(),
                Data.FollTargObj, 10);
            for(int i = 0; i < Objs.Count; i++)
            {
                PathFinderSys Sys = Objs.ElementAt(i).AddComponent<PathFinderSys>();
                Sys.Initialize(Data.objType);
            }
        }

        GraphNum = PlaMan.AddGraph(10, "Pointer FollSys");

        healthBar.Initialize();
        foreach (HealthBar BossBar in BossHealthBar)
        {
            BossBar.Initialize();
            BossBar.gameObject.SetActive(false);
        }

        JoyStickSpeEffDemoSFX.Stop();

        EffTypeData[] EffTypeDatas = InGameEffDataMan.effTypeData;

        for (int i = 0; i < EffTypeDatas.Length; i++)
        {
            GameObject EffObj = null;
            if (EffTypeDatas[i].IsMATEff)
            {
                EffObj = Instantiate(InGameEffVFXPref.gameObject, Vector2.zero, Quaternion.identity);
                ParticleSystemRenderer VFX = EffObj.GetComponent<ParticleSystemRenderer>();
                VFX.material = EffTypeDatas[i].EffectMAT;
                AddPoolObject("HealthBarEff" + EffTypeDatas[i].EffType.ToString(), EffObj, false);
                EffObj.gameObject.SetActive(false);
            }
            else if (EffTypeDatas[i].IsVFXEff)
            {
                EffObj = EffTypeDatas[i].EffVFX.gameObject;
                AddPoolObject("HealthBarEff" + EffTypeDatas[i].EffType.ToString(), EffObj, false);
            }
        }
    }

    private Queue<GameObject> AddPoolObject(string tag, GameObject Pref, bool IsSFXEff)
    {
        return PlaMan.AddPoolObject(tag, Pref, 25, IsSFXEff);
    }

    private GameObject CallPoolObject(string Tag, Vector3 Pos, bool IsSFX = false, AudioClip Clip = null)
    {
        return PlaMan.CallPoolObject(Tag, Pos, Quaternion.identity, IsSFX, Clip, true);
    }

    public void IsGetDam()
    {
        SetActiveEff(GetDamPnl);
    }

    Movements2D PlaMov;
    PlayerAttack PlaAtt;
    Health PlaHp;
    AttJoyStickSys JoyData;

    DailyQuestSys QuestMan;
    LevelCounter LvlMan;
    public void SetMC(GameObject player, PlayerData MainObjData, int CharaLvl)
    {
        if(QuestMan == null) QuestMan = FindObjectOfType<DailyQuestSys>();
        if(LvlMan == null) LvlMan = FindObjectOfType<LevelCounter>();
        if(PlaMan == null) PlaMan = FindObjectOfType<PlayerManager>();

        Player = player;
        healthBar.SetBarObj(player);

        NorAutoAttButt.gameObject.SetActive(true);
        CloseNorAutoAttButt.gameObject.SetActive(false);

        AutoAttButt.gameObject.SetActive(true);
        AutoAttSlider.gameObject.SetActive(true);
        SpeAttImg.gameObject.SetActive(true);

        PlayerManager.ObjectData Data = PlaMan.GetPoolObjectInGameData(player);
        PlaAtt = Data.PlaAtt;

        List<InGameEffData> BufferEff = new List<InGameEffData>();
        foreach(PlayerData.GameEffData EffData in ItemsManScrObj.InGameEffData)
        {
            if (QuestMan.PrefPlayerInGameSpeEff(MainObjData, EffData.EffName))
            {
                for (int i = 0; i < InGameBuffersData.Count; i++)
                    if(EffData.EffName == InGameBuffersData[i].EffectNameKey)
                    {
                        BufferEffImgs[i].sprite = EffData.EffImg;
                        BufferEffImgs[i].gameObject.SetActive(true);
                        BufferEff.Add(InGameBuffersData[i]);
                    }
            }
        }

        PlaAtt.InitializeSrc(healthBar, MainObjData, CharaLvl, BufferEff);

        SpeEffButt.gameObject.SetActive(false);
        //Searching The Select Chara Eff
        for(int i = 0; i < MainObjData.InGameSpeEff.Length; i++)
        {
            if (QuestMan.PrefPlayerInGameSpeEff(MainObjData, MainObjData.InGameSpeEff[i].EffName))
            {
                CDTime = MainObjData.InGameSpeEff[i].EffCD;
                IsInGameEff = true;
                SpeEffButt.gameObject.SetActive(true);
                EffImg.sprite = MainObjData.InGameSpeEff[i].EffImg;
                EffString = MainObjData.InGameSpeEff[i].EffName;
                SpeEffButt.onClick.RemoveAllListeners();
                SpeEffButt.onClick.AddListener(() => InGameEffFonct().Invoke());
                break;
            }
        }

        MythicBuffImg.gameObject.SetActive(false);
        //Searching The Select Chara Eff
        for (int i = 0; i < MainObjData.InGameMythicEff.Length; i++)
        {
            if (QuestMan.PrefPlayerInGameSpeEff(MainObjData, MainObjData.InGameMythicEff[i].EffName))
            {
                MythicBuffImg.gameObject.SetActive(true);
                MythicBuffImg.sprite = MainObjData.InGameMythicEff[i].EffImg;
                PlaAtt.InGameEffectCall(MainObjData.InGameMythicEff[i].EffName);
                break;
            }
        }

        LvlMan.SetMCHealthBar(healthBar);

        PlaHp = Data.Hp;
        PlaHp.SetHpBar(healthBar, CharaLvl);

        JoyData = Data.JoyData;

        PlaMov = Data.Mov;
        PlaMov.SetHpBar(healthBar);

        PlaAtt.IsAttData();

        CloseNorAutoAttButt.onClick.RemoveAllListeners();
        CloseNorAutoAttButt.onClick.AddListener(() => AutoAttEff(false));

        AutoAttButt.onClick.RemoveAllListeners();
        AutoAttButt.onClick.AddListener(() => AutoAttEff(true));
    }

    public void SetAttackData(EnemuAttData NorAttData, EnemuAttData SpeAttData, EnemuAttData InGameAttData, GameObject MC)
    {
        if(MC == Player)
        {
            NorAutoAttButt.onClick.RemoveAllListeners();
            NorAutoAttButt.onClick.AddListener(() => PlaAtt.AutoAttack(NorAttData, true));

            SpeAutoAttButt.onClick.RemoveAllListeners();
            SpeAutoAttButt.onClick.AddListener(() => PlaAtt.AutoAttack(SpeAttData, false));

            InGameAutoAttButt.onClick.RemoveAllListeners();
            InGameAutoAttButt.onClick.AddListener(() => PlaAtt.AutoAttack(InGameAttData, false));

            NorAttEvent.RemoveAllListeners();
            SpeAttEvent.RemoveAllListeners();

            NorAttEvent.AddListener(() => PlaAtt.IsInGameCallAttack(NorAttData));
            SpeAttEvent.AddListener(() => PlaAtt.IsInGameCallAttack(SpeAttData));
        }
    }

    private UnityEvent InGameEffFonct()
    {
        UnityEvent SpeEffEvent = new UnityEvent();
        SpeEffEvent.AddListener(() => PlaAtt.InGameEffectCall(EffString));
        SpeEffEvent.AddListener(() => StartEff = true);
        SpeEffEvent.AddListener(() => CDTimCount = CDTime);
        SpeEffEvent.AddListener(() => SpeEffButt.interactable = false);

        return SpeEffEvent;

    }

    private void AutoAttEff(bool IsAutoAtt)
    {
        AutoAttSlider.gameObject.SetActive(IsAutoAtt);
        PlaAtt.IsAutoAttSys(IsAutoAtt);
        SetAutoAttBool(IsAutoAtt);
        if(IsAutoAtt) 
        {
           AutoAttButt.gameObject.SetActive(false);
           CloseNorAutoAttButt.gameObject.SetActive(true);
       }
       else
        {
           AutoAttButt.gameObject.SetActive(true);
           CloseNorAutoAttButt.gameObject.SetActive(false);
       }

    }

    public void AddSpeAttVal(float Val)
    {
        SpeAttPorSlider.value = Val;
    }

    public void IsCallSpeAtt()
    {
           SpeAttPorSlider.value = 0;;
     }

    public void IsSpeEff(bool IsSpeeff)
    {
        if (IsSpeeff)
        {
            IsSpeAttEff.Play();
            SpeAttImg.gameObject.SetActive(false);
            SpeAttPorSlider.gameObject.SetActive(false);
        }
        else
        {
            IsSpeAttEff.Stop();
            SpeAttImg.gameObject.SetActive(true);
           SpeAttPorSlider.gameObject.SetActive(true);
        }
    }

    UnityEvent NorAttEvent = new UnityEvent(); 
    UnityEvent SpeAttEvent = new UnityEvent();
    private void JoyStickMan(Joystick Joy, EnemuAttData Data, Gradient DemoCol, Gradient CantAttCol, EnemuAttData.AttackSys AttSys, 
        Button AutoAttButt, UnityEvent JoyStickEvent)
    {
        if(Mathf.Abs(Joy.Horizontal) > 0 || Mathf.Abs(Joy.Vertical) > 0)
        {
            JoyData.SetJoyStickData(Joy, Data, DemoCol, CantAttCol, AttSys, JoyStickEvent);
            AutoAttButt.gameObject.SetActive(false);
        }
        else AutoAttButt.gameObject.SetActive(true);
    }

    float CDTime = 15f, CDTimCount;
    public bool StartEff, IsInGameEff;
    private void EffCDMan()
    {
        if (PlaAtt == null)
            return;

        if (IsInGameEff)
        {
            if (StartEff)
            {
                CDTimCount -= Time.deltaTime;
                SpeEffButt.gameObject.SetActive(true);
                SpeEffButt.interactable = false;
                InGameEffJoyStick.gameObject.SetActive(false);
                if (CDTimCount <= 0)
                {
                    EffCDTimeText.gameObject.SetActive(false);
                    StartEff = false;
                }
                else
                {
                    InGameEffJoyStick.gameObject.SetActive(false);
                    EffCDTimeText.gameObject.SetActive(true);
                    EffCDTimeText.text = CDTimCount.ToString("F0");
                }
            }
            else
            {
                var inGameData = PlaAtt.GetInGameEffData(EffString);
                    EffCDTimeText.gameObject.SetActive(false);
                if (inGameData != null)
                {
                    if (inGameData.IsJoyStickEff)
                    {
                        InGameEffJoyStick.gameObject.SetActive(true);
                        SpeEffButt.gameObject.SetActive(false);
                        InGameEffJoyStick.enabled = PlaAtt.CanCallEffect(EffString);
                        JoyStickMan(InGameEffJoyStick, inGameData.CallAttData, InGameEffDemoCol, CantAttCol,
                            EnemuAttData.AttackSys.none, InGameAutoAttButt, InGameEffFonct());
                    }
                    else
                    {
                        InGameEffJoyStick.gameObject.SetActive(false);
                        SpeEffButt.interactable = PlaAtt.CanCallEffect(EffString);
                    }
                }
            }
            var inGameData2 = PlaAtt.GetInGameEffData(EffString);
            if (inGameData2 != null && inGameData2.IsJoyStickEff)
            {
               // InGameEffJoyStick.gameObject.SetActive(true);
               // SpeEffButt.gameObject.SetActive(false);
            }
            else
            {
               // InGameEffJoyStick.gameObject.SetActive(false);
              //  SpeEffButt.gameObject.SetActive(true);
            }
        }
        else
        {
            InGameEffJoyStick.gameObject.SetActive(false);
            SpeEffButt.gameObject.SetActive(false);
        }
    }

    public void StartEffCD()
    {
        StartEff = true;
        CDTimCount = CDTime;
    }

    public void AttChangedEff(bool ShowEff)
    {
        if(ShowEff)
            JoyStickSpeEffDemoSFX.Play();
        else
            JoyStickSpeEffDemoSFX.Stop();
    }

    public void SetAutoAttBool(bool IsAutoAtt)
    {
        if (IsAutoAtt)
        {
            NorAutoAttButt.gameObject.SetActive(false);
           CloseNorAutoAttButt.gameObject.SetActive(true);
        }
        else
        {
            NorAutoAttButt.gameObject.SetActive(true);
            CloseNorAutoAttButt.gameObject.SetActive(false);
        }
    }

    public EffValText GetEffText()
    {
        return EffTextPref;
    }

    public void ReadText(TranslatorText Text, string text)
    {
        Text.ReadTextFile(null, text);
    }

    public void NotEnoughAmmo()
    {
        AudioClip Clip = ItemsManScrObj.GetSFX(InGameItemsDataMan.InGameSFXType.NotEnoAmmo);
        if (Clip != null)
            AudioMan.ButtonXCamSFX(Clip);
    }

    public void TransfEff()
    {

    }

    float SliderVal, ManaCount;
    bool IsJumping, CantAddmana;
     Animator JumpSliderAnim;
    private void JumpAction()
    {
        if(JumpManaCount >= JumpDecreaseVal)
        {
           PlaMov.JumpBufferDet();
            if (PlaMov.IsCanJump())
            {
                IsStartJumping();
            }
            else
            {
               JumpSliderAnim.SetTrigger("CantJump");
            }
        }
        
         else
         {
               JumpSliderAnim.SetTrigger("CantJump");
                ManaCount = 0;
                CantAddmana = true;
         }
    }

    public void IsStartJumping()
    {
           SliderVal = JumpManaCount;
           JumpSliderAnim.SetTrigger("Jump");

           JumpManaCount -= JumpDecreaseVal;
           JumpManaSlider.gameObject.SetActive(true);
                IsJumping = true;
                ManaCount = 0;
                CantAddmana = true;
                PlaMov.IsCallJump();
    }

    private void JumpingMan()
    {
        if (IsJumping)
        {
            JumpManaSlider.value = SliderVal;
            float Rate = StartJumpManaAddRate;
            SliderVal -= Time.deltaTime * (Rate * 2);
            if(SliderVal <= JumpManaCount)
            {
                JumpManaSlider.value = JumpManaCount;
                IsJumping = false;
            }
            JumpManaSlider.gameObject.SetActive(true);
        }

        if (CantAddmana)
        {
            ManaCount += Time.deltaTime;
            if(ManaCount >= StartJumpManaAddRate)
            {
                ManaCount = 0;
                CantAddmana = false;
            }
        }
        else
        {
            if(JumpManaCount < JumpManaMaxVal)
            {
                JumpManaCount += Time.deltaTime * AddJumpManaMul;
                JumpManaSlider.value = JumpManaCount;
            }
            else
            {
                JumpManaSlider.gameObject.SetActive(false); 
                JumpManaSlider.value = JumpManaMaxVal;
            }
        }
    }

    private void Update()
    {
        // Ensure PlayerManager is available
        if (PlaMan == null)
            return;

        Player = PlaMan.GetMC();

        if (Player == null)
            return;

        if (Player != null)
        {
            if(StartDel)
                StartLvlDelMan();

            if (!PauseSystem)
            {
               // ActionButtMan();
                CamRangeCheck();

                //For Pointer Obj Data
                if (SelTarg.Count > 0)
                {
                    for (int i = SelTarg.Count - 1; i >= 0; i--)
                    {
                        var targ = SelTarg[i];
                        if (targ == null || targ.Target == null)
                        {
                            // entr�e invalide : la retirer pour �viter NRE r�p�t�s
                            SelTarg.RemoveAt(i);
                            continue;
                        }
                        if (targ.PointerObj != null)
                            ArrowPointerSys(targ);
                    }
                }
            }
            JumpingMan();

            AddHpObjsMan();
            //PathsManager();
            PointersMan();

            EffCDMan();

            // Only call joystick/attack methods if player attack component initialized
            if (PlaAtt != null)
            {
                JoyStickMan(NorAttJoyStick, PlaAtt.GetAttData(EnemuAttData.AttackSys.NormalAttack), AttDemoCol, CantAttCol,
                    EnemuAttData.AttackSys.NormalAttack, NorAutoAttButt, NorAttEvent);
            }

            JoyStickMan(SpeAttJoyStick, PlaAtt.GetAttData(EnemuAttData.AttackSys.SpecialAttack), SpeAttDemoCol, CantAttCol,
                EnemuAttData.AttackSys.SpecialAttack, SpeAutoAttButt, SpeAttEvent);
        }
    }

    public void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    private void TextTrans(TranslatorText Text, string Key)
    {
        Text.ReadTextFile(null, Key);
    }

    private void SetButtEven()
    {
        PauseButt.onClick.AddListener(PauseGame);
        PlayButt.onClick.AddListener(ContinueGame);


        RestartButt.onClick.RemoveAllListeners();
        LeaveLvlButt.onClick.RemoveAllListeners();
        RestartButt.onClick.AddListener(() => LvlMan.RestartLvl());
        LeaveLvlButt.onClick.AddListener(() => LvlMan.GoToMainMenu());
    }

    //===============Pause Section===============
    public void PauseSys(bool StopGameTime, bool Pausesys, bool IsPausePnls = true)
    {
        PauseSystem = Pausesys;
        //MissMan.PauseMiss(Pausesys);

        AudioMan.PauseSFX(Pausesys);
        AudioMan.StopUnscTime(StopGameTime);

        if (!StopGameTime)
            Time.timeScale = 1;
        else
            Time.timeScale = 0;

        StarsMan.PauseSystem(Pausesys, IsPausePnls);

        bool CloseBool = false;

       if(CamAudSrc == null)
       {
           GameObject Cam = GameObject.FindGameObjectWithTag("MainCamera");
           MainCam = Cam.GetComponent<Camera>();
           CamAudSrc = Cam.GetComponent<AudioSource>();
        }

        if (Pausesys)
        {
            CamAudSrc.volume = .4f;
        }
        else
        {
            CamAudSrc.volume = 1f;
        }

     if(IsPausePnls)
     {
          ItemsMan.PauseSystem(Pausesys);
          if (Pausesys)
          {
            CloseBool = false;
          }
          else
          {
            CloseBool = true;
          }
            GamePlaySection.SetActive(CloseBool);
            ButtonsHolder.SetActive(CloseBool);
      }
      else CloseBool = true;



        if (Targets.Count > 0)
        {
            for (int i = 0; i < Targets.Count; i++)
            {
                if (Targets[i].PointerObj != null)
                    Targets[i].PointerObj.SetActive(CloseBool);
                if (Targets[i].TargPointer != null)
                    Targets[i].TargPointer.gameObject.SetActive(CloseBool);
            }
        }
        PlaMan.StopMainChara(Pausesys);
    }


    // ========================Boss Section==============
    public HealthBar SetBossHpBar(EnemyData BossData, EnemyHealth Boss)
    {
        bool CantAdd = false;
        HealthBar HpBar = null;
        if(BossDatas.Count > 0)
        {
            for(int i = 0; i < BossDatas.Count; i++)
            {
                if(Boss == BossDatas[i])
                {
                    CantAdd = true;
                    HpBar = BossHealthBar[i];
                    break;
                }
            }
        }

        if (!CantAdd)
        {
            BossDatas.Add(Boss);
            HpBar = BossHealthBar[BossDatas.Count - 1];
        }

        for (int i = 0; i < BossDatas.Count; i++)
        {
            string BossName = BossData.ObjData.ObjNameKey;
            TextTrans(BossNameTexts[i], BossName);
        }
        if(BossDatas.Count >= 1)
            for (int i = 0; i < BossDatas.Count; i++)
                BossHealthBar[i].gameObject.transform.localScale = new Vector2(.65f, .65f);

        OpenBossHpBar(Boss, false);
        HpBar.SetBarObj(Boss.gameObject);
        return HpBar;
    }

    public void CloseBossHpBar(EnemyHealth BossHp)
    {
        for(int i = 0; i < BossDatas.Count; i++)
        {
            if (BossHp == BossDatas[i])
            {
                BossHealthBar[i].gameObject.SetActive(false);
                BossHealthBar[i].CloseHpSlider();
                BossDatas.Remove(BossHp);
                break;
            }
        }
        if (BossDatas.Count < 1)
            for (int i = 0; i < BossDatas.Count; i++)
                BossHealthBar[i].gameObject.transform.localScale = new Vector2(1f, 1f);
    }

    List<HealthBar> SetActibeHp = new List<HealthBar>();
    public void OpenBossHpBar(EnemyHealth BossHp, bool IsSetActive)
    {
        if (BossDatas.Count > 0)
        {
            for (int i = 0; i < BossDatas.Count; i++)
            {
                if (BossHp == BossDatas[i])
                {
                    if (IsSetActive)
                        SetActibeHp.Add(BossHealthBar[i]);
                    else
                        SetActibeHp.Remove(BossHealthBar[i]);

                    BossHealthBar[i].gameObject.SetActive(IsSetActive);
                    break;
                }
            }
        }
        Vector2 Scale = new Vector2();
        if(SetActibeHp.Count > 0)
        {
            if (SetActibeHp.Count > 1)
                Scale = new Vector2(.5f, 1f);
            else Scale = new Vector2(1f, 1f);

            for (int i = 0; i < BossDatas.Count; i++)
                BossHealthBar[i].gameObject.transform.localScale = Scale;
        }

    }

    //===============Transport To Place Effect Section========
    public void TransToPoseff(Vector2 Pos, GameObject Player)
    {
        CallPoolObject("TransToPosEff", Player.transform.position);
        Player.transform.position = Pos;
    }

    //==========================Level Type Bar Effect Section==================

    public void OpenLvlTypeBar(bool IsOpen)
    {
        LvlTypePnl.SetActive(IsOpen);
    }

    //=============================Start Lvl Delay=============================

   public bool StartDel, SkipAnimLook;
    float StartDelay = 5f;

    public void InitializeScr(LevelData levelData, bool IsStartDel)
    {
        ReadText(LevelTypeText, levelData.Leveltype.ToString());
        if(levelData.Leveltype == LevelData.LevelType.NormalLevel || levelData.Leveltype == LevelData.LevelType.MissionTypeLevel)
            ReadText(LevelNumText, "<_Level> <" + levelData.levelNum.ToString() + ">");
        if (levelData.Leveltype == LevelData.LevelType.DomainLvlType)
        {
            int DomLvlKey = QuestMan.PrefDomainLvlTypeNum(levelData.domainData.LvlDataName, false);
            ReadText(LevelNumText, "_" + levelData.domainData.lvlsData[DomLvlKey].LvlName);
        }
        else if (levelData.Leveltype == LevelData.LevelType.BossLevel)
        {
            int BossLvlKey = QuestMan.PrefSelBossLvlType(levelData.BossData.LvlDataName, false);
            ReadText(LevelNumText, "_" + levelData.BossData.lvlsData[BossLvlKey].LvlName);
        }
        else LevelNumText.gameObject.SetActive(false);

        for (int i = 0; i < ItemsManScrObj.LvlTypeIconsDatas.Length; i++)
        {
            if (ItemsManScrObj.LvlTypeIconsDatas[i].LvlType == levelData.Leveltype)
            {
                LvlTypeIconImg.sprite = ItemsManScrObj.LvlTypeIconsDatas[i].LvlTypeIcon;
                break;
            }
        }
        StartDel = IsStartDel;
    }

    private void StartLvlDelMan()
    {
        if (!SkipAnimLook)
        {
            StartDelay -= Time.deltaTime;
            LvlTypePnl.SetActive(true);
                UpDownPnls.SetActive(true);

            ReadText(StartLevTimeText, "<Start level in:> <" + StartDelay.ToString("F0") + ">");

            if (StartDelay <= 0)
            {
                StartLevTimeText.gameObject.SetActive(false);
                TapToStartObj.SetActive(true);
                SkipAnimLook = true;
            }
            else
            {
                StartLevTimeText.gameObject.SetActive(true);
                TapToStartObj.SetActive(false);
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                StartLevTimeText.gameObject.SetActive(false);
                TapToStartObj.SetActive(false);
                UpDownPnls.SetActive(false);

                PlaMan.InitializeScrp();
                OpenLvlTypeBar(false);

                CamMan.CamSetFollChara(Player.gameObject);
            LvlTypePnl.SetActive(false);
                StartDel = false;
            }
        }
    }

    //=============================Low Hp Section=============================

    Animator LowHpPnlAnim;
    public void IsLowHp(bool IsLowHp, float Por)
    {
        LowHpPnl.SetActive(IsLowHp);
        LowHpPnlAnim.speed = 1 + (1 - Por);
    }

    //==========================In Game Buttons Action ================================

    public void ActionButtSet(UnityEvent Action, string ActionDesr, string ActionData, bool IsSafeMode, GameObject ColObj, 
         bool IsNotOnMissMode, Sprite ButtImg)  // Add Action Desr Parametre As Strig Here
    {
        GameObject Player = PlaMan.GetMC();
        if(Player == ColObj)
            ButtActionsSys(Action, ActionDesr, ActionData, IsSafeMode, IsNotOnMissMode, ButtImg);
        ActionButtMan();
    }

    public void ActionButtClose(string ActionData, GameObject ColObj)
    {
        GameObject Player = PlaMan.GetMC();
        if (Player == ColObj || ColObj == null)
            ButtActionOutSys(ActionData);
        ActionButtMan();
    }

    private void ButtActionsSys(UnityEvent Action, string ActionName, string ActionData, bool IsSafeMode, bool IsNotOnMissMode, 
        Sprite ActionImg)
    {
        bool CantAdd = false;
        ButtEventData Data = new ButtEventData();

        if (ActionsDesr.Count > 0)
        {
            for (int i = 0; i < ActionsDesr.Count; i++)
            {
                if (ActionsDesr[i].EventData == ActionData)
                {
                    Data = ActionsDesr[i];
                    CantAdd = true;
                    break;
                }
            }
        }
        Data.Event = Action;
        Data.EventDesc = ActionName;
        Data.EventData = ActionData;
        Data.ButtImg = ActionImg;
        Data.SafeModeEvent = IsSafeMode;
        Data.IsOnMissEvent = IsNotOnMissMode;

        if (!CantAdd)
            ActionsDesr.Add(Data);

        SettingButt();
    }

    private void ButtActionOutSys(string ActionData)
    {
        for (int i = 0; i < ActionsDesr.Count; i++)
        {
            if (ActionsDesr[i].EventData == ActionData)
            {
                ActionsDesr.Remove(ActionsDesr[i]);
                InGameActionButt[i].onClick.RemoveAllListeners();
                return;
            }
        }
    }

    private void ActionButtMan()
    {
        if(ActionsDesr.Count > 0)
        {
            ButtonsHolder.SetActive(true);
            for (int i = 0; i < ActionsDesr.Count; i++)
            {
                InGameActionButt[i].gameObject.SetActive(true);
            }
            for(int Num = ActionsDesr.Count; Num < InGameActionButt.Length; Num++)
            {
                InGameActionButt[Num].gameObject.SetActive(false);
                InGameActionButt[Num].onClick.RemoveAllListeners();
            }
        }
        else
        {
            for(int i = 0; i < InGameActionButt.Length; i++)
            {
                InGameActionButt[i].gameObject.SetActive(false);
                InGameActionButt[i].onClick.RemoveAllListeners();
            }
            ButtonsHolder.SetActive(false);
        }
    }

    private void SettingButt()
    {
        for(int Num = 0; Num < InGameActionButt.Length; Num++)
        {
            InGameActionButt[Num].onClick.RemoveAllListeners();
        }
        for (int i = 0; i < ActionsDesr.Count; i++)
        {
            ButtTexts[i].ReadTextFile(null, ActionsDesr[i].EventDesc);
            ButtImgs[i].gameObject.SetActive(true);
            if (ActionsDesr[i].ButtImg != null)
                ButtImgs[i].sprite = ActionsDesr[i].ButtImg;
            else
                ButtImgs[i].gameObject.SetActive(false);
            SetButtFonct(i, ActionsDesr[i].SafeModeEvent, ActionsDesr[i].IsOnMissEvent);
        }
    }

    private void SetButtFonct(int Num, bool IsSafeMode, bool IsNotOnMissMode)
    {
        InGameActionButt[Num].onClick.AddListener(() => ActionButtSys(ActionsDesr[Num].Event, IsSafeMode, IsNotOnMissMode));
    }

    private void ActionButtSys(UnityEvent Action, bool IsSafeMode, bool IsOnMiss)
    {
        if (IsSafeMode || IsOnMiss)
            PlaMan.PlayerModeCheck(Action, IsSafeMode, IsOnMiss);
        else
            Action.Invoke();
        SettingButt();
    }

    //-------------------Pause Game Eve-------------------
    private void PauseGame()
    {
        StartAnim(PauseAnim);
        OpenLvlTypeBar(true);
        FinScr.ShowItemsPnl(true);
        PauseSys(true, true, false);

        if (PlaMan.GetLvlData().Leveltype == LevelData.LevelType.TutoLvlType)
        {
            LeaveLvlButt.gameObject.SetActive(false);
            RestartButt.gameObject.SetActive(false);
        }
        else
        {
            RestartButt.gameObject.SetActive(PlaMan.GetLvlData().Leveltype != LevelData.LevelType.TestCharaRoom);

            LeaveLvlButt.gameObject.SetActive(true);
        }
    }

    //-------------------Continue Game Sys----------------------

    private void ContinueGame()
    {
       StartAnim(ClosePauAnim);
        OpenLvlTypeBar(false);
        FinScr.ShowItemsPnl(false);
        PauseSys(false, false);
    }

    //=============================Arrow Pointer Section====================


    [System.Serializable]
    public class FaceObjsData
    {
        public ObjsType objType;
        public Sprite PointerImg;
        public GameObject FollTargObj;
    }

    public enum ObjsType
    {
        MainNPCTalk,
        SideQuest,
        MissStep,
        Chest,
        EnemyXDanger
    }

    public List<TargData> SelTarg = new List<TargData>();

    [System.Serializable]
    public class TargData
    {
        public GameObject Target;

        public ObjsType objType;
        public GameObject PointerObj;
        public SpriteRenderer PointerImg;

        [Header("UI Pointer Obj Pref")]
        public GameObject PointerObjPref;
        public RectTransform TargPointer, TargPoiImg;
        public Image PointerUIImg;
        public Button ClickButtSFXData;
    }

    //==================================Simple Way For Pointer System================================================================

    public List<PointerGameData> PointersData = new List<PointerGameData>();
    [System.Serializable]
    public class PointerGameData
    {
        public GameObject Target;
        public TargData targData;

        public bool IsPointerSys;
    }

    GameObject PointerObjPrefHold, PointerPrefHold;

    public void SetInGameTargSimple(GameObject Target, bool IsActive, ObjsType objType, bool IsPointerSys, Sprite PointerImg,
        bool IsTargImg, Sprite TargetImg)
    {
        if (IsActive && Target != null)
        {
            bool CanAdd = true;
            if (PointersData.Count > 0)
                foreach (PointerGameData data in PointersData)
                    if (data.Target == Target)
                        CanAdd = false;
            if (CanAdd)
            {
                Targets[0].Target = Target;
                if (IsTargImg)
                {
                    Targets[0].PointerObj.SetActive(true);
                    Targets[0].PointerObjPref.SetActive(true);
                    Targets[0].PointerObj.transform.parent = Target.transform;
                    Targets[0].PointerObj.transform.position = Vector3.zero;
                    Targets[0].PointerObj.transform.localScale = Vector3.one;
                    Targets[0].PointerImg.sprite = TargetImg;
                }

                if (IsPointerSys)
                {
                    Targets[0].PointerUIImg.sprite = PointerImg;
                }
                RoomTarg.Add(Target);

                PointerGameData Data = new PointerGameData();
                Data.IsPointerSys = IsPointerSys;
                Data.Target = Target;
                Data.targData = Targets[0];
                PointersData.Add(Data);

                Targets.Remove(Targets[0]);
            }
        }
        else
        {
            if (PointersData.Count > 0)
            {
                for (int i = 0; i < PointersData.Count; i++)
                {
                    if (PointersData[i].Target == Target)
                    {
                        Targets[i].PointerObj.SetActive(false);
                        Targets[i].PointerObjPref.SetActive(false);
                        Targets[i].PointerObj.transform.parent = PointerObjPrefHold.transform;
                        if(PointersData[i].IsPointerSys) Targets[i].PointerObjPref.transform.parent = PointerObjPref.transform;
                        Targets[i].PointerImg.sprite = null;
                        Targets[i].PointerUIImg.sprite = null;
                        Targets.Add(PointersData[i].targData);
                        break;
                    }
                }
            }
        }
    }

    private void PointersMan()
    {
        if(PointersData.Count > 0)
        {
            foreach (PointerGameData Data in PointersData)
                if (Data.IsPointerSys)
                    ArrowPointerSys(Data.targData);
        }
        foreach (TargData data in Targets)
        {
            data.PointerObj.SetActive(false);
            data.PointerObjPref.SetActive(false);
        }
    }


    //==================================Hard Way Fr Pointer System (With Flesh System and Butt That Show Road Sys======================================

    private void SetTargetData()
    {
        PointerObjPrefHold = new GameObject("PointerObjPrefHold");
        PointerObjPrefHold.transform.parent = this.transform;
        PointerObjPrefHold.transform.localScale = Vector2.one;
        PointerObjPrefHold.transform.localPosition = Vector3.zero;

       PointerPrefHold = new GameObject("PointerPrefHold");
        PointerPrefHold.transform.parent = this.transform;
        PointerPrefHold.transform.localScale = Vector2.one;
        PointerPrefHold.transform.localPosition = Vector3.zero;

        for (int i = 0; i < 30; i++)
        {
            TargData Data = new TargData();

            GameObject PoinObj = Instantiate(PointerObjPref, Vector2.zero, Quaternion.identity);
            Data.PointerObj = PoinObj;
            PoinObj.transform.SetParent(PointerObjPrefHold.transform);
            PoinObj.transform.localScale = Vector2.one;
            Data.PointerImg = PoinObj.GetComponent<SpriteRenderer>();

            GameObject Pointer = Instantiate(PointerPref.gameObject, Vector2.zero, Quaternion.identity);
            Pointer.transform.SetParent(PointerPrefHold.transform);
            Pointer.transform.localScale = Vector2.one;
            Data.PointerObjPref = Pointer;
            Data.TargPointer = Pointer.GetComponent<RectTransform>();
            Data.TargPoiImg = Pointer.transform.GetChild(0).GetComponentInChildren<RectTransform>();
            Data.PointerUIImg = Pointer.GetComponent<Image>();
            Data.ClickButtSFXData = Pointer.GetComponentInChildren<Button>();

            Data.PointerObj.SetActive(false);
            Data.TargPointer.gameObject.SetActive(false);

            Targets.Add(Data);
        }
    }

    public bool IsAdd;
    public void SetInGameTarg(GameObject Target, bool IsActive, ObjsType objType)
    {
        if (IsActive)
        {
            for (int i = 0; i < ObjsData.Length; i++)
            {
                if (objType == ObjsData[i].objType)
                {
                    TargData Data = new TargData();
                    Data = Targets[0];
                    Data.objType = objType;
                    Targets.RemoveAt(0);

                    Data.Target = Target;
                    Targets.Add(Data);
                    SelTarg.Add(Data);
                    break;
                }
            }
        }
        else
        {
            if (Targets.Count > 0)
            {
                for (int i = 0; i < Targets.Count; i++)
                {
                    if (Targets[i].Target == Target)
                    {
                        if (Targets[i].TargPointer != null)
                        {
                            Targets[i].PointerObj.SetActive(IsActive);
                            Targets[i].TargPointer.gameObject.SetActive(IsActive);
                            Targets[i].Target = null;
                            SelTarg.Remove(Targets[i]);
                            for (int Num = 0; Num < RoomTarg.Count; Num++)
                                if (RoomTarg[Num] == Target)
                                    RoomTarg.Remove(Target);
                            break;
                        }
                    }
                }
            }
        }
    }

    private List<GameObject> RoomTarg = new List<GameObject>();
    public void SetInRoomPointerTarg(GameObject Target, bool IsActive)
    {
        if (IsActive)
        {
            for (int i = 0; i < RoomTarg.Count; i++)
            {
                if (RoomTarg[i] == Target)
                    return;
            }

            for (int i = 0; i < Targets.Count; i++)
            {
                if (Targets[i].Target == Target)
                {
                    Targets[i].PointerObj.transform.parent = Target.transform;

                    Targets[i].PointerObj.SetActive(IsActive);
                    Targets[i].TargPointer.localScale = Vector3.one;
                    Targets[i].TargPointer.gameObject.SetActive(IsActive);

                    if (Targets[i].objType != ObjsType.EnemyXDanger)
                    {
                        Targets[i].ClickButtSFXData.onClick.RemoveAllListeners();
                        Targets[i].ClickButtSFXData.onClick.AddListener(() => FollTargSys(Target));
                    }

                    for (int Num = 0; Num < ObjsData.Length; Num++)
                    {
                        if (Targets[i].objType == ObjsData[Num].objType)
                            Targets[i].PointerImg.sprite = ObjsData[Num].PointerImg;
                    }
                    RoomTarg.Add(Target);
                }
            }
          
        }
        else
        {
            if (Targets.Count > 0)
            {
                for (int i = 0; i < Targets.Count; i++)
                {
                    if (Targets[i].Target == Target)
                    {
                        if (Targets[i].TargPointer != null)
                        {
                            Targets[i].PointerObj.SetActive(IsActive);
                            Targets[i].TargPointer.gameObject.SetActive(IsActive);
                            break;
                        }
                    }
                }
            }
        }
    }

    public void SetMissStepsPointerTarg(bool IsOnMiss)
    {
        for (int i = 0; i < Targets.Count; i++)
        {
            if (Targets[i].objType != ObjsType.MissStep)
            {
                Targets[i].TargPointer.gameObject.SetActive(IsOnMiss);
                Targets[i].PointerObj.gameObject.SetActive(IsOnMiss);
            }
        }
        IsOnMission = IsOnMiss;
    }


    //=============Pointer Target Follow Sys==============
    private float nextWayPointDistance = 3f;

    List<PathFinderSys> PathFinders = new List<PathFinderSys>();
    private void FollTargSys(GameObject Target)
    {
        for (int i = 0; i < Targets.Count; i++)
        {
            if (Targets[i].Target == Target)
            {
                for (int Num = 0; Num < ObjsData.Length; Num++)
                {
                    if (Targets[i].objType == ObjsData[Num].objType)
                    {
                        PathFinderSys Obj = null;
                        foreach(PathFinderSys Sys in PathFinders)
                        {
                            if(Sys.Type == ObjsData[Num].objType)
                            {
                                Obj = Sys;
                                PathFinders.Remove(Sys);
                                break;
                            }
                        }
                        FollowPointerTarg(Obj, Target);
                        break;
                    }
                }
            }
        }
    }

    [System.Serializable]
    public class PathsData
    {
        public float PathDur, PathRate;
        public GameObject PathTarg;
        public PathFinderSys PathObj;
    }

    public List<PathsData> PathData = new List<PathsData>();
    private void FollowPointerTarg(PathFinderSys FollObj, GameObject Target)
    {
        DestroyPath(Target);

        PathsData NewPath = new PathsData();
        NewPath.PathTarg = Target;
        NewPath.PathObj = FollObj;

        PathData.Add(NewPath);
    }

    private void DestroyPath(GameObject Target)
    {
        if (PathData.Count > 0)
        {
            for (int i = 0; i < PathData.Count; i++)
            {
                if (PathData[i].PathTarg == Target)
                {
                    PlaMan.DisableObject(PathData[i].PathObj.gameObject, false);
                    PathData.RemoveAt(i);
                    PathFinders.Add(PathData[i].PathObj);
                    break;
                }
            }
        }
    }

    // Remplacement complet de PathsManager()
    private void PathsManager()
    {
        if (PathData.Count == 0) return;
        Player = PlaMan.GetMC();
        for (int i = 0; i < PathData.Count; i++)
        {
            PathsData Data = PathData[i];
            Data.PathRate -= Time.deltaTime;
            Data.PathDur += Time.deltaTime;

            if (Data.PathDur < 20f)
            {
                if (Data.PathRate < 0f)
                {
                    Data.PathRate = 2f;
                    // Si on a des PathFinders disponibles, affecter un pathfinder
                    if (Data.PathObj != null && Player != null)
                    {
                        PathFinderSys pf = Data.PathObj;
                        pf.transform.position = Player.transform.position;
                        pf.SetData(GraphNum, Player, Data.PathTarg);
                        Data.PathObj = pf;
                    }
                }
            }
            else
            {
                DestroyPath(Data.PathTarg);
            }
        }
    }
   
    private void ArrowPointerSys(TargData targData)
    {
        if (targData == null || targData.Target == null) return;
        if (MainCam == null && Camera.main == null) return;
        Camera cam = MainCam != null ? MainCam : Camera.main;
        if (cam == null) return;

        RectTransform pointer = targData.TargPointer;
        Vector3 TargetPos = targData.Target.transform.position;

        Vector3 TargetScrPoint = cam.WorldToScreenPoint(TargetPos);
        bool IsOffScreen = TargetScrPoint.x <= borderSize || TargetScrPoint.x >= Screen.width - borderSize || TargetScrPoint.y <= 0
            || TargetScrPoint.y >= Screen.height - borderSize;

        if (pointer != null)
        {
            if (IsOffScreen)
            {
                targData.TargPointer.gameObject.SetActive(true);

                Vector2 n1 = Player != null ? (Vector2)Player.transform.position : (Vector2)Vector2.zero;
                Vector2 n2 = (Vector2)TargetPos;

                float Rot = Mathf.Rad2Deg * (Mathf.Atan2(n2.y - n1.y, n2.x - n1.x));
                targData.TargPoiImg.localEulerAngles = new Vector3(0, 0, Rot);

                Vector3 TargScrPos = TargetScrPoint;
                TargScrPos.x = Mathf.Clamp(TargScrPos.x, borderSize, Screen.width - borderSize);
                TargScrPos.y = Mathf.Clamp(TargScrPos.y, borderSize, Screen.height - borderSize);

                Vector3 PointerWrldPos = cam.ScreenToWorldPoint(TargScrPos);
                pointer.position = PointerWrldPos;
                pointer.localPosition = new Vector3(pointer.localPosition.x, pointer.localPosition.y, 0f);
            }
            else
            {
                pointer.gameObject.SetActive(false);
            }
        }
    }

    //======================= Transform To Pos Check For Range==========
    public List<InGameEffObjSys> InGameEff = new List<InGameEffObjSys>();
    private void CamRangeCheck()
    {
        List<InGameEffObjSys> EffList = new List<InGameEffObjSys>();

        if (!isTransp)
        {
            if (InGameEff != null && InGameEff.Count > 0)
            {
                // ensure previous selected effs are closed
                if (SelEff != null)
                {
                    for (int i = 0; i < InGameEff.Count; i++)
                    {
                        if (InGameEff[i] != SelEff)
                            InGameEff[i].OpenTransfEff(false);
                    }
                }

                for (int i = 0; i < InGameEff.Count; i++)
                {
                    Vector3 TargetPos = InGameEff[i].transform.position;

                    Vector3 TargetScrPoint = Camera.main.WorldToScreenPoint(TargetPos);
                    bool IsOnScreen = TargetScrPoint.x <= borderSize || TargetScrPoint.x >= Screen.width - borderSize || TargetScrPoint.y <= 0
                        || TargetScrPoint.y >= Screen.height - borderSize;
                    if (!IsOnScreen)
                    {
                        if (InGameEff[i].EffOnRange())
                            EffList.Add(InGameEff[i]);
                    }
                }
            }

            if (EffList.Count > 0)
            {
                EffList.Sort(SortEff);
                EffList[0].OpenTransfEff(true);
                SelEff = EffList[0];
            }
            else
                SelEff = null;
        }
        else
        {
            if (InGameEff != null)
            {
                for (int i = 0; i < InGameEff.Count; i++)
                    InGameEff[i].OpenTransfEff(false);
            }
            SelEff = null;
        }


        TransToPosEffButt.gameObject.SetActive(SelEff != null);
    }

    bool isTransp;
    public InGameEffObjSys SelEff;
    public void IsTransporting(bool IsTransp)
    {
        isTransp = IsTransp;
    }

    private void TransportEvent()
    {
        SelEff.StartTransfEff();
    }


    private int SortEff(InGameEffObjSys TargA, InGameEffObjSys TargB)
    {
        float DisA = Vector2.Distance(TargA.gameObject.transform.position, Player.transform.position);
        float DisB = Vector2.Distance(TargB.gameObject.transform.position, Player.transform.position);

        return DisA.CompareTo(DisB);
    }

    //---------------------Npc Call Data--------------------


    public void BackToMcEff(Transform Pos)
    {
        GameObject Eff = Instantiate(BackToMCEff, Pos.position, Quaternion.identity);
    }

    //==============Full Hp Effect=====
    public List<KnockObjEff> ObjList = new List<KnockObjEff>();
    public bool IsOn;

    public void AddFullHpPor(float AddVal, GameObject HitTarget)
    {
        if (AddVal > 0)
        {
            GameObject Eff = CallPoolObject("AddFullHpPorPref", HitTarget.transform.position);
            if (GetSpeAttPorSFX != null)
                CallPoolObject("SFX", Player.transform.position, true, GetSpeAttPorSFX);
            SetActiveEff(GetSpeAttPorPnl);
            foreach (KnockObjEff Obj in ObjList)
            {
                if (Obj.gameObject == Eff)
                {
                    UnityEvent Event = new UnityEvent();
                    Event.AddListener(() => AddPorEffSys(AddVal));
                    Obj.SetData(Event);
                    break;
                }
            }
        }
    }

    private IEnumerator SetActiveEff(GameObject Obj)
    {
        Obj.SetActive(false);
        yield return new WaitForSeconds(.1f);
        Obj.SetActive(true);
        yield return new WaitForSeconds(1);
        Obj.SetActive(false);
    }

    private void AddHpObjsMan()
    {
        if (AddFullHpSecData == null || AddFullHpSecData.FullHpSlider == null)
            return;

        if (AddFullHpSecData.FullHpSlider.value >= 100)
        {
            if (PlaHp == null)
            {
                AddFullHpSecData.AddFullHpButt.gameObject.SetActive(false);
                return;
            }

            PlaCurrHp = PlaHp.GetCurrHp();
            PlaMaxHp = PlaHp.GetMaxHp();
            if (PlaCurrHp >= PlaMaxHp)
                AddFullHpSecData.AddFullHpButt.interactable = false;
            else
                AddFullHpSecData.AddFullHpButt.interactable = true;

           AddFullHpSecData.FullHpSlider.gameObject.SetActive(false);
        }
        else
        {
           AddFullHpSecData.FullHpSlider.gameObject.SetActive(true);
            AddFullHpSecData.AddFullHpButt.gameObject.SetActive(false);
        }
    }

    public void AddPorEffSys(float AddVal)
    {
        AddFullHpPor(AddVal);
        GameObject Effect =  CallPoolObject("AddPorEff", Player.transform.position);
        CallPoolObject("SFX", Player.transform.position, true, AddFullHpSecData.AddPorSFX);

        Effect.transform.parent = Player.transform;
        Effect.transform.localPosition = Vector3.zero;
    }


    private void AddFullHpPor(float AddVal)
    {
        float AddPor = AddVal / 2;

        if(AddFullHpSecData.FullHpSlider.value >= 100)
        {
            if(FullHpEffNum > 0)
            {
                for(int i = 0; i < FullHpEffNum; i++)
                {
                    if(AddFullHpSecData.FullHpSliders[i].value < 100)
                    {
                        float RestPor =AddFullHpSecData.FullHpSliders[i].value + AddPor;
                        if (RestPor >= 100)
                        {
                            if(i + 1 < FullHpEffNum)
                                AddFullHpSecData.FullHpSliders[i + 1].value = RestPor - 100;

                            AddFullHpSecData.FullHpSliders[i].value = 100;
                        }
                        else
                        {
                            AddFullHpSecData.FullHpSliders[i].value += AddPor;
                        }
                        break;
                    }
                }
            }
            AddFullHpSecData.AddFullHpButt.gameObject.SetActive(true);
        }
        else
        {
            float RestPor = AddFullHpSecData.FullHpSlider.value + AddPor;
            if(RestPor >= 100)
            {
                AddFullHpSecData.FullHpSlider.value = 100;
                if (FullHpEffNum > 0)
                {
                    AddFullHpSecData.FullHpSliders[0].value = RestPor - 100;
                }
            }
            else
            {
                AddFullHpSecData.FullHpSlider.value += AddPor;
            }
        }
    }

    private void AddFullHp()
    {
        PlaHp.AddFullHp();
        CallPoolObject("SFX", transform.position, true, AddFullHpSecData.DestEffSFX);

        GameObject Effect = CallPoolObject("AddFullHpEff", transform.position);
        Effect.transform.parent = Player.transform;
        Effect.transform.position = Vector2.zero;

        AddFullHpSecData.AddFullHpButt.gameObject.SetActive(false);

        if (FullHpEffNum > 0)
        {
            for (int i = FullHpEffNum - 1; i >= 0; i--)
            {
                if (AddFullHpSecData.FullHpSliders[i].value > 0)
                {
                    if(i > 0)
                    {
                        int NewVal = i - 1;
                        AddFullHpSecData.FullHpSliders[NewVal].value = AddFullHpSecData.FullHpSliders[i].value;
                        AddFullHpSecData.FullHpSliders[i].value = 0;
                    }
                    else
                    {
                        AddFullHpSecData.FullHpSlider.value = AddFullHpSecData.FullHpSliders[i].value;
                        AddFullHpSecData.FullHpSliders[i].value = 0;
                    }
                    break;
                }
            }
        }
        else
        {
            AddFullHpSecData.FullHpSlider.value = 0;
            AddFullHpSecData.AddFullHpButt.gameObject.SetActive(false);
        }
    }

    public void AddFullHpEffNum()
    {
        FullHpEffNum++;

        if (FullHpEffNum > 0)
        {
            for (int i = 0; i < FullHpEffNum; i++)
                AddFullHpSecData.FullHpSliders[i].gameObject.SetActive(true);

            for (int i = FullHpEffNum; i < AddFullHpSecData.FullHpSliders.Length; i++)
                AddFullHpSecData.FullHpSliders[i].gameObject.SetActive(false);
        }
    }
}


public class KnockObjEff : MonoBehaviour
{
    Rigidbody2D rb;
    UnityEvent DestrEvent = new UnityEvent();

   public float FollRate;
    public bool IsFollowMC;
    PlayerManager PlaMan;

    public void Initialize(bool _IsFollowMC)
    {
        IsFollowMC = _IsFollowMC;
        rb = GetComponent<Rigidbody2D>();
        PlaMan = FindObjectOfType<PlayerManager>();
    }

    public void SetData(UnityEvent DestroyEvent)
    {
        rb = GetComponent<Rigidbody2D>();
        DestrEvent = DestroyEvent;
    }

    private void OnEnable()
    { 
        float Range = Random.Range(-1, 1);
        int XPos = Mathf.Floor(Range) >= 0 ? 5 : -5;

        float YRange = Random.Range(-1, 1);
        int YPos = Mathf.Floor(YRange) >= 0 ? 5 : -5;

        DropDirection = new Vector2(XPos, YPos);
    }

    Vector2 DropDirection;
   public bool IsFollow;
    private void Update()
    {
        float Rate = 2;
        float MovSpeed = 50f;

        if (!IsFollow)
        {
            FollRate += Time.deltaTime;
            if (FollRate >= Rate)
            {
                IsFollow = true;
                rb.linearVelocity = Vector2.zero;
            }
        }
    }
   private void FixedUpdate()
    {
        float Rate = 2;
        float MovSpeed = 50f;
        GameObject Player = PlaMan.GetMC();

        if (!IsFollow)
        {
            rb.linearVelocity = DropDirection;
        }
        if(IsFollow && IsFollowMC)
        {
            FollRate = 0;
            transform.position = Vector2.MoveTowards(transform.position, Player.transform.position,
                   MovSpeed * Time.deltaTime); 
        }
    }

    private void OnTriggerEnter2D(Collider2D Coll)
    {
        if (IsFollow && IsFollowMC)
        {
            if (Coll.gameObject == PlaMan.GetMC().gameObject)
            {
                IsFollow = false;
                FollRate = 0;
                if (DestrEvent != null)
                    DestrEvent.Invoke();
                gameObject.SetActive(false);
            }
        }
    }
}


public class PathFinderSys : MonoBehaviour
{
    int PathNum, GraphNum;
    Seeker seeker;
    Path path;
    float nextWayPointDistance = 3;
    GameObject PathTarg, Player;

    public PauseLvlMan.ObjsType Type;

    public void Initialize(PauseLvlMan.ObjsType type)
    {
        seeker = gameObject.AddComponent<Seeker>();
        Rigidbody2D rb =  gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;

        Type = type;
    }

    public void SetData(int graphNum, GameObject player, GameObject pathTarg)
    {
        PathTarg = pathTarg;
        Player = player;
        GraphNum = graphNum;
    }

    private void Start()
    {
        if (seeker.IsDone())
            seeker.StartPath(Player.transform.position, PathTarg.transform.position, OnPathComplete, 1 << GraphNum);

         path = seeker.GetCurrentPath();

        if (PathNum < path.vectorPath.Count)
        {
            // Data.PathRate = .5f;
            Vector3 PlaPos = new Vector3(path.vectorPath[PathNum].x, path.vectorPath[PathNum].y, transform.position.z);

            transform.position = Vector3.MoveTowards(transform.position, PlaPos, 30000f * Time.deltaTime);

            float distance = Vector2.Distance(transform.position, path.vectorPath[PathNum]);

            if (distance <= nextWayPointDistance)
            {
                PathNum++;
            }
        }
    }

    private void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            Path path = p;
        }
    }
}


public class MovButtFonct : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool IsRightLeftMov;
    bool IsMoving;
    PlayerManager PlaMan;

    public void SetMovDir(bool IsRightLeft)
    {
       PlaMan = FindObjectOfType<PlayerManager>();
       IsRightLeftMov = IsRightLeft;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        PlaMan.GetPoolObjectInGameData(PlaMan.GetMC()).Mov.IsMovingFonct(true, IsRightLeftMov);
        IsMoving = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
       if(IsMoving) PlaMan.GetPoolObjectInGameData(PlaMan.GetMC()).Mov.IsMovingFonct(false, IsRightLeftMov);
       IsMoving = false;
    }
}