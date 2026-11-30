using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;
using static HealthBar;
using UnityEngine.Events;
using Unity.VisualScripting.FullSerializer;
using static InGameEffObjSys;
using System.Linq;

public class EnemyHealth : MonoBehaviour
{
    public enum EnemyType
    {
        NormalEnemy,
        BossEnemy
    }

    [Header("Health")]
    public int maxHealth;
    [SerializeField] private int CurrentHealth;

    public int EnemyLevel;

    public float HpAddVal;     // Called From EnemyData
    public int BaseHP;                // Called From enemyData

    private Animator anim;
    private BoxCollider2D BoxCol;
    private CircleCollider2D CircleCol;

    private EnemyAttack enemyAttack;
    private EnemyFollow enemyFollow;
    private EnemiesDetection enemyDete;

    [SerializeField] private EnemyData enemyData;
    [SerializeField] private bool IsTakeDamWithPer, IsTakeDamPerRate;
    [SerializeField] int MaxHitRate = 1;
    public int HitRate;

    [Header("Object VFX SFX")]
    [SerializeField] ParticleSystem StartObjVFX;
    [SerializeField] ParticleSystem HitVFX, DieVFX;
    [SerializeField] private AudioClip StartObjSFX, HurtSFX, DieSFX;      // Called From Enemy Data

    [Space]
    [SerializeField] bool CanRespawn;
    [SerializeField] float RespawnRate;

    private EnemyData.EnemyHealthDetails enemyHpData;
    

    [SerializeField] private EnemyType enemyType;

    [Header("Multiple Phases Enemy Sec")]
    [SerializeField] private bool IsMultPhasesEne;
    [SerializeField] private bool IsPhasePerNum;
    [SerializeField] PhasesData[] phasesData;
    EnemyData MainData;

    int PhaseNum;


    [System.Serializable]
    public class PhasesData
    {
        public EnemyData[] enemyData;
        public PhaseType phaseType;

        [Header("Only Per Hp Val Type")]
        [Range(0f, 1f)]
        public float HpPor;

        [Header("Dialogue")]
        public DialoguesManager.DialogueInfos FirstTimeDia;
        public DialoguesManager.DialogueInfos SecTimeDia;
        [HideInInspector] public int PhaseNum;
    }

    public enum PhaseType
    {
        PhasePerDeath, PhasePerHpVal,
    }

    [Header("Only For Normal Enemy Type")]
    [SerializeField] private HealthBar HpBar;
    [SerializeField] private GameObject FreezeCalObj;
    private HealthBar healthBar;

    [Header("Death Action")]
    [SerializeField] private bool IsDeathAction;
    [SerializeField] private EnemuAttData DeathAttData;
    [SerializeField] bool IsDropItems;
    [SerializeField] List<DropObjectData> DropItems = new List<DropObjectData>();

    [Header("Items Values Butt")]
    [SerializeField] private GameObject ItemsDataObj;

    [Header("DissolveSection")]
    private Material DissolveMat, DamMat;          // Called From Enemy Data
    private Material Mat;
    private bool StartDiss, DeadDiss, DamDiss;
    public float DissTim = 0f, DissEffTime, DamDissTime;

    [Header("KonckBackSection")]
    public float KnockForceX, KnockForceY;
    public float KnockCounter;
    private bool KnockDir, StopAttack;
    private Rigidbody2D _rb;

    [Header("Knock Mat Section")]
    private bool IsKnockMATEff;
    private Material KnockMAT;
    private float KnockDissTime = 1f;   
  

    [Header("Death Action Section")]
    private bool EnemyDead;

    [Header("Audio")]
    private AudioSource AudioSour;
  

    [Header("Coins Cal Section")]
    private InGameEffObjSys[] CoinsDropObj;
    private int BaseCoinsVal, CoinsVal;
    private float CoinsAddMul;

    [Header("Other Items Drop")]
    InGameEffObjSys[] EffObjs;
    private int DropForce;

    [Header("DailyQuest")]
    private DailyQuestSys DailyQuest;

    private DialoguesManager.DialogueInfos HurtDialogue, DeadDialogue;    // Called From Enemy Data


    //-------------Bullet Effects Sys-------------

    //In Game Effect
    [Header("Add Max Hp Eff")]
    [Range(0, 10000000)]
    int AddMaxHpVal;

    [Header("Add Deal Dam Eff")]
    [Range(0, 2)]
    public float DealDamMul;

    //Shield Val Effect
    public int ShieldValue, ShieldMaxVal;

    [Header("Armor Effect")]
    [Range(0, 2)]
    public float ArmorVal;

    [Header("Freeze Eff Section")]
    public float FreezeTime;
    public float FreezeVal, FreezeCoolDown;

    // Not Called
    bool CallFreezeMov;    // To Start The Freeze Mov Effect System
    bool FreezeMov;        //  To Make The Object Not Moving or Attacking
    bool CloseFreeze;  //To Reduce Freeze Val CoplDown Sys
    public bool IsFreezing;

    private bool _hasInitializedOnEnable = false;

    private void OnEnable()
    {
        EnemyDead = false;

        // Petite initialisation s�re � faire une seule fois par instance
        if (!_hasInitializedOnEnable)
        {
            _hasInitializedOnEnable = true;
        }
        else
        {
            StartDissEff();
            // D�fensif : ne pas appeler des singletons / donn�es si elles sont nulles
            if (EnemyLevel <= 0 && LevelCounter.instance != null && enemyData != null)
            {
                SetEneLevel(LevelCounter.instance.SetWrldLvl(enemyData.EnemyHpDet.EnemyBaseLvl, healthBar));
            }

            // Assurer healthBar avant l'utilisation
            if (healthBar == null)
            {
                // Si HpBar est assign� dans l'inspector on l'utilise
                if (HpBar != null) healthBar = HpBar;
            }

            if (healthBar != null)
            {
                healthBar.gameObject.SetActive(false);

                int MaxHp = !IsTakeDamPerRate ? maxHealth : MaxHitRate;
                healthBar.SetMaxHealth(MaxHp, this.gameObject, ObjectType.Enemy);
                healthBar.SetHealth(MaxHp);
               if (enemyAttack != null)
                  enemyAttack.SetHpBar(healthBar);
               if (enemyFollow != null)
                   enemyFollow.SetHpBar(healthBar);
            }
            else
            {
                // Optional: log si healthBar manquante (�vite exceptions silencieuses)
                // Debug.LogWarning($"{name} OnEnable: healthBar null, SetMaxHealth ignored.");
            }
        }
    }


