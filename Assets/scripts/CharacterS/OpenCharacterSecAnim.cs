using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using TMPro;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static LevelCounter;

public class OpenCharacterSecAnim : MonoBehaviour
{
    [SerializeField] private CharactersDataHolder PlayerDatas;
    [SerializeField] InGameItemsDataMan DataMan;

    [Header("Character Pos Sec")]
    [SerializeField] private GameObject CharacterPos;
    [SerializeField] Button OpenSecButt, CloseSecButt;
    [SerializeField] private TextMeshProUGUI UpdNumNotif;
    [SerializeField] private ObjsAnimManager ClosePnlAnim;
    [SerializeField] LevelData TryCharaLvlName;
    private GameObject InGameCharacter;

    [Header("Chara Obj Data")]
    [SerializeField] private TranslatorText PlayerLvlText;
    [SerializeField] private Image InGameEffImg, MythEffImg;

    [Header("Character Info Data")]
   // [SerializeField] private CharactersRariMan CharactersRariman;

    [SerializeField] private FirstSecCharaData FirstDataInfo;

    [SerializeField] InGameCharaEffectSec InGameEffSec;

    [SerializeField] private FirstUpdateCharaData UpdatePanelDetails;

    [SerializeField] private SecondUpdatePanelData SecondUpdatePanelDetails;

    public PlayerData CharaInfo;
    private LevelCounter LvlItemsMan;

    public int playerLevel, maxLevel = 10;

    [System.Serializable]
    public class BackGGroundSys
    {
        public LevelCounter.RariItem Type;
        public GameObject BackG;
    }


    [System.Serializable]
    public class FirstSecCharaData
    {
        public ObjsAnimManager OpenPnlAnim, CloseCharaSecAnim;
        public Image BackGImg;
        public Slider AttSlider, HpSlider, RechSlider, MovSlider;
        public Button OpenCharaSecButt, UpdCharaButt, selectButton, BuyCharaButt, CloseSecButt;
        public TextMeshProUGUI UpdCoinsText, UpdItemText, PriceText;
        public Image PriceIcon;
    }

    [System.Serializable]
    public class FirstUpdateCharaData
    {
        [Header("Chara First Panel Data")]
        public ObjsAnimManager OpenUpdPanelAnim, CloseUpdPanelAnim;
        public ParticleSystem UpdCharaPart; 
        public Slider AttSlider, HpSlider, RechSlider, MovSlider;
        public Button FirstUpdateButton, SelectButt, CloseSecButt, IsMaxLvlButt;
        public TranslatorText CharaName, CharaRarity, CharaDescr, LevelText;

        public TextMeshProUGUI AttValText, AddAttValText, HpValText, AddHpValText;
        public TranslatorText RechTimeText;

        public TextMeshProUGUI UpdCoinsCostText, UpdItemsCostText;
        public ParticleSystem SetCharaVFX;

        [Header("CharaExp Sec")]
        public TextMeshProUGUI CharaExpText;
        public TranslatorText CharaExpLvlText;
        public Slider CharaExpSlider;

        [Header("Unlock Character Section")]
        public TextMeshProUGUI FirstUnlCharaCostText;
        public Button FirstUnlockButton;
        public Image FirstUnlPriceIcon;

        [Header("Try Chara Sec")]
        public Button TryCharaButt;
        public ObjsAnimManager ReturnToPnlAnim;
    }

    [System.Serializable]
    public class SecondUpdatePanelData
    {
        [Header("Update Panel Section")]
        public TextMeshProUGUI UpdateCoins, UpdateItems;
        public TranslatorText UpTextUpdPan;
        public Button UpdateButton, ClosePnlButt;
        public ObjsAnimManager OpenCharaSecAnim, ClosePnlAnim, UpdateCharaAnim, UnlockCharaAnim;

        [Header("Hp Section")]
        public TextMeshProUGUI HpValText;
        public TextMeshProUGUI AddHpValText;

        [Header("Attack Section Texts")]
        public TranslatorText AttackNameText, AttackDescText;
        public TextMeshProUGUI AttValText, AddAttValText;
        public GameObject AttHolObj, RangeHolObj;

        [Header("Rech Time Sec")]
        public TranslatorText RechTimeText;

        [Header("Special Attack Texts")]
        public TranslatorText SpeAttNameText, SpeAttDescText;
        public TranslatorText GadgHpName, GadgAttName, AnothGadgHpName, AnothGadgAttName;
        public TextMeshProUGUI GadgHpValText, GadgAddHpValText, SpeAttValText, AddSpeAttValText, AnothGadgHpValText, AnothGadgAddHpValText, 
            AnothGadgAttValText, AnothGadgAddAttValText;

        public GameObject GadHpHold, SpeAttHold, AnothGadHpHold, AnothGadAttHold;

        [Space]
        public TextMeshProUGUI UnlCharaCostText;
        public Button UnlockButton;
        public Image UnlPriceIcon;
    }
 
    bool IsOpenUpdPnl;

    //-----------Character Levels Mangement Scroll Eff---------------

    public static OpenCharacterSecAnim instance;

    List<CharactersObjData> Datas = new List<CharactersObjData>();
    private void Awake()
    {
        instance = this;
        LvlItemsMan = FindObjectOfType<LevelCounter>();

        for(int i = 0; i < PlayerDatas.CharactersData.Length; i++)
        {
            GameObject InGameCharacter = Instantiate(PlayerDatas.CharactersData[i].CharaData.ObjData, CharacterPos.transform.position,
                        Quaternion.identity);
            CharactersObjData Data = new CharactersObjData();
            Data.CharaObj = InGameCharacter;
            Data.CharaData = PlayerDatas.CharactersData[i];
            Datas.Add(Data);

            Destroy(InGameCharacter.GetComponent<Movements2D>());

            Destroy(InGameCharacter.GetComponent<Health>());
            Destroy(InGameCharacter.GetComponent<PlayerAttack>());
            Destroy(InGameCharacter.GetComponent<Rigidbody2D>());
            Destroy(InGameCharacter.GetComponent<EnemiesDetection>());

            AttJoyStickSys JoyStick = InGameCharacter.GetComponent<AttJoyStickSys>();
            Destroy(JoyStick);

            Destroy(InGameCharacter.GetComponent<NPCContr>());
            InGameCharacter.transform.localScale = new Vector3(InGameCharacter.transform.localScale.x * 1.5f, InGameCharacter.transform.localScale.y * 1.5f,
               InGameCharacter.transform.localScale.z * 1.5f);
            InGameCharacter.transform.parent = CharacterPos.transform;
            InGameCharacter.transform.localPosition = Vector3.zero;

            InGameCharacter.SetActive(false);
        }

        PlayerPrefs.SetInt("IsCheckTestChara", 1);
    }

