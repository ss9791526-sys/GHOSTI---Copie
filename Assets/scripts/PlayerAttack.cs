using System.Collections.Generic;
using UnityEngine;
using static HealthBar;
using static PlayerManager;
using static EnemuAttData;
using static Health;
using Unity.VisualScripting;

public class PlayerAttack : MonoBehaviour
{
    private float SpeAttAddVal;
    private int PlayerLevel = 1;

    private Movements2D Mov;
    private Health Hp;

    [SerializeField] private Health.CharaType Charatype;
    [SerializeField] private PlayerData playerData;

    [Header("For Player Else Types")]
    [SerializeField] private HealthBar healthBar;

    public enum ObjType
    {
        Player, Gadg, InGameObjBaseLvl
    }

    private CharaInGameData CharaData;
    private AttJoyStickSys AttJoyStick;

    [Header("Normal Attack Section")]
    [SerializeField] private EnemuAttData attackDet;
    EnemuAttData BaseNorAtt;

    [Header("SpecialAttack Section")]
    [SerializeField] private EnemuAttData SpecialDet;
    private EnemuAttData BaseSpeAttData;
    public float SpeAttPor, MaxSpeAttPor = 100;

    [Header("InGame SpeEffect")]
    [SerializeField] List<InGameEffData> inGameCharaEffData = new List<InGameEffData>();

    [Header("InGame MyhticEffect")]
    [SerializeField] List<InGameEffData> inGameMythicEffData = new List<InGameEffData>();

    [Header("InLvl Effect")]
    [SerializeField] List<InGameEffData> inGameLvlEffData = new List<InGameEffData>();

    [Header("Start Lvl Effect")]
    [SerializeField] List<InGameEffData> inGameStartLvlEffData = new List<InGameEffData>();

    [Header("InGame Buffers")]
    List<InGameEffData> inGameUpgEffData = new List<InGameEffData>();

    [Header("Effects Man")]
    [SerializeField] List<InGameEffData> inGameEffData = new List<InGameEffData>();


    [Header("For Instantiating Objs")]
    private PlayerAttack MCPlaAtt;
    private PlayerData MainObjData;

    private int Damage, NorDam, SpeDam;
    float AttAddSpeAttVal, SpeAttAddSpeAttVal;


    [Header("Player Data")]
    public int MaxAmmos;
    public int currentAmmo;
    public float reloadTime, RealTimeCount;
    public float AutoAttTime;

    [Header("Boosting Section")]
    [Header("BoostSec")]
    private int BaseDam, BaseSpeDam;
    private float BoostAttVal;

    float AddProjSpeed, AddAttSpeed, AddProjectCount, AddAttXProjeDur, AddRechargeTime, AddAttXProjRangeEff, AddSpeAttVal;

    [Header("Can Do SpeAtt Sec")]
    bool CanDoSpeAtt;

    PauseLvlMan PauseMan;
    NPCContr ObjNPC;
    Rigidbody2D rb;

    private ObjectData GetData(GameObject Object)
    {
        return PlayerMan.GetPoolObjectInGameData(Object);
    }
    PlayerManager PlayerMan;
    public void SetObjData()
    {
        PauseMan = FindObjectOfType<PauseLvlMan>();
        PlayerMan = FindObjectOfType<PlayerManager>();

        ObjNPC = GetComponent<NPCContr>();
        rb = GetComponent<Rigidbody2D>();

        CharaData = playerData.CharaInfo;

        if (Mov == null)
            Mov = GetComponent<Movements2D>();
        if (Hp == null)
            Hp = GetComponent<Health>();
        if (Charatype == CharaType.Player)
        {
            MCPlaAtt = this;
            SetPlayerData();
            AttJoyStick = GetComponent<AttJoyStickSys>();
            if(AttJoyStick != null)
                AttJoyStick.Initialize();
        }

        if(SpecialDet != null)
            SpecialDet.Initialize(this.gameObject, playerData.CharaData.ObjNameKey, playerData.CharaData);
        if(attackDet != null)
            attackDet.Initialize(this.gameObject, playerData.CharaData.ObjNameKey, playerData.CharaData);

        if (BaseNorAtt == null)
            BaseNorAtt = attackDet;
        if (BaseSpeAttData == null)
            BaseSpeAttData = SpecialDet;
        SetAttData(BaseNorAtt, BaseSpeAttData);

        IsPlayerInitialize = true;

        MCPlaAtt = this;
        MainObjData = playerData;
        InGameEffStartEff(inGameCharaEffData);
        InGameEffStartEff(inGameMythicEffData);
        InGameEffStartEff(inGameLvlEffData);
        InGameEffStartEff(inGameStartLvlEffData);
    }