    GameObject MainObject;
    private void OnDisable()
    {
        StopAllCoroutines();
        List<EffectData> Datas = effectData;
        EnemyDead = true;
        CurrentHealth = 0;
        maxHealth = 0;
        effectData.Clear();
        if (Datas.Count > 0)
            foreach (EffectData Data in Datas)
                CloseEffMul(Data);
        if(healthBar != null) healthBar.ObjectDest();
         if (!IsMultPhasesEne) PlayerManager.instance.DisableObject(this.gameObject, false);
    }

    string CurrName;
    private void ChangeAnim(string AnimName, UnityEvent FinEvent = null)
    {
        IEnumerator WaitEvent(UnityEvent Event)
        {
            yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
            Event.Invoke();
        }

        bool CanAnim = false;
        if (CurrName != AnimName)
            CanAnim = true;

        if (CanAnim)
        {
            if (anim != null)
            {
                int hash = Animator.StringToHash(AnimName);
                if (anim.HasState(0, hash))
                {
                    if (FinEvent != null) StartCoroutine(WaitEvent(FinEvent));
                    else
                    {
                        UnityEvent Event = new UnityEvent();
                        Event.AddListener(() => enemyFollow.IsCantAnim(false));
                        StartCoroutine(WaitEvent(Event));
                    }
                    if (enemyFollow != null)
                         enemyFollow.IsCantAnim(true);
                    anim.CrossFade(AnimName, 0.2f);
                }
                else{
                    if(FinEvent != null) FinEvent.Invoke();
                }
            }
            else
            {
               if(FinEvent != null) FinEvent.Invoke();
            }

            CurrName = AnimName;
        }
    }

