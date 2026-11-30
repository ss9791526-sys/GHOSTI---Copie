using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "LevelData", fileName = "LevelData")]
public class LevelData : ScriptableObject
{
    public LevelType Leveltype;
    public string SceneName;

    [Header("!= Terminator Lvl Type")]
    public int levelNum;
    public int  PhaseNum;

    [Header("Level Img")]
    public Sprite LvlImg;
    public Sprite LvlBackGImg, LvlObjectsImg;

    [Header("Explo Rate")]
    public int ExploRateCount;

    [Header("Level SFX")]
    public AudioClip LvlMusic;
    public AudioClip OnAttLvlMusic;


    [Space]
    public StarsLevelDetails LevStarsDetails;

    [Header("Domain Type")]
    public LvlData domainData;

    [Header("Boss Lvl Type")]
    public LvlData BossData;

    //----------------------------------

    [System.Serializable]
    public class HpLevelDet
    {     
        [Range(0f, 1f)]
        public float Star1HpVal, Star2HpVal, Star3HpVal;
    }


    [System.Serializable]
    public class TimeLevelDet
    {
        public int Star1Time, Star2Time, Star3Time;
    }

    [System.Serializable]
    public class StarsLevelDetails
    {
        public StarsLevelType StarslevelType;

        public HpLevelDet HpLeveldet;

        public TimeLevelDet TimeLevelDet;

        public KillingModeDetails KillModeDet;

        public HpLevelDet ObjHpData;

    }

    public enum LevelType
    {
        NormalLevel,
        MissionTypeLevel,
        TerminatorLevel,
        BossLevel,
         DomainLvlType,
         SurviveType,
         TestCharaRoom,
         TutoLvlType
    }

    public enum StarsLevelType
    {
        none,
        CollectStarsType,
        HpValType,
        TimeType,
        KillEnemiesType,
        ProtectObj
    }

    [System.Serializable]
    public class SurviveModeDetails
    {
        public float Star1SurvHpVal, Star2SurvHpVal, Star3SurvHpVal;
    }

    [System.Serializable]
    public class KillingModeDetails
    {
        public int Star1KillVal, Star2KillVal, Star3KillVal;
    }

    [System.Serializable]
    public class AbyssModeDetails
    {
        public float TotalEnemies;

        public int Star1TimeVal, Star2TimeVal, Star3TimeVal;
    }


    //===================

    [System.Serializable]
    public class inGameEnemiesData
    {
        public EnemyData enemyData;
        public int EnemyLvl;
    }

    // Dungeon Data Section=====================

    [System.Serializable]
    public class LvlData
    {
        public string LvlDataName;
        public Sprite LvlDataImg;
        public List<EnemiesPhasesData> InDomEnemies;

        public LvlsData[] lvlsData;
    }

    [System.Serializable]
    public class LvlsData
    {
        public string LvlName;
        public int EnemiesLvl;
        public List<LevelCounter.RewData> LvlRew;
    }

    [System.Serializable]
    public class EnemiesPhasesData
    {
        public List<EnemyData> PhaseEnemies;
    }
}
