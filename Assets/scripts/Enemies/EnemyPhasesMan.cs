using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class EnemyPhasesMan : MonoBehaviour
{
    public EnemyData MainEnemyData;
    string ScrKey;

    [SerializeField] private PhasesData[] phasesData;
    public int PhaseNum;

    [Space]
    [SerializeField] StartPhasesType startPhasesType;
    [SerializeField] float StartPhasesRange;
    [SerializeField] PhaseType StartphaseType;
    [SerializeField] PhaseData StartEneData;

    private List<GameObject> Enemies = new List<GameObject>();

    [Space]
    [SerializeField] UnityEvent FinPhasesEvent;

    //Datas For PerHp X Death Type
    EnemyHealth Enemy;

    //Datas For PerWave Type
    bool IsSetEneLvl;
    int BaseEneLvl;

    [System.Serializable]
    public class PhasesData
    {
        public PhaseType phasesType;

        [Header("Per Hp Type Section")]
        public HpPhaseData PerHpPhasesData;
        
        [Header("Per Death Type Section")]
        public EnemyHealth Obj;

        [Header("Per Waves Type")]
        public WaveData WavesData;
        public bool IsWaveWithTime;
        public float WaveTime;

        [Header("Dialogue")]
        public DialoguesManager.DialogueInfos FirstTimeDia;
        public DialoguesManager.DialogueInfos SecTimeDia;
    }


    [System.Serializable]
    public class HpPhaseData
    {
        public EnemyHealth Obj;

        [Header("Only Per Hp Val Type")]
        [Range(0f, 1f)]
        public float HpPor;
    }

    [System.Serializable]
    public class PhaseData
    {
        public EnemyHealth Obj;

        public DialoguesManager.DialogueInfos FirstTimeDia;
        public DialoguesManager.DialogueInfos SecTimeDia;
    }

    [System.Serializable]
    public class WaveData
    {
        public List<EnemyPosData> Enemies;

        public DialoguesManager.DialogueInfos FirstTimeDia;
        public DialoguesManager.DialogueInfos SecTimeDia;
    }

    [System.Serializable]
    public class EnemyPosData
    {
        public EnemyHealth EnemyObj;
        public Transform EnemyPos;
    }

    public enum PhaseType
    {
        PerHp,
        PerDeath, PerWaves
    }

    public enum StartPhasesType
    {
        none, StartOnTriger, NorStart
    }

    //================Per Wave Type System=================

    public bool IsStartSpawn;

    private void Start()
    {
        ScrKey = MainEnemyData.ObjData.ObjNameKey;
        if(startPhasesType == StartPhasesType.NorStart)
        {
            UnityEvent Event = new UnityEvent();
            Event.AddListener(InstStartEne);
            SetDialogue(StartEneData.FirstTimeDia, StartEneData.SecTimeDia, Event);
        }
    }

    public void StartSpawn()
    {
        IsStartSpawn = true;

        if (phasesData[PhaseNum].IsWaveWithTime)
        {
            AnotherChancePanelAnim TimeCountMan = FindObjectOfType<AnotherChancePanelAnim>();
            UnityEvent TimeEvent = new UnityEvent();
        //    TimeEvent.AddListener(() => TimeCountMan.MissTimeDeath());
            TimeCountMan.StartingTimeCount(true, phasesData[PhaseNum].WaveTime, TimeEvent);
        }
    }

    //============================Start Phases Range=============================

    public bool StartPhases;
    private void OnTriggerEnter2D(Collider2D Coll)
    {
        PlayerManager PlaMan = FindObjectOfType<PlayerManager>();
        if(Coll.gameObject == PlaMan.GetMC() && !StartPhases && startPhasesType == StartPhasesType.StartOnTriger)
        {
            UnityEvent Event = new UnityEvent();
            Event.AddListener(InstStartEne);
            SetDialogue(StartEneData.FirstTimeDia, StartEneData.SecTimeDia, Event);
            StartPhases = true;
            return;
        }
    }

    private void InstStartEne()
    {
        GameObject enemy = null;
        if (StartphaseType == PhaseType.PerWaves)
            StartSpawn();
        else
            enemy = Instantiate(StartEneData.Obj.gameObject, transform.position, Quaternion.identity);
    
        enemy.GetComponent<EnemyHealth>().SetMainEneData(MainEnemyData);
       // enemy.GetComponent<EnemyHealth>().SetPhasesManData(this);
        Enemy = enemy.GetComponent<EnemyHealth>();
    }

    //============For Wave Phases Type====================

    private void Update()
    {
        WaveMan();
    }

    private void WaveMan()
    {
        if (IsStartSpawn)
        {
            if(Enemies.Count > 0)
            {
                for(int i = 0; i < Enemies.Count; i++)
                {
                    if (Enemies[i] == null)
                    {
                        Enemies.RemoveAt(i);
                        return;
                    }
                }
            }
            else
            {
                IsStartSpawn = false;
                int NextWave = PhaseNum;

                if (NextWave++ > phasesData.Length)
                {
                    PhasesDone();
                }
                else
                {
                    UnityEvent Event = new UnityEvent();
                    Event.AddListener(() => DiaEvent(0));
                    SetDialogue(phasesData[PhaseNum].FirstTimeDia, phasesData[PhaseNum].SecTimeDia, Event);
                }
            }
        }
    }

    private void SpawnEnemies()
    {
        for (int i = 0; i < phasesData[PhaseNum].WavesData.Enemies.Count; i++)
        {
            GameObject enemy = Instantiate(phasesData[PhaseNum].WavesData.Enemies[i].EnemyObj.gameObject,
                phasesData[PhaseNum].WavesData.Enemies[i].EnemyPos.transform.position, Quaternion.identity);
            enemy.SetActive(true);

            if (IsSetEneLvl)
                enemy.GetComponent<EnemyHealth>().SetEneLevel(BaseEneLvl);

            Enemies.Add(enemy);
        }
        IsStartSpawn = true;
    }

    //=============== Per HpX Death Type System================

    public void SetHpVal(int hpVal)
    {
        UnityEvent Event = new UnityEvent();
        Event.AddListener(() => DiaEvent(hpVal));

        if (Enemy != null)
            Enemy.CantTakeDam(true);
        PhaseType phaseType = phasesData[PhaseNum].phasesType;

        if (phaseType == PhaseType.PerHp)
        {
            float Val = Enemy.GetMaxHp() / hpVal;
            for(int i = phasesData.Length; i >= 0; i--)
            {
                bool PhaseManFin = true;
                if(Val < phasesData[i].PerHpPhasesData.HpPor)
                {
                    SetDialogue(phasesData[i].FirstTimeDia, phasesData[i].SecTimeDia, Event);
                    PhaseManFin = false;
                    break;
                }
                if (PhaseManFin)
                    PhasesDone();
            }
        }
        else if (phaseType == PhaseType.PerDeath)
        {
            if(hpVal <= 0)
            {
                if (PhaseNum < phasesData.Length)
                    SetDialogue(phasesData[PhaseNum].FirstTimeDia, phasesData[PhaseNum].SecTimeDia, Event);
                else
                    PhasesDone();
            }
        }
    }

    private void PhasesDone()
    {
        PlayerPrefs.SetInt(ScrKey, 1);
        if (FinPhasesEvent != null)
            FinPhasesEvent.Invoke();
    }

    private void SetDialogue(DialoguesManager.DialogueInfos FirstTimeDia, DialoguesManager.DialogueInfos SecTimeDia, UnityEvent Event)
    {
        bool FirstTimeKill = PlayerPrefs.GetInt(ScrKey, 0) == 0 ? false : true;

        if (!FirstTimeKill)
            SetDia(FirstTimeDia, Event);
        else
            SetDia(SecTimeDia, Event);
    }

    //======================Dialogue and Pass Events

    private void SetDia(DialoguesManager.DialogueInfos Dia, UnityEvent Event)
    {
        if(Dia.Dialogue.Length > 0)
        {
            DialoguesManager DiaMan = FindObjectOfType<DialoguesManager>();
            DiaMan.SetDialogue(Dia, null, Event);
        }
        else
        {
            Event.Invoke();
        }
    }

    private void DiaEvent(int HpVal)
    {
        if(Enemy != null)
        {
            Enemy.CantTakeDam(false);
           // Enemy.DestroyEnemy();
        }
        PhaseType phaseType = phasesData[PhaseNum].phasesType;

        if (phaseType == PhaseType.PerHp)
        {
            float Val = Enemy.GetMaxHp() / HpVal;
            for (int i = phasesData.Length; i >= 0; i--)
            {
                if (Val < phasesData[i].PerHpPhasesData.HpPor)
                {
                    GameObject NewEne = Instantiate(phasesData[i].PerHpPhasesData.Obj.gameObject, 
                        Enemy.gameObject.transform.position, Quaternion.identity);

                    EnemyHealth EneHp = NewEne.GetComponent<EnemyHealth>();
               //     EneHp.SetEnemyHp(HpVal);
                    EneHp.SetMainEneData(MainEnemyData);
                 //   EneHp.SetPhasesManData(this);

                    Enemy = EneHp;
                    break;
                }
            }
        }
        else if (phaseType == PhaseType.PerDeath)
        {
            if (HpVal <= 0)
            {
                GameObject NewEne = Instantiate(phasesData[PhaseNum].Obj.gameObject,
                    Enemy.gameObject.transform.position, Quaternion.identity);

                EnemyHealth EneHp = NewEne.GetComponent<EnemyHealth>();
                EneHp.SetMainEneData(MainEnemyData);
             //   EneHp.SetPhasesManData(this);

                Enemy = EneHp;
            }
        }
        else if (phaseType == PhaseType.PerWaves)
        {
            SpawnEnemies();
        }
        PhaseNum++;
    }
}
