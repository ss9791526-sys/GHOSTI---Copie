using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using UnityEngine.Events;

public class ShopManager : MonoBehaviour
{
    private ShopOfferScrObj Offer;
    private LevelCounter LvlItemsMan;


    [Header("In Game Offers")]
    [SerializeField] private Button OpenSecButt;
    [SerializeField] private ObjsAnimManager OpenSecAnim;
    [SerializeField] private OffersMan SpeOffers, FreeDailyOffers, ChestsOffers, ItemsOffers;

    public OffersHandler SpeOfferMan = new OffersHandler(), FreeOffMan = new OffersHandler(), ChestsOffMan = new OffersHandler(), 
        ItemsOffMan = new OffersHandler();

    //Spe Offers Manager
    [Header("Special Offers Man")]
    [SerializeField] private TextMeshProUGUI LeftTimeText;
    public string timeKey;
    public List<ShopOfferScrObj> OffersNum = new List<ShopOfferScrObj>();
    [SerializeField] public DateTime NewOffersTime;
    public string KeyName;
    public double totalSecondsLeft;
    int MaxSpeOff = 5;

    //For Daily Free Offer
  

    public List<int> OffersInt = new List<int>();
    public bool OffersOn;
    public double RestMin;

    [Header("Free Daily Offers")]
    [SerializeField] private TextMeshProUGUI FreeOffersLeftTimeText;
    [SerializeField] public DateTime NewFreeOffersTime;
    public string FreeKeyName;
    [SerializeField] public DateTime FreeOffersTime;
    public double FreeOffSecTimeLeft;
    public List<int> FreeOffersInt = new List<int>();
    int MaxFreeOff = 1;
    public List<ShopOfferScrObj> FreeOffer = new List<ShopOfferScrObj>();



    private bool GameFirstTimeOpen;      // Check If The Game Has Been Opend For The First
    private bool Initialize;

    [Header("Animation UI Elements")]
    [SerializeField] private ObjsAnimManager OpenOfferDataAnim;
    [SerializeField] private ObjsAnimManager ClosePnlAnim;
    [SerializeField] private Button BuyOfferButt, ClosePnlButt;
    [SerializeField] private GameObject OfferPriceObj;
    [SerializeField] private TextMeshProUGUI OfferNameText;
    [SerializeField] private Gradient SelectedSecCol;
    [SerializeField] private Button[] OffersRews;
    List<InGameItemsMan.RewButtCheckList> RewButtData = new List<InGameItemsMan.RewButtCheckList>();

    [Header("For Scrolling Effect")]
    [SerializeField] private RectTransform contentPanel;
    public bool IsSnapped;
    public Vector2 SliderTarg;
    public float SnapForce = 100f, SnapGab;
    public int CurrPos;


    [System.Serializable]
    public class OffersMan
    {
        public string OfferName;
        public TextMeshProUGUI TitleText;
        public Button OffersButt;
        public GameObject OfferHandler;
        public ShopOfferHandler OfferObjPref;

        [Header("Offer Managements")]
        public OfferType offerType;
        public ShopOfferScrObj[] Offers;

        [Header("Offer Notifications Sys")]
        public Image NotifImg;
    }

    [System.Serializable]
    public class OffersHandler
    {
        public ShopOfferHandler[] Offers;
    }

    public enum OfferType
    {
        InRange,
        Random
    }

    private void StartAnim(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }
    private void Awake()
    {
        SetNorOffers(ChestsOffers, ChestsOffMan);
        SetNorOffers(ItemsOffers, ItemsOffMan);

        SetUpOffers(SpeOffers, SpeOfferMan, MaxSpeOff);
        SetUpOffers(FreeDailyOffers, FreeOffMan, MaxFreeOff);

        SpeOffersMan(OffersNum, SpeOfferMan, SpeOffers, MaxSpeOff, NewOffersTime, OffersInt);
        SpeOffersMan(FreeOffer, FreeOffMan, FreeDailyOffers, MaxFreeOff, NewFreeOffersTime, FreeOffersInt);

        SetSliderButtFonct();
        OpenSecButt.onClick.AddListener(InitializeScr);

        // To Check If There is new Offers That The Player Has Not see Them
        CheckForSection(SpeOffers, FreeDailyOffers, KeyName);
        CheckForSection(FreeDailyOffers, ChestsOffers, FreeKeyName);
        CheckForSection(ChestsOffers, ItemsOffers, null);
        CheckForSection(ItemsOffers, null, null);
    }

