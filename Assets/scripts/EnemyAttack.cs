using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static HealthBar;

public class EnemyAttack : MonoBehaviour
{
    private Animator anim;

    private EnemyFollow enemyFollow;
    private EnemiesDetection enemyDetection;
    private EnemyHealth EnemyHp;

    private BoxCollider2D BoxCol;

    [SerializeField] private EnemyData enemyData;
    private EnemyData.EnemyAttackDetails enemyAttDet;

    [Header("If The Attack Range Type Is RangeType")]
    [SerializeField] private EnemuAttData enemyAttData;

    [Header("Enemy Base Data")]
    private int DamVal;
    private int BaseAtt, EnemyLvl;   // Called From Enemy Data
    private float AttAddMul;         // Called From Enemy Data

    private int BaseDam;

    [Header("Boosting Section")]
    [Header("BoostSec")]
    private float BoostAttVal;

    float AddProjSpeed, AddAttSpeed, AddProjectCount, AddAttXProjeDur, AddRechargeTime, AddAttXProjRangeEff, AddSpeAttVal;
 
    public void SetData()
    {
        if (enemyFollow == null)
            enemyFollow = GetComponent<EnemyFollow>();

        if (enemyDetection == null)
            enemyDetection = GetComponent<EnemiesDetection>();

        if (EnemyHp == null)
            EnemyHp = GetComponent<EnemyHealth>();
        if (anim == null)
            anim = GetComponent<Animator>();

        if (BoxCol == null)
            BoxCol = GetComponent<BoxCollider2D>();

        // attackDet = enemyAttData.AttData;

        enemyAttData.Initialize(this.gameObject, enemyData.ObjData.ObjNameKey, enemyData.ObjData);
    }

    public void CallAttack()
    {
        enemyAttData.StartAttacking(DamVal, EnemyLvl, enemyData.ObjData, this.gameObject, this.gameObject);
    }

    private void OnDisable()
    {
        enemyAttData.gameObject.SetActive(false);
        if (effectData.Count > 0)
            foreach (EffectData data in effectData)
            {
                healthBar.RemoveEff(data.CloseEffObj);
                CloseEffMul(data);
            }
        effectData.Clear();
    }

    private void OnEnable()
    {
        enemyAttData.gameObject.SetActive(true);
    }

    private void SetScrData()
    {
        enemyAttDet = enemyData.EnemyAttackDet;
        BaseAtt = enemyAttDet.BaseAttVal;
        AttAddMul = enemyAttDet.AttAddVal;
    }

    public void SetEnemyLvl(int enemyLvl)        // Called From Enemy Health Scr Scr
    {
        EnemyLvl = enemyLvl;
        SetScrData();
        BaseDam = AttackValCal();
    }

    public void CanAttSearch(bool CanSearch)
    {
        enemyAttData.IsCanAttSearch(CanSearch);
    }

    private void Update()
    {
        BaseDam = AttackValCal();
        DamVal = (int)Mathf.Floor(BaseDam * (1 + BoostAttVal));
        enemyData.ObjData.InGameDamVal = DamVal;

        enemyData.ObjData.AddProjSpeed = AddProjSpeed;
        enemyData.ObjData.AddAttSpeed = AddAttSpeed;
        enemyData.ObjData.AddProjectCount = AddProjectCount;
        enemyData.ObjData.AddAttXProjeDur = AddAttXProjeDur;
        enemyData.ObjData.AddRechargeTime = AddRechargeTime;
        enemyData.ObjData.AddAttXProjRangeEff = AddAttXProjRangeEff;

        EffectMan();
    }

    private int AttackValCal()
    {
        int AttValAdd = (int)Mathf.Ceil((BaseAtt + (EnemyLvl * AttAddMul)));
        return AttValAdd;
    }

    //===========================Attack Systems Details====================================

    public void CancelAttack()
    {
        enemyAttData.CancelAtt();
    }

    bool IsPause;
    public void PauseAtt(bool isPause)
    {
        IsPause = isPause;
        enemyAttData.PauseAtt(isPause);
    }

    //--------------------Searching For Targets---------------------