    private void Start()
    {
        FirstDataInfo.OpenCharaSecButt.onClick.RemoveAllListeners();
        FirstDataInfo.OpenCharaSecButt.onClick.AddListener(() => StartAnim(FirstDataInfo.OpenPnlAnim));

        StartAnim(ClosePnlAnim);
        LevelCounter.instance.ItemsUpBarAnim(true);
    }

    float CheckSys;
    bool IsCheck;
    private void Update()
    {
        AddEffSysManager();

        if (!IsCheck)
        {
            CheckSys += Time.deltaTime;
            if (CheckSys >= 1)
            {
                bool IsTest = PlayerPrefs.GetInt("IsTestChara") == 0 ? false : true;

                if (IsTest)
                {
                    string CharaKey = DailyQuestSys.instance.PrefSelDemoPlayer(false);
                    for (int i = 0; i < PlayerDatas.CharactersData.Length; i++)
                    {
                        if (CharaKey == PlayerDatas.CharactersData[i].CharaData.ObjNameKey)
                        {
                            SetInGameChara(PlayerDatas.CharactersData[i]);
                            PlayerPrefs.SetInt("IsTestChara", 0);
                            StartAnim(UpdatePanelDetails.ReturnToPnlAnim);
                            break;

                        }
                    }
                }
                else
                    SetInGameChara(null);

                PlayerPrefs.SetInt("IsCheckTestChara", 0);
                CheckSys = 0;
                IsCheck = true;
            }
        }
    }


    private void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    private void TextTranslate(TranslatorText Text, string TextId)
    {
        Text.ReadTextFile(null, TextId);
    }


    private void CoinsValCheck(TextMeshProUGUI Text, int CostVal)
    {
        LvlItemsMan.CoinsCheck(CostVal, Text);
    }

    private void UpgIteValCheck(TextMeshProUGUI Text, int CostVal)
    {
        LvlItemsMan.UpgIteCheck(CostVal, Text);
    }


    private void RariItemsValCheck(TextMeshProUGUI Text, int CostVal, LevelCounter.RariItem Itemtype, Image IconImg)
    {
        LvlItemsMan.RariItemCheck(CostVal, Itemtype, Text, IconImg);
    }

    //============================== Character Obj Section

    public class CharactersObjData
    {
        public PlayerData CharaData;
        public GameObject CharaObj;
    }

    public void SetQuestCharacter(PlayerData Data)
    {
        SetSelectedChara(Data);
    }

    private void SetInGameChara(PlayerData Character)
    {
        PlayerData Data = null;
        if (Character == null)
        {
            string CharaIndex = DailyQuestSys.instance.PrefSelPlayer(false);
            for (int i = 0; i < PlayerDatas.CharactersData.Length; i++)
            {
                if (PlayerDatas.CharactersData[i].CharaData.ObjNameKey == CharaIndex)
                {
                    Data = PlayerDatas.CharactersData[i];
                }
            }
        }
        else
            Data = Character;


        for (int i = 0; i < Datas.Count; i++)
        {
            if (Datas[i].CharaData == Data)
            {
                bool ChangeChara = false;

                if (InGameCharacter != null)
                    if (InGameCharacter != Datas[i].CharaObj)
                        ChangeChara = true;

                if (ChangeChara)
                {
                    InGameCharacter.SetActive(false);
                    UpdatePanelDetails.SetCharaVFX.Stop();

                    UpdatePanelDetails.SetCharaVFX.Play();

                    LevelCounter.instance.BlinkPanelEff();
                }

                InGameCharacter = Datas[i].CharaObj;
                InGameCharacter.SetActive(true);
            }
        }
        CharaInfo = Data;
        playerLevel = DailyQuestSys.instance.PrefPlayerLvl(CharaInfo, false);
        SetCharaUpdData(Data);

        PlayerInfosCheck();

    }

    private void SetSelectedChara(PlayerData playerData)
    {
        DailyQuestSys.instance.PrefSelPlayer(true, playerData);
        SetInGameChara(null);
    }

    //----------------Character Info Data---------------------

    public void SetChara(PlayerData Data)
    {
        SetInGameChara(Data);
    }

    private int CoinsReqItems()
    {
        return CharactersSecManager.instance.CoinsReqItems(CharaInfo);
    }

    private int UpgReqItems()
    {
        return CharactersSecManager.instance.UpgReqItems(CharaInfo);
    }

    private bool LockBoolCheck()
    {
        bool IsLock = false;
        if (CharaInfo.IsFreeChara || CharaInfo.CharaData.ObjNameKey == DailyQuestSys.instance.PrefSelPlayer())
            IsLock = true;
        else
            IsLock = DailyQuestSys.instance.PrefIsLockPlayer(false, CharaInfo);
        return IsLock;
    }

    //===========================InGame Effect Sec=======================================

    [System.Serializable]
    public class InGameCharaEffectSec
    {
        public ButtData OpenInGameEffButt, OpenInGameSpeEffButt, OpenInGameMythEffButt;

        [Header("EffInfos")]
        public ButtData[] OpenInGameEffButts;