    public EnemuAttData GetAttData(EnemuAttData.AttackSys AttData)
    {
        EnemuAttData Data = null;

        if (AttData == EnemuAttData.AttackSys.NormalAttack)
            Data = attackDet;
        else if (AttData == EnemuAttData.AttackSys.SpecialAttack)
            Data = SpecialDet;

        return Data;
    }

    public void CanAttSearch(bool CanSearch)
    {
        attackDet.IsCanAttSearch(CanSearch);
    }

    public void InitializeSrc(HealthBar Healthbar, PlayerData mainObjData, int CharaLvl, List<InGameEffData> InGameUpgEff)
    {
        if (Charatype == CharaType.Player)
        {
            MainObjData = mainObjData;

            CharaData = playerData.CharaInfo;

            PlayerLevel = CharaLvl;

            MCPlaAtt = this;
            SetPlayerData();

            healthBar = Healthbar;
            healthBar.SetMaxAmmo(MaxAmmos, reloadTime, CharaData);
            healthBar.SetAmmo(MaxAmmos);

            inGameUpgEffData = InGameUpgEff;
            var SafeList = new List<InGameEffData>(inGameUpgEffData);
            foreach (InGameEffData Data in SafeList)
            {
                inGameEffData.Add(Data);
            }
        }
    }

    bool IsPlayerInitialize;
    private void OnEnable()
    {
        if(attackDet != null) attackDet.gameObject.SetActive(true);
        if(SpecialDet != null)
            SpecialDet.gameObject.SetActive(true);

        if(IsPlayerInitialize)
        {
            if (effectData.Count > 0)
                for (int i = 0; i < effectData.Count; i++)
                    CloseEffSys(effectData[i].EffectObjKey);

            for (int i = 0; i < inGameEffData.Count; i++)
                CloseDataEff(inGameEffData[i]);
            for (int Num = 0; Num < inGameCharaEffData.Count; Num++)
                CloseDataEff(inGameCharaEffData[Num]);
            inGameEffData.Clear();

            SetAttData(BaseNorAtt, BaseSpeAttData);
        }

        if (inGameStartLvlEffData.Count > 0)
            foreach (InGameEffData Data in inGameStartLvlEffData)
                InGameEffectCall(Data.EffectNameKey);
    }

    private void OnDisable()
    {
        CloseAttDatas(inGameCharaEffData);
        CloseAttDatas(inGameMythicEffData);
        CloseAttDatas(inGameLvlEffData);
        CloseAttDatas(inGameUpgEffData);
        CloseAttDatas(inGameStartLvlEffData);

        if(attackDet != null) attackDet.CloseAttData();
        if(SpecialDet != null) SpecialDet.CloseAttData();

        if(attackDet != null) attackDet.gameObject.SetActive(false);
        if(SpecialDet != null) SpecialDet.gameObject.SetActive(false);

        if (IsPlayerInitialize)
        {
            if (effectData.Count > 0)
                foreach (EffectData data in effectData)
                {
                    healthBar.RemoveEff(data.CloseEffObj);
                    CloseEffMul(data);
                }
            effectData.Clear();

            for (int i = 0; i < inGameEffData.Count; i++)
                CloseDataEff(inGameEffData[i]);
            for (int Num = 0; Num < inGameCharaEffData.Count; Num++)
                CloseDataEff(inGameCharaEffData[Num]);

            inGameEffData.Clear();

            SetAttData(BaseNorAtt, BaseSpeAttData);
        }

        if(PlayerMan != null)
        {
            PlayerMan.CloseAttData(attackDet);
            PlayerMan.CloseAttData(SpecialDet);
        }
    }