    void Start()
    {
        RewButtData = InGameItemsMan.instance.GetRewButtData(OffersRews);
    }

    private void InitializeScr()
    {
        OpenSecButt.GetComponentInChildren<Image>().gameObject.SetActive(false);

        StartCoroutine(SetActiveOffers(SpeOfferMan));
        StartCoroutine(SetActiveOffers(FreeOffMan));
        StartCoroutine(SetActiveOffers(ChestsOffMan));
        StartCoroutine(SetActiveOffers(ItemsOffMan));

        StartAnim(OpenSecAnim);
        Initialize = true;
    }

    private IEnumerator SetActiveOffers(OffersHandler offers)     // For Scroll Not Responding Clitch
    {
        ShopOfferHandler[] Offers = offers.Offers;
        if(Offers.Length > 0)
        {
            for (int i = 0; i < Offers.Length; i++)
            {
                Offers[i].gameObject.SetActive(false);
            }
        }
        yield return new WaitForSeconds(.5f);

        if (Offers.Length > 0)
        {
            for (int i = 0; i < Offers.Length; i++)
                Offers[i].gameObject.SetActive(true);
        }
    }



    private void Update()
    {
        if (Initialize)
        {
            CheckForSection(SpeOffers, FreeDailyOffers, KeyName);
            CheckForSection(FreeDailyOffers, ChestsOffers, FreeKeyName);
            CheckForSection(ChestsOffers, ItemsOffers, null);
            CheckForSection(ItemsOffers, null, null);

            DisplayTimer(LeftTimeText, SpeOffers);
            DisplayTimer(FreeOffersLeftTimeText, FreeDailyOffers);

            Sliding();

        }
    }

    //==================Mov Slider Effect================

    private void CheckForSection(OffersMan OffMan, OffersMan NextHand, string TimeKey)
    {
        float Target = -(OffMan.OfferHandler.GetComponent<RectTransform>().transform.localPosition.x - SnapGab);
        bool SeenBool = PlayerPrefs.GetInt("Offers are already seen" + OffMan.OfferName + TimeKey, 0) == 0 ? false : true;

        if(TimeKey != null)
        {
            Image Img = OffMan.NotifImg;
            if (SeenBool)
            {
                Img.gameObject.SetActive(false);
            }
            else
            {
                Img.gameObject.SetActive(true);
                OpenSecButt.GetComponentInChildren<Image>().gameObject.SetActive(true);
            }
        }

        if (Initialize)
        {
            if (NextHand != null)
            {
                float NextTarget = -(NextHand.OfferHandler.GetComponent<RectTransform>().transform.localPosition.x - SnapGab);

                if (contentPanel.localPosition.x <= Target && contentPanel.localPosition.x >= NextTarget)
                {
                    OffMan.OffersButt.GetComponentInChildren<TextMeshProUGUI>().color = SelectedSecCol.Evaluate(1);
                    PlayerPrefs.SetInt("Offers are already seen" + OffMan.OfferName + TimeKey, 1);
                    return;
                }

                else
                {
                    OffMan.OffersButt.GetComponentInChildren<TextMeshProUGUI>().color = Color.white; 
                    OpenSecButt.GetComponentInChildren<Image>().gameObject.SetActive(false);
                    return;
                }
                  
            }
            else
            {
                if (contentPanel.localPosition.x > Target)
                {
                    OffMan.OffersButt.GetComponentInChildren<TextMeshProUGUI>().color = SelectedSecCol.Evaluate(1);
                    PlayerPrefs.SetInt("Offers are already seen" + OffMan.OfferName + TimeKey, 1);
                    return;
                }
                else
                {
                    OffMan.OffersButt.GetComponentInChildren<TextMeshProUGUI>().color = Color.white;
                    OpenSecButt.GetComponentInChildren<Image>().gameObject.SetActive(false);
                    return;
                }
            }
        }
    }

