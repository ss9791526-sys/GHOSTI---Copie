using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static HealthBar;
using UnityEngine.Events;
using Unity.VisualScripting.FullSerializer;

public class Health : MonoBehaviour
{
    public enum CharaType
    {
        Player,
        Gadget, InGameObj
    }

    [SerializeField] private CharaType charaType;
    [SerializeField] private PlayerData playerData;

    [Header("ForEalse Player Types")]
    [SerializeField] private HealthBar healthBar;

    [Header("Take Dam Effect Tags")]
    [SerializeField] string TakeDamEffTag;

    private CharaInGameData CharaData;
    private Animator anim;

    public bool IsDeath;
    //Not In Room Death System
    private bool NotInRoom;
    private float NotInRoomDelay;


    [Header("Health")]
    public int CurrentHealth;
    public int maxHealth;
    public int CharaLevel;

    [Header("Is Death Attack action Section")]
    [SerializeField] private bool IsDeathAction;
    [SerializeField] private EnemuAttData DeathActions;

    [Space]
    [SerializeField] private bool IsTranDeaEff;
    [SerializeField] private GameObject TransEff;
    [SerializeField] private AudioClip TransfSFX;
   
    [Header("DissolveSection")]
    private Material Mat;
    private Material KnockMat;
    private bool IsDiss;
    private float DissTim = 1f;

    [Header("Object VFX SFX")]
    [SerializeField] ParticleSystem StartObjVFX;
    [SerializeField] ParticleSystem HitVFX, DieVFX;
    [SerializeField] private AudioClip StartObjSFX, HurtSFX, DieSFX;      // Called From Enemy Data


    [Header("KonckBackSection")]
    private float KnockForceX, KnockForceY;
    public float KnockCounter;
    public bool Isnock;
    private Rigidbody2D rb;

    private Movements2D Mov;
    private PlayerAttack PlaAtt;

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
    private float ArmorVal;

    [Header("Ghost Effect Sys")]
    public bool GhostEff;

    //Close Ghost Eff System
    public bool IsCloseGhostEff;

    [Header("Freeze Eff Section")]
    private float FreezeTime;
    private float FreezeVal;
    private bool IsFreezing;

    //FreezeCoolDown Effect
    private float FreezeCoolDown;
    bool CallFreezeMov;    // To Start The Freeze Mov Effect System
    bool FreezeMov;        //  To Make The Object Not Moving or Attacking
    bool CloseFreeze;  //To Reduce Freeze Val CoplDown Sys

    SpriteRenderer MainMat;
    PauseLvlMan PauseMan;
    BoxCollider2D BoxCol;
    // Start is called before the first frame update

    NPCContr NPCObj;

    private void CallPoolObject(string ObjKey, bool IsSFX = false, AudioClip Clip = null)
    {
        PlayerManager.instance.CallPoolObject(ObjKey, transform.position, Quaternion.identity, IsSFX, Clip);
    }

    private void OnEnable()
    {
        if(healthBar != null)
            if (charaType == CharaType.InGameObj)
                if(healthBar != null) SetGadgetLvl(LevelCounter.instance.SetWrldLvl(1, healthBar));

       if(IsInitialize)
       {
           CallPoolObject(playerData.CharaData.ObjNameKey + "StartObjVFX");
           CallPoolObject("SFX", true, StartObjSFX);
       }
    }

