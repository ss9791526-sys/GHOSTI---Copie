using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using static HealthBar;
using UnityEngine.SceneManagement;
using static InGameItemsMan;
using static InGameItemsDataMan;

public class LevelCounter : MonoBehaviour
{
    //For Add Exp Mul Eff
    float ExpMul;
    public bool IsTestGameMode;
    public List<RewData> AddItemsList = new List<RewData>();

    [Space]

    [SerializeField] private InGameItemsDataMan ItemsDatas;
    [SerializeField] private Gradient SuffItemCol, InSuffItemCol;
    [SerializeField] private GameObject BlinkPanel;
    [SerializeField] private ObjsAnimManager OpenUpBarAnim, CloseUpBarAnim;
    [SerializeField] float StartLvlDel;
    [SerializeField] LevelData MainMenuScene;

    [SerializeField] private GameObject StartDelPnl;
    Animator BlinkEffAnim, StartDelAnim;

    [Header("Notice Text Sys Sec")]
    [SerializeField] private TranslatorText NoticeText;

    [Header("Slow Mot Eff")]
    [SerializeField] private GameObject SlowMotPnl;

    [Header("World Level")]
    [SerializeField] private TextMeshProUGUI WrldLvlText;
    [SerializeField] private ObjsAnimManager WrldLvlUpAnim;
    [SerializeField] private GameObject EnemiesLvlUpEff;
    int WorldLvl;
    int EnemiesAddVal;

    [Header("Experience Section")]
    [SerializeField] private float MultiNum;
    [SerializeField] private float PowMultip;
    [SerializeField] private float DivNum;
    [SerializeField] private Slider LevelSlider;
    [SerializeField] private TextMeshProUGUI CurrentRequiredXpText, GloabaLLevelText;
    [SerializeField] private AudioClip XpAddSFX;
    [SerializeField] private Gradient XpCol;
    private int AddVal;


    [Header("Rarity Items Sec")]
    [SerializeField] Button[] RariItemsButt;
    [SerializeField] List<RewData> RarityItemsList;