    PlayerManager PlayerMan;
    public void SetObjData()
    {
        PlayerMan = FindObjectOfType<PlayerManager>();
        if (TryGetComponent<Animator>(out Animator Anim))
            anim = Anim;

        if (TryGetComponent<SpriteRenderer>(out SpriteRenderer Img))
        {
            MainMAT = Img;
            Mat = Img.material;
        }

        if (TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
            _rb = rb;
        if (TryGetComponent<BoxCollider2D>(out BoxCollider2D boxCol))
            BoxCol = boxCol;
        if (TryGetComponent<CircleCollider2D>(out CircleCollider2D cirCol))
            CircleCol = cirCol;

        if (TryGetComponent<AudioSource>(out AudioSource AudSrc))
            AudioSour = AudSrc;

        if (TryGetComponent< EnemyAttack> (out EnemyAttack eneAtt))
            enemyAttack = eneAtt;
        if (TryGetComponent<EnemyFollow>(out EnemyFollow eneFoll))
            enemyFollow = eneFoll;
        if (TryGetComponent<EnemiesDetection>(out EnemiesDetection eneDet))
            enemyDete = eneDet;

        DailyQuest = FindObjectOfType<DailyQuestSys>();

        if (HpBar != null)
        {
            HpBar.Initialize();
            HpBar.SetBarObj(this.gameObject);
        }
        if (IsDeathAction)
            DeathAttData.Initialize(this.gameObject, enemyData.ObjData.ObjNameKey + "DeathAction", enemyData.ObjData);
        MainData = enemyData;
        MainObj = this.gameObject;

        if (HitVFX != null)
            AddPoolObject(enemyData.ObjData.ObjNameKey + "HitVFX", HitVFX.gameObject);
        if (DieVFX != null)
            AddPoolObject(enemyData.ObjData.ObjNameKey + "DieVFX", DieVFX.gameObject);
        if (StartObjVFX != null)
            AddPoolObject(enemyData.ObjData.ObjNameKey + "StartObjVFX", StartObjVFX.gameObject);

        StartDissEff();
        // D�fensif : ne pas appeler des singletons / donn�es si elles sont nulles
        if (EnemyLevel <= 0 && LevelCounter.instance != null && enemyData != null)
        {
            SetEneLevel(LevelCounter.instance.SetWrldLvl(enemyData.EnemyHpDet.EnemyBaseLvl, healthBar));
        }

        // Assurer healthBar avant l'utilisation
        if (healthBar == null)
        {
            // Si HpBar est assign� dans l'inspector on l'utilise
            if (HpBar != null) healthBar = HpBar;
        }

        if (healthBar != null)
        {
            healthBar.gameObject.SetActive(false);

            int MaxHp = !IsTakeDamPerRate ? maxHealth : MaxHitRate;
            healthBar.SetMaxHealth(maxHealth, this.gameObject, ObjectType.Enemy);
        }
        else
        {
            // Optional: log si healthBar manquante (�vite exceptions silencieuses)
            // Debug.LogWarning($"{name} OnEnable: healthBar null, SetMaxHealth ignored.");
        }
        if (DropItems.Count > 0)
        {
            for (int i = 0; i < DropItems.Count; i++)
            {
                Queue<GameObject> ObjsList = PlayerManager.instance.AddPoolObject(enemyData.ObjData.ObjNameKey + "DrpoItem" + i,
                    DropItems[i].DropObj, 5);

                for (int Num = 0; Num < ObjsList.Count; Num++)
                {
                    KnockObjEff Eff = ObjsList.ElementAt(Num).AddComponent<KnockObjEff>();
                    Eff.Initialize(false);
                }
            }
        }
    }


    void AddPoolObject(string Tag, GameObject Obj)
    {
        PlayerManager.instance.AddPoolObject(Tag, Obj, 30, true, false);
    }


    void CallPoolObject(string Tag, bool IsSFX = false, AudioClip SFX = null)
    {
        PlayerMan.CallPoolObject(Tag, transform.position, Quaternion.identity, IsSFX, SFX);
    }

    private void SetScrData()
    {
        enemyHpData = enemyData.EnemyHpDet;

        BaseHP = enemyHpData.BaseHpVal;
        HpAddVal = enemyHpData.HpAddVal;
        DissolveMat = new Material(enemyHpData.DissolveXStartMAT);
        DamMat = new Material(enemyHpData.DamMat);

        HurtDialogue = enemyHpData.HurtDia;
        DeadDialogue = enemyHpData.DeadDia;
    }

    bool CantTakedam;
    public void CantTakeDam(bool _Canttakedam)
    {
        CantTakedam = _Canttakedam;
    }

    private void Update()
    {
        if(MainMAT != null)
            MatSys();

        if (!EnemyDead)
            if(IsStartEffMan) EffectMan();

        FreezeMan();

        DeadEffSys();
    }

    public void KnockMatEffect(Material KnockMat)
    {
        KnockMAT = KnockMat;
        IsKnockMATEff = true;
        KnockDissTime = 1f;
    }

    public void KnockEffect(EnemyData.KnockingDet KnockData, Transform EffObj)
    {
        float KnockTime = KnockData.KnockDur;
        float KnockForX = KnockData.KnockForces.x;
        float KnockForY = KnockData.KnockForces.y;

        if (enemyData.EnemyHpDet.IsEffectByKnock)
        {
            if (KnockCounter <= 0)
            {
                KnockCounter = KnockTime;

                if (EffObj.position.x > transform.position.x)
                    KnockForceX = -KnockForX;
                else
                    KnockForceX = KnockForX;

                KnockForceY = KnockForY;
            }
        }
    }

    public void DestroyEnemy(bool CantCallDeathAtt)
    {
        EnemyDeadEff(CantCallDeathAtt);
    }

    //====================For Phases Type Enemy========================
    public int GetMaxHp()
    {
        return maxHealth;
    }

    public int GetCurrHp()
    {
        return CurrentHealth;
    }

    private void SetShieldValSys()
    {
        healthBar.SetShieldVal(ShieldValue, ShieldMaxVal);
    }

    public EnemyData GetEneData()
    {
        return enemyData;
    }

    private void FixedUpdate()
    {
        if (enemyData.EnemyHpDet.IsEffectByKnock)
        {
            if (KnockCounter > 0)
            {
                StopAttack = true;

                _rb.linearVelocity = new Vector2(KnockForceX, KnockForceY);

                if (enemyAttack != null)
                {
                    enemyAttack.CancelAttack();
                }
                enemyFollow.IsKnocking(true);

                KnockCounter -= Time.deltaTime;
            }
            else
            {
                if (StopAttack)
                {
                    enemyFollow.IsKnocking(false);
                    StopAttack = false;
                }
            }
        }
    }

    public void TakeDamage(int damage, float SpeAttPor, Vector2 HitPos, Color DamCol, GameObject MC, PlayerData CharaData, bool isTakeDamWithPer,
        float EffMul, float TextScale, EffRateType EffType, bool IsDestObjEffData, string KillObjEffData)
    {
        if (!EnemyDead && !CantTakedam && !IsTakeDamPerRate)
        {
           int EffVal = 0;
            int MaxHp = maxHealth;

            if (EffType == EffRateType.PerVal)
                EffVal = (int)Mathf.Floor(damage * EffMul);
            else if (EffType == EffRateType.PerPor)
            {
                int EffValCheck = (int)Mathf.Floor(MaxHp * EffMul);
                if (EffValCheck >= damage)
                    EffVal = damage;
                else
                    EffVal = EffValCheck;
            }

            //Substrac The Armor Val First From The Dam
            SetActiveHpBar(true);
            float armorVal = ArmorVal;
            float DealDam = DealDamMul;
            int baseDam = (int)Mathf.Ceil(EffVal * (1 + DealDam));

            int dam = (int)Mathf.Ceil(baseDam * (1 - armorVal));

            int RealDealDam = 0;
            if(dam > 0)
            {
                //Shield Effect Section
                if (ShieldValue > 0)
                {
                    int BaseDam = dam;
                    int Checkdam = (int)Mathf.Ceil(BaseDam - ShieldValue);

                    if (Checkdam > 0)
                    {
                        dam = Checkdam;
                        ShieldValue = 0;
                    }
                    else
                    {
                        dam = 0;
                        ShieldValue -= Checkdam;
                    }
                    SetShieldValSys();
                }

                if (EffType == EffRateType.ToPorVal)
                {
                    if (CurrentHealth < MaxHp * EffMul)
                    {
                        dam = (int)Mathf.Ceil(MaxHp - (MaxHp * EffMul));
                    }
                }

                if (dam >= CurrentHealth)
                    RealDealDam = CurrentHealth;
                else RealDealDam = dam;

                if (DailyQuest != null)
                { 
                    if (CharaData != null)
                        DailyQuest.DamageEnemies(RealDealDam, CharaData, MainData);
                }

                CurrentHealth -= dam;
                DamDissTime = 0;

                if (dam > 0)
                    TakeDamageText(HitPos, dam, DamCol, TextScale);

            }

            if (MC != null)
                if (MC == PlayerManager.instance.GetMC())
                    InGameMissionsMan.instance.DealDamage(RealDealDam);


           if (PlayerManager.instance.GetPoolObjectInGameData(MC).PlaAtt != null)
                    PlayerManager.instance.GetPoolObjectInGameData(MC).PlaAtt.AddSpeAttPor(SpeAttPor, this.gameObject);

            healthBar.SetHealth(CurrentHealth);

            if (CurrentHealth > 0)
            {
                //ChangeAnim("Hurt");
                 CallPoolObject(enemyData.ObjData.ObjNameKey + "HitVFX");
                CallPoolObject("SFX", true, HurtSFX);
                DamDiss = true;
                DamDissTime = 0;

                healthBar.ShowHpSlider();
                DialoguesManager.instance.SetDialogue(HurtDialogue);

                PlayerManager.instance.CallPoolObject(enemyData.ObjData.ObjNameKey + "Hurt SFX", transform.position, Quaternion.identity);
                EnePhasesSys();
            }
            else
            {
                EnemyDeadEff(false);
                //This Bool Is For First Time Kill Dia For Phase Enemy Type
                PlayerPrefs.SetInt(MainData.ObjData.ObjNameKey + "EnemyKilled", 1);

                if (!IsMultPhasesEne)
                {
                    FinishingScreenAnimation.instance.EnemyKilled(MainData);

                    EnemyData.EnemyHealthDetails HpData = MainData.EnemyHpDet;

                    //ItemsMan System
                    if (!cantGetRew)
                    {
                        List<LevelCounter.RewData> Rews = new List<LevelCounter.RewData>();
                        if (HpData.KillItems.Length > 0)
                        {
                            for (int i = 0; i < HpData.KillItems.Length; i++)
                            {
                                LevelCounter.RewData Data = HpData.KillItems[i].Item;
                                Data.RewVal = HpData.KillItems[i].BaseItemVal + (EnemyLevel * HpData.KillItems[i].AddVal);
                                Rews.Add(Data);
                            }
                        }
                        LevelCounter.instance.SetRewards(Rews, null, true, FinishingScreenAnimation.RewType.Enemy, true, enemyData);
                    }

                    bool IsBossEne = true;
                    if (enemyType != EnemyType.BossEnemy)
                    {
                        IsBossEne = false;
                        healthBar.CloseHpSlider();
                    }
                    else
                        PauseLvlMan.instance.CloseBossHpBar(this);

                    if (MC != null)
                        if (MC == PlayerManager.instance.GetMC())
                            LvlAudioManagement.instance.FreezeTimeEff(IsBossEne);

                    if (IsDestObjEffData)
                        if (PlayerManager.instance.GetPoolObjectInGameData(MC).PlaAtt != null)
                            PlayerManager.instance.GetPoolObjectInGameData(MC).PlaAtt.InGameEffectCall(KillObjEffData);

                    PlayerManager.instance.EnemyKilled(this.gameObject, MainData, CharaData);
                }
                else
                {
                    if(PhaseNum < phasesData.Length)
                    {
                        if (phasesData[PhaseNum].phaseType != PhaseType.PhasePerDeath)
                            PlayerManager.instance.EnemyKilled(this.gameObject, MainData, CharaData);
                    }
                    else
                    {
                        PlayerManager.instance.EnemyKilled(this.gameObject, MainData, CharaData);

                        if (IsDestObjEffData)
                            if (PlayerManager.instance.GetPoolObjectInGameData(MC).PlaAtt != null)
                                PlayerManager.instance.GetPoolObjectInGameData(MC).PlaAtt.InGameEffectCall(KillObjEffData);

                    }
                }
            }
        }

        if (!EnemyDead && !CantTakedam && IsTakeDamPerRate)
        {
            bool CanDam = false;
            if (IsTakeDamWithPer)
            {
                if (isTakeDamWithPer)
                    CanDam = true;
            }
            else CanDam = true;

            if (CanDam)
            {
                HitRate++;
                if(healthBar != null)
                    healthBar.SetHealth(HitRate);
                if (HitRate < MaxHitRate)
                {
                    ChangeAnim("Hurt");
                    DamDiss = true;
                    DamDissTime = 0;

                    if (healthBar != null)
                        healthBar.ShowHpSlider();
                }
                else
                {
                    EnemyDeadEff(false);
                    if (healthBar != null)
                        healthBar.CloseHpSlider();
                }
            }
        }
    }

    private void TakeDamageText(Vector2 HitPos, int Damage, Color DamCol, float TextScale)
    {
        PlayerManager.instance.CallPoolObject("EffText", HitPos, Quaternion.identity, false, null, false, 
            true, Damage, TextScale, DamCol, false);
        ResetAttSys();
    }

    //========Enemy Phases System========

    public GameObject MainObj;
    private void EnePhasesSys()
    {
        if(phasesData.Length > 0)
        {
            if(PhaseNum < phasesData.Length)
            {
                int MaxHp = maxHealth;
                int Hp = 0;
                gameObject.SetActive(false);

                if (phasesData[PhaseNum].phaseType == PhaseType.PhasePerHpVal)
                {
                    if (IsPhasePerNum)
                    {
                        Hp = (int)Mathf.Floor(phasesData[PhaseNum].HpPor * MaxHp);
                        if (CurrentHealth <= Hp)
                        {
                            SetDialogue(phasesData[PhaseNum].FirstTimeDia, phasesData[PhaseNum].SecTimeDia, phasesData[PhaseNum].enemyData, Hp);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < phasesData.Length; i++)
                        {
                            Hp = (int)Mathf.Floor(phasesData[i].HpPor * MaxHp);
                            if (CurrentHealth <= Hp)
                            {
                                PhaseNum = i;
                                SetDialogue(phasesData[i].FirstTimeDia, phasesData[i].SecTimeDia, phasesData[i].enemyData, CurrentHealth);
                                break;
                            }
                        }
                    }
                }
                else
                {
                    SetDialogue(phasesData[PhaseNum].FirstTimeDia, phasesData[PhaseNum].SecTimeDia, phasesData[PhaseNum].enemyData, Hp);
                }
            }
        }
    }

    private void SetDialogue(DialoguesManager.DialogueInfos FirstTimeDia, DialoguesManager.DialogueInfos SecTimeDia, EnemyData[] Data,
         int HpVal)
    {
        EnemyDead = true;
        bool FirstTimeKill = PlayerPrefs.GetInt(MainData.ObjData.ObjNameKey + "EnemyKilled", 0) == 0 ? false : true;
        DialoguesManager.DialogueInfos DiaInfos = null;
        if (!FirstTimeKill)
            DiaInfos = FirstTimeDia;
        else
            DiaInfos = SecTimeDia;

        if(DiaInfos.Dialogue.Length > 0)
        {
            UnityEvent FinDiaEvent = new UnityEvent();
            FinDiaEvent.AddListener(() => CallPhaseObj(Data, HpVal));
            DialoguesManager.instance.SetDialogue(DiaInfos, null, FinDiaEvent);
        }
        else CallPhaseObj(Data, HpVal);
    }

    private void CallPhaseObj(EnemyData[] data, int Hp)
    {
        foreach(EnemyData Data in data)
        { 
            GameObject Obj = PlayerManager.instance.CallPoolObject(Data.ObjData.ObjNameKey, transform.position, Quaternion.identity);
            EnemyHealth EneHp = PlayerManager.instance.GetPoolObjectInGameData(Obj).EneHp;
            EneHp.SetObjHp(Hp);
            EneHp.SetMainEneData(MainData);
            EneHp.SetMainObj(MainObj);
            EneHp.SetEnemiesPhases(phasesData, PhaseNum + 1, IsPhasePerNum);
        }
        gameObject.SetActive(false);
    }

    public void SetEnemiesPhases(PhasesData[] _phasesData, int phaseNum, bool isPhasePerNum)
    {
        phasesData = _phasesData;
        PhaseNum = phaseNum;
        IsPhasePerNum = isPhasePerNum;
        IsMultPhasesEne = true;
    }

    public void SetMainEneData(EnemyData Data)
    {
        MainData = Data;
    }

    public void SetMainObj(GameObject Object)
    {
        MainObj = Object;
    }

     private void ResetAttSys()
    {
        float Val = (float)Random.Range(0, 1);
        if (enemyData.EnemyHpDet.IsStopAttackWhenIsDamaging)
        {
            if (Val <= enemyData.EnemyHpDet.StopAttRate)
            {
                if(enemyAttack != null)
                    enemyAttack.CancelAttack();
            }
        }
    }

    SpriteRenderer MainMAT;
    // Cache active material to avoid repeated renderer.material access (allocations)
    private Material _activeMaterial;

    // Coroutine helper moved out to avoid nested function allocations
    private System.Collections.IEnumerator WaitAnimEventCoroutine(UnityEvent ev)
    {
        // Cache animator state length once
        float len = 0f;
        if (anim != null)
            len = anim.GetCurrentAnimatorStateInfo(0).length;

        yield return new WaitForSeconds(len);
        ev?.Invoke();
    }

    //For StartDiss Coroutine Bug, Inactive Bug
    float StartDissDel;
    bool StartDissolve;
    private void MatSys()
    {
        if (StartDiss)
        {
            if (!StartDissolve)
            {
                StartDissDel += Time.deltaTime;
                if (StartDissDel > 1)
                {
                    ChangeAnim("Start");
                    StartDissDel = 0;
                }
                StartDissolve = true;
            }

            if (_activeMaterial != DissolveMat)
            {
                MainMAT.material = DissolveMat; // assign once
                _activeMaterial = DissolveMat;
            }

            _rb.bodyType = RigidbodyType2D.Static;
            BoxCol.enabled = false;
            BoxCol.isTrigger = true;

            DissTim += Time.deltaTime / 4;
            DissEffTime += Time.deltaTime / 4; 
            if (_activeMaterial != null)
            {
                _activeMaterial.SetFloat("_FadeAlpha", DissTim);
                _activeMaterial.SetFloat("_Fade", DissTim);
            }

            if (DissTim >= 1f)
            {
                DissTim = 1f;
                DissEffTime = 0;
                BoxCol.isTrigger = false;
                BoxCol.enabled = true;
                if (CircleCol != null)
                    CircleCol.enabled = true;
                _rb.bodyType = RigidbodyType2D.Dynamic;

                if (DissolveMat != null)
                    DissolveMat.SetFloat("_FadeAlpha", DissTim);
                // switch back to original material only if necessary
                if (_activeMaterial != Mat)
                {
                    MainMAT.material = Mat;
                    _activeMaterial = Mat;
                }
                StartDiss = false;
            }
        }

        if (DeadDiss)
        {
            if (_activeMaterial != DissolveMat)
            {
                MainMAT.material = DissolveMat;
                _activeMaterial = DissolveMat;
            }

            _rb.bodyType = RigidbodyType2D.Static;
            BoxCol.enabled = false;
            BoxCol.isTrigger = true;
            if (_activeMaterial != null)
            {
                _activeMaterial.SetFloat("_FadeAlpha", DissTim);
                _activeMaterial.SetFloat("_Fade", DissEffTime);
            }

            DissTim -= Time.deltaTime / 4;
            DissEffTime += Time.deltaTime / 4;
            if (DissTim <= 0f)
            {
                DissTim = 1f;
                if (DissolveMat != null)
                    DissolveMat.SetFloat("_Fade", DissTim);
                DeadDiss = false;
            }
        }

        if (DamDiss)
        {
            if (_activeMaterial != DamMat)
            {
                MainMAT.material = DamMat;
                _activeMaterial = DamMat;
            }
            if (_activeMaterial != null)
                _activeMaterial.SetFloat("_Fade", DamDissTime);

            DamDissTime += Time.deltaTime / 4;
            if (DamDissTime >= 1)
            {
                DamDissTime = 0;
                if (_activeMaterial != Mat)
                {
                    MainMAT.material = Mat;
                    _activeMaterial = Mat;
                }
                DamDiss = false;
            }
        }

        if (IsKnockMATEff)
        {
            if (_activeMaterial != KnockMAT)
            {
                MainMAT.material = KnockMAT;
                _activeMaterial = KnockMAT;
            }
            if (DissolveMat != null)
                DissolveMat.SetFloat("_Fade", KnockDissTime);
            KnockDissTime -= Time.deltaTime / 2;
            if (KnockDissTime <= 0f)
            {
                if (DissolveMat != null)
                    DissolveMat.SetFloat("_Fade", KnockDissTime);
                if (_activeMaterial != Mat)
                {
                    MainMAT.material = Mat;
                    _activeMaterial = Mat;
                }
                KnockDissTime = 0f;
                IsKnockMATEff = false;
            }
        }
    }

    private void StartDissEff()
    {
        DissTim = 0;
        StartDiss = true;
        StartDissolve = false;
        CallPoolObject(enemyData.ObjData.ObjNameKey + "StartObjVFX");
        CallPoolObject("SFX", true, StartObjSFX);
    }

    private void EnemyDeadEff(bool CantCallDeathAtt)
    {
        IsStartEffMan = false;
        EnemyDead = true;

        if (DropItems.Count > 0)
            for (int i = 0; i < DropItems.Count; i++)
                if (DropItems[i].DropRate >= Random.Range(0, 1))
                    PlayerManager.instance.CallPoolObject(enemyData.ObjData.ObjNameKey + "DrpoItem" + i, transform.position,
                        Quaternion.identity);

        if (IsDeathAction && !CantCallDeathAtt)
            DeathAttData.StartAttacking(enemyData.ObjData.InGameDamVal, EnemyLevel, enemyData.ObjData, this.gameObject, this.gameObject);

        DialoguesManager.instance.SetDialogue(DeadDialogue);

        CallPoolObject(enemyData.ObjData.ObjNameKey + "DieVFX");
        CallPoolObject("SFX", true, DieSFX);

        PlayerManager.instance.EnemyNotOnAtt(this.gameObject);
        DissTim = 0;
        DeadDiss = true;


        void DeadEvent()
        {
                if (IsMultPhasesEne)
                {
                    if(PhaseNum < phasesData.Length)
                    {
                        if (phasesData[PhaseNum].phaseType == PhaseType.PhasePerDeath)
                            EnePhasesSys();
                        else
                        {
                           PlayerManager.instance.DisableObject(MainObj, false);

                        }
                    }
                    else
                    {
                        PlayerManager.instance.DisableObject(MainObj, false);

                    }
                    gameObject.SetActive(false);
                }
     else
     {
            if (TransformedObj != null && IsCanGoToMObj)
            {
                GameObject NewChara = PlayerManager.instance.CallPoolObject(TransformedObj.ObjNameKey, transform.position, Quaternion.identity);

                PlayerManager.instance.GetPoolObjectInGameData(NewChara).EneHp.SetObjHp(DestObjHp);
            }

            if (CanRespawn)
            {
                PlayerManager.instance.RespawnEne(RespawnRate, enemyData.ObjData, transform.position);
            }
            PlayerManager.instance.DisableObject(this.gameObject, false);
      }
        }

        UnityEvent Deadevent = new UnityEvent();
        Deadevent.AddListener(DeadEvent);

        ChangeAnim("Die", Deadevent);
        healthBar.ObjectDest();
    }

    private void DeadEffSys()
    {
        if (EnemyDead)
        {
            IsStartEffMan = false;
            if(enemyDete != null)
                enemyDete.StopDetectSys(true);
            if (enemyFollow != null)
                enemyFollow.PauseFollowing();

            if (BoxCol != null)
            {
                //BoxCol.enabled = false;
               // BoxCol.isTrigger = true;
            }
            if (CircleCol != null)
            {
               // CircleCol.enabled = false;
              //  CircleCol.isTrigger = true;
            }

            _rb.gravityScale = 0;
            _rb.bodyType = RigidbodyType2D.Static;
            if(healthBar != null)
                healthBar.gameObject.SetActive(false);
        }
    }


    private int HealthCalculator()
    {
        int HPAdd = (int)Mathf.Floor((BaseHP + (HpAddVal * EnemyLevel))) + AddMaxHpVal;
        return HPAdd;
    }

    private void LootDrop()
    {
        if(CoinsDropObj.Length > 0)
        {
            CoinsVal = (int)Mathf.Floor(BaseCoinsVal + (CoinsAddMul * (EnemyLevel - 1)));

            int CoinsChance = Random.Range(0, CoinsDropObj.Length);

            for (int i = 0; i < CoinsChance; i++)
            {
                GameObject CoinsObj = Instantiate(CoinsDropObj[i].gameObject, transform.position, Quaternion.identity);
                Vector2 DropDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
                CoinsObj.GetComponent<Rigidbody2D>().AddForce(DropDirection * DropForce, ForceMode2D.Impulse);
                int Val = (int)Random.Range((CoinsVal / CoinsChance) / 2, CoinsVal / CoinsChance);
                CoinsObj.GetComponent<InGameEffObjSys>().SetObjVal(Val);
            }
        }

        if(EffObjs.Length > 0)
        {
            int EffChan = Random.Range(0, EffObjs.Length);
            for (int i = 0; i < EffChan; i++)
            {
                GameObject CoinsObj = Instantiate(EffObjs[i].gameObject, transform.position, Quaternion.identity);
                Vector2 DropDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
                CoinsObj.GetComponent<Rigidbody2D>().AddForce(DropDirection * DropForce, ForceMode2D.Impulse);
            }
        }
    }

    //=============Transform To Main Obj When Hp Is 0===========

    [Header("Transform Obj Eff")]
    private bool IsCanGoToMObj;
    public int DestObjHp;

    ObjsDataScrObj TransformedObj;
    bool CantGetHp;    //This Bool Check If Tis Chara Is Transformed Chara Att The Current Hp Will Not Be The MaxHp In Start

    public void TransformEff(ObjsDataScrObj MainObj, bool isCanGoToMObj, int ObjHp)
    {
        IsCanGoToMObj = isCanGoToMObj;
        DestObjHp = ObjHp;
        TransformedObj = MainObj;
    }

    public void SetObjHp(int Hp)
    {
        CurrentHealth = Hp;
        CantGetHp = true;
        if (healthBar != null)
            healthBar.SetHealth(CurrentHealth);
    }

    ////---------------AddingLevels-------------------
    ///

    bool cantGetRew;

    public void SetEneLevel(int LevelNum)
    {
       EnemyLevel = LevelNum;
        SetHpData();
    }

    public void ResetWrldLvl()
    {
        SetEneLevel(LevelCounter.instance.SetWrldLvl(enemyData.EnemyHpDet.EnemyBaseLvl, healthBar));
    }

    public void CantGetRew()
    {
        cantGetRew = true;
    }

    private void SetHpData()
    {
        SetScrData();
        if(enemyAttack != null)
            enemyAttack.SetEnemyLvl(EnemyLevel);

        maxHealth = HealthCalculator();

        if (CurrentHealth > 0)
            CurrentHealth = (int)Mathf.Ceil(HealthCalculator() * (CurrentHealth / maxHealth));
        else
        {
            CurrentHealth = maxHealth;
        }

        if (enemyType != EnemyType.BossEnemy)
            healthBar = HpBar;
        if(healthBar != null)
        {
             healthBar.SetLevel(EnemyLevel);
             healthBar.SetMaxHealth(maxHealth, this.gameObject, ObjectType.Enemy);
        }
    }

    public void InitializeHpBar()
    {
        if (enemyType == EnemyType.BossEnemy)
        {
            healthBar = PauseLvlMan.instance.SetBossHpBar(MainData, this);
            healthBar.SetMaxHealth(maxHealth, this.gameObject, ObjectType.Enemy);
            healthBar.SetHealth(CurrentHealth);
            healthBar.SetLevel(EnemyLevel);
        }
        if (enemyAttack != null)
            enemyAttack.SetHpBar(healthBar);
        if (enemyFollow != null)
            enemyFollow.SetHpBar(healthBar);
    }

    public void RemoveHpBar()
    {
        if (enemyType == EnemyType.BossEnemy)
            PauseLvlMan.instance.CloseBossHpBar(this);
    }

    public void SetActiveHpBar(bool IsSetActive)
    {
        if (enemyType == EnemyType.BossEnemy)
        {
            PauseLvlMan.instance.OpenBossHpBar(this, IsSetActive);
        }
        else
            healthBar.gameObject.SetActive(IsSetActive);

    }

    //========================Effect System Manager======

    public List<EffectData> effectData = new List<EffectData>();

    public bool IsStartEffMan;
    private void EffectMan()
    {
        if (effectData.Count > 0)
        {
            foreach (EffectData effData in effectData)
            {
                effData.RateCount += Time.deltaTime;
                float Rate = effData.EffRate - .1f;

                if (effData.RateCount >= Rate)
                {
                    if (effData.effectSystem == EffectSystem.Damage)
                        TakeDamage((int)effData.EffVal, effData.SpeAttVal, this.transform.position, effData.EffCol, effData.PlaAttMC.gameObject, effData.CharaData, 
                          effData.IsTakeDamWithPerEff, effData.EffMul, effData.EffMul, effData.ValType,
                          effData.IsDestObjEff, effData.DestObjEffData);
                    else if (effData.effectSystem == EffectSystem.AddHp)
                        AddHpSys((int)effData.EffVal, this.transform.position, effData.EffCol, effData.EffMul,
                            effData.ValType, (int)effData.EffMul);
                    else if (effData.effectSystem == EffectSystem.FreezeType)
                        FreezeEffSys(effData.EffVal, EffRateType.PerVal, 0);

                    effData.RateCount = 0;
                }
                if (effData.effectSystem == EffectSystem.FreezeType)
                    IsOnFreezeEff = true;
                else if (effData.effectSystem == EffectSystem.FreezeMovType)
                    CallFreezeMov = true;
                else if (effData.effectSystem == EffectSystem.GhostEffType)
                {
                    if (!GhostEff)
                        GhostEffMan();
                    GhostEff = true;

                }
                else if (effData.effectSystem == EffectSystem.CloseGhostEff)
                {
                    if (!IsCloseGhostEff)
                        GhostEffMan();
                    IsCloseGhostEff = true;
                }

                List<string> toClose = new List<string>();
                if (effData.effectType == EffType.EffPerSec)
                {
                    effData.TimeCount += Time.deltaTime;

                    if (effData.TimeCount >= effData.EffTime)
                    {
                       // CloseEffSys(effData.EffectObjKey);
                        CloseEffSys(effData.EffectObjKey);
                        return;
                    }
                }
            }
        }
        GhostEffDelay();
    }
    public void AddEff(EffectData Data)
    {
        EffectSystem effSys = Data.effectSystem;
        bool CantAdd = true;

        if (effSys == EffectSystem.FreezeType || effSys == EffectSystem.FreezeMovType || effSys == EffectSystem.GhostEffType ||
             effSys == EffectSystem.Damage || effSys == EffectSystem.AddHp || effSys == EffectSystem.CloseGhostEff || effSys == EffectSystem.AddExpMul ||
             effSys == EffectSystem.AddDealDamEff || effSys == EffectSystem.AddMaxHp || effSys == EffectSystem.ShieldType || effSys == EffectSystem.ArmorEff)
            CantAdd = false;

        if (!CantAdd)
        {
            if(PlayerManager.instance.AddCloseEffSys(effectData, Data, this.gameObject, healthBar))
            {
                IsStartEffMan = false;
                healthBar.AddEff(Data);
                effectData.Add(Data);
                if (!Data.IsPauseEff)
                    AddCloseEffSys(Data, false);
                IsStartEffMan = true;
            }
         }
    }

    public void AddCloseEffSys(EffectData Data, bool AddXRemEff)
    {
        float EffMul = Data.EffMul;

        if (AddXRemEff)
            EffMul = EffMul * -1;

        EffectSystem effSys = Data.EffSys;

        if (effSys == EffectSystem.ArmorEff)
            ArmorVal += EffMul;
        else if (effSys == EffectSystem.ShieldType)
        {
            ShieldValEff(Data.EffVal, EffMul, Data.ValType, AddXRemEff);
        }
        else if (effSys == EffectSystem.AddMaxHp)
        {
            AddMaxHpEff(Data.EffVal, EffMul, Data.ValType, AddXRemEff);
        }
        else if (effSys == EffectSystem.AddDealDamEff)
        {
            DealDamMul += EffMul;
        }
        else if (effSys == EffectSystem.AddExpMul)
            LevelCounter.instance.AddEff(Data);

        bool AddEff = true;
        if (AddXRemEff)
            AddEff = false;

        if (Data.effectSystem == EffectSystem.FreezeType)
            IsOnFreezeEff = AddEff;
        else if (Data.effectSystem == EffectSystem.FreezeMovType)
            CallFreezeMov = AddEff;
        else if (Data.effectSystem == EffectSystem.GhostEffType)
            GhostEff = AddEff;
        else if (Data.effectSystem == EffectSystem.CloseGhostEff)
            IsCloseGhostEff = AddEff;
        GhostEffMan();

        Data.IsPauseEff = AddXRemEff;
    }

    public void CloseEffSys(string ObjKey)
    {
        for (int i = 0; i < effectData.Count; i++)
            if (effectData[i].EffectObjKey == ObjKey)
            {
                IsStartEffMan = false;
                CloseEffMul(effectData[i]);
                healthBar.CloseEff(ObjKey);
                effectData.Remove(effectData[i]);
                if(effectData.Count > 0) IsStartEffMan = true;
            }
    }

    public void CloseEff(GameObject CloseEffKey)
    {
        if(effectData.Count > 0)
        {
            for (int i = 0; i < effectData.Count; i++)
            {
                if (effectData[i].CloseEffObj == CloseEffKey)
                {
                    healthBar.RemoveEff(CloseEffKey);
                    CloseEffMul(effectData[i]);
                    effectData.Remove(effectData[i]);
                }
            }
        }
    }

    private void CloseEffMul(EffectData Data)
    {
        PlayerManager.instance.CloseEffMul(effectData, Data, this.gameObject);
    }

    //------------------------Adding Hp Sys Section-----------------------------------


    private void AddHpSys(int AddHp, Vector2 HitPos, Color TextCol, float HpMulVal, EffRateType EffType, float TextScale)
    {
        int EffVal = 0;
        int MaxHp = maxHealth;
        bool CantAddEff = false;

        if (EffType == EffRateType.PerVal)
            EffVal = (int)Mathf.Floor(AddHp * HpMulVal);
        else if (EffType == EffRateType.PerPor)
        {
            int EffValCheck = (int)Mathf.Floor(MaxHp * HpMulVal);
            if (EffValCheck >= AddHp)
                EffVal = AddHp;
            else
                EffVal = EffValCheck;
        }
        else if (EffType == EffRateType.ToPorVal)
        {
            if (CurrentHealth < MaxHp * HpMulVal)
                EffVal = (int)Mathf.Ceil(MaxHp - (MaxHp * HpMulVal));
            else
                CantAddEff = true;
        }

        if (!EnemyDead && !CantAddEff)
        {
            if (CurrentHealth < maxHealth)
            {
                PlayerManager.instance.CallPoolObject("EffText", HitPos, Quaternion.identity, false, null, false, true, AddHp, TextScale, TextCol, false);
               
                healthBar.IsAddHpEff();
            }
            CurrentHealth += EffVal;
            if (CurrentHealth >= maxHealth)
                CurrentHealth = maxHealth;
        }
    }

    //------------Add Hp Per Time Section------------------

    public void AddHp(int HpVal, Vector2 HitPos, Color TextCol, float EffMul, EffRateType ValType, float TextScale)
    {
        AddHpSys(HpVal, HitPos, TextCol, EffMul, ValType, TextScale);
    }

    //---------------------Shield Effect System-------------------------

    private void ShieldValEff(float Value, float HpMulVal, EffRateType EffType, bool IsAddXRem)
    {
        float EffVal = 0;
        int CurrHp = CurrentHealth;
        int maxHp = maxHealth;
        float HpMul = CurrHp / maxHp;

        int MaxHp = maxHealth;
        if (EffType == EffRateType.PerVal)
            EffVal = Value * HpMulVal;
        else if (EffType == EffRateType.PerPor)
            EffVal = (int)Mathf.Floor(MaxHp * HpMulVal);

        if (IsAddXRem)
            ShieldMaxVal -= (int)EffVal;
        else
            ShieldMaxVal += (int)EffVal;

        int Maxhp = maxHealth;
        ShieldValue = (int)Mathf.Floor(Maxhp * HpMul);

        SetShieldValSys();
    }

    //================Add Max Hp Effect====================

    private void AddMaxHpEff(float Value, float HpMulVal, EffRateType EffType, bool IsAddXRem)
    {
        float EffVal = 0;
        int CurrHp = CurrentHealth;
        int maxHp = maxHealth;
        float HpMul = CurrHp / maxHp;

        int MaxHp = maxHealth;
        if (EffType == EffRateType.PerVal)
            EffVal = Value * HpMulVal;
        else if (EffType == EffRateType.PerPor)
            EffVal = (int)Mathf.Floor(MaxHp * HpMulVal);

        if (IsAddXRem)
        {
            AddMaxHpVal -= (int)EffVal;
            maxHealth -= (int)EffVal;
        }
        else
        {
            AddMaxHpVal += (int)EffVal;
            maxHealth += (int)EffVal;
        }

        int Maxhp = maxHealth;
        CurrentHealth = (int)Mathf.Floor(Maxhp * HpMul);

        healthBar.SetMaxHealth(maxHealth, this.gameObject, ObjectType.Enemy);
        healthBar.SetHealth(CurrentHealth);
    }

    //----------------------Freezing Eff System--------------------------

    public void FreezeEffSys(float freezeVal, EffRateType EffType, float EffMul)
    {
        float EffVal = 0;
        float FreeVal = FreezeVal;
        bool CantAddEff = false;

        if (EffType == EffRateType.PerVal)
            EffVal = freezeVal;
        else if (EffType == EffRateType.PerPor)
            EffVal = (int)Mathf.Floor(100 * EffMul);
        else if (EffType == EffRateType.ToPorVal)
        {
            if (FreezeVal < FreeVal * EffMul)
                EffVal = FreeVal - (FreeVal * EffMul);
            else
                CantAddEff = true;
        }

        if (!IsFreezing && !CantAddEff)
        {
            FreezeVal += EffVal;
            healthBar.IsAddFreeEff();
            healthBar.CallEffect(EffectSystem.FreezeType);
            FreezeCoolDown = 0;
            CloseFreeze = false;
            if(FreezeVal >= 100)
            {
                IsFreezing = true;
                FreezeVal = 100;
            }
        }
    }

    bool IsOnFreezeEff;  // Bool That Will Stop Freeze Value Decreasing Ovre Time There Is A FreezeEff

    private void FreezeMan()
    {
        if (IsFreezing)
        {
            FreezeTime += Time.deltaTime;
            if (FreezeTime >= 3)
            {
                CallFreezeMov = false;
                FreezeTime = 0;
                FreezeVal = 0;
                IsFreezing = false;
                if(enemyAttack != null) enemyAttack.PauseAtt(false);
                healthBar.CallEffect(EffectSystem.FreezeMovType, false, false);

            }
            else
            {
                if(enemyAttack != null) enemyAttack.PauseAtt(true);
                FreezeVal = 100;
                healthBar.CallEffect(EffectSystem.FreezeMovType, false, true);
                CallFreezeMov = true;
            }
        }
        else
        {
            if (FreezeVal > 0)
            {
                if (FreezeVal >= 100)
                {
                    IsFreezing = true;
                    FreezeTime = 0;
                }
                else
                {
                    if (!IsOnFreezeEff)
                    {
                        if (CloseFreeze)
                            FreezeVal -= Time.deltaTime;
                        else
                        {
                            FreezeCoolDown += Time.deltaTime;
                            if (FreezeCoolDown >= 3)
                            {
                                FreezeCoolDown = 0;
                                CloseFreeze = true;
                            }
                        }
                    }
                    else
                    {
                        FreezeCoolDown = 0;
                        CloseFreeze = false;
                    }
                }
            }
            else
            {
                CloseFreeze = false;
                FreezeVal = 0;
            }
        }

        if (!CallFreezeMov)
        {
            if (FreezeMov)
            {
                _rb.bodyType = RigidbodyType2D.Dynamic;
                if(enemyFollow != null) enemyFollow.ContiFollowing();
                if(enemyAttack != null) enemyAttack.PauseAtt(false);
                FreezeMov = false;
            }
        }
        else
        {
            _rb.bodyType = RigidbodyType2D.Static;
            if(enemyFollow != null) enemyFollow.PauseFollowing();
            if(enemyAttack != null) enemyAttack.PauseAtt(true);
            FreezeMov = true;
        }
        if(healthBar != null)
            healthBar.SetFreezeVal(FreezeVal);
        
    }

    // This Function Is Called If The Enemy Has Been Damaged or is Attacking

    //============Close Ghost Effect Type==============
    bool IsCloseGhostEff, GhostEff;

    private void GhostEffMan()
    {
        List<GameObject> Enemies = PlayerManager.instance.GetEnemiesInGame();

        if (Enemies.Count > 0)
        {
            for (int i = 0; i < Enemies.Count; i++)
            {
                PlayerManager.ObjectData Data = PlayerManager.instance.GetPoolObjectInGameData(Enemies[i]);

                if (Data != null)
                {
                    EnemiesDetection EneDet = Data.EneDet;
                    if (EneDet != null)
                    {
                        if (!IsCloseGhostEff)
                        {
                            if (GhostEff)
                                EneDet.SetGhostTarg(this.gameObject);
                            else
                                EneDet.SetNotGhostTarg(this.gameObject);
                        }
                        else
                            EneDet.SetNotGhostTarg(this.gameObject);
                    }
                }

            }
        }
    }

    public void IsOnGhostMode(bool IsOnGhostMode)
    {
        GhostEff = IsOnGhostMode;
    }

    bool CloseGhostEff;
    float EffDel;

    public void AttCloseGhostMode()
    {
        for (int i = 0; i < effectData.Count; i++)
            if (effectData[i].effectSystem == EffectSystem.GhostEffType && effectData[i].CanCloseGhpstEffInAtt)
                CloseEffSys(effectData[i].EffectObjKey);
    }

    private void GhostEffDelay()
    {
        if (CloseGhostEff)
        {
            EffDel -= Time.deltaTime;
            healthBar.CallEffect(EffectSystem.CloseGhostEff, true);
            if(EffDel <= 0)
            {
                healthBar.CallEffect(EffectSystem.CloseGhostEff, false);
                CloseGhostEff = false;
                EffDel = 0;
            }
        }
    }
}
