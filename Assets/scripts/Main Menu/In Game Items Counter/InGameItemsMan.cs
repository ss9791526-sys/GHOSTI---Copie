using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static LevelCounter;
using static InGameItemsDataMan;
using UnityEngine.Events;

public class InGameItemsMan : MonoBehaviour
{
    private LevelCounter LvlItemMan;
    [SerializeField] private InGameItemsDataMan inGameItemsData;
    [SerializeField]private ObjsAnimManager closeScrAnim;

 [Header("In Game Rewards Sec")]
    [SerializeField] private GameObject RewPnlItems;
    [SerializeField] private Button GetRewButt;
    [SerializeField] private ObjsAnimManager InGameAddItems, MainMenuAddItems, CloseItemsPnlAnim;
    [SerializeField] private Button[] RewButt, MMRewButt;
    private List<RewButtCheckList> RewImg = new List<RewButtCheckList>(), MMRewImgs = new List<RewButtCheckList>();

    [Header("In Game KillEnemy Items Count")]
    [SerializeField] GameObject[] EnemyInfoPref;
    [SerializeField] private GameObject OpenEneSecObj;
    [SerializeField] List<EnemyButtData> EnemyItemObjs;
    [SerializeField] private GameObject EnemiesHold;
    [System.Serializable]
    public class EnemyButtData
    {
        public GameObject ObjToSetActive;
        public Image EnemyImg;
        public Button[] RewButts;
        [HideInInspector] public List<RewButtCheckList> ButtsList = new List<RewButtCheckList>();
    }

    [System.Serializable]
    public class ItemsData
    {
        public List<RewButtCheckList> ButtList = new List<RewButtCheckList>();

        public GameObject ObjToSetActive;
        public List<LevelCounter.RewData> ItemData;
        public Image EnemyImg;
        public EnemyData Data;
        public float ItemCDShow;
    }
    public List<ItemsData> itemsData = new List<ItemsData>();

    [Header("Item Data Panel Section")]
    [SerializeField] private ObjsAnimManager OpenItemDataPnlAnim, CloseItemDataPnlAnim;
    [SerializeField] private Image ItemDataBackGImg, ItemDataImg;
    [SerializeField] Button BackPnlButt;
    [SerializeField] private TranslatorText ItemDataName, ItemDataDesc;

    [Header("DropItems Section")]
    [SerializeField] private Image DropItemsImg, DropItemsBackGImg;
    [SerializeField] private ObjsAnimManager DropItemsSecAnim, DropItemsOpenAnim, DropItemsCloseAnim;
    [SerializeField] private TranslatorText DropItemsNameText;
    [SerializeField] private TextMeshProUGUI DropItemsToCollNumText;
    [SerializeField] Button OpenChestsButt;
    private ItemsDropData[] RariChestData;

    [Header("Quest Management")]
    [SerializeField] private ObjsAnimManager ReachQuestAnim;
    [SerializeField] DailyQuestHandler ReachQuestHandl;

    [Header("Reach New Event Sec")]
    [SerializeField] private ObjsAnimManager ReachNewEventAnim;
    [SerializeField] DailyQuestHandler ReachNewEventHandl;

    [Header("Selected Quests Section")]
    [SerializeField] private GameObject SelQuestPnl;
    [SerializeField] private Button CloseQuestButt, GoToQuestButt;
    [SerializeField] DailyQuestHandler SelQuestHandl;
    private DailyQuestClass SelQuest;

    [SerializeField] private CharactersDataHolder PlayerDatas;
    [SerializeField] private EnemiesDataHolder EnemiesData;
    private bool QuestsOn;
    private List<DailyQuestClass> QuestsObjs = new List<DailyQuestClass>();

    [Header("Objs Data Demo Infos")]
    [SerializeField] private InGameObjsDemosClassData DemosXObjSec;

    //For Demos Type System
    private ObjsDataScrObj DemoInGame;
    private Sprite[] DemoImgs;
    int ImgNum;