    [Header("Load Levels Sect")]
    [SerializeField] private Image loadingScreen;
    [SerializeField] private Slider slider;
    [SerializeField] TranslatorText OnLoadNoticeNameText, OnLoadNoticeText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] int MaxNoticeTextsNum;
    [SerializeField] TextAsset LoadPnlTextHold;

    [Header("Lvl Up Rew")]
    [SerializeField] private ObjsAnimManager LvlUpAnim;
    [SerializeField] private TranslatorText LvlUpText;
    [SerializeField] private Button[] rewInfos;
    List<RewButtCheckList> RewButtData = new List<RewButtCheckList>();
    private LvlAudioManagement AudioMan;

    [Header("ONLY For Main Menu = Insuffisant Items Panel")]
    [SerializeField] private ObjsAnimManager UnSiffItemsAnim;
    [SerializeField] private ObjsAnimManager CloseUnsiItemsPnlAnim;
    [SerializeField] private TranslatorText NessItemsValText;
    [SerializeField] private Button GoToBuyItems, ClosePnlButt;
    [SerializeField] private TextMeshProUGUI NessGemCostText, NessItemValText;
    [SerializeField] private ObjsAnimManager ShopItemsAnim;

    private DailyQuestSys InGameMissMan;


    [System.Serializable]
    public class RewData
    {
        public int RewVal;
        [Range(0, 1)]
        public float RewDropPoss;
        [Range(0, 1)]
        public List<RewItemsPoss> RewItemsPoss = new List<RewItemsPoss>();

        public ItemTypeData ItemDataType;

        [Header("Only For Chest Type")]
        public RariItem ChestType;

        [Header("ONLY For ItemsData Type")]
        public RewType rewItemType;
        public ItemType ItemType;
        public RariItem RariItemType;
    }

    [System.Serializable]
    public class RewItemsPoss
    {
        [Range(0, 1)]
        public float RewItemsPossRate;
        public int RewVal;
    }

    public enum RewType
    {
        Item,
        RariItem
    }

    public enum ItemType
    {
        Coins,
        Gems,
        UpgItem,
        Exp
    }

    public enum RariItem
    {
        DropItems,
        BasicItems,
        RareItems,
        EpicItems,
        SuperRareItems,
        LegendaryItems,
        MythicItems
    }

    public enum ItemTypeData
    {
        Items,
        Chests, MystObj
    }

    InGameItemsMan ItemsMan;
    LevelCounter LvlMan;
    DailyQuestSys QuestsMan;
    private void Awake()
    {
        instance = this;

        InGameMissMan = FindObjectOfType<DailyQuestSys>();
        BlinkEffAnim = BlinkPanel.GetComponent<Animator>();
        StartDelAnim = StartDelPnl.GetComponent<Animator>();     
        ItemsMan = FindObjectOfType<InGameItemsMan>();  
        QuestsMan = FindObjectOfType<DailyQuestSys>();
    }

    public static LevelCounter instance;

    private void Start()
    {
        WorldLvl = DailyQuestSys.instance.PrefInGameWrldLvl(false);

        AudioMan = FindObjectOfType<LvlAudioManagement>();
        WrldLvlText.text = WorldLvl.ToString();

        ClosePnlButt.onClick.AddListener(() => StartAnim(CloseUnsiItemsPnlAnim));

        RewButtData = InGameItemsMan.instance.GetRewButtData(rewInfos);
        List<RewButtCheckList> ButtList = InGameItemsMan.instance.GetRewButtData(RariItemsButt);

        
        RewardsCheckSys(RarityItemsList, ButtList, true, false);
        BlinkPanelEff();

        if(IsTestGameMode) TestAddRew(AddItemsList);
        LevelUp();
        TextTranslatorManager.instance.SetTextAssets(LoadPnlTextHold);
    }

   public void TestAddRew(List<RewData> Rewards)
    {
        List<RewData> RewInfos = new List<RewData>();

        for (int i = 0; i < Rewards.Count; i++)
        {
            float DropPor = Random.Range(0f, 1f);
            if(DropPor <= Rewards[i].RewDropPoss)
            {
                RewData Data = Rewards[i];

                RewInfos.Add(Data);

                if (Rewards[i].ItemDataType == ItemTypeData.Items)
                {
                    if (Rewards[i].rewItemType == RewType.Item)
                    {
                        //========For Add Enemy Exp Mul Eff
                        RewData ItemData = Rewards[i];

                        AddItemsMan(Data.RewVal, Data.ItemType);
                    }
                    else if (Data.rewItemType == RewType.RariItem)
                        AddRarItemsMan(Data.RewVal, Data.RariItemType);
                }
            }
        }
        InGameItemsMan.instance.SetChests(Rewards);
    }

    private void Update()
    {
        EffectMan();
    }

    public void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    public void ReadText(TranslatorText Text, string text, TextAsset TextHold = null)
    {
        Text.ReadTextFile(TextHold, text);
    }

    public int GetGlobalLvl(int Lvl)
    {
        var GloLvl = Lvl;
        return GloLvl;
    }

    public void NoticeTextAction(string Text)
    {
        ReadText(NoticeText, Text);
        NoticeText.gameObject.SetActive(false);
        StartCoroutine(CloseText());
    }

    private IEnumerator CloseText()
    {
        NoticeText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2);
        NoticeText.gameObject.SetActive(false);
    }

    public void BlinkPanelEff()
    {
        BlinkPanel.SetActive(false);
        StartCoroutine(Blinkeff(2, BlinkPanel, null));
    }

    public void StartDelSystem(UnityEvent FinDelEvent)
    {
        StartDelPnl.gameObject.SetActive(false);
        UnityEvent Event = FinDelEvent;
        Event.AddListener( () => InGameItemsMan.instance.OpenChest(null) );
        Event.AddListener( () => BlinkPanelEff() );
        StartCoroutine(Blinkeff(StartLvlDel, StartDelPnl, Event));
    }

    private IEnumerator Blinkeff(float BlinkStartDel, GameObject Anim, UnityEvent FinEvent)
    {
        Anim.gameObject.SetActive(true);
        yield return new WaitForSeconds(BlinkStartDel);

        //Anim.SetTrigger("Blink");
        if (FinEvent != null)
            FinEvent.Invoke();
        Anim.gameObject.SetActive(false);
    }

    //================= Slow Mot Eff======

    public void SlowMotEff(bool StartEff)
    {
        SlowMotPnl.SetActive(StartEff);
    }

    //======Up And Down Up Items Bar Anim====
    public void ItemsUpBarAnim(bool IsOpen)
    {
        if (IsOpen)
            StartAnim(OpenUpBarAnim);
        else
            StartAnim(CloseUpBarAnim);
    }

    //===================Player Exp System Section================

    private int RequiredXpCalcule(int Lvl)
    {
        int TotalReq = 0;

        for (int GloLevel = 1; GloLevel <= Lvl; GloLevel++)
        {
            TotalReq += (int)Mathf.Floor(GloLevel + MultiNum * Mathf.Pow(PowMultip, GloLevel / DivNum));
        }
        return TotalReq / 4;
    }
    
    private void LevelUp()
    {
        SetGloLvl();

        SetWorldLvl();
    }

    private void SetGloLvl()
    {
        int PrefVal = DailyQuestSys.instance.PrefExp(false);
        int PrefLvl = DailyQuestSys.instance.PrefInGameLvl(false);
        int CheckVal = RequiredXpCalcule(PrefLvl);

        if (PrefVal >= CheckVal)
        {
            for (int i = PrefLvl; i < 100; i++)
            {
                if (InGameMissMan != null)
                    InGameMissMan.ReachExpLvl();

                if (RequiredXpCalcule(i) > CheckVal)
                {
                    DailyQuestSys.instance.PrefInGameLvl(true, i);
                    SetLVLUpItems(i);
                    break;
                }
            }
        }

        int GloLvl = DailyQuestSys.instance.PrefInGameLvl(false);
        int PrevVal = GloLvl;
        GloabaLLevelText.text = GloLvl.ToString();
        CurrentRequiredXpText.text = PrefVal + "/" + RequiredXpCalcule(GloLvl);

        LevelSlider.maxValue = RequiredXpCalcule(GloLvl) - RequiredXpCalcule(PrevVal - 1);
        LevelSlider.value = PrefVal - RequiredXpCalcule(PrevVal - 1);
    }

    public void SetCharaExpData(PlayerData CharaData)
    {
        SetCharaLvl(CharaData);

        int CharaExp = DailyQuestSys.instance.PrefInGamePlayerExp(CharaData, false);
        int CharaLvl = DailyQuestSys.instance.PrefInGamePlayerLvl(CharaData, false);
        int NextLvlVal = RequiredXpCalcule(DailyQuestSys.instance.PrefInGamePlayerLvl(CharaData, false));
        int NextLvl = CharaLvl;
        int CharaPrevExp = RequiredXpCalcule(NextLvl - 1);

        OpenCharacterSecAnim.instance.SetCharaExpData(CharaExp, NextLvlVal, CharaPrevExp, CharaLvl);
    }

    private void SetCharaLvl(PlayerData MCData)
    {
        int PrefVal = DailyQuestSys.instance.PrefInGamePlayerExp(MCData, false);
        int PrefLvl = DailyQuestSys.instance.PrefInGamePlayerLvl(MCData, false);
        int CheckVal = RequiredXpCalcule(DailyQuestSys.instance.PrefInGamePlayerLvl(MCData, false));

        if (PrefVal >= CheckVal)
        {
            for (int i = PrefLvl; i < 100; i++)
            {
                // if (InGameMissMan != null)
                //  InGameMissMan.ReachExpLvl();

                if (RequiredXpCalcule(i)> CheckVal)
                {
                    DailyQuestSys.instance.PrefInGamePlayerLvl(MCData, true, i);
                    break;
                }
            }
        }
    }


    private IEnumerator LevelUpCheck(int ReachLvl, int GlobalLevel)
    {
        float Rate = 10f;
        for(int i = GlobalLevel + 1; i <= ReachLvl; i++)
        {
            SetLVLUpItems(i);
            yield return new WaitForSeconds(Rate);
        }
    }


    LevelData Lvldata;
    public void SetLvlType(LevelData LvlType)
    {
        Lvldata = LvlType;
    }

    private void AddExpVal(int ExpVal)
    {
        bool CantAdd = false;

        if(Lvldata != null)
        {
            if (Lvldata.Leveltype != LevelData.LevelType.TestCharaRoom)
            {
                if (Lvldata.Leveltype == LevelData.LevelType.SurviveType)
                {
                    LvFinStarsCou.instance.AddExp((int)Mathf.Ceil(ExpVal * (1 + ExpMul)));
                    CantAdd = true;
                }
                else
                {
                    AddCharaExpVal(ExpVal);
                }
            }
        }
        if(!CantAdd)
        {
            int ExpValue = (int)Mathf.Ceil(ExpVal * (1 + ExpMul));
            DailyQuestSys.instance.PrefExp(true, ExpValue);
            LevelUp();
        }
    }

    public void AddCharaExpVal(int ExpVal)
    {
        DailyQuestSys.instance.PrefInGamePlayerExp(PlayerManager.instance.GetMCData(), true, ExpVal);
    }

    private void SetLVLUpItems(int RewLvl)
    {
        StartAnim(LvlUpAnim);
        ReadText(LvlUpText, RewLvl.ToString());
        InGameItemsMan.instance.ItemDataCheck(ItemsDatas.GameLvlRewds[RewLvl].LvlRewd, RewButtData);
    }


    //===================Add Exp Por Effect===================

    public List<EffectData> effectData = new List<EffectData>();
    HealthBar healthBar;

    public void SetMCHealthBar(HealthBar HpBar)
    {
        healthBar = HpBar;
    }

    private void EffectMan()
    {
        if (effectData.Count > 0)
        {
            foreach (EffectData effData in effectData)
            {
                if (effData.effectType == EffType.EffPerSec)
                {
                    effData.TimeCount += Time.deltaTime;

                    if (effData.TimeCount >= effData.EffTime)
                    {
                        CloseEff(effData.EffectObjKey);
                        return;
                    }
                }
            }
        }
    }

    public void AddEff(EffectData Data)
    {
        ExpMul += Data.EffMul;

        healthBar.AddEff(Data);
        effectData.Add(Data);
    }

    public void CloseEff(string ObjKey)
    {
        List<EffectData> List = new List<EffectData>();

        for (int i = 0; i < effectData.Count; i++)
            if (effectData[i].EffectObjKey == ObjKey)
            {
                ExpMul -= effectData[i].EffMul;
                if(ExpMul <= 0)
                    ExpMul = 0;

                List.Add(effectData[i]);
            }

        if (List.Count > 0)
            for (int i = 0; i < List.Count; i++)
                effectData.Remove(List[i]);

        healthBar.CloseEff(ObjKey);
    }

    //=======================World Level Section===========================

    private void SetWorldLvl()
    {
        if (InGameMissMan == null)
            InGameMissMan = FindObjectOfType<DailyQuestSys>();

        int LvlNum = InGameMissMan.PrefInGameWrldLvl(false);
        int GlobalLevel = InGameMissMan.PrefInGameWrldLvl(false);
        int AddVal = 5;
        int WrldLvl = (int)Mathf.Floor(GlobalLevel / AddVal);
        WrldLvlText.text = WrldLvl.ToString();
        EnemiesAddVal = (WrldLvl -1) * AddVal;

        if (WrldLvl > LvlNum)
        {
            InGameMissMan.PrefInGameWrldLvl(true, WrldLvl);

            if (InGameMissMan != null)
                InGameMissMan.ReachWrldLvl();

            StartAnim(WrldLvlUpAnim);
            //Add Object Lvl System Here

            if(ObjsInLvl.Count > 0) 
                for (int i = 0; i < ObjsInLvl.Count; i++)
                    if (ObjsInLvl[i] == null)
                        ObjsInLvl[i].AddWrldLvl();
        }
    }

    public void SetEnemiesWrldSurLvlType(int GloLvl)
    {
        int AddVal = 5;
        int WrldLvl = (int)Mathf.Ceil(GloLvl / AddVal);
        EnemiesAddVal = (WrldLvl - 1) * AddVal;

        if (ObjsInLvl.Count > 0)
            for (int i = 0; i < ObjsInLvl.Count; i++)
                ObjsInLvl[i].AddWrldLvl();
    }

   public List<HealthBar> ObjsInLvl = new List<HealthBar>();
    public int SetWrldLvl(int BaseLvlNum, HealthBar ObjHpBar)
    {
        bool CantAdd = false;
        if (ObjsInLvl.Count > 0)
        {
            if( !ObjsInLvl.Contains(ObjHpBar) )
            {
               ObjsInLvl.Add(ObjHpBar);
            }
        }
        else ObjsInLvl.Add(ObjHpBar);

        if (InGameMissMan == null)
            InGameMissMan = FindObjectOfType<DailyQuestSys>();

        int LvlNum = InGameMissMan.PrefInGameWrldLvl(false);
        int GlobalLevel = InGameMissMan.PrefInGameWrldLvl(false);
        int AddVal = 5;
        int WrldLvl = (int)Mathf.Floor(GlobalLevel / AddVal);
        WrldLvlText.text = WrldLvl.ToString();
        EnemiesAddVal = WrldLvl * AddVal;

        int NewWrldLvl = WrldLvl + 1;
        if (NewWrldLvl > LvlNum)
        {
            InGameMissMan.PrefInGameWrldLvl(true, NewWrldLvl);
        }

        int lvlNum = BaseLvlNum + EnemiesAddVal;

        return lvlNum;
    }

    public void EnemyDead(HealthBar HpBar)
    {
            if( ObjsInLvl.Contains(HpBar) )
            {
               ObjsInLvl.Remove(HpBar);
            }
    }

    //==========================Item Val Check Section============================

    public bool CoinsCheck(int Val, TextMeshProUGUI ValText, Image ItemImg = null, Button ItemButt = null)
    {
        RewData Data = new RewData();
        Data.ItemType = ItemType.Coins;
        Data.RewVal = Val;
        return ItemsValCheck(Data, ValText, ItemImg, true);
    }

    public bool GemsCheckVal(int Val, TextMeshProUGUI ValText, Image ItemImg = null, Button ItemButt = null)
    {
        RewData Data = new RewData();
        Data.ItemDataType = ItemTypeData.Items;
        Data.ItemType = ItemType.Gems;
        Data.RewVal = Val;
        return ItemsValCheck(Data, ValText, ItemImg, true);
    }

    public bool UpgIteCheck(int Val, TextMeshProUGUI ValText, Image ItemImg = null, Button ItemButt = null)
    {
        RewData Data = new RewData();
        Data.ItemDataType = ItemTypeData.Items;
        Data.ItemType = ItemType.UpgItem;
        Data.RewVal = Val;
        return ItemsValCheck(Data, ValText, ItemImg, true);
    }

    public void RariItemCheck(int Val, RariItem ItemType, TextMeshProUGUI ValText, Image ItemImg)
    {
        RewData Data = new RewData();
        Data.rewItemType = RewType.RariItem;
        Data.RariItemType = ItemType;
        Data.RewVal = Val;
        ItemsValCheck(Data, ValText, ItemImg, true);
    }

    public void RewardsCheckSys(List<RewData> Rews, List<RewButtCheckList> ButtList, bool IsDefaultVal, bool IsCheckSys)
    {
        if(Rews.Count > 0)
        {
           for(int i = 0; i < Rews.Count; i++)
           {
               if(ButtList.Count > 0) ItemsValCheck(Rews[i], ButtList[i].ValText, ButtList[i].ItemImg, IsCheckSys, ButtList[i].ClickButt, IsDefaultVal);
           }
           for (int Rest = Rews.Count; Rest < ButtList.Count; Rest++)
           {
              if (ButtList[Rest].ClickButt != null)
                  ButtList[Rest].ClickButt.gameObject.SetActive(false);
              ButtList[Rest].ItemImg.sprite = null;
            }
        }

        else
        {
           for (int Rest = 0; Rest < ButtList.Count; Rest++)
           {
              if (ButtList[Rest].ClickButt != null)
                  ButtList[Rest].ClickButt.gameObject.SetActive(false);
              ButtList[Rest].ItemImg.sprite = null;
           }
        }
    }

    public bool ItemsValCheck(RewData Data, TextMeshProUGUI ItemValText, Image ItemImg = null, bool IsCheckVal = false,
        Button ItemButt = null, bool IsDefaultVal = false)
    {
        bool ValEnough = false;
        int Value = 0;
        if (Data.rewItemType == RewType.Item)
        {
            ItemType Itemtype = Data.ItemType;

            int CoinsVal = DailyQuestSys.instance.PrefCoins(false);

            int GemsVal = DailyQuestSys.instance.PrefGems(false);

            int UpgItemsVal = DailyQuestSys.instance.PrefUpgItems(false);

            if (Itemtype == ItemType.Coins)
                Value = CoinsVal;
            else if (Itemtype == ItemType.Gems)
                Value = GemsVal;
            else if (Itemtype == ItemType.UpgItem)
                Value = UpgItemsVal;

        }
        else if (Data.rewItemType == RewType.RariItem)
            Value = DailyQuestSys.instance.PrefSpeItems(Data.RariItemType, false);

        if (IsCheckVal)
        {
            if (ItemValText != null)
                ItemValText.text = Data.RewVal.ToString();
            if (Data.RewVal <= Value)
            {
                if (ItemValText != null)
                    ItemValText.color = SuffItemCol.Evaluate(0);
                ValEnough = true;
            }
            else
            {
                if (ItemValText != null)
                    ItemValText.color = InSuffItemCol.Evaluate(0);
            }
        }
        else
        {
            if (ItemValText != null)
            {
                if (IsDefaultVal)
                    ItemValText.text = Value.ToString();
                else
                    ItemValText.text = Data.RewVal.ToString();
            }
        }
        if(ItemImg != null)
        {
            ItemData ImgData = ItemsDatas.SetItemData(Data);
            ItemImg.sprite = ImgData.ItemImg;
            if (ItemButt != null)
                InGameItemsMan.instance.ButtFonct(ItemButt, ImgData);
        }

        return ValEnough;
    }

    //Buy Fonction Section

    public void AddItems(List<RewData> Datas)
    {
        for (int i = 0; i < Datas.Count; i++)
        {
            if (Datas[i].rewItemType == RewType.Item)
            {
                AddItemsMan(Datas[i].RewVal, Datas[i].ItemType);
            }
            else if (Datas[i].rewItemType == RewType.RariItem)
                AddRarItemsMan(Datas[i].RewVal, Datas[i].RariItemType);
        }
    }

    public void BuyFonct(List<RewData> Datas, UnityEvent BuyEvent)
    {
        bool CanBuy = false;
        for(int i = 0; i < Datas.Count; i++)
        {
            CanBuy = ItemsValCheck(Datas[i], null, null, true);
            if (!CanBuy)
                break;
        }
        if (CanBuy)
        {
            BuyEvent.Invoke();
            for (int i = 0; i < Datas.Count; i++)
            {
                if (Datas[i].rewItemType == RewType.Item)
                {
                    AddItemsMan(-Datas[i].RewVal, Datas[i].ItemType);
                }
                else if (Datas[i].rewItemType == RewType.RariItem)
                    AddRarItemsMan(-Datas[i].RewVal, Datas[i].RariItemType);
            }
        }
        else
        {
            //   if (UnSiffItemsAnim != null)
            //   InsuffItemsAnim();
            //   else
            LevelCounter.instance.NoticeTextAction("_Insuffisant items");
        }
    }


    public void AddItemsMan(int Val, ItemType Itemtype, UnityEvent BuyFonct = null)
    {
        int IteVal = 0;

        int CoinsVal = DailyQuestSys.instance.PrefCoins(false);

        int GemsVal = DailyQuestSys.instance.PrefGems(false);

        int UpgItemsVal = DailyQuestSys.instance.PrefUpgItems(false);

        if (Itemtype == ItemType.Coins)
        {
            IteVal = CoinsVal;
        }
        else if (Itemtype == ItemType.Gems)
        {
            IteVal = GemsVal;
        }
        else if (Itemtype == ItemType.UpgItem)
        {
            IteVal = UpgItemsVal;
        }
        else if (Itemtype == ItemType.Exp)
            AddExpVal(Val);

        IteVal += Val;
        if (IteVal >= 0)
        {
            if (Itemtype == ItemType.Coins)
                DailyQuestSys.instance.PrefCoins(true, Val);
            else if (Itemtype == ItemType.Gems)
                DailyQuestSys.instance.PrefGems(true, Val);
            else if (Itemtype == ItemType.UpgItem)
                DailyQuestSys.instance.PrefUpgItems(true, Val);

            if (BuyFonct != null)
                BuyFonct.Invoke();
        }
        else
            LevelCounter.instance.NoticeTextAction("_Insuffisant items");
        List<RewButtCheckList> ButtList = ItemsMan.GetRewButtData(RariItemsButt);

        RewardsCheckSys(RarityItemsList, ButtList, true, false);
    }


    private void AddRarItemsMan(int Val, RariItem Itemtype)
    {
        int IteVal =  QuestsMan.PrefSpeItems(Itemtype, false);

        int val = IteVal + Val;
        if (val >= 0)
        {
            QuestsMan.PrefSpeItems(Itemtype, true, Val);
        }
        else
            LvlMan.NoticeTextAction("_Insuffisant items");
    }

    private IEnumerator AddItemseff(int MainVal, int Val, AudioClip AddSFX, Gradient ColGra, TextMeshProUGUI Text)
    {
        Text.color = ColGra.Evaluate(0);

        //To Check If The Add Val Is Big Enough
        int Addval = 10;
        int ItemVal = Mathf.Abs(Val);
        int ItemMainVal = MainVal;

        if (ItemVal <= Addval)
            AddVal = ItemVal;
        else
            AddVal = Addval;


        //Adding Vals Sys
        int val = ItemMainVal + Val;
        for (int i = 0; i <= ItemVal; i+= AddVal)
        {
            if (val < ItemMainVal)
                MainVal -= i;
            else
                MainVal += i;

            Text.text = MainVal.ToString();
            yield return new WaitForSecondsRealtime(.01f);
            if((i += AddVal) >= ItemVal)
            {
                MainVal = val;
                Text.text = MainVal.ToString();
                Text.color = Color.white;
                break;
            }
        }

        Text.color = Color.white;
    }

    //======================UnSiff Item Manager========================

    List<RestItemTypeData> ItemsData = new List<RestItemTypeData>();
    public class RestItemTypeData
    {
        public string String;
        public int GemVal;
        public RewData AddVal;

        public bool IsItemType;
        public bool IsRariItemType;
    }

    private void InsuffItemsSys(RewData ItemData)
    {
        int ValLeft = 0;

        GameObject BuyText = GoToBuyItems.GetComponentInChildren<HorizontalLayoutGroup>().gameObject;
        string Text = "";
        ItemType itemType = ItemData.ItemType;
        int Cost = ItemData.RewVal;
        RewData NewData = new RewData();
        NewData = ItemData;

        int CoinsVal = QuestsMan.PrefCoins(false);

        int UpgItemsVal = QuestsMan.PrefUpgItems(false);

        if (itemType == ItemType.Coins)
        {
            int coins = CoinsVal;
            ValLeft = Cost - coins;
            GetRestItemsSys(itemType, ValLeft);
            Text = "<You need> <" + ValLeft + "> <_Coins>";
        }
        else if (itemType == ItemType.Gems)
        {
            Text = "<_You need> <" + ValLeft + "> <_Gems>";
            GoToBuyItems.onClick.AddListener(() => StartAnim(ShopItemsAnim));
        }
        else if (itemType == ItemType.UpgItem)
        {
            int UpgIte = UpgItemsVal;
            ValLeft = Cost - UpgIte;
            GetRestItemsSys(itemType, ValLeft);
            Text = "<_You need> <" + ValLeft + ">  <_Upgrade Items>";
        }
        NewData.RewVal = ValLeft;

        RestItemTypeData Data = new RestItemTypeData();
        Data.IsItemType = true;
        Data.AddVal = NewData;
        Data.String = Text;
        Data.GemVal = GetRestItemsSys(itemType, ValLeft);
        ItemsData.Add(Data);
    }

    private int GetRestItemsSys(ItemType Itemtype, int ItemVal)
    {
        int GemVal = 0;
        int RestItem = 0;

        int CoinsVal = QuestsMan.PrefCoins(false);

        int UpgItemsVal = QuestsMan.PrefUpgItems(false);

        if (Itemtype == ItemType.Coins)
        {
            int coinsVal = CoinsVal;
            RestItem = ItemVal - coinsVal;
            float ValToChan = .1f;
            GemVal = (int)Mathf.Ceil(RestItem * ValToChan);
        }
        else if (Itemtype == ItemType.UpgItem)
        {
            RestItem = ItemVal - UpgItemsVal;
            float ValToChan = .1f * 2;
            GemVal = (int)Mathf.Ceil(RestItem * ValToChan);
        }
        return GemVal;
    }

    // For Rari Iyem Unsiff Items Sys

    private void UnsiffRariItemsSys(RewData ItemData)
    {
        if (UnSiffItemsAnim != null)
        {
             RariItem Itemtype = ItemData.RariItemType;
            int Cost = ItemData.RewVal;
            RewData NewData = new RewData();
            NewData = ItemData;
            int ItemVal = ItemData.RewVal;

            int ValLeft = ItemVal - Cost;
            string Text = "";

            if (Itemtype == RariItem.RareItems)
                Text = "<_You need> <"+  ValLeft + "> <-_Rare Items>";
            if (Itemtype == RariItem.EpicItems)
                Text = "<_You need> <" + ValLeft + "> <_Epic Items>";
            if (Itemtype == RariItem.SuperRareItems)
                Text = "<_You need> <" + ValLeft + "> <_Super Rare Items>";
            if (Itemtype == RariItem.LegendaryItems)
                Text = "<_You need> <" + ValLeft + "> <_Legendary Items>";
            if (Itemtype == RariItem.MythicItems)
                Text = "<_You need> <" + ValLeft + "> <_Mythic Items>";

            NewData.RewVal = ValLeft;

            RestItemTypeData Data = new RestItemTypeData();
            Data.IsItemType = true;
            Data.AddVal = NewData;
            Data.String = Text;
            Data.GemVal = GetRestRariItemsSys(Itemtype, ValLeft);
            ItemsData.Add(Data);
        }
    }

    private int GetRestRariItemsSys(RariItem Itemtype, int ItemVal)
    {
        int Val = 0;
        int RestItem = 0;

        int Value = QuestsMan.PrefSpeItems(Itemtype, false);
        int MulVal = 0;

        if (Itemtype == RariItem.RareItems)
        {
            MulVal = 19;
        }
        else if (Itemtype == RariItem.EpicItems)
        {
            MulVal = 69;
        }
       else if (Itemtype == RariItem.SuperRareItems)
        {
            MulVal = 139;
        }
        else if (Itemtype == RariItem.LegendaryItems)
        {
            MulVal = 189;
        }
        else if (Itemtype == RariItem.MythicItems)
        {
            MulVal = 289;
        }

        RestItem = ItemVal - Value;
        Val = RestItem * MulVal;

        return Val;
    }

    private void InsuffItemsAnim()
    {
        StartAnim(UnSiffItemsAnim);
        BuyRestItem();
    }

    private void BuyRestItem()
    {
        int gemsVal = 0;
        NessItemValText.text = "";

        for (int i = 0; i < ItemsData.Count; i++)
        {
            gemsVal += ItemsData[i].GemVal;
            NessItemValText.text += ItemsData[i].String + "/n";
        }
        GemsCheckVal(gemsVal, NessGemCostText);
        GoToBuyItems.onClick.RemoveAllListeners();
        GoToBuyItems.onClick.AddListener(() => RestItemBuy(gemsVal));

        ClosePnlButt.onClick.RemoveAllListeners();
        ClosePnlButt.onClick.AddListener(CloseButtFonct);
    }

    private void RestItemBuy(int gemsVal)
    {
        List<RewData> Datas = new List<RewData>();
        for (int i = 0; i < ItemsData.Count; i++)
            Datas.Add(ItemsData[i].AddVal);

        AddItems(Datas);
        if (GemsCheckVal(gemsVal, NessGemCostText))
        {
            AddItems(Datas);
            AddItemsMan(-gemsVal, ItemType.Gems);
            CloseButtFonct();
        }
        else
            LvlMan.NoticeTextAction("_Gems unsiffusant");
    }

    private void CloseButtFonct()
    {
        ItemsData.Clear();
        StartAnim(CloseUnsiItemsPnlAnim);
    }

    //==========Rewards Section=============

    public bool  IsOngame;
    public void SetRewards(List<RewData> Rewards, List<InGameItemsMan.RewButtCheckList> RewButt, bool IsOnGameRew,
        FinishingScreenAnimation.RewType Type = FinishingScreenAnimation.RewType.none, bool IsEnemyKill = false,EnemyData enemyData = null)
    {
        List<RewData> RewInfos = new List<RewData>();

        for (int i = 0; i < Rewards.Count; i++)
        {
            float DropPor = Random.Range(0f, 1f);
            if(DropPor <= Rewards[i].RewDropPoss)
            {
                RewData Data = Rewards[i];

                RewInfos.Add(Data);

                if (Rewards[i].ItemDataType == ItemTypeData.Items)
                {
                    if (Rewards[i].rewItemType == RewType.Item)
                    {
                        //========For Add Enemy Exp Mul Eff
                        RewData ItemData = Rewards[i];
                        if (IsEnemyKill)
                            if (Data.ItemType == ItemType.Exp)
                                Data.RewVal += (int)Mathf.Ceil(ItemData.RewVal * ExpMul);

                        AddItemsMan(Data.RewVal, Data.ItemType);
                    }
                    else if (Data.rewItemType == RewType.RariItem)
                        AddRarItemsMan(Data.RewVal, Data.RariItemType);
                }
            }
        }
        IsOngame = IsOnGameRew;

        ItemsMan.ItemDataCheck(RewInfos, RewButt, IsOngame, Type, IsEnemyKill, enemyData);

        ItemsMan.SetChests(Rewards);
    }


    //=========================Load Level Sec=========================

    public void LoadLevel(LevelData LevData)
    {
        UnityEvent ChestEvent = new UnityEvent();
        ChestEvent.AddListener( () => StartLoading(LevData) );
        ItemsMan.OpenChest(ChestEvent);
    }


     void StartLoading(LevelData LevData)
    {
        loadingScreen.gameObject.SetActive(true);
        loadingScreen.sprite = LevData.LvlImg;

        ReadText(OnLoadNoticeText, "LoadLvlNoticeName" + (int)Mathf.Ceil(Random.Range(0, MaxNoticeTextsNum)) , LoadPnlTextHold);
        ReadText(OnLoadNoticeNameText, "LoadLvlNoticeText" + (int)Mathf.Ceil(Random.Range(0, MaxNoticeTextsNum)), LoadPnlTextHold);
        Time.timeScale = 1;
        BlinkPanelEff();
        StartCoroutine(LoadAsynch(LevData.SceneName));
    }

    public void GoToMainMenu()
    {
        LoadLevel(MainMenuScene);
    }

    public void RestartLvl()
    {
        StartCoroutine(RestartAsynch());
    }

    IEnumerator LoadAsynch(string sceneName)
    {
        yield return new WaitForSecondsRealtime(0.1f);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);


        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / .9f);
            float TextVal = progress;
            progressText.text = (TextVal * 100).ToString("F0") + "%";
            slider.value = progress;

            yield return null;
        }
    }

    IEnumerator RestartAsynch()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);

        loadingScreen.gameObject.SetActive(true);

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / .9f);

            slider.value = progress;

            yield return null;
        }
    }
}