    private void SetAttData(EnemuAttData attData, EnemuAttData SpeAttData)
    {
        if(attData != null)
            attackDet = attData;
        if (SpeAttData != null)
            SpecialDet = SpeAttData;
        IsAttData();
    }

     void CloseAttDatas(List<InGameEffData> DataList)
    {
      if(DataList.Count > 0)
      {
         for(int i = 0; i < DataList.Count; i++)
         {
            if(DataList[i].IsChangeAttData) if(DataList[i].NorAttData != null) DataList[i].NorAttData.CloseAttData();
            if(DataList[i].IsChangeAttData) if(DataList[i].SpeAttData != null) DataList[i].SpeAttData.CloseAttData();
            if(DataList[i].IsCallAttack) if(DataList[i].CallAttData != null) DataList[i].CallAttData.CloseAttData();
         }
       }
     }

    //=======================AutoAttack Section===================

    public bool IsNorAutoAtt, IsSpeAttAutoAtt;
    public bool CantAutoAtt; // Called If The The Player Is Spe Att Aiming

    public void IsAutoAttSys(bool IsAutoAtt)
    {
        IsNorAutoAtt = IsAutoAtt;
        PauseMan.SetAutoAttBool(IsAutoAtt);
        AutoAttTime = 0;
    }

    public void CantAutoAttSys(bool CantAtt)
    {
        CantAutoAtt = CantAtt;
    }

    //=====Ragion Done==============

    public void SetLvl(int Level, PlayerAttack mainPlayer, PlayerData playerData)       // Only For Gadget Chara Type
    {
        MainObjData = playerData;
        if (Charatype != CharaType.InGameObj)
            PlayerLevel = Level;
        else PlayerLevel = 1;

        MCPlaAtt = mainPlayer;

        SetPlayerData();
    }

    void Update()
    {
        EffectMan();
        if (Charatype == CharaType.Player)
        {
            Reloading();
            if (CanDoSpeAtt)
            {
                PauseLvlMan.instance.IsSpeEff(true);
            }
            else
            {
                if (SpeAttPor < MaxSpeAttPor)
                    PauseLvlMan.instance.IsSpeEff(false);
                if (SpeAttPor >= MaxSpeAttPor)
                {
                    PauseLvlMan.instance.IsSpeEff(true);
                }
            }
        }

        if(inGameEffData.Count > 0)
            InGameEffMan();

        if (IsAttacking)
        {
            AttJoyStick.AttDurCantAtt(true);
            AttJoyStick.CantAtt(true);
        }
    }

    public void CallAttack(EnemuAttData AttData)
    {
        float SpeVal = CharaData.attackInfodet.OnHitdet.AddSpeAttPor;
        SpeAttAddVal = SpeVal * (1 + AddSpeAttVal);
        AttData.StartAttacking(Damage, PlayerLevel, playerData.CharaData, this.gameObject, this.gameObject, playerData, MainObjData, this, MCPlaAtt,
            SpeAttAddVal, true);
        Hp.AttCloseGhostMode();
        if(Mov != null)
            Mov.CloseIdle(true);
    }

    public void CantAttack(bool CantAttBool)
    {
        if(AttJoyStick != null)
            AttJoyStick.CantAtt(CantAttBool);
    }
    
    public void PauseAtt(bool IsPause)
    {
        if (Charatype == CharaType.Player)
        {
            CantAttack(IsPause);
            if (AttJoyStick != null)
                AttJoyStick.CantAtt(IsPause);
        }
        else
        {
            attackDet.PauseAtt(IsPause);
            if (SpecialDet != null) SpecialDet.PauseAtt(IsPause);
        }
    }

    public void InDiaPauseSys(bool Cantatt)   // Called If The Player Is On Dialogue Mode
    {
        if(effectData.Count > 0) 
            for (int i = 0; i < effectData.Count; i++)
                CloseEffSys(effectData[i].EffectObjKey);

        if (AttJoyStick != null)
            AttJoyStick.CantAtt(Cantatt);

        //Dashing Sec

        rb.gravityScale = 1;
        rb.linearVelocity = Vector2.zero;
    }

