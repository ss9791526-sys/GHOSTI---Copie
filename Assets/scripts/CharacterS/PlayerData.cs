using UnityEngine;


[CreateAssetMenu(menuName = "PlayerData", fileName = "PlayerData")]
public class PlayerData : ScriptableObject
{
    [Header("PlayerStats")]
    public CharaInGameData CharaInfo;
    public ObjsDataScrObj CharaData;

    public LevelCounter.RariItem CharaRari;

    [Space]
    public bool IsFreeChara;

    [Range(1, 1000)]
    public int Price = 1;

    [Header("InGame Effects")]
    public GameEffData[] InGameSpeEff;

    [Header("InGame Mythic Eff")]
    public GameEffData[] InGameMythicEff;

    [System.Serializable]
    public class GameEffData 
    {
        public string EffName;
        public Sprite EffImg;
        public int EffPrice;

        [Space]
        public bool IsEffPerCD;
        public float EffCD;
    }

    public enum ShootRange
    {
        Fix,
        Short,
        Normal,
        Long,
        VeryLong,
    }

    public enum MovSpeedType
    {
        Fix,
        VeryFast,
        Fast,
        Normal,
        Long,
    }


    public enum AttackSys
    {
        NormalAttack,
        Gadgettype
    }

    [System.Serializable]
    public class AttackInfos
    {
        public string AttName;
        public AttackSys attackType;
        public bool IsRepeatedAtt;

        [Header("Only OnHit attType")]
        public OnHitDet OnHitdet;

        [Header("Only For Gadget Att Type")]
        public PlayerData Gadgetdet;
    }

    [System.Serializable]
    public class OnHitDet
    {
        public int BullNum;
        public float AddSpeAttPor;
        public EnemyData.KnockingDet KnockDet;

        public DamValSys DamValsys;

        [Header("Only For PerNum Type")]
        public int BaseDamVal;
        public int AddDamVal;

        [Header("Only For PerValMul Type")]
        [Range(0, 1)]
        public float EffMulVal;

        public OnHitType HitDet;
        [Header("Only For Attack Per Time Type")]
        public float EffDur;
    }

    [System.Serializable]
    public class GadgetInfo
    {
        public CharaInGameData ObjInfo;
    }

    public enum OnHitType
    {
        NorEff,
        EffPerTime
    }
    public enum DamValSys
    {
        PerNum,
        PerValMul
    }

}
