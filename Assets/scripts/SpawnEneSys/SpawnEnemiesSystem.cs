using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using static PlayerManager;


[System.Serializable]
public class WavesDetails
{
    public List<EnemySpawnData> enemiesDetails = new List<EnemySpawnData>();
    public FinishSpawnType finishSpawnType;
    public bool CantGetRewInKillEne, IsSetMCAtt;
    public bool IsRandomEnemiesWave;

    [Header("For Spawn In Ene Death Type")]
    public float InDeathSpawnRate;

    [Space]
    public bool IsRandomWaveNum;

    [Header("Rate Sec")]
    public bool IsSpawnWithRate;
    public float SpawnRate;

    [Space]
    public bool IsWaveTime;
    public bool IsSurviveForTime;
    public float WaveTime;

    [Header("Next Wave Sec")]
    public bool IsNextWaveWithTime;
    public float NextWaveTime;

    public bool IsShowTexts;
    public UnityEvent FinishSpawnEneEvent;
}

public enum FinishSpawnType
{
    NormalFin, AddWaves, SpawnInEneDeath
}

[System.Serializable]
public class EnemySpawnData
{
    public List<EnemySpawnDetail> enemiesDetails = new List<EnemySpawnDetail>();
}

[System.Serializable]
public class EnemySpawnDetail
{
    public EnemyData enemyData;
    public Transform EnePos;
}

namespace SpawnEneSys
{
    public class SpawnEnemiesSystem : MonoBehaviour
    {
        //Called In LvFinStarsScript
        public WavesDetails Wave = new WavesDetails();
        public float NextWaveTimeCount;
        public int WaveNum;
        public bool canSpawn, IsStartSpawn;
        public int MaxEnemies, EnemiesKilled;


        private GameObject Player;
        //For Wave With Wave With Set EnemiesLvl
        bool IsSetEneLvl;
        int EnemiesLvl;

        //For Add Waves Spawn Type
        public List<EnemySpawnData> BaseWavesNumData;

        //To Stack Enemies To Destroy Them for Restart Lvl Fonction
        public List<GameObject> InLevelWaves = new List<GameObject>();
        public List<SpawnEneData> InLvlEne = new List<SpawnEneData>();

        [System.Serializable]
        public class SpawnEneData
        {
            public GameObject EneObj;
            public EnemySpawnDetail EneData;
        }

        //Spawn Rate Effect
        [Range(0, 2)]
        float SpawnRateMul;

        //For Spawn Ene In Death Type
        List<EneSpawnData> SpawnData = new List<EneSpawnData>();
        [System.Serializable]
        public class EneSpawnData
        {
            public float Timing;
            public EnemySpawnDetail EneData;
        }

        //Respawn System
        public List<RespData> RespEneData = new List<RespData>();
        [System.Serializable]
        public class RespData
        {
            public GameObject Enemy;
            public float RespawnRate;
        }

        AnotherChancePanelAnim TimeCountMan;
        private void Awake()
        {
            TimeCountMan = FindObjectOfType<AnotherChancePanelAnim>();

            GameObject WavesHold = new GameObject("WaveHold");
            WavesHold.transform.parent = transform;
            for (int i = 0; i < 30; i++)
            {
                WaveObjHold.Add(new GameObject("Wave Num" + i));
                WaveObjHold[i].transform.parent = WavesHold.transform;
            }
        
        }

        private void Update()
        {
            if (IsStartSpawn)
                SpawnWaveMan();

            if (StartWaveSearch)
                WavesSearch();

            Player = PlayerManager.instance.GetMC();
        }

        private GameObject CallPoolObject(string Tag, Vector2 Pos)
        {
            return PlayerManager.instance.CallPoolObject(Tag, Pos, Quaternion.identity);
        }

        public void FinishSpawn()
        {
            if (Wave != null)
            {
                if (Wave.IsWaveTime)
                    TimeCountMan.StartingTimeCount(false, 0, null);
            }

            if (InLevelWaves.Count > 0)
            {
                for (int i = 0; i < InLvlEne.Count; i++)
                    PlayerManager.instance.DisableObject(InLvlEne[i].EneObj, false);

                InLevelWaves.Clear();
                InLvlEne.Clear();
            }

            IsStartSpawn = false;
            StartWaveSearch = false;
            WaveNum = 0;
        }

        public void InitializeScr(bool isSetEneLvl, int EnemiesBaseLvl, UnityEvent PassLvlEvent = null,
            UnityEvent NotCompleWaveEvent = null)          // Called From Player Manager Scr
        {
            WaveFinished = false;
            EnemiesKilled = 0;

            NextWaveTimeCount = Wave.NextWaveTime;

            if (Wave.finishSpawnType == FinishSpawnType.AddWaves)
                StartWaveSearch = true;

            if (Wave.IsWaveTime)
            {
                if (!Wave.IsSurviveForTime)
                    TimeCountMan.StartingTimeCount(true, Wave.WaveTime, NotCompleWaveEvent);
                else
                    TimeCountMan.StartingTimeCount(true, Wave.WaveTime, PassLvlEvent);
            }

            IsSetEneLvl = isSetEneLvl;

            if (IsSetEneLvl)
                EnemiesLvl = EnemiesBaseLvl;

            FinishWaveEvent = PassLvlEvent;
            canSpawn = true;
            IsStartSpawn = true;

            LvFinStarsCou.instance.StartSpawnSys(this);
        }