        [Header("Eff Data Sec")]
        public ObjsAnimManager OpenPnlAnim, ClosePnlAnim;
        public TranslatorText ItemName, ItemDesc;
        public Button ClosePnlButt, BuyEffButt;
        public TextMeshProUGUI EffCostText;
        public GameObject LockPnlImg;
        public TranslatorText LockTextLvl;
    }
    [System.Serializable]
    public class ButtData
    {
        public Button Butt;
        public Image ButtImg;
        public GameObject LockImg;
        public TextMeshProUGUI LvlText;
    }

    private void InGameEffDataSys(ButtData buttData, int LockLevel, PlayerData.GameEffData[] EffData)
    {
        InGameCharaEffectSec Data = InGameEffSec;
            buttData.LvlText.text = LockLevel.ToString(); 
        if(playerLevel < LockLevel)
        {
            buttData.LockImg.SetActive(true);   
            buttData.LvlText.gameObject.SetActive(true);      
        }
        else
       {
            buttData.LockImg.SetActive(false);
            buttData.LvlText.gameObject.SetActive(false);  
       }

        bool EffFounded = false;

        for (int i = 0; i < EffData.Length; i++)
        {
            if (DailyQuestSys.instance.PrefPlayerInGameSpeEff(CharaInfo, EffData[i].EffName, false))
            {
                buttData.ButtImg.sprite = EffData[i].EffImg;
                buttData.ButtImg.gameObject.SetActive(true);
                EffFounded = true;
                break;
            }
        }
        if (!EffFounded)
            buttData.ButtImg.gameObject.SetActive(false);

        buttData.Butt.onClick.RemoveAllListeners();
        buttData.Butt.onClick.AddListener(() => OpenEffData(LockLevel, EffData, buttData));
    }

    private void OpenEffData(int LockLevel, PlayerData.GameEffData[] EffData, ButtData buttData)
    {
        InGameCharaEffectSec Data = InGameEffSec;
        StartAnim(Data.OpenPnlAnim);
        ButtData[] EffButts = InGameEffSec.OpenInGameEffButts;

        bool EffFonded = false;
        for(int i = 0; i < EffData.Length; i++)
        {
            if (DailyQuestSys.instance.PrefPlayerInGameSpeEff(CharaInfo, EffData[i].EffName))
            {
                OpenEffDataSec(EffData[i], buttData.ButtImg, EffData, LockLevel);
                EffButts[i].Butt.Select();
                EffFonded = true;
                break;
            }
        }

        if (!EffFonded)
        {
            OpenEffDataSec(EffData[0], buttData.ButtImg, EffData, LockLevel);
            EffButts[0].Butt.Select();
        }

        for (int i = 0; i < EffData.Length; i++)
        {
            EffButts[i].ButtImg.sprite = EffData[i].EffImg;
            EffButts[i].Butt.gameObject.SetActive(true);
        }
        for(int i = EffData.Length; i < EffButts.Length; i++)
        {
            EffButts[i].Butt.gameObject.SetActive(false);
        }

        if (playerLevel < LockLevel)
        {
            Data.LockPnlImg.SetActive(true);
            if( LockBoolCheck() ) TextTranslate(Data.LockTextLvl, "<_Upgrade this character to level> < > <" + LockLevel.ToString() + ">");
            else TextTranslate(Data.LockTextLvl, "<_Unlock this character>");

            for(int i = 0; i < EffButts.Length; i++)
                EffButts[i].LockImg.SetActive(true);
        }
        else
        {
            Data.LockPnlImg.SetActive(false);
        }
        for (int i = 0; i < EffData.Length; i++)
        {
            EffButts[i].LockImg.SetActive(!DailyQuestSys.instance.PrefPlayerInGameSpeEffLock(CharaInfo, EffData[i].EffName));
            SetButtData(EffButts[i].Butt, EffData[i], buttData, EffData, LockLevel);
        }
    }

    private void SetButtData(Button Butt, PlayerData.GameEffData EffData, ButtData buttData, PlayerData.GameEffData[] EffsData, int LockLevel)
    {
        Butt.onClick.RemoveAllListeners();
        Butt.onClick.AddListener(() => OpenEffDataSec(EffData ,buttData.ButtImg, EffsData, LockLevel));
    }

    private void OpenEffDataSec(PlayerData.GameEffData Data, Image OpenButt, PlayerData.GameEffData[] EffsData, int LockLevel)
    {
        InGameCharaEffectSec SecData = InGameEffSec;

        TextTranslate(SecData.ItemName, "_" + Data.EffName);
        TextTranslate(SecData.ItemDesc, Data.EffName + ".desc");

        if (DailyQuestSys.instance.PrefPlayerInGameSpeEffLock(CharaInfo, Data.EffName))
        {
            SecData.BuyEffButt.gameObject.SetActive(false);
            DailyQuestSys.instance.PrefPlayerInGameSpeEff(CharaInfo, Data.EffName, true);

            foreach(PlayerData.GameEffData effData in EffsData)
                if(effData != Data)
                    DailyQuestSys.instance.PrefPlayerInGameSpeEff(CharaInfo, Data.EffName, false);
            OpenButt.sprite = Data.EffImg;
        }
       else
       {
          if(playerLevel < LockLevel)
          {
              SecData.BuyEffButt.gameObject.SetActive(false);      
          }
          else
          {
            SecData.BuyEffButt.gameObject.SetActive(true);
            SecData.BuyEffButt.onClick.RemoveAllListeners();

            UnityEvent BuyFonct = new UnityEvent();
            BuyFonct.AddListener(() => BuySpeEffSys(Data, OpenButt, EffsData, LockLevel) );

            SecData.BuyEffButt.onClick.AddListener(() => LevelCounter.instance.AddItemsMan(-Data.EffPrice, LevelCounter.ItemType.Coins,
                BuyFonct));

            LevelCounter.instance.CoinsCheck(Data.EffPrice, SecData.EffCostText);
          }
       }
    }