    bool IsInitialize;
    public void SetData()
    {
        if (anim == null)
            anim = GetComponent<Animator>();
        if (Mat == null)
            Mat = GetComponent<SpriteRenderer>().material;
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
        if (Mov == null)
            Mov = GetComponent<Movements2D>();
        if (PlaAtt == null)
            PlaAtt = GetComponent<PlayerAttack>();
        if (MainMat == null)
            MainMat = GetComponent<SpriteRenderer>();

        NPCObj = GetComponent<NPCContr>();
        PauseMan = FindObjectOfType<PauseLvlMan>();

        BoxCol = GetComponent<BoxCollider2D>();

        PlayerManager PlayerMan = FindObjectOfType<PlayerManager>();
        if (HitVFX != null)
            PlayerMan.AddPoolObject(playerData.CharaData.ObjNameKey + "HitVFX", HitVFX.gameObject, 5);
        if (DieVFX != null)
            PlayerMan.AddPoolObject(playerData.CharaData.ObjNameKey + "DieVFX", DieVFX.gameObject, 5);
        if (StartObjVFX != null)
            PlayerMan.AddPoolObject(playerData.CharaData.ObjNameKey + "StartObjVFX", StartObjVFX.gameObject, 5);

        if (IsDeathAction)
            DeathActions.Initialize(this.gameObject, playerData.CharaData.ObjNameKey + "DeathAction", playerData.CharaData);
        IsInitialize = true;
    }