    public bool IsMovBack;
    public void IsCallAttack(bool Attacking)
    {
        if (!IsPause)
        {
            if (!IsMovBack)
            {
                enemyDetection.StopDetectSys(Attacking);
                if (Attacking)
                {
                    if (enemyFollow != null)
                        enemyFollow.PauseFollowing();
                }
                else
                {
                    if (enemyFollow != null)
                        enemyFollow.ContiFollowing();
                }
            }
        }
    }


    public void MovBackSys(GameObject Target, bool isMovBack, bool IsIdleSpeed)
    {
        IsMovBack = isMovBack;
        enemyDetection.StopDetectSys(true);
        if (enemyFollow != null)
            enemyFollow.ContiFollowing();
        enemyFollow.StartFollowing(Target, true, EnemyFollow.FollowSys.NormalFoll, IsIdleSpeed, true);
    }

    //========================Effect System Manager======

    public List<EffectData> effectData = new List<EffectData>();
    HealthBar healthBar;

    public void SetHpBar(HealthBar HpBar)
    {
        healthBar = HpBar;
    }

    private void EffectMan()
    {
        if (effectData.Count > 0)
        {
            foreach (EffectData effData in effectData)
            {
                if (effData.effectType == EffType.EffPerSec)
                {
                    effData.TimeCount += Time.deltaTime;

                    if (effData.TimeCount >= effData.EffTime)
                    {
                        CloseEffSys(effData.EffectObjKey);
                        return;
                    }
                }
            }
        }
    }

    public void AddEff(EffectData Data)
    {
        EffectSystem effSys = Data.effectSystem;
        bool CantAdd = true;

        if (effSys == EffectSystem.AddDam || effSys == EffectSystem.AddProjSpeed || effSys == EffectSystem.AddAttSpeed ||
             effSys == EffectSystem.ReduceAttSpeed || effSys == EffectSystem.AddProjectCount || effSys == EffectSystem.AddAttXProjeDur
            || effSys == EffectSystem.AddRechargeTime || effSys == EffectSystem.AddAttXProjRangeEff || effSys == EffectSystem.CanDoSpeAtt ||
            effSys == EffectSystem.AddSpeAttVal || effSys == EffectSystem.AddSpeAttPor)
            CantAdd = false;

        if (!CantAdd)
        {
            if(PlayerManager.instance.AddCloseEffSys(effectData, Data, this.gameObject, healthBar))
            {
                healthBar.AddEff(Data);
                effectData.Add(Data);
                if (!Data.IsPauseEff)
                    AddCloseEffSys(Data, false);
            }
        }
    }

    public void AddCloseEffSys(EffectData Data, bool AddXRemEff)
    {
        float EffMul = Data.EffMul;

        if (AddXRemEff)
            EffMul = EffMul * -1;

        EffectSystem effSys = Data.EffSys;

        if (effSys == EffectSystem.AddDam)
        {
            BoostAttVal += EffMul;
        }
        else if (effSys == EffectSystem.AddProjSpeed)
        {
            AddProjSpeed += EffMul;
        }
        else if (effSys == EffectSystem.AddAttSpeed)
            AddAttSpeed += EffMul;
        else if (effSys == EffectSystem.ReduceAttSpeed)
            AddAttSpeed -= EffMul;
        else if (effSys == EffectSystem.AddAttXProjeDur)
            AddAttXProjeDur += EffMul;
        else if (effSys == EffectSystem.AddAttXProjRangeEff)
            AddAttXProjRangeEff += EffMul;
        else if (effSys == EffectSystem.AddSpeAttVal)
            AddSpeAttVal += EffMul;

        Data.IsPauseEff = AddXRemEff;
    }

    public void CloseEffSys(string ObjKey)
    {
        for (int i = 0; i < effectData.Count; i++)
            if (effectData[i].EffectObjKey == ObjKey)
            {
                CloseEffMul(effectData[i]);
                healthBar.CloseEff(ObjKey);
            }
    }

    public void CloseEff(GameObject CloseEffKey)
    {
        if (effectData.Count > 0)
        {
            for (int i = 0; i < effectData.Count; i++)
            {
                if (effectData[i].CloseEffObj == CloseEffKey)
                {
                    CloseEffMul(effectData[i]);
                    healthBar.RemoveEff(CloseEffKey);
                }
            }
        }
    }

    private void CloseEffMul(EffectData Data)
    {
        effectData.Remove(Data);
        PlayerManager.instance.CloseEffMul(effectData, Data, this.gameObject);
    }
}