    private void BuySpeEffSys(PlayerData.GameEffData Data, Image OpenButt, PlayerData.GameEffData[] EffsData, int LockLevel)
    {
        DailyQuestSys.instance.PrefPlayerInGameSpeEffLock(CharaInfo, Data.EffName, true);
       OpenEffDataSec(Data, OpenButt, EffsData, LockLevel);

        InGameEffDataSys(InGameEffSec.OpenInGameEffButt, 10, DataMan.InGameEffData);
        InGameEffDataSys(InGameEffSec.OpenInGameSpeEffButt, 9, CharaInfo.InGameSpeEff);
        InGameEffDataSys(InGameEffSec.OpenInGameMythEffButt, 11, CharaInfo.InGameMythicEff);
        PlayerInfosCheck();
    }

    //=====================First Chara Infos Sliders=================

    public float MaxSliderValHp, MaxSliderValAtt, MaxSliderValRech, MaxSliderValMov;

    public enum SliderType
    {
        AttSlider, HpSlider, RechSlider, MovSlider
    }

    private void SetSliderVal(SliderType sliderType, Slider slider)
    {
        int CharaLvl = playerLevel;
        if (sliderType == SliderType.AttSlider)
        {
            slider.maxValue = MaxSliderValAtt;
            int AttVal = CharaInfo.CharaInfo.attackInfodet.OnHitdet.BaseDamVal + ((CharaLvl - 1) * CharaInfo.CharaInfo.attackInfodet.OnHitdet.AddDamVal);
            slider.value = AttVal;
        }
        else if (sliderType == SliderType.HpSlider)
        {
            slider.maxValue = MaxSliderValHp;
            int HpVal = CharaInfo.CharaInfo.BaseHp + ((CharaLvl - 1) * CharaInfo.CharaInfo.AddHpVal);
            slider.value = HpVal;
        }
        else if (sliderType == SliderType.MovSlider)
        {
            slider.maxValue = MaxSliderValMov;
            float MovVal = CharaInfo.CharaInfo.MovVal;
            slider.value = MovVal;
        }
        else if (sliderType == SliderType.RechSlider)
        {
            slider.maxValue = MaxSliderValRech;
            float RechVal = CharaInfo.CharaInfo.RechargeTime;
            slider.value = RechVal;
        }
    }

    private void SetSelectCharaInfos()
    {
        SetSliderVal(SliderType.AttSlider ,FirstDataInfo.AttSlider);
        SetSliderVal(SliderType.HpSlider, FirstDataInfo.HpSlider);
        SetSliderVal(SliderType.RechSlider, FirstDataInfo.RechSlider);
        SetSliderVal(SliderType.MovSlider, FirstDataInfo.MovSlider);

        InGameEffDataSys(InGameEffSec.OpenInGameEffButt, 10, DataMan.InGameEffData);
        InGameEffDataSys(InGameEffSec.OpenInGameSpeEffButt, 9, CharaInfo.InGameSpeEff);
        InGameEffDataSys(InGameEffSec.OpenInGameMythEffButt, 11, CharaInfo.InGameMythicEff);
        InGameEffSec.ClosePnlButt.onClick.RemoveAllListeners();
        InGameEffSec.ClosePnlButt.onClick.AddListener(() => StartAnim(InGameEffSec.ClosePnlAnim));

        SetRariObjsData(CharaInfo.CharaRari);

        FirstDataInfo.selectButton.onClick.RemoveAllListeners();
        FirstDataInfo.UpdCharaButt.onClick.RemoveAllListeners();
        FirstDataInfo.BuyCharaButt.onClick.RemoveAllListeners();

        FirstDataInfo.selectButton.onClick.AddListener(SelectFonct);
        FirstDataInfo.UpdCharaButt.onClick.AddListener(() => StartAnim(UpdatePanelDetails.OpenUpdPanelAnim));
        FirstDataInfo.BuyCharaButt.onClick.AddListener(() => StartAnim(UpdatePanelDetails.OpenUpdPanelAnim));

        FirstDataInfo.UpdCharaButt.onClick.AddListener(() => IsOpenUpdPnl = true);
        FirstDataInfo.BuyCharaButt.onClick.AddListener(() => IsOpenUpdPnl = true);

        FirstDataInfo.CloseSecButt.onClick.RemoveAllListeners();
        FirstDataInfo.CloseSecButt.onClick.AddListener(() => StartAnim(FirstDataInfo.CloseCharaSecAnim));
        FirstDataInfo.CloseSecButt.onClick.AddListener(() => SetInGameChara(null));

        TextTranslate(PlayerLvlText, "<_Level> < > <" + playerLevel.ToString() + ">");
        InGameEffImg.gameObject.SetActive(false);
        MythEffImg.gameObject.SetActive(false);
        for (int i = 0; i < CharaInfo.InGameSpeEff.Length; i++)
        {
            if (DailyQuestSys.instance.PrefPlayerInGameSpeEff(CharaInfo, CharaInfo.InGameSpeEff[i].EffName, false))
            {
                InGameEffImg.gameObject.SetActive(true);
                InGameEffImg.sprite = CharaInfo.InGameSpeEff[i].EffImg;
                break;
            }
        }
        for (int i = 0; i < CharaInfo.InGameMythicEff.Length; i++)
        {
            if (DailyQuestSys.instance.PrefPlayerInGameSpeEff(CharaInfo, CharaInfo.InGameMythicEff[i].EffName, false))
            {
                MythEffImg.gameObject.SetActive(true);
                MythEffImg.sprite = CharaInfo.InGameMythicEff[i].EffImg;
                break;
            }
        }

        if (LockBoolCheck())
        {
            FirstDataInfo.UpdCharaButt.gameObject.SetActive(true);
            FirstDataInfo.selectButton.gameObject.SetActive(true);
            FirstDataInfo.BuyCharaButt.gameObject.SetActive(false);

            if (CharaInfo.CharaData.ObjNameKey == DailyQuestSys.instance.PrefSelPlayer())
                FirstDataInfo.selectButton.gameObject.SetActive(false);
        }
        else
        {
            FirstDataInfo.UpdCharaButt.gameObject.SetActive(false);
            FirstDataInfo.selectButton.gameObject.SetActive(false);
            FirstDataInfo.BuyCharaButt.gameObject.SetActive(true);
        }

        RariItemsValCheck(FirstDataInfo.PriceText, CharaInfo.Price, CharaInfo.CharaRari, FirstDataInfo.PriceIcon);

        CoinsValCheck(FirstDataInfo.UpdCoinsText, CoinsReqItems());
        UpgIteValCheck(FirstDataInfo.UpdItemText, UpgReqItems());
    }