    private LvlCamManager CamMan;

    [System.Serializable]
    public class InGameObjsDemosClassData
    {
        public Image ObjImg;
        public TranslatorText ObjNameText, ObjDescText;

        [Header("For NPC X Enemy Objs Data")]
        public Button ClosePnlButt;
        public ObjsAnimManager OpenObjsDataPnlAnim;
        public ObjsAnimManager CloseObjsDataPnlAnim;

        [Header("For Demos Type")]
        public ObjsAnimManager OpenDemoDataPnlAnim;
        public ObjsAnimManager CloseDemoDataPnlAnim;
        public Button OpenDemoButt, CloseDemoButt, NextDemoImg, PrevDemoImg;
    }

    public static InGameItemsMan instance;
    PlayerManager PlaMan;
    DailyQuestSys QuestsMan;

    private void Awake()
    {
        instance = this;
        PlaMan = FindObjectOfType<PlayerManager>();
        QuestsMan = FindObjectOfType<DailyQuestSys>();
    }

    PauseLvlMan PauseMan;
    FinishingScreenAnimation FinScr;
    private void Start()
    {
        RariChestData = inGameItemsData.itemsDropData;
        PauseMan = FindObjectOfType<PauseLvlMan>();
        FinScr = FindObjectOfType<FinishingScreenAnimation>();

        // if There are Chests Not Collected if The Player Log Out From The Game;
        LvlItemMan = FindObjectOfType<LevelCounter>();

        for(int i = 0; i < EnemyInfoPref.Length; i++)
        {
            EnemyButtData Data = new EnemyButtData();
            Data.ObjToSetActive = EnemyInfoPref[i];
            Data.EnemyImg = Data.ObjToSetActive.GetComponentInChildren<Image>();

            ScrollRect Scroll = EnemyInfoPref[i].GetComponentInChildren<ScrollRect>();
            GameObject scroll = Scroll.gameObject;
            HorizontalLayoutGroup Hor = scroll.GetComponentInChildren<HorizontalLayoutGroup>();
            Data.RewButts = new Button[Hor.transform.childCount];

            for (int Num = 0; Num < Hor.transform.childCount; Num++)
                Data.RewButts[Num] = Hor.transform.GetChild(Num).GetComponent<Button>();
            Data.ButtsList = GetRewButtData(Data.RewButts);

            EnemyItemObjs.Add(Data);
        }
        StartAnim(closeScrAnim);

        RewImg = GetRewButtData(RewButt);
        MMRewImgs = GetRewButtData(MMRewButt);

        GetRewButt.onClick.RemoveAllListeners();
        GetRewButt.onClick.AddListener( () => OpenChest(CloseChestEvent) );

        OpenChestsButt.onClick.RemoveAllListeners();
        OpenChestsButt.onClick.AddListener( () => NextChestOpen = true );
        OpenChest(CloseChestEvent);
    }

    private void Update()
    {
        ItemsMan();
        NewQuestsMan();
    }

    private void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    private void TextTran(TranslatorText Text, string Key)
    {
        Text.ReadTextFile(null, Key);
    }

    //==============Items Data Section LIKE Genshin Impact====================

    [System.Serializable]
    public class RewButtCheckList
    {
        public Button ClickButt;
        public Image ItemImg;
        public TextMeshProUGUI ValText;
    }

    public List<RewButtCheckList> GetRewButtData(Button[] Butts)
    {
        List<RewButtCheckList> List = new List<RewButtCheckList>();
        for(int i = 0; i < Butts.Length; i++)
        {
            RewButtCheckList NewData = new RewButtCheckList();
            NewData.ClickButt = Butts[i];
            Image[] Imgs = Butts[i].GetComponentsInChildren<Image>();
            NewData.ItemImg = System.Array.Find(Imgs, img => img.gameObject != Butts[i].gameObject);
            NewData.ValText = Butts[i].GetComponentInChildren<TextMeshProUGUI>();
            List.Add(NewData);
        }
        return List;
    }