    private void SetSliderButtFonct()
    {
        SpeOffers.OffersButt.onClick.AddListener(() => SliderEffect(SpeOffers.OfferHandler.gameObject.GetComponent<RectTransform>()));
        FreeDailyOffers.OffersButt.onClick.AddListener(() => SliderEffect(FreeDailyOffers.OfferHandler.gameObject.GetComponent<RectTransform>()));
        ChestsOffers.OffersButt.onClick.AddListener(() => SliderEffect(ChestsOffers.OfferHandler.gameObject.GetComponent<RectTransform>()));
        ItemsOffers.OffersButt.onClick.AddListener(() => SliderEffect(ItemsOffers.OfferHandler.gameObject.GetComponent<RectTransform>()));
    }

    private void SliderEffect(RectTransform Handler)
    {
        IsSnapped = true;
        SliderTarg = new Vector2(-(Handler.transform.localPosition.x - SnapGab), contentPanel.transform.localPosition.y);

        StartCoroutine(SpeOffSliderFixBug());

    }

    private IEnumerator SpeOffSliderFixBug()
    {
        yield return new WaitForSeconds(.5f);
        IsSnapped = false;
    }

    private void Sliding()
    {
        if (IsSnapped)
        {
            contentPanel.localPosition = Vector3.MoveTowards(contentPanel.localPosition, SliderTarg, SnapForce * Time.deltaTime);

            if (contentPanel.transform.localPosition.x == SliderTarg.x)
            {
                contentPanel.transform.localPosition = SliderTarg;
                IsSnapped = false;
                return;
            }
        }
    }


    //================Special Offers Handler Manager ========================

    private void SetUpOffers(OffersMan Offers, OffersHandler OffHand, int MaxOff)
    {
        OffHand.Offers = new ShopOfferHandler[MaxOff];

        for (int i = 0; i < OffHand.Offers.Length; i++)
        {
            GameObject Off = Instantiate(Offers.OfferObjPref.gameObject, Offers.OfferHandler.transform.position, Quaternion.identity);
            Off.transform.parent = Offers.OfferHandler.transform;
            Off.GetComponent<RectTransform>().transform.localScale = Vector3.one;
            OffHand.Offers[i] = Off.GetComponent<ShopOfferHandler>();
        }
    }