        //========================Ranking Waves=============

        bool StartWaveSearch, AddWaveSys;
        int AddWaveSpot;
        private void WavesSearch()
        {
            if (StartWaveSearch)
            {
                if (BaseWavesNumData.Count < Wave.enemiesDetails.Count)
                {
                    bool CantAdd = false;
                    int RanNum = (int)Mathf.Ceil(Random.Range(0, Wave.enemiesDetails.Count));
                    if (BaseWavesNumData.Count > 0)
                    {
                        for (int i = 0; i < BaseWavesNumData.Count; i++)
                        {
                            if (BaseWavesNumData[i] == Wave.enemiesDetails[RanNum])
                            {
                                CantAdd = true;
                                break;
                            }
                        }
                    }

                    if (!CantAdd)
                        BaseWavesNumData.Add(Wave.enemiesDetails[RanNum]);
                }
                else
                    AddWaveSys = true;

                if (AddWaveSys)
                {
                    for (int i = 0; i < Wave.enemiesDetails.Count; i++)
                    {
                        EnemySpawnData Data = new EnemySpawnData();

                        for (int Num = i; Num < AddWaveSpot; Num++)
                            for (int WaveNum = 0; WaveNum < BaseWavesNumData[Num].enemiesDetails.Count; WaveNum++)
                                Data.enemiesDetails.Add(BaseWavesNumData[Num].enemiesDetails[WaveNum]);

                        Wave.enemiesDetails.Add(Data);
                    }
                    StartWaveSearch = false;
                }
            }
        }

        //---------------- Spawn System---------------------

        UnityEvent FinishWaveEvent = new UnityEvent();
        private bool WaveFinished;

        private void SpawnWaveMan()
        {
            if (!WaveFinished)
            {
                if (Wave.IsNextWaveWithTime)
                {
                    NextWaveTimeCount -= Time.deltaTime * (1 + SpawnRateMul);

                    float waveTime = Wave.NextWaveTime;
                    if (NextWaveTimeCount <= 0)
                    {
                        canSpawn = true;
                        NextWaveTimeCount = waveTime;
                    }
                }
            }

            if (canSpawn)
            {
                StartCoroutine(SpawnSys());
                canSpawn = false;
            }
            SpawnEneMan();
        }

        private void EnemiesDeathMan()
        {
            if (WaveNum > 0)
            {
                //Fpr Spawing Enemies System
                if (InLvlEne.Count <= 0)
                {
                    if (!WaveFinished)
                    {
                        if (Wave.IsNextWaveWithTime)
                        {
                            NextWaveTimeCount = Wave.NextWaveTime;
                        }
                        else
                            canSpawn = true;
                    }
                    else
                    {
                        if (FinishWaveEvent != null)
                            FinishWaveEvent.Invoke();

                        if (Wave.FinishSpawnEneEvent != null)
                            Wave.FinishSpawnEneEvent.Invoke();
                    }
                }
            }
        }


        public void EnemyKilled(GameObject EnemyObj)
        {
            if (InLvlEne.Count > 0)
            {
                for (int i = 0; i < InLvlEne.Count; i++)
                {
                    if (InLvlEne[i].EneObj == EnemyObj)
                    {
                        if (Wave.finishSpawnType == FinishSpawnType.SpawnInEneDeath)
                        {
                            EneSpawnData Data = new EneSpawnData();
                            Data.EneData = InLvlEne[i].EneData;
                            SpawnData.Add(Data);
                        }
                        InLvlEne.RemoveAt(i);
                        EnemiesKilled++;
                        EnemiesDeathMan();
                        break;
                    }
                }
            }
        }

        //================Survive Lvl Type Section==============

        private ObjectData GetData(GameObject Obj)
        {
            return PlayerManager.instance.GetPoolObjectInGameData(Obj);
        }