    private void SelectFonct()
    {
        DailyQuestSys.instance.PrefSelPlayer(true, CharaInfo);
        SetSelChara();
        CharactersSecManager.instance.InitializeScr();
    }

    private void SetSelChara()
    {
        for (int i = 0; i < PlayerDatas.CharactersData.Length; i++)
            if (DailyQuestSys.instance.PrefSelPlayer(false) == PlayerDatas.CharactersData[i].CharaData.ObjNameKey)
            {
                SetChara(PlayerDatas.CharactersData[i]);
                SetSelectedChara(PlayerDatas.CharactersData[i]);
            }
    }

    //---------First Open Section Character--------------


    private void SetRariObjsData(LevelCounter.RariItem Type)
    {
        for (int i = 0; i < DataMan.rarityData.Length; i++)
        {
            if (Type == DataMan.rarityData[i].RariItemType)
            {
                TextTranslate(UpdatePanelDetails.CharaRarity, DataMan.rarityData[i].RarityName);

                FirstDataInfo.BackGImg.sprite = DataMan.rarityData[i].RarityImg;
                break;
            }
        }
    }


    private void PlayerInfosCheck()
    {
        UpdatePanelDetails.SelectButt.onClick.RemoveAllListeners();
        UpdatePanelDetails.FirstUpdateButton.onClick.RemoveAllListeners();
        SecondUpdatePanelDetails.UpdateButton.onClick.RemoveAllListeners();
        UpdatePanelDetails.IsMaxLvlButt.onClick.RemoveAllListeners();
        if (LockBoolCheck())
        {
            if (playerLevel >= maxLevel)
            {
                playerLevel = maxLevel;
                UpdatePanelDetails.FirstUpdateButton.gameObject.SetActive(false);
                UpdatePanelDetails.IsMaxLvlButt.gameObject.SetActive(true);
                UpdatePanelDetails.IsMaxLvlButt.onClick.RemoveAllListeners();
                UpdatePanelDetails.IsMaxLvlButt.onClick.AddListener(OpenUpdatePanel);
            }
            else
            {
                UpdatePanelDetails.FirstUpdateButton.gameObject.SetActive(true);
                UpdatePanelDetails.IsMaxLvlButt.gameObject.SetActive(false);
                UpdatePanelDetails.FirstUpdateButton.onClick.AddListener(OpenUpdatePanel);
                UpdatePanelDetails.SelectButt.onClick.AddListener(SelectFonct);
                UpdatePanelDetails.SelectButt.onClick.AddListener(() => StartAnim(UpdatePanelDetails.CloseUpdPanelAnim));
                UpdatePanelDetails.SelectButt.onClick.AddListener(() => IsOpenUpdPnl = false);
            }

            UpdatePanelDetails.SelectButt.gameObject.SetActive(true);

            if (CharaInfo.CharaData.ObjNameKey == DailyQuestSys.instance.PrefSelPlayer())
                UpdatePanelDetails.SelectButt.gameObject.SetActive(false);

            UpdatePanelDetails.FirstUnlockButton.gameObject.SetActive(false);

            LvlItemsMan.CoinsCheck(CoinsReqItems(), UpdatePanelDetails.UpdCoinsCostText);
            LvlItemsMan.UpgIteCheck(UpgReqItems(), UpdatePanelDetails.UpdItemsCostText);
        }
        else
        {
            UpdatePanelDetails.FirstUpdateButton.gameObject.SetActive(false);
                UpdatePanelDetails.IsMaxLvlButt.gameObject.SetActive(false);
            UpdatePanelDetails.SelectButt.gameObject.SetActive(false);

            UpdatePanelDetails.FirstUnlockButton.gameObject.SetActive(true);
            UpdatePanelDetails.FirstUnlockButton.onClick.AddListener(UnLockCharaCheck);

            RariItemsValCheck(UpdatePanelDetails.FirstUnlCharaCostText, CharaInfo.Price, CharaInfo.CharaRari, UpdatePanelDetails.FirstUnlPriceIcon);
        }
        LevelCounter.instance.SetCharaExpData(CharaInfo);

        UpdatePanelDetails.TryCharaButt.onClick.RemoveAllListeners();
        UpdatePanelDetails.TryCharaButt.onClick.AddListener(TryCharaFonct);

        UpdatePanelDetails.CloseSecButt.onClick.RemoveAllListeners();
        UpdatePanelDetails.CloseSecButt.onClick.AddListener(() => StartAnim(UpdatePanelDetails.CloseUpdPanelAnim));
        UpdatePanelDetails.CloseSecButt.onClick.AddListener(() => IsOpenUpdPnl = false);
        UpdatePanelDetails.CloseSecButt.onClick.AddListener( () => SetCharaUpdData(false));

        int CharaLvl = playerLevel;
        int AttVal = CharaInfo.CharaInfo.attackInfodet.OnHitdet.BaseDamVal + ((CharaLvl - 1) * CharaInfo.CharaInfo.attackInfodet.OnHitdet.AddDamVal);
        AttackTextMan(UpdatePanelDetails.AttValText, CharaInfo.CharaInfo.attackInfodet.OnHitdet.BullNum, AttVal,
            UpdatePanelDetails.AttValText.gameObject);

        bool ShowAddVal = true;
        if(LockBoolCheck() ) ShowAddVal = false;
        AddValEff(CharaInfo.CharaInfo.attackInfodet.OnHitdet.AddDamVal, UpdatePanelDetails.AddAttValText, ShowAddVal);

        int HpVal = CharaInfo.CharaInfo.BaseHp + ((CharaLvl - 1) * CharaInfo.CharaInfo.AddHpVal);
        UpdatePanelDetails.HpValText.text = HpVal.ToString();

        AddValEff(CharaInfo.CharaInfo.AddHpVal, UpdatePanelDetails.AddHpValText, ShowAddVal);

        TextTranslate(UpdatePanelDetails.RechTimeText, "<" + CharaInfo.CharaInfo.RechargeTime.ToString() + "> <s>");

        SetSliderVal(SliderType.AttSlider, UpdatePanelDetails.AttSlider);
        SetSliderVal(SliderType.HpSlider, UpdatePanelDetails.HpSlider);
        SetSliderVal(SliderType.RechSlider, UpdatePanelDetails.RechSlider);
        SetSliderVal(SliderType.MovSlider, UpdatePanelDetails.MovSlider);

        TextTranslate(UpdatePanelDetails.CharaName, "_" + CharaInfo.CharaData.ObjNameKey);
        TextTranslate(UpdatePanelDetails.CharaDescr, CharaInfo.CharaData.ObjNameKey + ".desc");
        TextTranslate(UpdatePanelDetails.LevelText, "<_Level> " + "<" + playerLevel.ToString() + ">");


        SetSelectCharaInfos();
    }

