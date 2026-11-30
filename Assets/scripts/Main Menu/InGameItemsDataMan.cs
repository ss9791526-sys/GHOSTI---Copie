using UnityEngine;
using System.Collections.Generic;
using static LevelCounter;

[CreateAssetMenu(fileName = "InGameItemsDataMan", menuName = " InGameItemsDataMan")]
public class InGameItemsDataMan : ScriptableObject
{
    public ItemsData[] itemsData;
    public ItemsDropData[] itemsDropData;

    public RarityData[] rarityData;

    public QuestsData[] questsData;

    public LvlRewards[] GameLvlRewds;

    public LevelTypeIconsData[] LvlTypeIconsDatas;

    [Header("InGame Items Sec")]
    public PlayerData.GameEffData[] InGameEffData;

    public InGameItems[] InGameItemsData;

    public InGameItems[] tomesData;

    [Header("Levels Data")]
    public ActLvlsHolderScrObj[] Acts;

    [Header("Wrld Eff Data")]
    public EffTypeData[] effTypeData;
    public ParticleSystem AddWrldLvlEff;
    public ParticleSystem AddHpEff, AddFreezeEff, FreezeMovEff;

    [Header("Audio Data")]
    public InGameSFXData[] inGameSFX;


    [System.Serializable]
    public class LvlRewards
    {
        public List<LevelCounter.RewData> LvlRewd;
    }


    [System.Serializable]
    public class ItemsDropData
    {
        public RariItem type;
        public Sprite ChestBackGImg, ChestImg;
        public float ChestAnimDel;
        public List<LevelCounter.RewData> RewsPosib;
    }

    [System.Serializable]
    public class ItemsData
    {
        public LevelCounter.ItemTypeData ItemDataType;

        [Header("Only For Chest Type")]
        public LevelCounter.RariItem ChestType;

        [Header("ONLY For ItemsData Type")]
        public LevelCounter.RewType rewItemType;
        public LevelCounter.ItemType ItemType;
        public LevelCounter.RariItem RariItemType;

        [Header("Data")]
        public ItemData Data;
    }

    [System.Serializable]
    public class QuestsData
    {
        public DailyQuestClass.QuestType questType;

        public Sprite QuestTypeImage;
    }

    [System.Serializable]
    public class ItemData
    {
        public Sprite ItemImg;
        public Sprite ItemBackG;
        public string ItemName;
        public AudioClip AddItemSFX;
        public Sprite AvatarBackImg;
    }

    [System.Serializable]
    public class RarityData
    {
        public LevelCounter.RariItem RariItemType;
        public Sprite RarityImg, RarityColImg;
        public string RarityName;
        public Color MainRariCol;
        public Color SecRariCol;
    }

    [System.Serializable]
    public class LevelTypeIconsData
    {
        public LevelData.LevelType LvlType;
        public Sprite LvlTypeIcon;
    }


    [System.Serializable]
    public class EffTypeData
    {
        public EffectSystem EffType;
        public Sprite EffImg;

        public bool IsMATEff;
        public Material EffectMAT;

        public bool IsVFXEff;
        public ParticleSystem EffVFX;

        [HideInInspector] public ParticleSystem Effect;
    }

    public Sprite GetLvlTypeIcon(LevelData LvlData)
    {
        Sprite Img = null;
        for (int i = 0; i < LvlTypeIconsDatas.Length; i++)
           if(LvlData != null) if (LvlTypeIconsDatas[i].LvlType == LvlData.Leveltype) Img = LvlTypeIconsDatas[i].LvlTypeIcon;
        return Img;
    }

    public ItemData SetItemData(LevelCounter.RewData TypeData)
    {
        ItemData Data = new ItemData();
        if(TypeData.ItemDataType == ItemTypeData.Items)
        {
            for(int i = 0; i < itemsData.Length; i++)
            {
                if (TypeData.rewItemType == RewType.Item)
                {
                    if(TypeData.ItemType == itemsData[i].ItemType)
                    {
                        Data = itemsData[i].Data;
                        break;
                    }
                }
                else if (TypeData.rewItemType == RewType.RariItem)
                {
                    if (TypeData.RariItemType == itemsData[i].RariItemType)
                    {
                        Data = itemsData[i].Data;
                        break;
                    }
                }
            }
        }
        else if (TypeData.ItemDataType == ItemTypeData.Chests)
        {
            for (int i = 0; i < itemsData.Length; i++)
            {
                if (TypeData.ChestType == itemsData[i].ChestType)
                {
                    Data = itemsData[i].Data;
                    break;
                }
            }
        }

        return Data;
    }

    [System.Serializable]
    public class InGameItems
    {
        public Sprite Itemimg;
        public string ItemName;
        public EnemuAttData ItemEffData;

        public ItemType Itemtype;

        [Header(("Only For InGameItem Type"))]
        public int EffBaseVal;
        public InGameItemType InGametype;

        [Header("Only For Spe EffItems Type")]
        public int ItemCost;
        [Range(0, 1)]
        public float EffVal;
        public int ItemCD;

        [Header("Tome Type Sec")]
        public int MaxTomeLvl;
        public TomeEffType[] TomeEffDatas;

        public enum InGameItemType
        {
            Coins,
            Gems,
            UpgItems
        }
    }

    [System.Serializable]
    public class LevelsData
    {
        public LevelData.LevelType LvlType;
        public LevelData[] Levels;
    }


    //========================SFX Section=====================

    [System.Serializable]
    public class InGameSFXData
    {
        public InGameSFXType SFXType;
        public AudioClip SFX;
        public GameObject InterEff;
    }


    public enum InGameSFXType
    {
        GrouMov,
        GrassMov,
        Jump,
        Fall,
        OnAir,
        NotEnoAmmo,
        close,
        Click,
        BackTo,
        Notice
    }

    public AudioClip GetSFX(InGameSFXType Type)
    {
        AudioClip Clip = null;
        for (int i = 0; i < inGameSFX.Length; i++)
            if (Type == inGameSFX[i].SFXType)
                Clip = inGameSFX[i].SFX;

        return Clip;
    }
}

public enum TomeTypeName
{
    AddHp, MaxHp, ArmorEff,

    MovSpeed, AddExpMul, SpawnRate, AddEffSpot, AddCharaLvl,

    ProjeSpeed, AddDamVal, AttSpeed, ProjeCount, AttXProjeDur, AddAttXZoneScaleEff, AddRechargeTime, 
}

public enum ItemType
{
    InGameItem,
    SpeEffItem, TomeEff
}

[System.Serializable]
public class TomeEffType
{
    public TomeTypeName TomeName;
    [Range(0, 1)]
    public float AddValPor;
}