    public void ItemDataCheck(List<RewData> Rewards, List<RewButtCheckList> RewImgs, bool IsOnGameRew = false, 
        FinishingScreenAnimation.RewType RewType = FinishingScreenAnimation.RewType.none, bool IsEnemyKill = false, EnemyData data = null
        , bool IsCheckVal = false)
    {
        if (IsOnGameRew)
        {
            FinScr.AddItems(Rewards, RewType);
        }

        if (!IsEnemyKill)
        {
            if (RewImgs == null)
            {
                if (IsOnGameRew)
                {
                    RewImgs = RewImg;
                    StartAnim(InGameAddItems);
                }
                else
                {
                    RewImgs = MMRewImgs;
                    StartAnim(MainMenuAddItems);
                }
            }
            if (RewImgs != null)
            {
                if(LvlItemMan == null) LvlItemMan = FindObjectOfType<LevelCounter>();
                LvlItemMan.RewardsCheckSys(Rewards, RewImgs, false, IsCheckVal);
            }
        }
        else
            EnemyItemsData(data, Rewards);

    }

    int ObjNum;
    public void EnemyItemsData(EnemyData enemy, List<LevelCounter.RewData> Items)
    {
        List<ItemsData> Datas = itemsData;

        GameObject ObjData = EnemyItemObjs[ObjNum].ObjToSetActive;
        EnemiesHold.transform.localPosition = Vector2.zero;
        ObjData.transform.parent = EnemiesHold.transform;
        ObjData.transform.localScale = Vector3.one;

        itemsData.Add(new ItemsData());

        for(int i = 1; i < itemsData.Count; i++)
        {
            itemsData[i] = Datas[i - 1];
        }

        ItemsData Data = new ItemsData();
        Data.ItemData = Items;
        Data.Data = enemy;
        Data.ObjToSetActive = ObjData;
        Data.EnemyImg = EnemyItemObjs[ObjNum].EnemyImg;
        Data.ButtList = EnemyItemObjs[ObjNum].ButtsList;

        itemsData[0] = Data;

        for (int i = 0; i < itemsData.Count; i++)
        {
            itemsData[i].EnemyImg.sprite = Data.Data.ObjData.ObjImg;
            itemsData[i].ObjToSetActive.SetActive(true);
            ItemDataCheck(Data.ItemData, itemsData[i].ButtList);
        }
        for (int Num = itemsData.Count; Num < EnemyItemObjs.Count; Num++)
            EnemyItemObjs[Num].ObjToSetActive.SetActive(false);

        EnemiesDataObjMan();
        ObjNum++;
    }

    private void EnemiesDataObjMan()
    {
        for(int i = 0; i < itemsData.Count; i++)
        {
            itemsData[i].ObjToSetActive.transform.localScale = Vector3.one;
        }
    }

    private void ItemsMan()
    {
        if (itemsData.Count > 0)
        {
            OpenEneSecObj.SetActive(true);
            float CloseRate = 5;
            foreach (ItemsData Data in itemsData)
            {
                Data.ItemCDShow += Time.deltaTime;
                if (Data.ItemCDShow >= CloseRate)
                {
                    Data.ObjToSetActive.SetActive(false);
                    itemsData.Remove(Data);
                    ObjNum--;
                    break;
                }
                else 
                    Data.ObjToSetActive.SetActive(true);
            }
        }
        else
            OpenEneSecObj.SetActive(false);
    }

    public void ButtFonct(Button Butt, ItemData Data)
    {
        Butt.onClick.RemoveAllListeners();
        Butt.onClick.AddListener(() => ShowItemData(Data));
    }

    private void ShowItemData(ItemData itemData)
    {
        ItemDataEff(itemData);
    }