    public void SetCharaExpData(int CharaExp, int CharaNextExp, int CharaPrevExp, int CharaLvl)
    {
        int CharaExpLvl = DailyQuestSys.instance.PrefInGamePlayerExp(CharaInfo, false);

        UpdatePanelDetails.CharaExpSlider.maxValue = CharaNextExp - CharaPrevExp;
        UpdatePanelDetails.CharaExpSlider.value = CharaExp - CharaPrevExp;
        UpdatePanelDetails.CharaExpText.text = CharaExp + "/" + CharaNextExp;
        TextTranslate(UpdatePanelDetails.CharaExpLvlText, "<_Level> <" + CharaLvl.ToString() +">");
    }

    private void TryCharaFonct()
    {
        GameObject TryCharaMan = new GameObject("TryChara Man");
        TryCharaSys Man = TryCharaMan.AddComponent<TryCharaSys>();

        DailyQuestSys.instance.PrefSelDemoPlayer(true, CharaInfo);
        LevelCounter.instance.LoadLevel(TryCharaLvlName);
    }
    //Update Panel Section

    private void OpenUpdatePanel()
    {
        StartAnim(SecondUpdatePanelDetails.OpenCharaSecAnim);
        IsOpenUpdPnl = true;
        SetCharaUpdData(false);
    }