    public void TargetHit(EnemuAttData.AttackSys attackType)                 // Called From Enemy Health Src
    {
        if(MCPlaAtt != this)    // If This is A Gadget Not Player
            MCPlaAtt.TargetHit(attackType);
        else
        {
            if (attackType == AttackSys.SpecialAttack)
                SpecialDet.IsHitTarg();
            else attackDet.IsHitTarg();
        }
    }

    public void AddSpeAttPor(float AddSpeAttPor, GameObject HitObj)
    {
        if (MCPlaAtt != this)
            MCPlaAtt.AddSpeAttPor(AddSpeAttPor, HitObj);
        else
        {
            if (this.gameObject == PlayerManager.instance.GetMC())
                if(HitObj != null)
                    PauseMan.AddFullHpPor(AddSpeAttPor, HitObj);

            if (!CanDoSpeAtt)
            {
                if (SpeAttPor < MaxSpeAttPor)
                {
                    SpeAttPor += AddSpeAttPor;
                }

                if (SpeAttPor >= MaxSpeAttPor)
                {
                    SpeAttPor = MaxSpeAttPor;
                }
            }
            PauseLvlMan.instance.AddSpeAttVal(SpeAttPor);
        }
    }

    public void AddSpeAttEff(float EffMul, EffRateType ValType, float EffVal)
    {
        float Value = 0;
        if (ValType == EffRateType.PerVal)
            Value = EffVal * EffMul;
        else if (ValType == EffRateType.PerPor)
            Value = EffMul * 100;
        else if (ValType == EffRateType.ToPorVal)
        {
            float Por = SpeAttPor;
            float Val = Por / 100;
            if (Val < EffMul)
            {
                float PorVal = SpeAttPor;
                Value = (EffMul * 100) - PorVal;
            }
        }
        if (Value > 0)
            AddSpeAttPor(Value, null);
    }

    private void SetPlayerData()
    {
        int AttDam = playerData.CharaInfo.attackInfodet.OnHitdet.BaseDamVal + (playerData.CharaInfo.attackInfodet.OnHitdet.AddDamVal * PlayerLevel);
        int SpeAttDam = playerData.CharaInfo.SpeAttDet.OnHitdet.BaseDamVal + (playerData.CharaInfo.SpeAttDet.OnHitdet.AddDamVal * PlayerLevel);
        if (Charatype == CharaType.Player)
        {
            reloadTime = CharaData.RechargeTime;
            MaxAmmos = CharaData.AmmoNum;
            currentAmmo = MaxAmmos;
        }
        BaseDam = AttDam;
        BaseSpeDam = SpeAttDam;
    }

    public bool IsSuffAmmo()
    {
        bool IsSuffAmmo = false;
        if (currentAmmo < 1)
            IsSuffAmmo = false;
        else
            IsSuffAmmo = true;

        return IsSuffAmmo;
    }

    private void Reloading()
    {
        float RechTime = (1 - AddRechargeTime);
        RechTime = Mathf.Clamp(RechTime, 0, 1);

        float ReloaTime = reloadTime;
        float Num = ReloaTime * RechTime;

        if (currentAmmo < MaxAmmos)
        {
            RealTimeCount += Time.deltaTime;

            if (RealTimeCount >= Num)
            {
                currentAmmo++;
                RealTimeCount = 0;
            }
        }
        else
            currentAmmo = MaxAmmos;

        if (IsNorAutoAtt)
        {
            if (AutoAttTime < Num)
            {
                AutoAttTime += Time.deltaTime;
            }
            else
            {
                if (!CantAutoAtt)
                {
                    //Not Auto Att If The Player Is SpeAttAiming Or SpecialAttacking
                    AutoAttack(attackDet, true);
                }
                AutoAttTime = Num;
            }
        }
    }

    public void AddAmmo()  //Called For BackTo Pla Bull (RagNag Chara)
    {
        currentAmmo++;
        healthBar.SetAmmo(currentAmmo);
    }