        private void SpawnEneMan()
        {
            for (int i = 0; i < SpawnData.Count; i++)
            {
                SpawnData[i].Timing += Time.deltaTime;

                if (SpawnData[i].Timing >= Wave.InDeathSpawnRate)
                {
                    GameObject Enemy = CallPoolObject(SpawnData[i].EneData.enemyData.ObjData.ObjNameKey,
                        SpawnData[i].EneData.EnePos.transform.position);
                    ObjectData Data = GetData(Enemy);

                    if (Wave.IsSetMCAtt)
                    {
                        Data.EneDet.SetAttack(Player);
                    }

                    if (IsSetEneLvl)
                        Data.EneHp.SetEneLevel(EnemiesLvl);

                    if (Wave.CantGetRewInKillEne)
                        Data.EneHp.CantGetRew();

                    Enemy.transform.parent = InLevelWaves[0].transform;
                    SpawnEneData ObjData = new SpawnEneData();
                    ObjData.EneData = SpawnData[i].EneData;
                    ObjData.EneObj = Enemy;
                    InLvlEne.Add(ObjData);
                    SpawnData.Remove(SpawnData[i]);
                    return;
                }
            }
        }

        List<GameObject> WaveObjHold = new List<GameObject>();
        private IEnumerator SpawnSys()
        {
            InLevelWaves.Add(WaveObjHold[WaveNum]);
            List<EnemySpawnDetail> EnemiesData = new List<EnemySpawnDetail>();

            if (!Wave.IsRandomEnemiesWave)
                EnemiesData = Wave.enemiesDetails[WaveNum].enemiesDetails;
            else
            {
                for (int i = 0; i < Wave.enemiesDetails[WaveNum].enemiesDetails.Count; i++)
                {
                    int num = (int)Random.Range(0, Wave.enemiesDetails[WaveNum].enemiesDetails.Count);
                    EnemiesData.Add(Wave.enemiesDetails[WaveNum].enemiesDetails[num]);
                }
            }

            List<SpawnEneData> EnemiesInWave = new List<SpawnEneData>();
            if (Wave.IsSpawnWithRate)
            {
                for (int i = 0; i < EnemiesData.Count; i++)
                {
                    // conserve le comportement existant, mais protège contre allocations répétées
                    yield return new WaitForSeconds(Wave.SpawnRate);

                    GameObject enemy = CallPoolObject(EnemiesData[i].enemyData.ObjData.ObjNameKey,
                        EnemiesData[i].EnePos.gameObject.transform.position);
                    SpawnEneData Data = new SpawnEneData();
                    Data.EneData = EnemiesData[i];
                    Data.EneObj = enemy;
                    EnemiesInWave.Add(Data);

                    // petit délai pour laisser Unity traiter l'activation
                    yield return _spawnTick;
                }
            }
            else
            {
                // Etaler les activations pour éviter un spike CPU si beaucoup d'ennemis
                for (int i = 0; i < EnemiesData.Count; i++)
                {
                    GameObject Enemy = CallPoolObject(EnemiesData[i].enemyData.ObjData.ObjNameKey,
                        EnemiesData[i].EnePos.transform.position);
                    SpawnEneData Data = new SpawnEneData();
                    Data.EneData = EnemiesData[i];
                    Data.EneObj = Enemy;
                    EnemiesInWave.Add(Data);

                    // IMPORTANT : yield pour répartir le coût sur plusieurs frames
                    yield return _spawnTick;
                }
            }

            if (EnemiesInWave.Count > 0)
            {
                for (int i = 0; i < EnemiesInWave.Count; i++)
                {
                    GameObject Enemy = EnemiesInWave[i].EneObj;
                    PlayerManager.ObjectData Data = GetData(Enemy);
                    if (Wave.IsSetMCAtt && Data?.EneDet != null)
                    {
                        Data.EneDet.SetAttack(Player);
                    }
                    if (IsSetEneLvl && Data?.EneHp != null)
                        Data.EneHp.SetEneLevel(EnemiesLvl);

                    if (Wave.CantGetRewInKillEne && Data?.EneHp != null)
                        Data.EneHp.CantGetRew();

                    Enemy.transform.parent = WaveObjHold[WaveNum].transform;
                    InLvlEne.Add(EnemiesInWave[i]);

                    // Make Some Del On activation / initialisations
                    yield return _spawnTick;
                }
            }

            int NextWaveNum = WaveNum;
            NextWaveNum++;
            //In Survive Lvl Type The The Next Wave Will be Randomelse{

            if (!Wave.IsRandomEnemiesWave)
            {
                if (NextWaveNum >= Wave.enemiesDetails.Count)
                {
                    if (Wave.finishSpawnType == FinishSpawnType.NormalFin)
                    {
                        //Means That The Waves List Has Completed
                        WaveFinished = true;
                        LvFinStarsCou.instance.CloseSpawnSys(this);
                        yield return null;
                    }
                    else if (Wave.finishSpawnType == FinishSpawnType.AddWaves)
                    {
                        AddWaveSpot++;
                        StartWaveSearch = true;
                    }
                }
            }
            else
            {
                WaveNum = (int)Mathf.Ceil(Random.Range(0, Wave.enemiesDetails.Count));
            }
            WaveNum++;
        }


        public void AddSpawnRateEff(float AddMul)
        {
            SpawnRateMul += AddMul;
        }

        private WaitForSeconds _spawnTick = new WaitForSeconds(0.02f);
    }

}