    private void SetCharaUpdData(bool UpdEffXUnlockChara)
    {
        Infos.Clear();

        string UpdText = "";
        if(!UpdEffXUnlockChara)
            UpdText = "_Did you really want to upgrade this character?";
        else
            UpdText = "_Did you really want to unlock this character?";
        TextTranslate(SecondUpdatePanelDetails.UpTextUpdPan, UpdText);

        SecondUpdatePanelDetails.ClosePnlButt.onClick.RemoveAllListeners();
        SecondUpdatePanelDetails.ClosePnlButt.onClick.AddListener(CloseUpdPnlEvent);

        SecondUpdatePanelDetails.UpdateButton.onClick.RemoveAllListeners();
        SecondUpdatePanelDetails.UnlockButton.onClick.RemoveAllListeners();

        if (!UpdEffXUnlockChara)
        {
            SecondUpdatePanelDetails.UpdateButton.gameObject.SetActive(playerLevel < maxLevel);
            if(playerLevel < maxLevel) SecondUpdatePanelDetails.UpdateButton.onClick.AddListener(AddLevel); 
            SecondUpdatePanelDetails.UnlockButton.gameObject.SetActive(false);
        }
        else
        {
            SecondUpdatePanelDetails.UpdateButton.gameObject.SetActive(false);
            
            SecondUpdatePanelDetails.UnlockButton.gameObject.SetActive(true);
        }

        CoinsValCheck(SecondUpdatePanelDetails.UpdateCoins, CoinsReqItems());
        UpgIteValCheck(SecondUpdatePanelDetails.UpdateItems, UpgReqItems());

        TextTranslate(SecondUpdatePanelDetails.AttackNameText, "_" + CharaInfo.CharaInfo.attackInfodet.AttName);
        TextTranslate(SecondUpdatePanelDetails.AttackDescText, CharaInfo.CharaInfo.attackInfodet.AttName + ".desc");

        TextTranslate(SecondUpdatePanelDetails.RechTimeText, "<" + CharaInfo.CharaInfo.RechargeTime.ToString() + "> <s>");

        int CharaLvl = playerLevel;
        int PrevCharaLvl = CharaLvl - 1;
        int AttVal = CharaInfo.CharaInfo.attackInfodet.OnHitdet.BaseDamVal + ( PrevCharaLvl * CharaInfo.CharaInfo.attackInfodet.OnHitdet.AddDamVal);
        AttackTextMan(SecondUpdatePanelDetails.AttValText, CharaInfo.CharaInfo.attackInfodet.OnHitdet.BullNum, AttVal, SecondUpdatePanelDetails.AttHolObj);

        
        if(IsOpenUpdPnl) AddValEff(CharaInfo.CharaInfo.attackInfodet.OnHitdet.AddDamVal, SecondUpdatePanelDetails.AddAttValText, UpdEffXUnlockChara);
        else SecondUpdatePanelDetails.AddAttValText.gameObject.SetActive(false);

        int HpVal = CharaInfo.CharaInfo.BaseHp + ( PrevCharaLvl * CharaInfo.CharaInfo.AddHpVal);
        SecondUpdatePanelDetails.HpValText.text = HpVal.ToString();

        if(IsOpenUpdPnl) AddValEff(CharaInfo.CharaInfo.AddHpVal, SecondUpdatePanelDetails.AddHpValText, UpdEffXUnlockChara);
        else SecondUpdatePanelDetails.AddHpValText.gameObject.SetActive(false);

        // ==================Special Attack Infos==============================

        PlayerData.AttackInfos SpeAttinfo = CharaInfo.CharaInfo.SpeAttDet;
        TextTranslate(SecondUpdatePanelDetails.SpeAttNameText, "_" + SpeAttinfo.AttName);
        TextTranslate(SecondUpdatePanelDetails.SpeAttDescText, SpeAttinfo.AttName + ".desc");

        if (SpeAttinfo.attackType == PlayerData.AttackSys.NormalAttack)
        {
            SecondUpdatePanelDetails.GadHpHold.gameObject.SetActive(false);
            SecondUpdatePanelDetails.AnothGadHpHold.gameObject.SetActive(false);
            SecondUpdatePanelDetails.AnothGadAttHold.gameObject.SetActive(false);

            int AddAttVal = SpeAttinfo.OnHitdet.BaseDamVal + ( PrevCharaLvl * SpeAttinfo.OnHitdet.AddDamVal );
            AttackTextMan(SecondUpdatePanelDetails.SpeAttValText, SpeAttinfo.OnHitdet.BullNum, AddAttVal, SecondUpdatePanelDetails.SpeAttHold);
            TextTranslate(SecondUpdatePanelDetails.GadgAttName, "<_Damage>");

            AddValEff(SpeAttinfo.OnHitdet.AddDamVal, SecondUpdatePanelDetails.AddSpeAttValText, UpdEffXUnlockChara);

        }
        else if (SpeAttinfo.attackType == PlayerData.AttackSys.Gadgettype)
        {
            CharaInGameData GadData = SpeAttinfo.Gadgetdet.CharaInfo;

            SecondUpdatePanelDetails.GadHpHold.gameObject.SetActive(true);

            int GadHpVal = GadData.BaseHp + ( PrevCharaLvl * GadData.AddHpVal);
            SecondUpdatePanelDetails.GadgHpValText.text = GadHpVal.ToString();
            AddValEff(GadData.AddHpVal, SecondUpdatePanelDetails.GadgAddHpValText, UpdEffXUnlockChara);
            TextTranslate(SecondUpdatePanelDetails.GadgHpName, "<_" + SpeAttinfo.Gadgetdet.CharaData.ObjNameKey + "> < > <_Hp>");
            TextTranslate(SecondUpdatePanelDetails.GadgAttName, "<_" + SpeAttinfo.Gadgetdet.CharaData.ObjNameKey + "> < > <_Damage>");

            PlayerData.AttackInfos GadAttInfo = GadData.attackInfodet;
            if (GadAttInfo.attackType == PlayerData.AttackSys.NormalAttack)
            {
                SecondUpdatePanelDetails.AnothGadHpHold.gameObject.SetActive(false);
                SecondUpdatePanelDetails.AnothGadAttHold.gameObject.SetActive(false);

                int SpeAttVal = GadAttInfo.OnHitdet.BaseDamVal + ( PrevCharaLvl * GadAttInfo.OnHitdet.AddDamVal);
                AttackTextMan(SecondUpdatePanelDetails.SpeAttValText, SpeAttinfo.OnHitdet.BullNum, SpeAttVal, SecondUpdatePanelDetails.SpeAttHold);

               AddValEff(GadAttInfo.OnHitdet.AddDamVal, SecondUpdatePanelDetails.AddSpeAttValText, UpdEffXUnlockChara);

            }
            else if (GadAttInfo.attackType == PlayerData.AttackSys.Gadgettype)
            {
                SecondUpdatePanelDetails.AnothGadHpHold.gameObject.SetActive(true);
                SecondUpdatePanelDetails.AnothGadAttHold.gameObject.SetActive(true);


              TextTranslate(SecondUpdatePanelDetails.AnothGadgHpName, "<_" + GadAttInfo.Gadgetdet.CharaData.ObjNameKey + "> < > <_Hp>");
              TextTranslate(SecondUpdatePanelDetails.AnothGadgAttName, "<_" + GadAttInfo.Gadgetdet.CharaData.ObjNameKey + "> < > <_Damage>");

                SecondUpdatePanelDetails.SpeAttHold.gameObject.SetActive(false);

                int AnothGadHpVal = GadAttInfo.Gadgetdet.CharaInfo.BaseHp + ( PrevCharaLvl * GadAttInfo.Gadgetdet.CharaInfo.AddHpVal);
                SecondUpdatePanelDetails.AnothGadgHpValText.text = AnothGadHpVal.ToString();

                AddValEff(GadAttInfo.Gadgetdet.CharaInfo.AddHpVal, SecondUpdatePanelDetails.AnothGadgAddHpValText, UpdEffXUnlockChara);

                int GadAttVal = GadAttInfo.Gadgetdet.CharaInfo.attackInfodet.OnHitdet.BaseDamVal + ( PrevCharaLvl * GadAttInfo.Gadgetdet.CharaInfo.attackInfodet.OnHitdet.AddDamVal);
                AttackTextMan(SecondUpdatePanelDetails.AnothGadgAttValText, GadAttInfo.Gadgetdet.CharaInfo.attackInfodet.OnHitdet.BullNum, GadAttVal,
                        SecondUpdatePanelDetails.AnothGadAttHold);

                AddValEff(GadAttInfo.Gadgetdet.CharaInfo.attackInfodet.OnHitdet.AddDamVal, SecondUpdatePanelDetails.AnothGadgAddAttValText,
                    UpdEffXUnlockChara);
            }
        }
    }

    private void CloseUpdPnlEvent()
    {
        StopAllCoroutines();
        StartAnim(SecondUpdatePanelDetails.ClosePnlAnim);
    }