    private void SpeOffersMan(List<ShopOfferScrObj> Lists, OffersHandler OffHand, OffersMan Offers, int MaxOff, DateTime TimeKey, List<int> Nums)
    {
        DateTime currentTime = DateTime.Parse(PlayerPrefs.GetString(DateTime.Now.ToString(), 
            DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        if (string.IsNullOrEmpty(PlayerPrefs.GetString(Offers.OfferName, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"))))
            PlayerPrefs.SetString(Offers.OfferName, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));

        DateTime NewOffers = DateTime.Parse(PlayerPrefs.GetString(Offers.OfferName, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        DateTime Time1 = new DateTime(NewOffers.Year, NewOffers.Month, NewOffers.Day, NewOffers.Hour, NewOffers.Minute, NewOffers.Second);
        TimeSpan Time = Time1 - currentTime;
        double TotalTime = Time.TotalSeconds;

        if (TotalTime < 1)
        {
            SetNewOffers(Lists, OffHand, Offers, Offers.OfferName, MaxOff, TimeKey, Nums);
        }
        else
        {
            SetOffersData(Lists, OffHand, Offers, Offers.OfferName, MaxOff, TimeKey, Nums);
        }
      
    }

    private void SetOffersData(List<ShopOfferScrObj> Lists, OffersHandler OffHand, OffersMan Offers, string TimeKey, int MaxOff, DateTime Time,
        List<int> Nums)
    {
        string KeyNameBool = "";        // For Offers Bool Check

        DateTime NewTime = DateTime.Parse(PlayerPrefs.GetString(Offers.OfferName, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        if (Time == NewOffersTime)
        {
            NewOffersTime = NewTime;
            KeyName = NewOffersTime.ToString("yyyy/MM/dd hh:mm:ss");
            KeyNameBool = KeyName;
        }
        else
        {
            NewFreeOffersTime = NewTime;
            FreeKeyName = NewFreeOffersTime.ToString("yyyy/MM/dd hh:mm:ss");
            KeyNameBool = FreeKeyName;
        }

        Nums.Clear();
        Lists.Clear();

        for (int i = 0; i < MaxOff; i++)
        {
            int Offer = PlayerPrefs.GetInt(Offers.OfferName + i + TimeKey, 0);     // Make The Int With Duratin Parametre For Spe Offers ONLY

            OffHand.Offers[i].SetOffer(Offers.Offers[Offer], KeyNameBool);
            Lists.Add(Offers.Offers[Offer]);
            Nums.Add(Offer);
        }
    }

    private void SetNewOffers(List<ShopOfferScrObj> Lists, OffersHandler OffHand, OffersMan Offers, string TimeKey, int MaxOff, DateTime OffTime,
        List<int> Num)
    {
        Num.Clear();
        Lists.Clear();

        System.Random random = new System.Random();

        for (int j = 0; j < MaxOff; j++)
        {
            Num.Add(random.Next(Offers.Offers.Length));
            ShopOfferScrObj Val = Offers.Offers[Num[j]];
            Lists.Add(Val);
        }

        string KeyNameBool = "";        // For Offers Bool Check

        // For Offers Dur
        DateTime currentTime = DateTime.Now;
        Lists.Sort(Timing);
        TimeSpan Add1Day = new TimeSpan(Lists[Lists.Count - 1].OfferDur, 0, 0, 0);
        DateTime OffersTime = currentTime.Add(Add1Day);
        DateTime NewTime = new DateTime(OffersTime.Year, OffersTime.Month, OffersTime.Day, 00, 00, 00);


        if (OffTime == NewOffersTime)
        {
            NewOffersTime = NewTime;
            KeyName = NewOffersTime.ToString("yyyy/MM/dd hh:mm:ss");
            KeyNameBool = NewOffersTime.ToString("yyyy/MM/dd hh:mm:ss");
        }
        else
        {
            NewFreeOffersTime = OffTime;
            FreeKeyName = NewFreeOffersTime.ToString("yyyy/MM/dd hh:mm:ss");
            KeyNameBool = NewFreeOffersTime.ToString("yyyy/MM/dd hh:mm:ss");
        }
        //

        for (int i = 0; i < MaxOff; i++)
        {
            ShopOfferScrObj Val = Offers.Offers[Num[i]];
            Lists.Add(Val);
            OffHand.Offers[i].SetOffer(Val, KeyNameBool);
            PlayerPrefs.SetInt(Offers.OfferName + i + TimeKey, Num[i]);
        }

        PlayerPrefs.SetString(Offers.OfferName, NewTime.ToString("yyyy/MM/dd hh:mm:ss"));
    }

    private int Timing(ShopOfferScrObj NumA, ShopOfferScrObj NumB)
    {
        int A = NumA.OfferDur;
        int B = NumB.OfferDur;
        return A.CompareTo(B);
    }

    private void DisplayTimer(TextMeshProUGUI TimerText, OffersMan Offers)
    {
        DateTime start = DateTime.Parse(PlayerPrefs.GetString(DateTime.Now.ToString(),
          DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        DateTime NewOffers = DateTime.Parse(PlayerPrefs.GetString(Offers.OfferName, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        DateTime Time1 = new DateTime(NewOffers.Year, NewOffers.Month, NewOffers.Day, NewOffers.Hour, NewOffers.Minute, NewOffers.Second);

        TimeSpan timeLeft = Time1 - start;
        double TimeShower = timeLeft.TotalSeconds;

        SetTimeDet(TimeShower, Time1);
        string text;

        text = "";
        if (TimeShower > 1)
        {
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
                TimeSpan ts = TimeSpan.FromSeconds(TimeShower);
                text += ts.Minutes + "m ";
                text += ts.Seconds + "s";
            }
            else
            {
                text += Mathf.FloorToInt((float)TimeShower) + "s";
            }
        }
        else
        {
            PlayerPrefs.SetString(Offers.OfferName, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));

            SpeOffersMan(OffersNum, SpeOfferMan, SpeOffers, MaxSpeOff, NewOffersTime, OffersInt);
            SpeOffersMan(FreeOffer, FreeOffMan, FreeDailyOffers, MaxFreeOff, NewFreeOffersTime, FreeOffersInt);
        }

        TimerText.text = text;
    }

    private void SetTimeDet(double TimeShower, DateTime OfferTime)
    {
        if(OfferTime == NewOffersTime)
        {
            totalSecondsLeft = TimeShower;
            NewOffersTime = OfferTime;
        }
        else
        {
            FreeOffSecTimeLeft = TimeShower;
            NewFreeOffersTime = OfferTime;
        }
    }

    //==============Normal Offers Manager====================

    private void SetNorOffers(OffersMan Offerman, OffersHandler OffHand)
    {
        OffHand.Offers = new ShopOfferHandler[Offerman.Offers.Length];

        for(int i = 0; i < OffHand.Offers.Length; i++)
        {
            GameObject Off = Instantiate(Offerman.OfferObjPref.gameObject, Offerman.OfferHandler.transform.position, Quaternion.identity);
            Off.transform.parent = Offerman.OfferHandler.transform;
            Off.SetActive(false);
            Off.GetComponent<RectTransform>().transform.localScale = Vector3.one;
            OffHand.Offers[i] = Off.GetComponent<ShopOfferHandler>();

            OffHand.Offers[i].SetOffer(Offerman.Offers[i], null);
            Off.SetActive(true);
        }
    }


    //============================ Open Offer Infos Panel====================

    public void SetOffer(ShopOfferScrObj ShopOffer, int Cost, ShopOfferHandler OffHand)
    {
        LvlItemsMan = FindObjectOfType<LevelCounter>();

        StartAnim(OpenOfferDataAnim);
        ClosePnlButt.onClick.RemoveAllListeners();
        BuyOfferButt.onClick.RemoveAllListeners();
        Offer = ShopOffer;

        ClosePnlButt.onClick.AddListener(() => StartAnim(ClosePnlAnim));
        BuyOfferButt.onClick.AddListener(() => BuyRews(Cost, OffHand));

        InGameItemsMan.instance.ItemDataCheck(ShopOffer.ItemsRew, RewButtData);

        ButtTextMan(Cost);
    }

    private void ButtTextMan(int Cost)
    {

        if (Offer.CostData.costType == ShopOfferScrObj.CostItemType.Item)
        {
            if (Offer.CostData.itemType == ShopOfferScrObj.ItemType.Coins)
            {
              //  LvlItemsMan.CoinsCheck(Cost, OfferPriceObj);
            }
            else if (Offer.CostData.itemType == ShopOfferScrObj.ItemType.Gems)
            {
              //  LvlItemsMan.GemsCheckVal(Cost, OfferPriceObj);
            }
            else if (Offer.CostData.itemType == ShopOfferScrObj.ItemType.UpgItems)
            {
              //  LvlItemsMan.UpgIteCheck(Cost, OfferPriceObj);
            }
        }
        else
        {
           // LvlItemsMan.RariItemCheck(Offer.CostData.cost, OfferPriceObj, Offer.CostData.RariItem);
        }
    }

    private void BuyRews(int Cost, ShopOfferHandler OffHand)
    {
        UnityEvent Event = new UnityEvent();
        Event.AddListener(() => BuyEvent(OffHand));

        TextMeshProUGUI Text = BuyOfferButt.GetComponentInChildren<TextMeshProUGUI>();
        Text.text = Cost.ToString();

        if (Offer.CostData.costType == ShopOfferScrObj.CostItemType.Item)
        {
            if (Offer.CostData.itemType == ShopOfferScrObj.ItemType.Coins)
            {
                //LvlItemsMan.CoinsBuyFon(Cost, Event);
            }
            else if (Offer.CostData.itemType == ShopOfferScrObj.ItemType.Gems)
            {
               // LvlItemsMan.GemsBuyFon(Cost, Event);
            }
            else if(Offer.CostData.itemType == ShopOfferScrObj.ItemType.UpgItems)
            {
              //  LvlItemsMan.UpgIteBuyFon(Cost, Event);
            }
        }
        else
        {
           // LvlItemsMan.RariItemsBuyFon(Offer.CostData.cost, Offer.CostData.RariItem, Event);
        }
    }

    private void BuyEvent(ShopOfferHandler OffHand)
    {
        LvlItemsMan.SetRewards(Offer.ItemsRew, null , false);
        OffHand.OfferBuyed();
        StartAnim(ClosePnlAnim);
    }

}