    public void SetGadgetLvl(int Lvl)
    {
        if(charaType != CharaType.InGameObj)
            CharaLevel = Lvl;

        SetHpData();
        CurrentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.SetBarObj(this.gameObject);
            healthBar.ShowHpSlider();
            healthBar.SetMaxHealth(maxHealth, this.gameObject, ObjectType.GadgetXNPC);
            healthBar.SetLevel(CharaLevel);
            healthBar.SetHealth(CurrentHealth);
        }
    }

    public void ResetWrldLvl()
    {
        if (charaType == CharaType.InGameObj)
            if (charaType == CharaType.InGameObj)
                SetGadgetLvl(LevelCounter.instance.SetWrldLvl(1, healthBar));
    }

    private void Cantmov(bool cantMove, bool StopGrav)
    {
        if(Mov != null)
            Mov.CantMove(cantMove, StopGrav);
        if(PlaAtt != null)
            PlaAtt.CantAttack(cantMove);
    }

    public void SetHpBar(HealthBar HpBar, int CharaLvl)
    {
        healthBar = HpBar;
        CharaLevel = CharaLvl;
        SetHpData();
        CurrentHealth = maxHealth;

        healthBar.SetMaxHealth(maxHealth, this.gameObject, ObjectType.Player);
        healthBar.SetHealth(CurrentHealth);
        healthBar.SetBarObj(this.gameObject);
        healthBar.SetLevel(CharaLevel);
    }

    private void SetHpData()
    {
        CharaData = playerData.CharaInfo;
        maxHealth = ( ((CharaLevel - 1) * CharaData.AddHpVal) + CharaData.BaseHp ) + AddMaxHpVal;
    }

    private void SetShieldValSys()
    {
        healthBar.SetShieldVal(ShieldValue, ShieldMaxVal);
    }

    public int GetMaxHp()
    {
        return maxHealth;
    }

    public int GetCurrHp()
    {
        return CurrentHealth;
    }

    public void StopScrSys(bool PauseBool)     //  Called When The Player Is On Dialogue Mode
    {
        if (PauseBool)
        {
            this.enabled = false;
            BoxCol.isTrigger = true;
        }
        else
        {
            this.enabled = true;
            BoxCol.isTrigger = false;
        }
    }

    public void InDiaStopHealth()
    {
        if (effectData.Count > 0)
            for (int i = 0; i < effectData.Count; i++)
                CloseEffSys(effectData[i].EffectObjKey);

        GhostEff = false;
    }


    string CurrName;
    private void ChangeAnim(string AnimName, UnityEvent Waitevent)
    {
        IEnumerator WaitEvent()
        {
            yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
            if(Waitevent != null)
            Waitevent.Invoke();
            if(Mov != null) Mov.IsCantAnim(false);
        }

        if(Mov != null) Mov.IsCantAnim(true);
        bool CanAnim = false;
        if (CurrName != AnimName)
            CanAnim = true;

        if (CanAnim)
        {

                int hash = Animator.StringToHash(AnimName);
                if (anim.HasState(0, hash))
                {
                   anim.CrossFade(AnimName, 0.2f);
                   CurrName = AnimName;
                    StartCoroutine(WaitEvent());
                }
                else
                    if(Waitevent != null) Waitevent.Invoke();
        }

    }

    private void Update()
    {
        KnockSysContr();
        EffectMan();

        FreezeMan();

        // If The Obj Is Not Been in Room
        if (NotInRoom)
        {
            float Delay = 5;
            NotInRoomDelay += Time.deltaTime;
            if (NotInRoomDelay > Delay)
            {
                PlayerManager.instance.CheckPointsDam(this.gameObject);
                NotInRoom = false;
                NotInRoomDelay = 0;
            }
        }
        else
            NotInRoomDelay = 0;
    }

    private void FixedUpdate()
    {
        if (IsKnockEff)
        {
            if (KnockCounter > 0)
            {
                rb.linearVelocity = new Vector2(KnockForceX, KnockForceY);

                KnockCounter -= Time.deltaTime;
                Cantmov(true, true);
            }
            else if (KnockCounter <= 0)
            {
                Cantmov(false, false);
                IsKnockEff = false;
            }
        }
    }

    public void TakeDamage(int damage, Vector2 HitPos, Color DamCol, float TextScale, float EffMul, EffRateType EffType)
    {
        int EffVal = 0;
        int MaxHp = maxHealth;

        if(PlaAtt != null)
            PlaAtt.InGameEffectCall(TakeDamEffTag);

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
        
        float armorVal = ArmorVal;
        float DealDam = DealDamMul;
        int baseDam = (int)Mathf.Ceil(EffVal * (1 + DealDam));

        int dam = (int)Mathf.Ceil(baseDam * (1 - armorVal));


        if (dam > 0)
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
            CurrentHealth -= dam;

            TakeDamageText(HitPos, dam, DamCol, TextScale);
        }


        if (CurrentHealth > 0)
        {
            if (charaType == CharaType.Player)
            {
                float SlowHpEffPor = Mathf.Floor(maxHealth / 4);
                if (CurrentHealth <= SlowHpEffPor)
                {
                    PauseMan.IsLowHp(true, CurrentHealth / maxHealth);
                }
                PauseLvlMan.instance.IsGetDam();
            }


            DialoguesManager.instance.CharaSpeech(playerData, DialoguesManager.SpeechType.Hurt, NPCObj);

            //ChangeAnim("hurt", null);
            
            CallPoolObject(playerData.CharaData.ObjNameKey + "HitVFX");
            CallPoolObject("SFX", true, HurtSFX);
        }
        else
        {
            CurrentHealth = 0;

            IsDeath = true;
            //Player

            if(PlaAtt != null) PlaAtt.CantAttack(true);
            this.StopScrSys(true);
            Cantmov(true, true);
            this.StopScrSys(true);
            AnotherChancePanelAnim.instance.MCDeathCheck(this.gameObject);
        }
        healthBar.SetHealth(CurrentHealth);
    }

    private void TakeDamageText(Vector2 HitPos, int Damage, Color DamCol, float TextScale)
    {
        PlayerManager.instance.CallPoolObject("EffText", HitPos, Quaternion.identity, false, null, false, true, Damage, TextScale, DamCol,
            false);

        ShakeEff();
    }

    private void ShakeEff()
    {
        if (charaType == CharaType.Player)
        {
            LvlCamManager.ShakeData shake = new LvlCamManager.ShakeData();
            shake.CanShake = true;
            shake.ShakeVal = .5f;
            LvlCamManager.instance.ShakeCamEffect(shake, this.transform);
        }
    }

    public void FinishLvl()
    {
        DialoguesManager.instance.CharaSpeech(playerData, DialoguesManager.SpeechType.FinishLvl, NPCObj);
    }

    bool IsFaceEne;
    public void IsFacingEnemy(bool isFaceEne)
    {
        if (isFaceEne)
            if (!IsFaceEne)
                DialoguesManager.instance.CharaSpeech(playerData, DialoguesManager.SpeechType.FaceEnemy,NPCObj);

        IsFaceEne = isFaceEne;
       // if (GadgData != null)
           // GadgData.IsAttacking(isFaceEne);
    }

    public void DestroyObj(bool CantCallDeathAtt = false)
    {
        Cantmov(true, true);
        this.StopScrSys(true);
        healthBar.ObjectDest();

        UnityEvent Event = new UnityEvent();
        Event.AddListener(() => DestEvent());
        ChangeAnim("die", Event);

        CallPoolObject(playerData.CharaData.ObjNameKey + "DieVFX");
        CallPoolObject("SFX", true, DieSFX);

        if (IsDeathAction && !CantCallDeathAtt)
            PlaAtt.CallAttack(DeathActions);

        DialoguesManager.instance.CharaSpeech(playerData, DialoguesManager.SpeechType.Die, NPCObj);
    }

    private void DestEvent()
    {
        // If The Game Started The Chara Can Transform With 100%, But When The Transform Att Action Called 
        // The Transformation Will be For The Last Hp Val Not 100%

        if (TransformedObj != null && IsCanGoToMObj)
        {
            if (PlayerManager.instance.GetMC() == this.gameObject)
            {
                GameObject Obj = PlayerManager.instance.SetMainObj(TransformedObj, transform);
                PlayerManager.instance.GetPoolObjectInGameData(Obj).Hp.SetObjHp(DestObjHp);
            }
        }

        PlayerManager.instance.DisableObject(this.gameObject, false);
    }

    public void KnockMATEff(Material KnockMAT)
    {
        KnockMat = KnockMAT;
        DissTim = 1;
        IsDiss = true;
    }

    bool IsKnockEff;
    public void KnockEffect(EnemyData.KnockingDet KnockData, Transform EffObj)
    {
        float KnockTime = KnockData.KnockDur;

        float KnockForX = KnockData.KnockForces.x;
        float KnockForY = KnockData.KnockForces.y;
        KnockCounter = KnockTime;
        IsKnockEff = true;

        if (EffObj.position.x > transform.position.x)
            KnockForceX = -KnockForX;
        else
            KnockForceX = KnockForX;

        KnockForceY = KnockForY;
    }

    private void KnockSysContr()
    {
        if(KnockMat != null)
        {
            if (IsDiss)
            {
                MainMat.material = KnockMat;
                MainMat.material.SetFloat("_Fade", DissTim);
                DissTim -= Time.deltaTime / 2;
                if (DissTim <= 0)
                {
                    DissTim = 0;
                    IsDiss = false;

                    KnockMat.SetFloat("_Fade", DissTim);

                }
            }
            else if (!IsDiss)
            {
                DissTim = 1f;
                MainMat.material.SetFloat("_Fade", DissTim);
                KnockMat = null;
                MainMat.material = Mat;
            }
        }
      
    }

    //=============Transform To Main Obj When Hp Is 0===========

    [Header("Transform Obj Eff")]
    private bool IsCanGoToMObj;
    public int DestObjHp;

    PlayerData TransformedObj;
    bool CanGetHp;    //This Bool Check If Tis Chara Is Transformed Chara Att The Current Hp Will Not Be The MaxHp In Start

    public void TransformEff(PlayerData MainObj, bool isCanGoToMObj, int ObjHp)
    {
        IsCanGoToMObj = isCanGoToMObj;
        DestObjHp = ObjHp;
        TransformedObj = MainObj;
        PlayerManager.instance.SetMainObj(MainObj, transform);
    }

    public void SetObjHp(int Hp)
    {
        CurrentHealth = Hp;
        if (healthBar != null)
            healthBar.SetHealth(CurrentHealth);
    }
    //===================Effect System =========================

    public List<EffectData> effectData = new List<EffectData>();

    private void EffectMan()
    {
        if (effectData.Count > 0)
        {
            foreach (EffectData effData in effectData)
            {
                effData.RateCount += Time.deltaTime;

                if (effData.RateCount >= effData.EffRate)
                {
                    if (!effData.IsPauseEff)
                    {
                        if (effData.effectSystem == EffectSystem.Damage)
                        {
                            TakeDamage((int)effData.EffVal, transform.position, effData.EffCol, effData.EffMul, effData.EffMul,
                                effData.ValType);
                        }
                        else if (effData.effectSystem == EffectSystem.AddHp)
                            AddHpSys((int)effData.EffVal, this.transform.position, effData.EffCol, effData.EffMul,
                                effData.ValType, (int)effData.EffMul);
                        else if (effData.effectSystem == EffectSystem.FreezeType)
                            FreezeEffSys(effData.EffVal, EffRateType.PerVal, 0);
                    }
                    effData.RateCount = 0;
                }
                if (!effData.IsPauseEff)
                {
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
                }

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

        if (effSys == EffectSystem.FreezeType || effSys == EffectSystem.FreezeMovType || effSys == EffectSystem.GhostEffType ||
             effSys == EffectSystem.Damage || effSys == EffectSystem.AddHp || effSys == EffectSystem.CloseGhostEff || effSys == EffectSystem.AddExpMul ||
             effSys == EffectSystem.AddDealDamEff || effSys == EffectSystem.AddMaxHp || effSys == EffectSystem.ShieldType || effSys == EffectSystem.ArmorEff)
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
                    healthBar.RemoveEff(CloseEffKey);
                    CloseEffMul(effectData[i]);
                }
            }
        }
    }

    private void CloseEffMul(EffectData Data)
    {
        effectData.Remove(Data);
        PlayerManager.instance.CloseEffMul(effectData, Data, this.gameObject);
    }

    //-----------------Add Hp Section-----------------------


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

        if (!CantAddEff)
        {
            if (IsDeath)
            {
                Cantmov(false, false);
                PlaAtt.CantAttack(false);
                this.StopScrSys(false);

                DialoguesManager.instance.CharaSpeech(playerData, DialoguesManager.SpeechType.BackToLife, NPCObj);
                IsDeath = false;
            }

            if (CurrentHealth < maxHealth)
            {
                PlayerManager.instance.CallPoolObject("EffText", HitPos, Quaternion.identity, false, null, false, true, EffVal, TextScale, 
                    TextCol, false);
            }

            CurrentHealth += EffVal;
            healthBar.IsAddHpEff();

            if (CurrentHealth >= maxHealth)
            {
                CurrentHealth = maxHealth;
            }

            if (charaType == CharaType.Player)
            {
                float SlowHpEffPor = Mathf.Floor(maxHealth / 4);
                if (CurrentHealth > SlowHpEffPor)
                {
                    PauseMan.IsLowHp(false, CurrentHealth / maxHealth);
                }
            }

            if (healthBar != null)
                healthBar.SetHealth(CurrentHealth);
        }
    }


    public void AddHpNor(int AddHp, float TextScale, Vector2 HitPos,Color TextCol, float HpMulVal, EffRateType EffType)
    {
        AddHpSys(AddHp, HitPos, TextCol, HpMulVal, EffType, TextScale);
    }

    public void AddFullHp()
    {
        CurrentHealth = maxHealth;
        healthBar.IsAddHpEff();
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
            if (FreezeVal >= 100)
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
                healthBar.CallEffect(EffectSystem.FreezeMovType, false, false);

            }
            else
            {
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
                rb.bodyType = RigidbodyType2D.Dynamic;
                Cantmov(false, false);
                PlaAtt.PauseAtt(false);
                FreezeMov = false;
            }
        }
        else
        {
            rb.bodyType = RigidbodyType2D.Static;
            Cantmov(true, true);
            PlaAtt.PauseAtt(true);
            FreezeMov = true;
        }
        healthBar.SetFreezeVal(FreezeVal);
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

        healthBar.SetMaxHealth(maxHealth, this.gameObject, ObjectType.Player);
        healthBar.SetHealth(CurrentHealth);
    }

    //============Close Ghost Effect Type==============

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
                    if(EneDet != null)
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

    public void AttCloseGhostMode()
    {
        for (int i = 0; i < effectData.Count; i++)
            if (effectData[i].effectSystem == EffectSystem.GhostEffType && effectData[i].CanCloseGhpstEffInAtt)
                CloseEffSys(effectData[i].EffectObjKey);
    }
}