    private void ItemDataEff(ItemData itemData)
    {
        StartAnim(OpenItemDataPnlAnim);
        ItemDataBackGImg.sprite = itemData.ItemBackG;
        ItemDataImg.sprite = itemData.ItemImg;

        TextTran(ItemDataName, itemData.ItemName);
        string DescKey = itemData.ItemName + ".desc";
        TextTran(ItemDataDesc, DescKey);

        BackPnlButt.onClick.RemoveAllListeners();
        BackPnlButt.onClick.AddListener(() =>StartAnim(CloseItemDataPnlAnim));
    }

    //==============Rari Chest Section====================

    public void SetChests(List<LevelCounter.RewData> RewData)
    {
        for (int i = 0; i < RewData.Count; i++)
        {
          if (RewData[i].ItemDataType == LevelCounter.ItemTypeData.Chests)
          {
            for (int Type = 0; Type < RewData[i].RewVal; Type++)
            {
                int ChestVal = QuestsMan.PrefChestNum(false);
                int NewVal = ChestVal + 1;
               // PlayerPrefs.SetString("ChestType" + NewVal, RewData[i].ChestType.ToString() );

               QuestsMan.PrefChestType(NewVal, true, RewData[i].ChestType.ToString() );
                QuestsMan.PrefChestNum(true, NewVal);
            }
          }
        }

        for (int i = 0; i < RewData.Count; i++)
        {
            if (RewData[i].ItemDataType == LevelCounter.ItemTypeData.MystObj)
            {
                QuestsMan.PrefMystObjs(true, RewData[i].RewVal);
            }
        }
    }

    public void OpenChest(UnityEvent FinOpenEvent)
    {
         CloseChestEvent = FinOpenEvent;
         StartCoroutine( OpenChestSys() );
    }

    public bool NextChestOpen;
    public int ChestNumber;
    public UnityEvent CloseChestEvent = new UnityEvent();

    public IEnumerator OpenChestSys()
    {
        int ChestVal = QuestsMan.PrefChestNum(false);
        ChestNumber = ChestVal;
        StartAnim(CloseItemsPnlAnim);
        NextChestOpen = false;

        if (ChestVal > 0)
        {
            StartAnim(DropItemsCloseAnim);
            OpenChestsButt.gameObject.SetActive(true);
            //string Val = PlayerPrefs.GetString("ChestType" + 1);
            string Val = QuestsMan.PrefChestType(1, false);

          for(int i = 0; i < RariChestData.Length; i++)
          {
            if (RariChestData[i].type.ToString() == Val)
            {
                  StartAnim(DropItemsSecAnim);

                    NextChestOpen = false;
                    DropItemsImg.sprite = RariChestData[i].ChestImg;
                    DropItemsBackGImg.sprite = RariChestData[i].ChestBackGImg;

                    int ValCheck = ChestVal;
                    int NewVal = ValCheck - 1;
                    if (NewVal > 0)
                        DropItemsToCollNumText.text = (NewVal - 1).ToString();
                    else
                        DropItemsToCollNumText.gameObject.SetActive(false);

                    string ChestKey = "<_" + RariChestData[i].type;
                    TextTran(DropItemsNameText, ChestKey);

                    yield return new WaitUntil(() => NextChestOpen);
                    StartAnim(DropItemsOpenAnim);
                 
                    //DailyQuestSys.instance.PrefChests(RariChestData[i].type, true, NewVal);
                    OpenChestsButt.gameObject.SetActive(false);

                    yield return new WaitForSeconds(5);
                    LvlItemMan.SetRewards(RariChestData[i].RewsPosib, null, false);

                    int ChestValue = QuestsMan.PrefChestNum(false);
                    int NewChestVal = ChestValue - 1;

                   if(NewChestVal > 0)
                   {
                       for(int ChestNum = 0; ChestNum <= PlayerPrefs.GetInt("ChestNum", 0); ChestNum++)
                       {
                          int AddVal = ChestNum;
                         // PlayerPrefs.SetString("ChestType" + ChestNum, PlayerPrefs.GetString("ChestType" + (AddVal + 1) ) );
                         // PlayerPrefs.SetInt("ChestNum", NewChestVal);

                          QuestsMan.PrefChestType( ChestNum, true, QuestsMan.PrefChestType( (AddVal + 1) , false) );
                          QuestsMan.PrefChestNum(true, NewChestVal);
                       }
                   }

                  else 
                  {
                      //PlayerPrefs.SetInt("ChestNum", 0);
                     QuestsMan.PrefChestNum(true, 0);
                  }
                

             }

          }

        }
        else 
        {
           //PlayerPrefs.SetInt("ChestNum", 0);
            QuestsMan.PrefChestNum(true, 0);
           if(CloseChestEvent != null) CloseChestEvent.Invoke();
           StartAnim(CloseItemsPnlAnim);
        }


    }

