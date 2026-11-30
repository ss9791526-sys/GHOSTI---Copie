using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;


[CreateAssetMenu(menuName = "LevelEnvirDetails", fileName = "LevelEnvirDetails")]
public class LevelEnvirData : ScriptableObject
{
    public PlayerManagerDetai playerManDetails;
    [Space]
    public PlayerMovDetails playerMovDetails;    // Called From Player Movements2D Script
    [Space]
    public LevObjsDetails levObjsDetails;
    [Space]
    public FinishScreenDetails FinishSrcDet;     // Called From FinshingScreenAnimation Script
    [Space]
    public AnotherChanceDetails AnotherChanDet;
    [Space]
    public StartCamAnimDet StartCamAnimdet;
    [Space]
    public LvlCamDetails LvlCamDet;
    [Space]
    public StarsMissDetails StarsManDet;
    

    [System.Serializable]
    public class PlayerManagerDetai
    {
        public AudioClip BackGroundSFX;
        public AudioClip CoinsAddSFX;
        public AudioClip ExpAddSFX;

        [Header("Pause Panel Anim SFX")]
        public AudioClip ClickButtSFX;
    }

    [System.Serializable]
    public class PlayerMovDetails
    {
        public ParticleSystem MovEff, JumpEff;
        public float MovRateVal;
        public float TimeToIdleSpeech;

        public AudioClip HerbsInterSFX;
        public AudioClip GroundInterSFX;
        public AudioClip WallInterSFX;
        public AudioClip JumpSFX;
        public LayerMask GroundLayer, HerbsLayer, SpikesLayer, WallLayer;
    }

    [System.Serializable]
    public class AnotherChanceDetails
    {
        public float AnotherChanceTime;
        public int AddValCostGem;
    }

    [System.Serializable]
    public class FinishScreenDetails
    {
        public AudioClip AddingCoinsSFX, AddCoinsSFX;
        public AudioClip AddingXPSFX, AddEXSFX;
        public Color CoinsCol, ExCol;
        public Sprite FullStarImg, EmpStarImg;
    }

    [System.Serializable]
    public class LevObjsDetails
    {
        [Header("Spikes Details")]
        public float XKnockVal, YKnockVal, KnockDur;
        public int KnockBaseDam;
        public float KnockLevMul;

        [Header("Moving Plat SFX")]
        public AudioClip MovSFX;

        [Header("Falling Plat SFX")]
        public AudioClip ShakePlatSFX;
        public AudioClip FallingPlatSFX;
    }

    [System.Serializable]
    public class StartCamAnimDet
    {
        public float StartDelay;
        public float CamSpeed;
        public LevTypeInfo[] levTypeInfos;
        

        [System.Serializable]
        public class LevTypeInfo
        {
            public LevelData.LevelType LevType;
            public string LevTypeText;
            public Sprite LevTypeIcon;
        }
    }

    [System.Serializable]
    public class LvlCamDetails
    {
        public float NorCamSize;
        public float CamZoomRate;

        public float AttCamSize;
        public float DaiCamSize;
        public float FinishLevCamSize;
    }

    [System.Serializable]
    public class StarsMissDetails
    {
        public string NorLevHpMiss;
        public string NorLevTimeMiss;

        [Header("Mission Type Level Section")]
        public string MissSurvMiss;
        public string MissKillMiss;
        public string MissAbyssMiss;
    }

}
