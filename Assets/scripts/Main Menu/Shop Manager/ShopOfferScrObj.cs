using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShopOfferScrObj", menuName = "ShopOfferScrObj")]
public class ShopOfferScrObj : ScriptableObject
{
    public Sprite BackGImg;

    [Header("Offer Rewards")]
    public List<LevelCounter.RewData> ItemsRew;

    [Header("Price and Val Section")]
    public OfferCostType CostType;
    public CostTypeData CostData;

    [Header("Offer Promo Sec")]
    public bool IsPromoOffer;
    [Range(0f, 1f)]
    public float PromoPor;

    [Header("Offer Dur Section")]
    public OfferTimeType TimeType;
    public int OfferDur;
    public TimeSpan LeftTime;


    public enum ItemType
    {
        Coins,
        Gems,
        UpgItems
    }

    public enum OfferTimeType
    {
        NoTimeOffer,
        TimeOffer
    }

    public enum CostItemType
    {
        Item,
        RariItems
    }

    public enum OfferCostType
    {
        FreeOffer,
        NotFreeOffer
    }

    [System.Serializable]
    public class CostTypeData
    {
        public int cost;

        public CostItemType costType;

        public ItemType itemType;

        public LevelCounter.RariItem RariItem;
    }
}