    //==========================Obj Date Demo==============================

    public void SetObjData(ObjsDataScrObj Data, ObjDemoInfoSys.ObjType objType)
    {
        if (objType == ObjDemoInfoSys.ObjType.PlayerXNPCXEnemy)
        {
            bool ObjLocked = PlayerPrefs.GetInt("Objs Data Locked" + Data.ObjNameKey, 0) == 0 ? false : true;
            if (!ObjLocked)
            {
                if (objType == ObjDemoInfoSys.ObjType.PlayerXNPCXEnemy)
                {
                    StartCoroutine(OpenObjDesc(Data));
                }
            }
        }

        if (objType == ObjDemoInfoSys.ObjType.Demo)
        {
            if (Data != DemoInGame)
            {
                DemoInGame = Data;
                ShowDemo(Data);
            }
        }
      
    }

    bool ClosePnl;
    private IEnumerator OpenObjDesc(ObjsDataScrObj Data)
    {
        CamMan = FindObjectOfType<LvlCamManager>();

        StartAnim(DemosXObjSec.OpenObjsDataPnlAnim);
        DemosXObjSec.ObjImg.sprite = Data.ObjImg;

        TextTran(DemosXObjSec.ObjNameText, Data.ObjNameKey);
        string ObjDescKey = Data.ObjNameKey + ".desc";
        TextTran(DemosXObjSec.ObjDescText, ObjDescKey);

        PlayerPrefs.SetInt("Objs Data Locked" + Data.ObjNameKey, 1);
        DemosXObjSec.CloseDemoButt.onClick.RemoveAllListeners();
        DemosXObjSec.CloseDemoButt.onClick.AddListener(() => ClosePnl = true);
        PauseMan.PauseSys(true, true);

        yield return new WaitForSecondsRealtime(1);

        yield return new WaitUntil(() => ClosePnl);
        PauseMan.PauseSys(false, false);
        StartAnim(DemosXObjSec.CloseObjsDataPnlAnim);
        CamMan.CamSetFollChara(PlaMan.GetMC());
        ClosePnl = false;
    }

    //For Demo Obj Type

    public void DemoNotOnRange(ObjsDataScrObj DemoData)
    {
        if(DemoData == DemoInGame)
        {
            DemoInGame = null;
            DemosXObjSec.OpenDemoButt.gameObject.SetActive(false);
            CloseDemoPnl();
        }
    }

    private void ShowDemo(ObjsDataScrObj DemoData)
    {
        DemoInGame = DemoData;
        DemoImgs = DemoData.DemoImgs;

        StartAnim(DemosXObjSec.OpenDemoDataPnlAnim);

        DemosXObjSec.OpenDemoButt.onClick.RemoveAllListeners();
        DemosXObjSec.OpenDemoButt.onClick.AddListener(() => StartAnim(DemosXObjSec.OpenDemoDataPnlAnim));

        DemosXObjSec.CloseDemoButt.onClick.RemoveAllListeners();
        DemosXObjSec.CloseDemoButt.onClick.AddListener(CloseDemoPnl);

        DemosXObjSec.NextDemoImg.onClick.RemoveAllListeners();
        DemosXObjSec.NextDemoImg.onClick.AddListener(() => SwitchDemoImg(true));
        DemosXObjSec.PrevDemoImg.onClick.RemoveAllListeners();
        DemosXObjSec.PrevDemoImg.onClick.AddListener(() => SwitchDemoImg(false));
    }