    public void IsInGameCallAttack(EnemuAttData Data)
    {
        float AttVal = BoostAttVal;
        NorDam = (int)Mathf.Ceil(BaseDam * (1 + AttVal));
        SpeDam = (int)Mathf.Ceil(BaseSpeDam * (1 + AttVal));

        float NorAddSpeAttVal = playerData.CharaInfo.attackInfodet.OnHitdet.AddSpeAttPor;
        float SpeAddSpeAttVal = playerData.CharaInfo.SpeAttDet.OnHitdet.AddSpeAttPor;
        float AddPor = AddSpeAttVal;
        AttAddSpeAttVal = NorAddSpeAttVal * (1 + AddPor);
        SpeAttAddSpeAttVal = SpeAddSpeAttVal * (1 + AddPor);

        playerData.CharaData.InGameAttAddSpeAttVal = AttAddSpeAttVal;
        playerData.CharaData.InGameSpeAttAddSpeAttVal = SpeAttAddSpeAttVal;

        playerData.CharaData.InGameDamVal = NorDam;
        playerData.CharaData.InGameSpeAttDamVal = SpeDam;

        playerData.CharaData.AddProjSpeed = AddProjSpeed;
        playerData.CharaData.AddAttSpeed = AddAttSpeed;
        playerData.CharaData.AddProjectCount = AddProjectCount;
        playerData.CharaData.AddAttXProjeDur = AddAttXProjeDur;
        playerData.CharaData.AddRechargeTime = AddRechargeTime;
        playerData.CharaData.AddAttXProjRangeEff = AddAttXProjRangeEff;

        if (Data == attackDet)
            Attack();
        else if (Data == SpecialDet)
            SpecialAttack();
        else
            Data.StartAttacking(Damage, PlayerLevel, playerData.CharaData, this.gameObject, this.gameObject, playerData, MainObjData,
                this, MCPlaAtt, SpeAttAddVal);
    }

    public bool IsAttacking;
    private void Attack()
    {  
        if (Charatype == CharaType.Player && !IsNorAutoAtt)
        {
            if (currentAmmo >= 1)
            {
                IsAttacking = true;
                currentAmmo--;
                healthBar.SetAmmo(currentAmmo);
            }
        }
        else
            IsAttacking = true;

        if (IsAttacking)
        {
            DialoguesManager.instance.CharaSpeech(playerData, DialoguesManager.SpeechType.Attack, ObjNPC);
          
            Mov.CloseIdle(true);
            AutoAttTime = 0;

            Damage = NorDam;

            float SpeVal = CharaData.attackInfodet.OnHitdet.AddSpeAttPor;
            SpeAttAddVal = SpeVal * (1 + AddSpeAttVal);

            Hp.AttCloseGhostMode();
            attackDet.StartAttacking(Damage, PlayerLevel, playerData.CharaData, this.gameObject, this.gameObject, playerData, MainObjData, this, MCPlaAtt,
              SpeAttAddVal, IsAttacking);
            AttCloseInGameEff(EnemuAttData.AttackSys.NormalAttack);
        }
        else
            PauseMan.NotEnoughAmmo();
    }

    private void SpecialAttack()
    {
        DialoguesManager.instance.CharaSpeech(playerData, DialoguesManager.SpeechType.SpeAtt, ObjNPC);

        SpeAttPor = 0;
        PauseLvlMan.instance.IsCallSpeAtt();
        Damage = SpeDam;

        float SpeVal = playerData.CharaInfo.SpeAttDet.OnHitdet.AddSpeAttPor;
        SpeAttAddVal = SpeVal * (1 + AddSpeAttVal);

        Hp.AttCloseGhostMode();
        SpecialDet.StartAttacking(Damage, PlayerLevel, playerData.CharaData, this.gameObject, this.gameObject, playerData, MainObjData,
                this, MCPlaAtt, SpeAttAddVal, true);

        AttCloseInGameEff(AttackSys.SpecialAttack);
        IsAttacking = true;

    }

    public bool AutoAttCalled;
    public void AutoAttack(EnemuAttData AttData, bool IsCheckAmmo)
    {
        bool CanAttack = false;
        if(AttData != null)
        {
            if (AttJoyStick.IsCanAttack())
            {
                if (IsCheckAmmo && currentAmmo < 1)
                {
                    CanAttack = false;
                }
                else CanAttack = true;
            }
            if (CanAttack)
                AttData.AutoAtt(this);
            AutoAttCalled = true;
        }
    }

