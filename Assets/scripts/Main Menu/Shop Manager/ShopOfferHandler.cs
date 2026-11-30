using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ShopOfferHandler : MonoBehaviour
{
    public ShopOfferScrObj Offer;
    private string KeyName;
    public ShopManager ShopMan;
    private bool Initialize;

    private Button Butt;
    [SerializeField] private Image BackGImg;
    [SerializeField] private GridLayoutGroup RewGridMan;
    [SerializeField] private Button[] OfferImgs;

    [SerializeField] private TextMeshProUGUI OfferPriceText, PromoPriceText, OfferDurText, DurText, PromoValText;

    [SerializeField] private GameObject LockOffPnl;
    List<InGameItemsMan.RewButtCheckList> RewButtData = new List<InGameItemsMan.RewButtCheckList>();
    private bool LockOffer;

    [Header("Time Section")]
    public double totalSecondsLeft;


    public void OfferBuyed()
    {
        PlayerPrefs.SetInt("Offer Buyed" + Offer.name + KeyName, 1);
        SetOffer(Offer, KeyName);
    }

    public void SetOffer(ShopOfferScrObj offer, string Key)
    {
        Offer = offer;
        KeyName = Key;

        RewButtData = InGameItemsMan.instance.GetRewButtData(OfferImgs);

        int OfferCost = 0;

        // ==================Offer Cost System=========================

        BackGImg.sprite = Offer.BackGImg;

        if (Offer.CostData.costType == ShopOfferScrObj.CostItemType.Item)
        {
            if (Offer.CostData.itemType == ShopOfferScrObj.ItemType.Coins)
                LevelCounter.instance.CoinsCheck(Offer.CostData.cost, OfferPriceText);
            else if (Offer.CostData.itemType == ShopOfferScrObj.ItemType.Gems)
                LevelCounter.instance.GemsCheckVal(Offer.CostData.cost, OfferPriceText);
            else if (Offer.CostData.itemType == ShopOfferScrObj.ItemType.UpgItems)
                LevelCounter.instance.UpgIteCheck(Offer.CostData.cost, OfferPriceText);
        }


        if (Offer.CostType == ShopOfferScrObj.OfferCostType.FreeOffer)
        {
            PromoPriceText.gameObject.SetActive(false);
            OfferPriceText.gameObject.SetActive(true);
            OfferPriceText.text = "FREE";
        }
        else if (Offer.CostType == ShopOfferScrObj.OfferCostType.NotFreeOffer)
        {
            if (Offer.IsPromoOffer)
            {
                PromoPriceText.gameObject.SetActive(true);
                int Cost = Offer.CostData.cost;
                int PromoVal = (int)Mathf.Ceil(Offer.CostData.cost * Offer.PromoPor);

                OfferCost = PromoVal;

                Image PromoValImg = PromoPriceText.GetComponentInChildren<Image>();
                PromoValImg.gameObject.SetActive(true);
                PromoValText.text = (Offer.PromoPor * 100) + "%";
                Offer.CostData.cost = Cost - PromoVal;

                if (Offer.CostData.costType == ShopOfferScrObj.CostItemType.Item)
                {
                    if (Offer.CostData.itemType == ShopOfferScrObj.ItemType.Coins)
                        LevelCounter.instance.CoinsCheck(PromoVal, PromoPriceText);
                    else if (Offer.CostData.itemType == ShopOfferScrObj.ItemType.Gems)
                        LevelCounter.instance.GemsCheckVal(PromoVal, PromoPriceText);
                    else if (Offer.CostData.itemType == ShopOfferScrObj.ItemType.UpgItems)
                        LevelCounter.instance.UpgIteCheck(PromoVal, PromoPriceText);
                }
                // Promo Text Effect
                OfferPriceText.transform.localScale = new Vector3(.7f, .7f, .7f);
                OfferPriceText.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0, 0, 0, .5f);
            }
            else
            {
                PromoPriceText.gameObject.SetActive(false);

                OfferCost = Offer.CostData.cost;
            }
        }
        InGameItemsMan.instance.ItemDataCheck(Offer.ItemsRew, RewButtData);
        // Scaling Offers Rew Img If the Lenght Is Higher Than 2
        if(Offer.ItemsRew.Count > 1)
            RewGridMan.cellSize = new Vector2(100, 100);
        else
            RewGridMan.cellSize = new Vector2(230, 230);

        //If The Offer is Alearady Buyed
        if(Key != null)
        {
            LockOffer = PlayerPrefs.GetInt("Offer Buyed" + Offer.name + Key, 0) == 0 ? false : true;
            Butt = GetComponent<Button>();
            Butt.onClick.RemoveAllListeners();

            if (LockOffer)
            {
                LockOffPnl.SetActive(true);
            }
            else
            {
                Butt.onClick.AddListener(() => SetOfferSys(OfferCost));
                LockOffPnl.SetActive(false);
            }
        }
        else
        {
            Butt = GetComponent<Button>();
            Butt.onClick.RemoveAllListeners();
            Butt.onClick.AddListener(() => SetOfferSys(OfferCost));
        }
        CheckTimeKey();
    }

    private void CheckTimeKey()
    {
        DateTime currentTime = DateTime.Parse(PlayerPrefs.GetString(DateTime.Now.ToString(),
            DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        if (string.IsNullOrEmpty(PlayerPrefs.GetString(Offer.name + KeyName, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"))))
            PlayerPrefs.SetString(Offer.name + KeyName, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));

        DateTime NewOffers = DateTime.Parse(PlayerPrefs.GetString(Offer.name + KeyName, DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        DateTime Time1 = new DateTime(NewOffers.Year, NewOffers.Month, NewOffers.Day, NewOffers.Hour, NewOffers.Minute, NewOffers.Second);
        TimeSpan Time = Time1 - currentTime;
        double TotalTime = Time.TotalSeconds;

        if (TotalTime < 1)
        {
            TimeSpan Add1Day = new TimeSpan(Offer.OfferDur - 1, 0, 0, 0);
            DateTime OffersTime = currentTime.Add(Add1Day);
            DateTime OffTime = new DateTime(OffersTime.Year, OffersTime.Month, OffersTime.Day, 0, 0, 0);
            PlayerPrefs.SetString(Offer.name + KeyName, OffTime.ToString("yyyy/MM/dd hh:mm:ss"));
        }

        Initialize = true;
    }

    private void LeftTimeMan()
    {
        string text;
        text = "";

        DateTime start = DateTime.Parse(PlayerPrefs.GetString(DateTime.Now.ToString(),
       DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));


        DateTime NewOffers = DateTime.Parse(PlayerPrefs.GetString(Offer.name + KeyName, 
            DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss")));

        DateTime Time1 = new DateTime(NewOffers.Year, NewOffers.Month, NewOffers.Day, NewOffers.Hour, NewOffers.Minute, NewOffers.Second);

        TimeSpan timeLeft = Time1 - start;

        totalSecondsLeft = timeLeft.TotalSeconds;

        if (totalSecondsLeft > 1)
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
                TimeSpan ts = TimeSpan.FromSeconds(totalSecondsLeft);
                text += ts.Minutes + "m ";
                text += ts.Seconds + "s";
            }
            else
            {
                text += Mathf.FloorToInt((float)totalSecondsLeft) + "s";
            }

            OfferDurText.gameObject.SetActive(true);
            DurText.text = text;
            return;
        }
        else
        {
            OfferDurText.gameObject.SetActive(false);
            OfferBuyed();
        }
    }

    private void Update()
    {
        if(Offer != null && Initialize)
        {
            if (Offer.TimeType == ShopOfferScrObj.OfferTimeType.TimeOffer)
                LeftTimeMan();
            else
            {
                OfferDurText.gameObject.SetActive(false);
            }
        }
    }

    private void SetOfferSys(int Cost)
    {
        ShopMan = FindObjectOfType<ShopManager>();
        ShopMan.SetOffer(Offer, Cost, this);
    }
}