    private void AttackTextMan(TextMeshProUGUI Text, int BullNum, int AttVal, GameObject TextHold)
    {
        if(AttVal > 0)
        {
            TextHold.gameObject.SetActive(true);
            if (BullNum > 1)
                Text.text = AttVal + " X " + BullNum;
            else
                Text.text = AttVal.ToString();
        }
        else
            TextHold.gameObject.SetActive(false);
    }

    public List<UpdInfos> Infos = new List<UpdInfos>();
    private bool StartEff;

    [System.Serializable]
    public class UpdInfos
    {
        public TextMeshProUGUI text;
        public int Val, ValCount;
        public float RateCount;
    }

    private void AddValEff(int AddVal, TextMeshProUGUI Text, bool UpdXUnlChara)
    {
        if (!UpdXUnlChara)
        {
            if (AddVal > 0)
            {
                UpdInfos info = new UpdInfos();
                info.text = Text;
                info.Val = AddVal;
                Infos.Add(info);
                Text.gameObject.SetActive(true);
            }
            else
                Text.gameObject.SetActive(false);

        }
        else
            Text.gameObject.SetActive(false);
    }

    private void AddEffSysManager()
    {
        if (Infos.Count > 0)
        {
            for (int i = 0; i < Infos.Count; i++)
            {
                int Val = Infos[i].Val;
                int AddVal = (int)Mathf.Ceil(Val * .2f);

                Infos[i].RateCount += Time.deltaTime;
                if (Infos[i].RateCount > 1f)
                {
                    Infos[i].RateCount = 0;
                    Infos[i].ValCount += AddVal;
                    Infos[i].text.text = "+ " + Infos[i].Val;

                    Infos[i].text.text = "+ " + Infos[i].ValCount;
                    if (Infos[i].Val >= Infos[i].ValCount)
                    {
                        Infos[i].text.text = "+ " + Infos[i].Val;
                        Infos.Remove(Infos[i]);
                        return;
                    }
                }
            }
        }
    }

    private void AddLevel()
    {
        UnityEvent Eve = new UnityEvent();
        Eve.AddListener(AddLvlEvent);

        List<LevelCounter.RewData> UpdateCost = new List<LevelCounter.RewData>();

        RewData coins = new RewData();
        coins.ItemDataType = LevelCounter.ItemTypeData.Items;
        coins.rewItemType = RewType.Item;
        coins.ItemType = LevelCounter.ItemType.Coins;
        coins.RewVal = CoinsReqItems();

        RewData UpdItem = new RewData();
        UpdItem.ItemDataType = LevelCounter.ItemTypeData.Items;
        UpdItem.rewItemType = RewType.Item;
        UpdItem.ItemType = LevelCounter.ItemType.UpgItem;
        UpdItem.RewVal = UpgReqItems();

        UpdateCost.Add(coins);
        UpdateCost.Add(UpdItem);

        LevelCounter.instance.BuyFonct(UpdateCost, Eve);
    }

    private void AddLvlEvent()
    {
        playerLevel++;
        StartAnim(SecondUpdatePanelDetails.UpdateCharaAnim);
        StartAnim(UpdatePanelDetails.OpenUpdPanelAnim);
        StartAnim(SecondUpdatePanelDetails.ClosePnlAnim);
        DailyQuestSys.instance.PrefPlayerLvl(CharaInfo, true);
        DailyQuestSys.instance.UpgradeCharaToLvl(CharaInfo);

        PlayerInfosCheck();
        CharactersSecManager.instance.InitializeScr();    // To Set Characters Data
    }
    //------------Unlock Section-------------

    private void UnLockCharaCheck()
    {
        SecondUpdatePanelDetails.UnlockButton.onClick.RemoveAllListeners();
        RariItemsValCheck(SecondUpdatePanelDetails.UnlCharaCostText, CharaInfo.Price, CharaInfo.CharaRari, SecondUpdatePanelDetails.UnlPriceIcon);

        StartAnim(SecondUpdatePanelDetails.OpenCharaSecAnim);
        IsOpenUpdPnl = true;
        SetCharaUpdData(true);

        UnityEvent Event = new UnityEvent();
        Event.AddListener(UnLockCharacter);

        List<LevelCounter.RewData> Cost = new List<LevelCounter.RewData>();
        RewData Price = new RewData();
        Price.ItemDataType = ItemTypeData.Items;
        Price.rewItemType =  RewType.RariItem;
        Price.RariItemType = CharaInfo.CharaRari;
        Price.RewVal = CharaInfo.Price;
        Cost.Add(Price);

        SecondUpdatePanelDetails.UnlockButton.onClick.RemoveAllListeners();
        SecondUpdatePanelDetails.UnlockButton.onClick.AddListener(() => LevelCounter.instance.BuyFonct(Cost, Event));
    }

    private void UnLockCharacter()
    {
        DailyQuestSys.instance.PrefIsLockPlayer(true, CharaInfo);
        DailyQuestSys.instance.UnLockCharacter(CharaInfo);
        StartAnim(UpdatePanelDetails.OpenUpdPanelAnim);
        StartAnim(SecondUpdatePanelDetails.ClosePnlAnim);
        StartAnim(SecondUpdatePanelDetails.UnlockCharaAnim);
        CharactersSecManager.instance.InitializeScr();
        PlayerInfosCheck();
    }


    //============Try Chara Sec=======

    public void CancelTryChara(PlayerData Data)
    {
        SetSelectedChara(Data);
        StartAnim(UpdatePanelDetails.OpenUpdPanelAnim);
    }

}


public class TryCharaSys : MonoBehaviour
{
    private void Update()
    {
        bool IsTest = PlayerPrefs.GetInt("IsCheckTestChara") == 0 ? false : true;

        if (IsTest)
        {
            PlayerPrefs.SetInt("IsTestChara", 1);
            Destroy(this.gameObject);
            return;
        }
        DontDestroyOnLoad(this.gameObject);
    }
}