    EnemuAttData InGameData;
    public void IsAttData()
    {
        PauseMan.SetAttackData(attackDet, SpecialDet, InGameData, this.gameObject);
    }

    public void AttFinished(bool IsFinished)
    {
        if (IsFinished)
        {
            IsAttacking = false;
            if (AttJoyStick != null)
            {
                AttJoyStick.AttDurCantAtt(false);
                AttJoyStick.CantAtt(false);
            }
            if(Mov != null)
            {
                Mov.StopAnimEff(false);
                Mov.CantMove(false);
            }
            CantAutoAttSys(false);

            Mov.CloseIdle(false);
        }
        else
        {
            AttJoyStick.AttDurCantAtt(true);
            AttJoyStick.CantAtt(true);
        }
    }

    //========================Effect System Manager======

   public List<EffectData> effectData = new List<EffectData>();

    private void EffectMan()
    {
        if (effectData.Count > 0)
        {
            foreach (EffectData effData in effectData)
            {
                if (effData.effectType != EffType.Onehit)
                {
                    effData.RateCount += Time.deltaTime;
                    if (effData.RateCount >= effData.EffRate)
                    {
                        if (effData.effectSystem == EffectSystem.ZoneEff)
                        {
                            GameObject ZoneEff = PlayerMan.CallPoolObject(effData.ZoneEffTagKey, transform.position, transform.rotation);
                            GetData(ZoneEff).ZoneAttData.SetValData(playerData.CharaData, PlayerLevel, false, "", null, effData.AttType, playerData, this);
                        }
                        else if (effData.effectSystem == EffectSystem.AddSpeAttPor)
                        {
                            AddSpeAttEff(effData.EffMul, effData.ValType, effData.EffVal);
                        }
                        effData.RateCount = 0;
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

        if (effSys == EffectSystem.AddDam || effSys == EffectSystem.AddProjSpeed || effSys == EffectSystem.AddAttSpeed ||
             effSys == EffectSystem.ReduceAttSpeed || effSys == EffectSystem.AddProjectCount || effSys == EffectSystem.AddAttXProjeDur
            || effSys == EffectSystem.AddRechargeTime || effSys == EffectSystem.AddAttXProjRangeEff || effSys == EffectSystem.CanDoSpeAtt ||
            effSys == EffectSystem.AddSpeAttVal || effSys == EffectSystem.AddSpeAttPor)
            CantAdd = false;

        if (!CantAdd)
        {
            if (PlayerMan.AddCloseEffSys(effectData, Data, this.gameObject, healthBar))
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
        else if (effSys == EffectSystem.AddProjectCount)
        {
            MaxAmmos += (int)EffMul;
            healthBar.SetAmmo(currentAmmo);
            healthBar.SetMaxAmmo(MaxAmmos, reloadTime, CharaData);
        }
        else if (effSys == EffectSystem.AddAttXProjeDur)
            AddAttXProjeDur += EffMul;
        else if (effSys == EffectSystem.AddRechargeTime)
        {
            AddRechargeTime += EffMul;
            float RechTime = (1 - AddRechargeTime);
            RechTime = Mathf.Clamp(RechTime, 0, 1);
            float RechargeTime = RealTimeCount;
            RealTimeCount = RechargeTime * RechTime;
        }
        else if (effSys == EffectSystem.AddAttXProjRangeEff)
            AddAttXProjRangeEff += EffMul;
        else if (effSys == EffectSystem.CanDoSpeAtt)
            CanDoSpeAtt = true;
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
        PlayerMan.CloseEffMul(effectData, Data, this.gameObject);
    }

    //====In Game Effects System=========

    void InGameEffStartEff(List<InGameEffData> InGameEff)
    {
        foreach (InGameEffData Data in InGameEff)
        {
            if (Data.IsChangeAttData)
            {
                if (Data.NorAttData != null)
                    Data.NorAttData.Initialize(this.gameObject, playerData.CharaData.ObjNameKey +  Data.EffectNameKey + "NorAttData",
                        playerData.CharaData);
                if (Data.SpeAttData != null)
                    Data.SpeAttData.Initialize(this.gameObject, playerData.CharaData.ObjNameKey +  Data.EffectNameKey + "SpeAttData",
                        playerData.CharaData);
            }
            if(Data.IsCallAttack)
                if (Data.CallAttData != null)
                    Data.CallAttData.Initialize(this.gameObject, playerData.CharaData.ObjNameKey + Data.EffectNameKey + "CallAttData", 
                        playerData.CharaData);
        }
    }

    public void InGameEffectCall(string EffectData)
    {
        bool CanAdd = true;
        if (inGameEffData.Count > 0)
            foreach (InGameEffData Data in inGameEffData)
                if (Data.EffectNameKey == EffectData)
                {
                    Data.IsCalledEff = false;
                    CanAdd = false;
                    break;
                }

        if (CanAdd)
        {
            InGameEffData AddEff = new InGameEffData();

            if (GetInGameEffData(EffectData) != null)
            {
                AddEff = GetInGameEffData(EffectData).Clone();
                if (AddEff != null)
                {
                    inGameEffData.Add(AddEff);
                }
            }
        }

    }

    private void AttCloseInGameEff(EnemuAttData.AttackSys attType)
    {
        for(int i = 0; i < inGameEffData.Count; i++)
        {
            if (inGameEffData[i].IsAttackEffClose)
                if (inGameEffData[i].CloseAttType == attType)
                {
                    inGameEffData[i].AttRateCount++;
                    if (inGameEffData[i].AttRateCount >= inGameEffData[i].AttRate)
                    {
                        if (inGameEffData[i].IsCDEff)
                        {
                            PauseMan.AttChangedEff(false);
                            PauseMan.StartEffCD();
                        }
                        CloseDataEff(inGameEffData[i]);
                    }
                }
        }
    }

    public InGameEffData GetInGameEffData(string EffectData)
    {
        InGameEffData AddEff = null;

        List<InGameEffData> List = new List<InGameEffData>();
        foreach (InGameEffData Data in inGameCharaEffData)
            List.Add(Data);
        foreach (InGameEffData Data in inGameMythicEffData)
            List.Add(Data);
        foreach (InGameEffData Data in inGameStartLvlEffData)
            List.Add(Data);
        foreach (InGameEffData Data in inGameUpgEffData)
            List.Add(Data);
        foreach (InGameEffData Data in inGameLvlEffData)
            List.Add(Data);

        if (List.Count > 0)
            for (int Eff = 0; Eff < List.Count; Eff++)
                if (List[Eff].EffectNameKey == EffectData)
                {
                    AddEff = List[Eff];
                    break;
                }

        return AddEff;
    }


    void InGameEffMan()
    {
        for (int i =0 ; i < inGameEffData.Count; i++)
        {
            InGameEffData Data = inGameEffData[i];
            bool CallEff = false;
            bool DisableEff = true;

            if (!Data.IsCalledEff)
                CallEff = CanCallEffect(Data.EffectNameKey);
            else
            {
                DisableEff = CanCallEffect(Data.EffectNameKey);
                if (Data.IsEffPerTime)
                {
                    Data.EffCDCount += Time.deltaTime;

                    if (Data.EffCDCount >= Data.EffTime)
                    {
                        DisableEff = false;
                        Data.EffCDCount = 0;
                    }
                }
            }

            if (CallEff)
            {
                CallDataEffect(Data);
            }
            if(!DisableEff)
            {
                CloseDataEff(Data);
            }
        }
    }

    private void CloseDataEff(InGameEffData Data)
    {
        bool CanClose = true;
       // if (!Data.IsOnGrass && !Data.IsHpValCondi && !Data.IsOnMov && !Data.IsEffPerTime) CanClose = false;
       // if(CanClose) if (Data.IsCallAttack) Data.CallAttData.CloseAttData();

        if (Data.IsChangeAttData)
            SetAttData(BaseNorAtt, BaseSpeAttData);

       Data.IsCalledEff =  false;

        if (!Data.IsOnGrass && !Data.IsHpValCondi && !Data.IsOnMov || Data.IsEffPerTime)
            inGameEffData.Remove(Data);
    }

    private void CallDataEffect(InGameEffData Data)
    {
        bool IsCD = true;
        if (Data.IsChangeAttData)
        {
            if (Data.IsCDEff)
            {
                PauseMan.AttChangedEff(true);
                IsCD = false;
            }
            SetAttData(Data.NorAttData, Data.SpeAttData);
        }
        if (Data.IsCallAttack)
        {
            CallAttack(Data.CallAttData);
        }
        if (Data.IsAttackEffClose)
        {
            Data.CallAttData.CloseAttData();
        }
        if (Data.CallEffOnGadg)
        {
            List<GameObject> InGameObjs = new List<GameObject>();
            List<GameObject> NorObj = attackDet.AddBuildObjSys(Data);

            if (NorObj.Count > 0)
                foreach (GameObject Obj in NorObj) InGameObjs.Add(Obj);
            if (SpecialDet != null)
            {
                List<GameObject> SpeObj = SpecialDet.AddBuildObjSys(Data);
                if (SpeObj.Count > 0)
                    foreach (GameObject Obj in SpeObj) InGameObjs.Add(Obj);
            }

            for (int i = 0; i < InGameObjs.Count; i++)
            {
                GetData(InGameObjs[i]).PlaAtt.InGameEffectCall(Data.GadgCallAttData);
            }
        }
        if (Data.CondiEvent != null) Data.CondiEvent.Invoke();
        if (Data.IsJoyStickEff) InGameData = Data.CallAttData;

        if (IsCD && Data.IsCDEff)
            PauseMan.StartEffCD();
        Data.IsCalledEff = true;

        if (!Data.IsCallGadgFirstCondi && !Data.IsOnGrass && !Data.IsHpValCondi && !Data.IsOnMov)
            inGameEffData.Remove(Data);
    }

    public bool CanCallEffect(string EffKey)
    {
        bool CallEff = false;

        List<InGameEffData> List = new List<InGameEffData>();
        foreach (InGameEffData Data in inGameCharaEffData)
            List.Add(Data);
        foreach (InGameEffData Data in inGameMythicEffData)
            List.Add(Data); 
        foreach (InGameEffData Data in inGameLvlEffData)
            List.Add(Data);
        foreach (InGameEffData Data in inGameUpgEffData)
            List.Add(Data);
        foreach (InGameEffData Data in inGameStartLvlEffData)
            List.Add(Data);

        if (List.Count > 0)
            for (int Eff = 0; Eff < List.Count; Eff++)
                if (List[Eff].EffectNameKey == EffKey)
                {
                    InGameEffData Data = List[Eff];
                    Health Hp = GetData(this.gameObject).Hp;
                    if (Data.IsHpValCondi)
                    {
                        float HpVal = Hp.GetCurrHp();
                        float MaxHpVal = Hp.GetMaxHp();

                        if (!Data.IsInfXSupVal)
                        {
                            if (HpVal / MaxHpVal <= Data.HpValCondi)
                            {
                                CallEff = true;
                            }
                        }
                        else
                        {
                            if (HpVal / MaxHpVal >= Data.HpValCondi)
                            {
                                CallEff = true;
                            }
                        }
                    }
                    if (Data.IsOnGrass)
                    {
                        if(IsOnGrass)
                            CallEff = true;
                    }
                    if (Data.IsOnMov)
                        if (Mov.CharaIsMoving())
                            CallEff = true;
                    if (Data.IsCallGadgFirstCondi)
                    {
                        List<GameObject> NorObj = attackDet.AddBuildObjSys(Data);
                        NorObj = attackDet.AddBuildObjSys(Data);

                        List<GameObject> SpeObj = new List<GameObject>();
                        if (SpecialDet != null)
                            SpeObj = SpecialDet.AddBuildObjSys(Data);

                        if (!Data.IsCalledEff)
                        {
                            if (NorObj.Count > 0 || SpeObj.Count > 0)
                                CallEff = true;
                            else
                                CallEff = false;
                        }
                    }
                    else
                    {
                        if (!Data.IsOnGrass && !Data.IsHpValCondi && !Data.IsOnMov)
                            CallEff = true;
                    }

                    break;
                }


        return CallEff;
    }

    public bool IsOnGrass;
    public void OnGrass(bool OnGrass)
    {
        IsOnGrass = OnGrass;
    }

    public bool IsCharaOnGrass()
    {
        return IsOnGrass;
    }
}