    private void CloseDemoPnl()
    {
        StartAnim(DemosXObjSec.CloseDemoDataPnlAnim); 
        DemosXObjSec.PrevDemoImg.interactable = false;
        DemosXObjSec.NextDemoImg.interactable = false;
        ImgNum = 0; 
        DemosXObjSec.ObjImg.sprite = DemoImgs[ImgNum];
    }

    private void SwitchDemoImg(bool NextXPrev)
    {
        if (NextXPrev)
            ImgNum++;
        else
            ImgNum--;

        if(ImgNum - 1 < 0)
            DemosXObjSec.PrevDemoImg.interactable = false;
        else
            DemosXObjSec.PrevDemoImg.interactable = true;

        if (ImgNum + 1 > DemoImgs.Length)
            DemosXObjSec.NextDemoImg.interactable = false;
        else
            DemosXObjSec.NextDemoImg.interactable = true;

        DemosXObjSec.ObjImg.sprite = DemoImgs[ImgNum];
    }

    //=================================== Reach Quests Anim Sys =====================

    public void QuestReached(DailyQuestClass Quest)     // Called From The Daily Quest Sys For Pop Out Effect
    {
        QuestsObjs.Add(Quest);
        QuestsOn = true;
    }


    [System.Serializable]
    public class EventData
    {
        public string EventDesc;
        public Sprite EventImg;
    }
    public List<EventData> eventsData = new List<EventData>();
    bool EventsOn;

    public void NewEventLocked(EventData Data)
    {
        eventsData.Add(Data);
        EventsOn = true;
    }

    float RateCount, EventRate;
    private void NewQuestsMan()
    {
        if (QuestsOn && !EventsOn)
        {
            float Rate = 5;

            RateCount -= Time.deltaTime;
            if(RateCount <= 0)
            {
                if (QuestsObjs.Count <= 0)
                {
                    QuestsOn = false;
                    return;
                }

                ReachQuestAnim.StartAnim();
                ReachQuestHandl.SetQuest(QuestsObjs[0]);
                QuestsObjs.RemoveAt(0);
                RateCount = Rate;
            }
        }

        if (EventsOn && !QuestsOn)
        {
            float Rate = 5;

            EventRate += Time.deltaTime;
            if (EventRate <= 0)
            {
                if (eventsData.Count <= 0)
                {
                    EventsOn = false;
                    return;
                }

                ReachNewEventAnim.StartAnim();
                ReachQuestHandl.SetQuest(null, true, eventsData[0].EventDesc, eventsData[0].EventImg);
                eventsData.RemoveAt(0);

                EventRate = Rate;
            }
        }
    }

    //=========================Selected Quest Manger===========================

    public void SelectedQuestMan(DailyQuestClass Quest, UnityEvent QuestEvent)
    {
        SelQuestPnl.SetActive(true);
        SelQuestHandl.SetQuest(Quest);

        GoToQuestButt.onClick.RemoveAllListeners();
        CloseQuestButt.onClick.RemoveAllListeners();

        GoToQuestButt.onClick.AddListener(QuestEvent.Invoke);
        CloseQuestButt.onClick.AddListener(CloseQuestEvent);
    }

    public void CloseQuestData(DailyQuestClass Quest)    // Called If The Quest Is Reached
    {
        if(Quest == SelQuest)
        {
            SelQuestPnl.SetActive(false);
            SelQuest = null;
        }
    }

    private void CloseQuestEvent()
    {
        SelQuestPnl.SetActive(false);
    }
}
