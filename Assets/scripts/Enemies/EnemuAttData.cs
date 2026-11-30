using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static EnemiesDetection;
using static EnemyAttack;
using static PlayerManager;

public class EnemuAttData : MonoBehaviour
{
    //Complexe System
    public enum TargetType
    {
        Player, Enemy, NPCXGadg, NorEff, 
    }

    ObjectData _objData;
    [SerializeField] ObjsDataScrObj ObjData;
    [Header("Complexe System")]
    [SerializeField] private TargetType targetType;
    [SerializeField] AttackDetailsSys NorAttData;

    [Header("Nor Eff")]
    public AttackDetailsSys AttDetail;
    public AttackDetailsSys CallAttData;

    public AttackDetailsSys GetData()
    {
        return AttDetail;
    }

    [Header("For NorEff Type")]

    [Header("For Enemy")]
    [SerializeField] EnemyXNPCAttData EneXNPCAttData;

    [Header("Att Demo System")]
    [SerializeField] AttackDetailsSys DemoAttData;

    [Space]
    [Header("Throwing Bullet JoyStick Section")]
    [SerializeField] private GameObject JoyStickPoint;
    [SerializeField] private float LanchForce;
    [SerializeField] private int NumOfPoints;
    [SerializeField] private float SpaceBetweenPoints;

    [System.Serializable]
    public class AttackDetailsSys
    {
        public string CallAttackNameKey;
        public RangeTypeSys RangeSys;
        [Space]
        public AttackCondiClass AttackCondi;

        [Header("RangeXAutoAtt Sec")]
        public ActionsInRange RangeData;

        [Header("Aim Sec")]
        public float AimRate;
        public string AimAnimTag;
        public AimDetails AimData;

        [Header("Attack Sec")]
        public bool IsDestAttObjects;
        public string AttackAnimTag;
        public bool AttWithNoDur;
        public float AttDur;
        public AttackSys AttSys;

        [Header("Attack Point Sec")]
        public bool IsFixAttackPoint;
        public Transform AttackPoint;
        public bool IsDeathAtt;
        public AttackTypeDet[] attackDet;
        [HideInInspector] public bool AttFinished;
        [HideInInspector] public Vector2 AttPointStartPos;

        [Header("Only Facing Att Type")]
        [Range(0, 1)]
        public float FacingTargRate;
        public AnimParts[] PartsToAnim;

        [Header("OnlyEneTarg Type(DiaSec)")]
        public DialoguesManager.DialogueInfos AttDia, HitTargDia;
    }

    [System.Serializable]
    public class AttackCondiClass
    {
        public bool IsCondiAtt;

        public bool IsHpCondi, IsInfXSupVal;
        [Range(0, 1f)]
        public float HpValCondi;

        [Space]
        public bool IsOnGrass;

        [Space]
        public bool IsOnMov;

        [Space]
        public bool IsAllAttObjsDestroyed;

    }

    [System.Serializable]
    public class EnemyXNPCAttData
    {
        public AttackDetailsSys[] attRangeData;
    }

    public enum JoyStickType
    {
        NormalAttack,
        BigRangeAttack,
        Throwing,
        ImageType,
        ChangeLineSizeType
    }
    [System.Serializable]
    public class DemoClass
    {
        public GameObject WeaponFirePoint;
        public AimType aimType;
        public float AttRange;
        public LayerMask LineDetTargets;
        public AttFaceType faceTargType;

        [Header("For Build Type")]
        public BuildType buildType;
        public Vector2 BuildSize;
    }

    public enum BuildType
    {
        OnGround, OnAir
    }

    public enum AimType
    {
        none,
        GroundAim,
        GroundPosYAim,
        NormalAim,
        FixAim,
        PositiveYAim
    }

    [System.Serializable]
    public class AimDetails
    {
        public DemoClass demoClass;

        public AimDemoData[] DemoData;
    }

    [System.Serializable]
    public class AimDemoData
    {
        public GameObject DemoObj;
        public Vector2 DemoScale;

        [Space]
        public JoyStickType joyStickType;

        [Header("Normal Att Type")]
        public LineRenderer LineDemo;

        [Header("For Image Type")]
        public SpriteRenderer AttDemo;

        [Header("For Change Line Size Type")]
        public LineRenderer ChangeLine;

        [Header("Throw Sys")]
        [HideInInspector] public List<SpriteRenderer> PointsImgs = new List<SpriteRenderer>();
    }

    [System.Serializable]
    public class ActionsInRange
    {
        [Space]
        public AttackCondiClass TargAttackondi;

        [Space]
        public TargetType targetType;
        public float AttackRange;
        public LayerMask TargetLayer, ObstLayers;

        [Header("Cant Att Ran Section")]
        public bool IsCantAttRan;
        public float CantAttRange;
        public bool CanMovBack;
        public EnemyFollow.FollowSys MovBackType;
        public float MovBackRange, MovBackDel;

        [Header("Ground Att Fata")]
        public bool IsGrouAttRange;
        public float UpDownLimVal;
        public bool IsAirFoll, IsJumpSys;
    }

    public enum RangeTypeSys
    {
        none,
        RandomRangeSys,
        OnRangeSys
    }

    public List<GameObject> BigRangeHitObjs = new List<GameObject>();

    [SerializeField] BoxCollider2D BoxCol;

    [Header("Laser Shoot Sys")]
    private LineRenderer LaserLine;
    private GameObject LaserAttackEff, LaserHitEff;
    private float LaserRangeCount;

    [Header("Dashing Attack Section")]
    private DashDetail DashDet;
    public bool Dashing;
    private List<GameObject> DashingObjs = new List<GameObject>();
    private float DashTimeCount;
    private Rigidbody2D rb;
    //Back To DashSys
    private bool GoStartPos;
    public GameObject dashPos;
    private Vector2 StartPos;

    [Header("Physical Damage Section")]
    private List<GameObject> PhyDamTarg = new List<GameObject>();
    private PhyDamDet PhysDet;

    public enum AttackType
    {
        ShootAttack,
        ZoneEffect,
        PhysicalDamage,
        DashingAttack,
        SelfEffectSys,
        BuildingEff,
        LaserAttack,
        TransformAtt,
        TransformToObAtt
    }

    public enum AttackSys
    {
        none,
        NormalAttack,
        SpecialAttack
    }

    public enum AttFaceType
    {
        FacingTar,MoveToTarget, FixFace, BuildType
    }
    public enum AttackMovSys
    {
        NormalAttack,
        CantMoveAtt
    }

    public enum ZoneDamType
    {
        InObjEff,
        OutObjEff
    }

    [System.Serializable]
    public class AttackTypeDet
    {
        public float AttDelay, AttDur;

        public AttackMovSys attackMovSys;

        [Header("For Demos Purposes")]
        public AimDetails DemoData;

        [Header("Slow Motion Section")]
        public LvlAudioManagement.SlowMotData slowMotData;

        public AudioClip AttSFX;
        public AttDataClass[] AttDatas;
    }

    [System.Serializable]
    public class AttDataClass
    {
        public string AttKeyData;

        [Header("Shake Section")]
        public LvlCamManager.ShakeData shakeData;

        public AttackType attackType;
        public Transform AttackPoint;

        public ParticleSystem AttackEff;

        public ParticleSystem HitEff;
        public AudioClip HitSFX;

        [Header("Is Mult Targets Eff")]
        public bool IsMultTargEff;
        public string AttTag;

        [Header("Shoot System")]
        public Projectile bulletPrefab;

        [Header("Zone Attack Sec")]
        public ZoneDamType ZoneDamtype;
        public ZoneEffectsSys ZoneEffects;
        public float ZoneRange;

        [Header("Self Effect Section")]
        public ZoneEffectsSys EffSys;

        [Header("Laser Shoot Sys")]
        public LaserAttData laserAttData;

        [Header("Dashing Attack Section")]
        public DashDetail DashDet;

        [Header("Transform Chara Attack Section")]
        public float TransfTime;

        [Header("Physical Damage")]
        public PhyDamDet PhyDamDetails;

        [Header("Build Section")]
        public ObjsDataScrObj BuildObj;

        [Header("Transform To Obj Att")]
        public TargetType ObjType;

        [Header("ForEnemy Tran Obj")]
        public bool IsCanReturnToThisChara;
        public ObjsDataScrObj TransObj;

        public GameObject CallObject;
    }


    [System.Serializable]
    public class PhyDamDet
    {
        public bool ShowRangeInGame;
        public float PhyDamGloRange;
        public DamType PhyDamType;
        public Vector2 FirstDetRange;
        public float FirstcolliderDistance;
        public ZoneEffectsSys DamDet;
        public LayerMask TargetLayers, ObstLayers;
    }
    public enum DamType
    {
        OneTarget,
        MultipleTarg
    }

    [System.Serializable]
    public class DashDetail
    {
        public BoxCollider2D DashBoxCol;
        public bool IsCantMovInDash;
        public float DashTime;
        public float DashSpeed;
        public DashType dashType;
        public ZoneEffectsSys InterEffDet;
        public LayerMask TargetLayers, ObstLayers;
    }

    [System.Serializable]
    public class LaserAttData
    {
        public LayerMask TargetLayers, ObstLayers;
        public float LaserLength, LaserAddMul;
        public float LaserRange;
        public GameObject HitEff;
        public Material LaserMAT;
        public ZoneEffectsSys EffData;
    }
    [System.Serializable]
    public class MovAttDet
    {
        public DashType Dashtype;
        public MovAttTypeSys DamType;
        public DashType dashType;
        public bool StopGravity;
        public LayerMask TargetLayer, ObstLayer;
        public float DashDur, DashSpeed;
        [Range(0, 1)]
        public float DashAccMul;
        public ZoneEffectsSys EffAtt;
    }

    public enum MovAttTypeSys
    {
        SingleMovingDamAttack,
        MulMovingDamAttack
    }

    public enum DashType
    {
        NormalDash,
        SwitchXJumpDash,
        BackToDash,
        BounceDash
    }

    [System.Serializable]
    public class AttackTypeSys
    {
        public bool IsEffAtt, IsZoneAtt;
        public InGameEffectData EffAtt;
        public ZoneEffectsSys ZoneAtt;
    }

    //========Attack Anim Parts

    [System.Serializable]
    public class AnimParts
    {
        public AnimType animType;
        public GameObject PartToanim;
        public float AnimMaxVal;
        public float AnimDownMaxVal;

        public enum AnimType
        {
            PosXMov,
            PosYMov,
            RotationZMov,
        }
    }

    Animator anim;
    public GameObject ObjectTag, HitMC, EffHoldObj;
    NPCContr ObjNPC;
    int Damage = 0;
    PlayerData playerData = null, MainObjData;
    PlayerAttack MCPlaAtt = null, MainObjPlaAtt;
    float SpeAttAddVal;
    int ObjLevel;
    public bool StartAttack;

    //==============Mult Targets System===================

    public List<MultTargEffData> MultTarEffData = new List<MultTargEffData>();
    [System.Serializable]
    public class MultTargEffData
    {
        public string ObjTag;
        public GameObject Object;
        public List<GameObject> HitTargets = new List<GameObject>();
    }

    public void AddMulTarg(string Tag, GameObject Object)
    {
        MultTargEffData Data = new MultTargEffData();
        Data.ObjTag = Tag;
        Data.Object = Object;
        MultTarEffData.Add(Data);
    }

    public bool CheckIsHitTarg(string Tag, GameObject HitTarg)
    {
        bool IsHit = false;

        foreach (MultTargEffData Eff in MultTarEffData)
            if(Eff.ObjTag == Tag)
            {
                bool IsHitTarg = false;
                if(Eff.HitTargets.Count > 0) 
                    foreach (GameObject Obj in Eff.HitTargets)
                        if (Obj == HitTarg)
                        {
                            IsHitTarg = true;
                            IsHit = true;
                            break;
                        }

                if (!IsHitTarg)
                {
                    Eff.HitTargets.Add(HitTarg);
                    foreach (MultTargEffData SimulareEff in MultTarEffData)
                        if (SimulareEff.ObjTag == Eff.ObjTag)
                            SimulareEff.HitTargets.Add(HitTarg);
                }
                break;
            }

        return IsHit;
    }

    public bool RemoveMultTar(GameObject Object, GameObject HitTarg)
    {
        foreach (MultTargEffData Eff in MultTarEffData)
            if (Eff.Object == Object)
                Eff.HitTargets.Remove(HitTarg);

        bool CanRem = false;
        foreach (MultTargEffData Eff in MultTarEffData)
            if (Eff.HitTargets.Contains(HitTarg))
                return true;

        return CanRem;
    }

    public void RemoveMultTarObj(GameObject Object)
    {
        foreach (MultTargEffData Eff in MultTarEffData)
            if (Eff.Object == Object)
            {
                MultTarEffData.Remove(Eff);
                break;
            }
    }

    private void ChangeAnim(string Animname)
    {
        int hash = Animator.StringToHash(Animname);
        if (anim != null && anim.HasState(0, hash))
            anim.CrossFade(Animname, 0f);
    }

    public void Initialize(GameObject Obj, string Key, ObjsDataScrObj objData)
    {
        ObjectTag = Obj;
        ObjData = objData;

        if (targetType == TargetType.Player || targetType == TargetType.NorEff)
        {
            AttDetail = NorAttData;
            if(AttDetail.IsFixAttackPoint)
                AttDetail.AttPointStartPos = AttDetail.AttackPoint.transform.localPosition;

            for (int i = 0; i < AttDetail.attackDet.Length; i++)
            {
                for (int Num = 0; Num < AttDetail.attackDet[i].AttDatas.Length; Num++)
                    PlayerManager.instance.AttDataSetKey(Key + AttDetail.attackDet[i].AttDatas[Num].attackType.ToString() + AttDetail.AttSys.ToString() + i,
                        AttDetail.attackDet[i]);

                foreach (AimDemoData Aim in AttDetail.attackDet[i].DemoData.DemoData)
                {
                    if (Aim.DemoObj != null)
                        Aim.DemoObj.gameObject.SetActive(false);

                    if(Aim.joyStickType == JoyStickType.Throwing)
                    {
                        for (int Point = 0; Point < NumOfPoints; Point++)
                        {
                            GameObject Object = Instantiate(JoyStickPoint, transform.position, Quaternion.identity);
                            Aim.PointsImgs.Add(Object.GetComponent<SpriteRenderer>());
                            Object.gameObject.SetActive(false);
                            Object.transform.parent = Aim.DemoObj.transform;
                        }
                    }
                }
            }
            foreach (AimDemoData Aim in AttDetail.AimData.DemoData)
            {
                if (Aim.DemoObj != null)
                    Aim.DemoObj.gameObject.SetActive(false);

                if (Aim.joyStickType == JoyStickType.Throwing)
                {
                    for (int Point = 0; Point < NumOfPoints; Point++)
                    {
                        GameObject Object = Instantiate(JoyStickPoint, transform.position, Quaternion.identity);
                        Aim.PointsImgs.Add(Object.GetComponent<SpriteRenderer>());
                        Object.gameObject.SetActive(false);
                        Object.transform.parent = Aim.DemoObj.transform;
                    }
                }
            }
        }
        else
        {
            if (NewTarget == null)
            {
                NewTarget = new GameObject("Cant Att Mov Back Obj Det");
                NewTarget.transform.parent = this.transform;
            }
            if (UpDownDet == null)
            {
                UpDownDet = new GameObject("Up Down Det");
                UpDownDet.transform.parent = this.transform;
            }

            foreach (AttackDetailsSys Data in EneXNPCAttData.attRangeData)
                foreach (AimDemoData Aim in Data.AimData.DemoData)
                    if (Aim.DemoObj != null)
                        Aim.DemoObj.gameObject.SetActive(false);

            for (int Ene = 0; Ene < EneXNPCAttData.attRangeData.Length; Ene++)
            {
                if (EneXNPCAttData.attRangeData[Ene].IsFixAttackPoint)
                    EneXNPCAttData.attRangeData[Ene].AttPointStartPos = EneXNPCAttData.attRangeData[Ene].AttackPoint.transform.localPosition;

                for (int i = 0; i < EneXNPCAttData.attRangeData[Ene].attackDet.Length; i++)
                {
                    foreach (AttDataClass Class in EneXNPCAttData.attRangeData[Ene].attackDet[i].AttDatas)
                    {
                        string KeyName = Key + Class.attackType.ToString() + Ene + EneXNPCAttData.attRangeData[Ene].AttSys.ToString()+i;
                        PlayerManager.instance.AttDataSetKey(KeyName, EneXNPCAttData.attRangeData[Ene].attackDet[i]);
                    }

                     
                    foreach (AimDemoData Aim in EneXNPCAttData.attRangeData[Ene].attackDet[i].DemoData.DemoData)
                    {
                        if (Aim.joyStickType == JoyStickType.Throwing)
                        {
                            for (int Point = 0; Point < NumOfPoints; Point++)
                            {
                                GameObject Object = Instantiate(JoyStickPoint, transform.position, Quaternion.identity);
                                Aim.PointsImgs.Add(Object.GetComponent<SpriteRenderer>());
                                Object.transform.parent = Aim.DemoObj.transform;
                            }
                        }
                        if (Aim.DemoObj != null)
                            Aim.DemoObj.gameObject.SetActive(false);
                    }
                }
                foreach (AimDemoData Aim in EneXNPCAttData.attRangeData[Ene].AimData.DemoData)
                {
                    if (Aim.joyStickType == JoyStickType.Throwing)
                    {
                        for (int Point = 0; Point < NumOfPoints; Point++)
                        {
                            GameObject Object = Instantiate(JoyStickPoint, transform.position, Quaternion.identity);
                            Aim.PointsImgs.Add(Object.GetComponent<SpriteRenderer>());
                            Object.transform.parent = Aim.DemoObj.transform;
                        }
                    }
                    if (Aim.DemoObj != null)
                        Aim.DemoObj.gameObject.SetActive(false);
                }
            }
        }
        dashPos = new GameObject("DashObj Pos");
        dashPos.transform.parent = this.transform;
        BuildRangeIndices();

        if (targetType != TargetType.NorEff)
        {
            InvokeRepeating("SearchForTar", 0f, .2f);
            anim = ObjectTag.GetComponent<Animator>();
            BoxCol = ObjectTag.GetComponent<BoxCollider2D>();
            ObjNPC = ObjectTag.GetComponent<NPCContr>();
            rb = ObjectTag.GetComponent<Rigidbody2D>();
        }
    }

    private void OnEnable()
    {
        if (targetType != TargetType.NorEff)
            InvokeRepeating("SearchForTar", 0f, .2f);
    }
    private void OnDisable()
    {
        if (targetType != TargetType.NorEff)
            CancelInvoke("SearchForTar");
    }


   public void StartAttacking(int DamVal, int ObjLvl, ObjsDataScrObj objData, GameObject MC, GameObject hitMC, PlayerData Data = null, PlayerData mainObjData = null, PlayerAttack PlaAtt = null, 
        PlayerAttack mainObjPlaAtt = null, float addSpeAttVal = 0, bool canAttack = false)
    {
        Damage = DamVal;
        ObjLevel = ObjLvl;
        ObjData = objData;
        HitMC = hitMC;
        ObjectTag = MC;

        MCPlaAtt = PlaAtt;
        playerData = Data;
        MainObjData = mainObjData;
        SpeAttAddVal = addSpeAttVal;
        MainObjPlaAtt = mainObjPlaAtt;
        IsDemoAim = false;

        if (mainObjPlaAtt != null)
            mainObjPlaAtt.InGameEffectCall(AttDetail.CallAttackNameKey);

        if (AttDetail.AimData.DemoData.Length > 0)
            for (int i = 0; i < AttDetail.AimData.DemoData.Length; i++)
                AttDetail.AimData.DemoData[i].DemoObj.gameObject.SetActive(false);
        if (ObjectTag != null)
            _objData = GetData(ObjectTag);

            bool IsAttack = true;
        if (Data != null)
        {
            IsAttack = canAttack;
        }
        if (IsAttack)
        {
            StartAttack = true;
            IsStartAimMovEff = false;
            PlayerManager.instance.SetAttData(this, AttDetail, objData, ObjectTag);
            AttackDia();
            ChangeAnim(AttDetail.AttackAnimTag);

            if (AttDetail.IsDestAttObjects)
                CloseAttData();

            if (ObjectTag != null)
            {
                _objData = GetData(ObjectTag);
                if (targetType == TargetType.Player)
                {
                    _objData.Mov.CantFaceInMov(StartAttack);
                    _objData.PlaAtt.AttFinished(false);
                    _objData.Mov.StopAnimEff(true);
                }
                if (targetType == TargetType.Enemy)
                    _objData.EneFoll.IsAttacking(true);
            }
        }
        else
        {
            ResetParts();
            if (targetType == TargetType.Player)
                _objData.PlaAtt.AttFinished(true);
            StartAttack = false;
            ChangeAnim("Idle");
        }
        CallAttData = AttDetail;

        IsStartAimMovEff = false;
    }

    public void CloseAttData()
    {
        foreach (AttackTypeDet Det in CallAttData.attackDet)
        {
            foreach (AttDataClass Class in Det.AttDatas)
            {
                if (Class.CallObject != null)
                {
                    if (Class.attackType == AttackType.SelfEffectSys)
                        PlayerManager.instance.CloseEff(Class.CallObject, Class.EffSys);
                    else if (Class.attackType == AttackType.BuildingEff)
                    {
                        if (GetData(Class.CallObject).EneHp != null) GetData(Class.CallObject).EneHp.DestroyEnemy(true);
                        if (GetData(Class.CallObject).Hp != null) GetData(Class.CallObject).Hp.DestroyObj(true);
                    }
                    else PlayerManager.instance.DisableObject(Class.CallObject, false);
                }
            }
        }
    }

    public void AutoAtt(PlayerAttack PlaAtt)
    {
        IsStartAimMovEff = false;
        if (AttSysMan(AttDetail))
            AttackSysType(AttDetail.AimData.demoClass.faceTargType);

        PlaAtt.IsInGameCallAttack(this);
    }

    public void ShakeEff(AttDataClass Class)
    {
        if(Class.AttackPoint!= null)
            LvlCamManager.instance.ShakeCamEffect(Class.shakeData, Class.AttackPoint.transform);
    }

    bool CancelAttAnim;
    public void CancelAtt()
    {
        AimRateCount = 0;

        if (!CancelAttAnim)
            ChangeAnim("Idle");
        CancelAttAnim = true;

        IsDemoAim = false;
        if (targetType == TargetType.Player)
            if (StartAttack)
                _objData.PlaAtt.AttFinished(false);
        
        StartAttack = false;
        ResetParts();

        PlayerManager.instance.RemoveAttData(this);

        //rb.velocity = Vector2.zero;
    }

    bool IsPauseAtt;
    public void PauseAtt(bool IspauseAtt) // Called In Object Freeze Mode
    {
        IsPauseAtt = IspauseAtt;
        PlayerManager.instance.PauseAttData(this, IspauseAtt);

    }

    public void IsHitTarg()
    {
        if (targetType != TargetType.Enemy)
            DialoguesManager.instance.CharaSpeech(playerData, DialoguesManager.SpeechType.HitTarg, ObjNPC);
        else DialoguesManager.instance.SetDialogue(AttDetail.HitTargDia);
    }

    private void AttackDia()
    {
        if (targetType != TargetType.Enemy)
            DialoguesManager.instance.CharaSpeech(playerData, DialoguesManager.SpeechType.Attack, ObjNPC);
        else DialoguesManager.instance.SetDialogue(AttDetail.AttDia);
    }

    public List<GameObject> AddBuildObjSys(InGameEffData Data)
    {
        List<GameObject> List = new List<GameObject>();
        if(CallAttData != null)
        {
            if (CallAttData.attackDet.Length > 0)
            {
                EnemuAttData.AttackTypeDet[] attDet = CallAttData.attackDet;
                for (int i = 0; i < attDet.Length; i++)
                {
                    foreach (AttDataClass Class in attDet[i].AttDatas)
                    {
                        if (Class.attackType == EnemuAttData.AttackType.BuildingEff)
                        {
                            foreach (ObjsDataScrObj obj in Data.ObjsData)
                                if (obj == Class.BuildObj)
                                    List.Add(Class.CallObject);
                        }
                    }
                }
            }
        }
        return List;
    }

    private void Update()
    {
        if (StartAttack)
        {
            if (targetType == TargetType.Player || targetType == TargetType.NorEff)
            {
                if (AttDetail.IsFixAttackPoint)
                    AttDetail.AttackPoint.transform.localPosition = AttDetail.AttPointStartPos;
            }
            else
            {
                for (int Ene = 0; Ene < EneXNPCAttData.attRangeData.Length; Ene++)
                    if (EneXNPCAttData.attRangeData[Ene].IsFixAttackPoint)
                        EneXNPCAttData.attRangeData[Ene].AttackPoint.transform.localPosition = EneXNPCAttData.attRangeData[Ene].AttPointStartPos;
            }
        }

        if (IsCantAtt)
        {
            MovApartRate += Time.deltaTime;

            if (MovApartRate >= AttDetail.RangeData.MovBackDel)
            {
                if (Target.transform.position.x > transform.position.x)
                    MovRightLeft = true;
                else
                    MovRightLeft = false;

                MovApartRate = AttDetail.RangeData.MovBackDel;
                StartMovApart = true;
            }
        }

        if (StartAttack && !IsPauseAtt)
        {
            DashingSysCal();
            IsTransforming();
            if (anim != null)
                anim.speed = 1 + ObjData.AddAttSpeed;
        }

        if (IsDemoAim && !IsPauseAtt)
        {
            bool IsTimeScale = false;
            if (targetType != TargetType.Player)
            {
                AttackSysType(AttDetail.AimData.demoClass.faceTargType);

                IsTimeScale = true;
                float RanRate = Random.Range(1, 3);
                AimRateCount += Time.deltaTime / RanRate;
                float Rate = AttDetail.AimRate;
                float RateCount = AimRateCount;
                DemoScale = RateCount / Rate;

                if (AimRateCount >= AttDetail.AimRate)
                {
                    if (GetData(ObjectTag).EneAtt != null) GetData(ObjectTag).EneAtt.CallAttack();
                    if (GetData(ObjectTag).PlaAtt != null) GetData(ObjectTag).PlaAtt.CallAttack(this);
                    AimRateCount = 0;
                }

            }
            // Throttle DemoAimSys to reduce heavy physics calls when many enemies are active
            if (Time.time - _lastDemoAimTime >= _demoAimInterval)
            {
                if (AttDetail.AimData.DemoData.Length > 0)
                    for (int i = 0; i < AttDetail.AimData.DemoData.Length; i++)
                        DemoAimSys(AttDetail.AimData, IsTimeScale);
                _lastDemoAimTime = Time.time;
            }
        }
    }

    public bool IsCanCondiAtt(GameObject Target, AttackCondiClass CondiClass)
    {
        bool CanAtt = false;
        if (CondiClass.IsCondiAtt)
        {
            GameObject Obj = Target;
            ObjectData dataObj = null;

            if (CondiClass.IsHpCondi)
            {
                float HpVal = 0;
                float MaxHpVal = 0;

                dataObj = GetData(Obj);
                if (dataObj != null)
                {
                    if (dataObj.Hp != null)
                    {
                        HpVal = dataObj.Hp.GetCurrHp();
                        MaxHpVal = dataObj.Hp.GetMaxHp();
                    }
                    else if (dataObj.EneHp != null)
                    {
                        HpVal = dataObj.EneHp.GetCurrHp();
                        MaxHpVal = dataObj.EneHp.GetMaxHp();
                    }
                }

                if (MaxHpVal > 0f)
                {
                    if (!CondiClass.IsInfXSupVal)
                    {
                        if (HpVal / MaxHpVal <= CondiClass.HpValCondi)
                        {
                            CanAtt = true;
                        }
                    }
                    else
                    {
                        if (HpVal / MaxHpVal >= CondiClass.HpValCondi)
                        {
                            CanAtt = true;
                        }
                    }
                }
            }
            if (CondiClass.IsOnGrass)
            {
                if (dataObj == null) dataObj = GetData(Obj);
                if (dataObj != null && dataObj.PlaAtt != null && dataObj.PlaAtt.IsCharaOnGrass())
                    CanAtt = true;
            }
            if (CondiClass.IsOnMov)
            {
                if (dataObj == null) dataObj = GetData(Obj);
                if (dataObj != null && dataObj.Mov != null && dataObj.Mov.CharaIsMoving())
                    CanAtt = true;
            }

            if (CondiClass.IsAllAttObjsDestroyed)
            {
                if (CallAttData == null)
                {
                    if (CallAttData == null || CallAttData.attackDet.Length <= 0)
                        CanAtt = true;
                }
                else
                {
                    CanAtt = true;
                    if (CallAttData.attackDet.Length > 0)
                    {
                        foreach (AttackTypeDet Det in CallAttData.attackDet)
                        {
                            foreach (AttDataClass Data in Det.AttDatas)
                            {
                                if (Data.CallObject != null)
                                {
                                    var callObjData = GetData(Data.CallObject);
                                    if (callObjData != null)
                                    {
                                        if (callObjData.Hp != null && callObjData.Hp.GetCurrHp() > 0)
                                        {
                                            CanAtt = false;
                                            break;
                                        }

                                        if (callObjData.EneHp != null && callObjData.EneHp.GetCurrHp() > 0)
                                        {
                                            CanAtt = false;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (!CanAtt) break;
                        }
                    }
                }
            }
        }
        else CanAtt = true;

        return CanAtt;
    }

    public void AttFinished()
    {
        ResetParts();
        if (AttDetail.IsDeathAtt)
        {
            if (targetType == TargetType.Enemy)
            {
                GetData(ObjectTag).EneHp.DestroyEnemy(true);
            }
            else
                GetData(ObjectTag).Hp.DestroyObj(true);
        }
        if (targetType == TargetType.Player)
            _objData.PlaAtt.AttFinished(true);
        if (targetType == TargetType.Enemy)
            _objData.EneFoll.IsAttacking(false);

        StartAttack = false;
        CantSearchForAttData = false;

        if (ObjectTag != null)
        {
            _objData = GetData(ObjectTag);
            if (targetType == TargetType.Player)
                _objData.Mov.CantFaceInMov(StartAttack);
        }
    }


    public float DemoScale;
    public Vector2 DemoVec;
    // Throttle demo aim updates to reduce per-frame physics cost
    private float _lastDemoAimTime = 0f;
    private float _demoAimInterval = 0.05f; // 20 Hz by default
    private GameObject CallObject(string Tag, Vector2 Pos, Quaternion Rot, bool IsSFX = false, AudioClip Clip = null)
    {
        return PlayerManager.instance.CallPoolObject(Tag, Pos, Rot, IsSFX, Clip);
    }

    // Cached lookup to avoid repeated expensive PlayerManager lookups in a single frame
    private GameObject _lastGetDataObj = null;
    private ObjectData _lastGetDataCache = null;
    private ObjectData GetData(GameObject Object)
    {
        if (Object == null) return null;
        if (_lastGetDataObj == Object && _lastGetDataCache != null) return _lastGetDataCache;
        _lastGetDataObj = Object;
        _lastGetDataCache = PlayerManager.instance != null ? PlayerManager.instance.GetPoolObjectInGameData(Object) : null;
        return _lastGetDataCache;
    }

    //===================Aiming Demo System=====================

    public float AimRateCount;
    public bool IsDemoAim;
    public bool IsDemoGrad;
    public Gradient DemoGradient;

    public void StartAiming(bool IsAiming, Gradient ColorGrad = null)
    {
        if (IsAiming)
        {
            if (StartAttack)
            {
                IsDemoAim = false;
                if (AttDetail.AimData.DemoData.Length > 0)
                    for (int i = 0; i < AttDetail.AimData.DemoData.Length; i++)
                        AttDetail.AimData.DemoData[i].DemoObj.SetActive(false);
            }
            else
            {
                if (!IsDemoAim)
                    ChangeAnim(AttDetail.AimAnimTag);
                if (AttDetail.AimData.DemoData.Length > 0)
                    for (int i = 0; i < AttDetail.AimData.DemoData.Length; i++)
                        AttDetail.AimData.DemoData[i].DemoObj.SetActive(true);

                IsDemoAim = true;
            }
            if(ColorGrad != null)
            {
                DemoGradient = ColorGrad;
                IsDemoGrad = true;
            }
        }
        if(!IsAiming)
        {
            if (IsDemoAim)
            {
                AimRateCount = 0;
                //ResetParts();
                ChangeAnim("Idle");
                StartAttack = false;
                IsDemoAim = false;
            }
            if (AttDetail != null)
                if (AttDetail.AimData.DemoData.Length > 0)
                    for (int i = 0; i < AttDetail.AimData.DemoData.Length; i++)
                        AttDetail.AimData.DemoData[i].DemoObj.SetActive(false);
        }
    }

    public void DemoAimSys(AimDetails AimDet, bool IsTimeScaleEff)
    { 
        foreach(AimDemoData AimData in AimDet.DemoData)
        {
            AimData.DemoObj.gameObject.SetActive(true);
            if (AimData.joyStickType == JoyStickType.NormalAttack)
                LineDetRange(AimData, IsTimeScaleEff, AimDet);
            else if (AimData.joyStickType == JoyStickType.ChangeLineSizeType)
                ChangeLineSizeSys(AimDet, AimData, IsTimeScaleEff);
            else if (AimData.joyStickType == JoyStickType.ImageType)
            {
                if (IsDemoGrad)
                    AimData.AttDemo.color = DemoGradient.Evaluate(1);

                if (IsTimeScaleEff)
                {
                    Color DemoCol = AimData.AttDemo.color;
                    AimData.AttDemo.color = new Color(DemoCol.r, DemoCol.b, DemoCol.g, DemoScale);
                }
                Vector2 Scale = AimData.DemoScale;
                DemoVec = new Vector2(Scale.x * (1 + ObjData.AddAttXProjRangeEff), Scale.y * (1 + ObjData.AddAttXProjRangeEff));
                AimData.AttDemo.transform.localScale = DemoVec;
            }
            else if (AimData.joyStickType == JoyStickType.Throwing)
            {
                for (int i = 0; i < NumOfPoints; i++)
                {
                    Color DemoCol = AimData.PointsImgs[i].color;
                    AimData.PointsImgs[i].color = new Color(DemoCol.r, DemoCol.b, DemoCol.g, DemoScale);
                    AimData.PointsImgs[i].transform.localScale = new Vector2(AimData.DemoScale.x * (1 + ObjData.AddAttXProjRangeEff)
                    , AimData.DemoScale.y * (1 + ObjData.AddAttXProjRangeEff));
                    AimData.PointsImgs[i].transform.position = PointPosition(i * SpaceBetweenPoints);

                    if (DetectionMan(AimData, AimDet, AimData.PointsImgs[i].gameObject.transform, i))
                        break;
                }
            }
        }
    }
    private void ChangeLineSizeSys(AimDetails AimDet, AimDemoData DemoData, bool IsTimeScaleEff)
    {
        LineRenderer Line = DemoData.ChangeLine;

        Line.endWidth = DemoData.DemoScale.y * (1 + ObjData.AddAttXProjRangeEff);

        if (IsDemoGrad)
            Line.colorGradient = DemoGradient;
        if (IsTimeScaleEff)
        {
            Color StartCol = Line.startColor;
            Color EndCol = Line.endColor;
            Line.startColor = new Color(StartCol.r, StartCol.b, StartCol.g, DemoScale);
            Line.endColor = new Color(EndCol.r, EndCol.b, EndCol.g, DemoScale);
        }

        float Distance = Vector2.Distance(AimDet.demoClass.WeaponFirePoint.transform.position, transform.position);

        Line.SetPosition(1, new Vector2(Distance, 0));
    }

    private Vector2 PointPosition(float t)
    {
        Vector2 Direction = AttDetail.AttackPoint.right;
        Vector2 position = (Vector2)AttDetail.AttackPoint.transform.position + (Direction.normalized * LanchForce * t) + .5f * Physics2D.gravity * (t * t);
        return position;
    }

    private bool DetectionMan(AimDemoData AimData, AimDetails AimDet, Transform PointPos, int PointsNum)                    // Fonction To Make Throwing Points Stop When The Point Hit A Enemy
    {
        bool StopForLoop = false;

        float RayCastLength = 1f;

        LayerMask DetLayers = AimDet.demoClass.LineDetTargets;
        List<SpriteRenderer> Pointsimgs = AimData.PointsImgs;
        GameObject ShootDemo = AimData.DemoObj;

        RaycastHit2D GroundDet = Physics2D.Raycast(PointPos.position, Vector2.down, RayCastLength, DetLayers);
        RaycastHit2D UpDet = Physics2D.Raycast(PointPos.position, Vector2.up, RayCastLength, DetLayers);
        RaycastHit2D LeftDet = Physics2D.Raycast(PointPos.position, Vector2.left, RayCastLength, DetLayers);
        RaycastHit2D RightDet = Physics2D.Raycast(PointPos.position, Vector2.right, RayCastLength, DetLayers);

        if (GroundDet.collider != null || UpDet.collider != null || LeftDet.collider != null || RightDet.collider != null)
        {
            for (int Num = PointsNum + 1; Num < NumOfPoints; Num++)                  // For loop To Enable The Rest Of The Points;
            {
                Pointsimgs[Num].gameObject.SetActive(false);
            }
            StopForLoop = true;
        }
        else
        {
            Pointsimgs[PointsNum].gameObject.SetActive(true);
        }
        if (IsDemoGrad)
            Pointsimgs[PointsNum].color = DemoGradient.Evaluate(1);

        ShootDemo.SetActive(true);
        ShootDemo.transform.parent = PointPos.transform;

        return StopForLoop;
    }

    private void LineDetRange(AimDemoData AimData, bool IsTimeScaleEff, AimDetails AimDet)
    {
        Vector2 Direction = AttDetail.AttackPoint.right;
        float range = AimData.DemoScale.x;
        float ShootRange = range * (1 + ObjData.AddAttXProjeDur);
        LineRenderer Line = AimData.LineDemo;

        Line.endWidth = AimData.DemoScale.y * (1 + ObjData.AddAttXProjRangeEff);

        if (IsDemoGrad)
            Line.colorGradient = DemoGradient;

        if (IsTimeScaleEff)
        {
            Color StartCol = Line.startColor;
            Color EndCol = Line.endColor;
            Line.startColor = new Color(StartCol.r, StartCol.b, StartCol.g, DemoScale);
            Line.endColor = new Color(EndCol.r, EndCol.b, EndCol.g, DemoScale);
        }

        RaycastHit2D hit = Physics2D.Raycast(AttDetail.AttackPoint.transform.position, Direction, ShootRange, AimDet.demoClass.LineDetTargets);
        if (hit.collider != null)
        {
            float Distance = ((Vector2)hit.point - (Vector2)AttDetail.AttackPoint.transform.position).magnitude;

            Line.SetPosition(1, new Vector2(Distance, 0));
        }
        else
        {
            Line.SetPosition(1, new Vector2(ShootRange, 0));
        }
    }

    //============Attack Event Section=====

    public void CallAttEvents(AttDataClass AttData)
    {
        if (AttData.attackType == AttackType.ShootAttack)
            ShootOneBullet(AttData);
        else if (AttData.attackType == AttackType.ZoneEffect)
            ZoneEffectAttack(AttData);
        else if (AttData.attackType == AttackType.DashingAttack)
            DashAttack(AttData);
        else if (AttData.attackType == AttackType.SelfEffectSys)
            SelfEffectSys(AttData);
        else if (AttData.attackType == AttackType.LaserAttack)
            laserAtt();
        else if (AttData.attackType == AttackType.TransformAtt)
            TransformAtt(AttData);
        else if (AttData.attackType == AttackType.PhysicalDamage)
            PhyDamage(AttData);
        else if (AttData.attackType == AttackType.BuildingEff)
            BuildObj(AttData);
        else if (AttData.attackType == AttackType.TransformToObAtt)
            TransformToObj(AttData);
        if(AttData.AttackPoint != null)
        {
            Transform AttPos = AttData.AttackPoint;
            CallObject(AttData.AttKeyData + "VFX", AttPos.position, AttPos.rotation);
        }
    }

    public void StartEffSFX(AttackTypeDet Attack, AttackDetailsSys AttSys)
    {
        if(Attack.AttSFX != null)
            CallObject("SFX", AttSys.AttackPoint.position, AttSys.AttackPoint.rotation, true, Attack.AttSFX);
    }

    public void ShootOneBullet(AttDataClass attackdet)
    {
        GameObject Bull = CallObject(attackdet.AttKeyData, attackdet.AttackPoint.position, attackdet.AttackPoint.rotation);

        ObjectData Data = GetData(Bull);

        bool IsPlayerAtt = false;
        if (targetType == TargetType.Player)
            IsPlayerAtt = true;
        Data.Proj.SetPoolBullData(ObjData, HitMC, ObjLevel, null, attackdet.IsMultTargEff, attackdet.AttTag, this, IsPlayerAtt, MainObjData, SpeAttAddVal,
            MCPlaAtt, AttDetail.AttSys);
        attackdet.CallObject = Bull;
    }

    public ObjectData ZoneAttData;
    public void ZoneEffectAttack(AttDataClass attackdet)
    {
        GameObject ZoneEff = CallObject(attackdet.AttKeyData, attackdet.AttackPoint.position,
            attackdet.AttackPoint.rotation);
        ZoneAttData = GetData(ZoneEff);

        GetData(ZoneEff).ZoneAttData.SetValData(ObjData, ObjLevel, attackdet.IsMultTargEff, attackdet.AttTag, this, AttDetail.AttSys, playerData, MCPlaAtt);

        if (attackdet.ZoneDamtype == ZoneDamType.InObjEff)
            ZoneEff.transform.parent = ObjectTag.transform;
        attackdet.CallObject = ZoneEff;
    }

    public void DashAttack(AttDataClass attackdet)
    {
        DashingObjs.Clear();
        DashingAttSys(attackdet);
    }

    public void SelfEffectSys(AttDataClass attackdet)
    {
        if (HitMC != null)
            PlayerManager.instance.StartEff(attackdet.EffSys, Damage, ObjectTag, HitMC, transform.position, playerData, MainObjData, MCPlaAtt, SpeAttAddVal);
        attackdet.CallObject = HitMC;
    }

    public void laserAtt()
    {
        //LaserShootSys(attackdet.laserAttData);
    }

    public void TransformAtt(AttDataClass attackdet)
    {
        TransformSys(attackdet);
    }

    public void PhyDamage(AttDataClass attackdet)
    {
        PhysicalDamSys(attackdet);
    }

    public void BuildObj(AttDataClass attackdet)
    {
        GameObject BuildObjData = PlayerManager.instance.CallPoolObject(attackdet.AttKeyData, attackdet.AttackPoint.position,
            attackdet.AttackPoint.rotation);

        ObjectData Data = GetData(BuildObjData);

        if (Data.Hp != null) Data.Hp.SetGadgetLvl(ObjLevel);
        if(Data.PlaAtt != null) Data.PlaAtt.SetLvl(ObjLevel, MCPlaAtt, MainObjData);

        if (Data.EneHp != null) Data.EneHp.SetEneLevel(ObjLevel);
        if (Data.EneAtt != null) Data.EneAtt.SetEnemyLvl(ObjLevel);

        attackdet.CallObject = BuildObjData;
    }

    public void TransformToObj(AttDataClass attackdet)
    {
        GameObject Obj = CallObject(attackdet.AttKeyData, attackdet.AttackPoint.position, attackdet.AttackPoint.rotation);

       if(GetData(Obj).Hp != null)  GetData(Obj).Hp.TransformEff(MainObjData, attackdet.IsCanReturnToThisChara, GetData(Obj).Hp.GetCurrHp());
        if (GetData(Obj).EneHp != null)  GetData(Obj).EneHp.TransformEff(ObjData, attackdet.IsCanReturnToThisChara, GetData(Obj).EneHp.GetCurrHp());
        PlayerManager.instance.DisableObject(ObjectTag, false);
    }


    //=======================Physical Damage====================

    private void PhysicalDamSys(AttDataClass attackdet)
    {
        PhyDamTarg.Clear();
        PhysDet = attackdet.PhyDamDetails;

        float DamCollDis = PhysDet.FirstcolliderDistance * (1 + ObjData.AddAttXProjRangeEff);
        float XRange = PhysDet.FirstDetRange.x * (1 + ObjData.AddAttXProjRangeEff);
        float YRange = PhysDet.FirstDetRange.y * (1 + ObjData.AddAttXProjRangeEff);

        RaycastHit2D[] hit = Physics2D.BoxCastAll(BoxCol.bounds.center + transform.right * transform.localScale.x * DamCollDis,
        new Vector3(BoxCol.bounds.size.x * XRange, BoxCol.bounds.size.y * YRange, BoxCol.bounds.size.z), 0,
        Vector2.right, 0, PhysDet.TargetLayers);

        if (hit.Length > 0)
        {
            for (int i = 0; i < hit.Length; i++)
            {
                float Distance = Vector2.Distance(hit[i].collider.gameObject.transform.position, attackdet.AttackPoint.transform.position);
                RaycastHit2D Obshit = Physics2D.Raycast(attackdet.AttackPoint.transform.position, Vector2.right, Distance, PhysDet.ObstLayers);

                if (Obshit.collider != null)
                {
                    float ObsDistance = Vector2.Distance(Obshit.point, attackdet.AttackPoint.transform.position);
                    if (Distance < ObsDistance)
                        PhyDamTarg.Add(hit[i].collider.gameObject);
                }
                else
                    PhyDamTarg.Add(hit[i].collider.gameObject);
            }
            SortTarg();
        }
    }

    private void SortTarg()
    {
        if (PhysDet.PhyDamType == DamType.OneTarget)
        {
            PhyDamTarg.Sort(SortByDis);

            PlayerManager.instance.StartEff(PhysDet.DamDet, Damage, ObjectTag, PhyDamTarg[0].gameObject,
                PhyDamTarg[0].transform.position, playerData, MainObjData, MCPlaAtt, SpeAttAddVal);
        }
        else
        {
            for (int i = 0; i < PhyDamTarg.Count; i++)
            {
                PlayerManager.instance.StartEff(PhysDet.DamDet, Damage, ObjectTag, PhyDamTarg[i].gameObject, PhyDamTarg[i].gameObject.transform.position,
                    playerData, MainObjData, MCPlaAtt, SpeAttAddVal);
            }
        }
    }

    private int SortByDis(GameObject TargA, GameObject TargB)
    {
        // Compare squared distances to avoid sqrt cost
        float dxA = TargA.transform.position.x - transform.position.x;
        float dyA = TargA.transform.position.y - transform.position.y;
        float DisA = dxA * dxA + dyA * dyA;

        float dxB = TargB.transform.position.x - transform.position.x;
        float dyB = TargB.transform.position.y - transform.position.y;
        float DisB = dxB * dxB + dyB * dyB;

        if (DisA < DisB) return -1;
        if (DisA > DisB) return 1;
        return 0;
    }


    //---------------Dashing Attack Sys----------------

   public float DashTiming, DashSpeed;
    AttDataClass DashAttData;
    private void DashingAttSys(AttDataClass Class)
    {
        StartPos = transform.position;
        DashDet = Class.DashDet;
        DashAttData = Class;
        //AddProjeSpped Eff
        float LifeTi = Class.DashDet.DashTime;
        float Speed = Class.DashDet.DashSpeed;

        DashSpeed = Speed * (1 + ObjData.AddAttSpeed);
        DashTiming = LifeTi * (1 + ObjData.AddAttXProjeDur);
        DashTimeCount = 0;

        dashPos.transform.localRotation = Class.AttackPoint.transform.rotation;
        dashPos.transform.parent = this.transform;
        Dashing = true;
    }

    private void DashingSysCal()
    {
        if (Dashing)
        {
            if (DashTimeCount <= DashTiming)
            {
                DashTimeCount += Time.deltaTime;
                rb.linearVelocity = new Vector2(DashAttData.AttackPoint.transform.right.x * DashSpeed, rb.linearVelocity.y);

                bool CantMov = DashDet.IsCantMovInDash;

                if (GetData(ObjectTag).Mov != null) GetData(ObjectTag).Mov.CantMove(true, CantMov, CantMov, CantMov);

                float extraHeightText = 1f;
                Vector2 BoxSize = new Vector2(DashDet.DashBoxCol.size.x, DashDet.DashBoxCol.size.y - (DashDet.DashBoxCol.size.y * .2f));
                BoxSize.y = BoxSize.y * (1 + ObjData.AddAttXProjRangeEff);

                RaycastHit2D RightHit2D = Physics2D.BoxCast(DashDet.DashBoxCol.bounds.center, BoxSize, 1f, Vector2.right,
                    extraHeightText, DashDet.TargetLayers);

                RaycastHit2D ObstHit2D = Physics2D.BoxCast(DashDet.DashBoxCol.bounds.center, BoxSize, 1f, Vector2.right,
                    extraHeightText, DashDet.ObstLayers);

                if (ObstHit2D.collider != null)
                {
                    if (DashDet.dashType == DashType.BackToDash)
                    {
                        if (!GoStartPos)
                        {
                            transform.localScale = new Vector2(transform.localScale.x * -1, transform.localScale.y);
                            DashTimeCount = 0;

                            GoStartPos = true;
                            Vector2 Startpos = StartPos - (Vector2)transform.position;
                            dashPos.transform.right = Startpos;
                        }
                    }

                    else if (DashDet.dashType == DashType.NormalDash)
                        rb.linearVelocity = Vector2.zero;
                    else if (DashDet.dashType == DashType.BounceDash)
                    {
                        transform.localScale = new Vector2(transform.localScale.x * -1, transform.localScale.y);
                        DashTimeCount = 0;

                        var Contact = ObstHit2D.point;
                        Vector2 NewDir = Vector2.Reflect(dashPos.transform.right, Contact);
                        dashPos.transform.right = NewDir;
                    }
                }

                if (RightHit2D.collider != null)
                {
                    if (RightHit2D.collider != null)
                    {
                        DashDamSys(RightHit2D.collider.gameObject);
                    }
                }
                BackDashSys();
            }
            else
            {
                rb.linearVelocity = Vector2.zero;

                Dashing = false;
            }
        }
    }


    private void BackDashSys()
    {
        if (GoStartPos)
        {
            float Distance = Vector2.Distance(StartPos, transform.position);

            if (Distance <= 1)
            {
                GoStartPos = false;
                DashTimeCount = DashTiming;
            }
        }
    }

    private void DashDamSys(GameObject HitObj)
    {
        if (DashingObjs != null && DashingObjs.Count > 0)
        {
            for (int i = 0; i < DashingObjs.Count; i++)
            {
                if (HitObj == DashingObjs[i])
                    return;
            }
        }

        PlayerManager.instance.StartEff(DashDet.InterEffDet, Damage, ObjectTag, HitObj,
            this.gameObject.transform.position, playerData, MainObjData, MCPlaAtt, SpeAttAddVal);

        DashingObjs.Add(HitObj);
    }

    //========================Transform Chara Att Type=============

    [Header("Transform Chara Att Type")]
    private float TransfTimeCount;
    private bool Trans;
    AttDataClass TransData;

    private void TransformSys(AttDataClass Class)
    {
        TransfTimeCount = Class.TransfTime;
        Trans = true;
        TransData = Class;
    }

    private void IsTransforming()
    {
        if (Trans)
        {
            TransfTimeCount -= Time.deltaTime;
            if (TransfTimeCount <= 0)
            {
                ObjectTag.transform.position = TransData.AttackPoint.position;
                Trans = false;
                TransfTimeCount = 0;
            }
        }
    }

    //==========================Facing Target Sys=====================****

    public Transform Facetrget;

    public void FacingDone()
    {
        IsStartAimMovEff = false;
    }

    public void AttackSysType(AttFaceType AttSys)
    {
        Vector2 tar = new Vector2();
        if(ObjectTag != null)
        {
            tar = ObjectTag.transform.position;
            SwitchSide();
        }

        if(Target != null)
            tar = Target.transform.position;

        if (AttSys == AttFaceType.FacingTar && Target != null)
        {
            FacingTarget(tar);
            float TarRot = Mathf.Abs(TargetRot);
            float AnimRate = 0;

            if (TarRot < 90)
                AnimRate = TarRot / 90;
            else
                AnimRate = (180 - TarRot) / 90;

            if(TargetRot > 0)
                AnimSys(AnimRate);
            else
                AnimSys(-AnimRate);
        }
       if (AttSys == AttFaceType.MoveToTarget)
            AttDetail.AttackPoint.transform.position = tar;

    }

    private void SwitchSide()
    {
        if(Target != null)
        {
            if (Target.transform.position.x <= ObjectTag.transform.position.x)
                ObjectTag.transform.localRotation = Quaternion.Euler(0, 180, 0);
            else
                ObjectTag.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
    }

    public GameObject Target, NewTarget;
    bool CanAttSearch;

    int RanAtt;

    public void IsCanAttSearch(bool CanSearch)
    {
        CanAttSearch = CanSearch;
    }

    bool CantSearchForAttData;   //Called When The Enemy Set A AttDetail The Search Will Start Over When The Att Is Done
    private void SearchForTar()
    {
        // Guards rapides pour r�duire appels inutiles
        if (!CanAttSearch || StartAttack || IsDemoAim || IsPauseAtt)
            return;

        CantSearchForAttData = false;

        // 1) Tester les OnRangeSys (d�terministes) via indices mis en cache
        for (int idx = 0; idx < _onRangeIndices.Length; idx++)
        {
            int i = _onRangeIndices[idx];
            if (i < 0 || i >= EneXNPCAttData.attRangeData.Length) continue;
            if (AttSysMan(EneXNPCAttData.attRangeData[i]))
            {
                CantSearchForAttData = true;
                break;
            }
        }

        // 2) Si rien trouv�, choisir un RandomRangeSys (sans cr�er de liste temporaire)
        if (!CantSearchForAttData && _randomRangeIndices.Length > 0)
        {
            int r = UnityEngine.Random.Range(0, _randomRangeIndices.Length);
            int chosenIndex = _randomRangeIndices[r];
            if (chosenIndex >= 0 && chosenIndex < EneXNPCAttData.attRangeData.Length)
            {
                AttDetail = EneXNPCAttData.attRangeData[chosenIndex];
                CantSearchForAttData = true;
            }
        }

        // 3) Lancer la logique existante si on a une AttDetail
        if (AttDetail != null)
            AttSysMan(AttDetail);
        else
            Attacking = false;

        StartAiming(CanAim);
    }

    public float JoyRot;
    public void AnimSys(float Rate)
    {
        float JoyStickY = Rate;
        JoyRot = Rate;

        if (AttDetail != null)
        {
            if (AttDetail.PartsToAnim.Length > 0)
            {
                foreach (AnimParts animParts in AttDetail.PartsToAnim)
                {
                    if (animParts.PartToanim != null)
                    {
                        IsOn = true;
                        if (animParts.animType == AnimParts.AnimType.PosXMov)
                        {
                            if (JoyStickY >= 0)
                                animParts.PartToanim.transform.localPosition = new Vector2(animParts.AnimMaxVal * JoyStickY, animParts.PartToanim.transform.localPosition.y);
                            else
                                animParts.PartToanim.transform.localPosition = new Vector2(animParts.AnimDownMaxVal * JoyStickY, animParts.PartToanim.transform.localPosition.y);
                        }

                        if (animParts.animType == AnimParts.AnimType.PosYMov)
                        {
                            if (JoyStickY >= 0)
                                animParts.PartToanim.transform.localPosition = new Vector2(animParts.PartToanim.transform.localPosition.x, animParts.AnimMaxVal * JoyStickY);
                            else
                                animParts.PartToanim.transform.localPosition = new Vector2(animParts.PartToanim.transform.localPosition.x, animParts.AnimDownMaxVal * JoyStickY);

                        }
                        if (animParts.animType == AnimParts.AnimType.RotationZMov)
                        {
                            float animRotX = animParts.PartToanim.transform.localRotation.x;
                            float animRotY = animParts.PartToanim.transform.localRotation.y;
                            if (JoyStickY >= 0)
                                animParts.PartToanim.transform.localRotation = Quaternion.Euler(animRotX, animRotY, animParts.AnimMaxVal * JoyStickY);
                            else
                                animParts.PartToanim.transform.localRotation = Quaternion.Euler(animRotX, animRotY, animParts.AnimDownMaxVal * JoyStickY);
                        }
                    }
                }
            }
        }
    }
    public bool IsOn, IsReset;
    private void ResetParts()
    {
        if(AttDetail != null)
        {
            if (AttDetail.PartsToAnim != null)
            {
                if (AttDetail.PartsToAnim.Length > 0)
                {
                    foreach (AnimParts animParts in AttDetail.PartsToAnim)
                    {
                        if (animParts.PartToanim != null)
                        {
                            IsReset = true;
                            if (animParts.animType == AnimParts.AnimType.PosXMov)
                                animParts.PartToanim.transform.localPosition = Vector2.zero;

                            if (animParts.animType == AnimParts.AnimType.PosYMov)
                                animParts.PartToanim.transform.localPosition = Vector2.zero;

                            if (animParts.animType == AnimParts.AnimType.RotationZMov)
                                animParts.PartToanim.transform.localRotation = Quaternion.Euler(0, 0, 0);
                        }

                    }
                }
            }
            if (AttDetail.AttackPoint != null)
            {
                AttDetail.AttackPoint.transform.localRotation = Quaternion.Euler(0, 0, 0);
                AttDetail.AttackPoint.transform.localPosition = AttPointStartPos;
            }
        }
    }

    public float TargetRot;
    public float TarRot;
    Vector2 AttPointStartPos;
    bool IsStartAimMovEff;
    private void FacingTarget(Vector2 target)
    {
        Vector2 n1 = transform.position;
        Vector2 n2 = target;
        float Rot = Mathf.Rad2Deg * (Mathf.Atan2(n2.y - n1.y, n2.x - n1.x));
        TargetRot = Rot;

        if (!IsStartAimMovEff)
        {
            TarRot = TargetRot;
            IsStartAimMovEff = true;
        }

        TarRot = Mathf.MoveTowards(TarRot, TargetRot, AttDetail.FacingTargRate * Time.deltaTime);
        AttDetail.AttackPoint.rotation = Quaternion.Euler(0, ObjectTag.transform.rotation.y, TarRot);
    }

    public bool Attacking, CanAim;

    List<GameObject> AttSysManTarget = new List<GameObject>();
    private bool AttSysMan(AttackDetailsSys AttData)
    {
        ActionsInRange AttDet = AttData.RangeData;

        if (IsCanCondiAtt(ObjectTag, AttData.AttackCondi))
        {
            RangeSearchTarget(AttDet);
        }
        else Target = null;

        // Cache own ObjectData to avoid repeated lookups
        var selfData = GetData(ObjectTag);

        if (Target != null)
        {
            bool IsGrouDet = false;
            Attacking = true;

            if (AttDet.IsCantAttRan)
            {
                Vector2 Dir = Target.transform.position - transform.position;
            
                RaycastHit2D TargLine = Physics2D.Raycast(transform.position, Dir, AttDet.CantAttRange, AttDet.TargetLayer);
                if (TargLine.collider != null)
                {
                    if (AttDet.CanMovBack)
                        CantAttSys(AttDet, transform);

                    IsCantAtt = true;
                    if(!StartMovApart)
                        Attacking = true;
                    CanAim = false;
                    IsGrouDet = true;
                }
                RaycastHit2D MovBackRangeLine = Physics2D.Raycast(transform.position, Dir, AttDet.MovBackRange,
                        AttDet.TargetLayer);
                if (StartMovApart)
                {
                    bool CloseMovApart = false;
                    if (MovBackRangeLine.collider == null)
                    {
                        CloseMovApart = true;
                    }

                    if (CloseMovApart)
                    {
                        IsGrouDet = false;
                        IsObstFlip = false;
                        MovApartRate = 0;
                        StartMovApart = false;
                        CanAim = true;
                        IsCantAtt = false;
                        GetData(ObjectTag).EneAtt.MovBackSys(NewTarget, false, false);
                    }
                    else
                    {
                        CanAim = false;
                        IsGrouDet = true;
                    }
                }
                if (MovBackRangeLine.collider == null)
                    IsCantAtt = false;
            }

            if(!IsGrouDet)
            {
                if (AttDet.IsGrouAttRange)
                {
                    float CollDis = AttDet.UpDownLimVal * (1 + ObjData.AddAttXProjeDur);

                    float YPos = 0;
                    if (Target.transform.position.y > transform.position.y)
                        YPos = transform.position.y;
                    else
                        YPos = transform.position.y;

                    RaycastHit2D UpHit = Physics2D.Raycast(new Vector2(transform.position.x, YPos), Vector2.right,
                        AttDet.AttackRange, AttDet.TargetLayer);
                   // RaycastHit2D DownHit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - CollDis), Vector2.right,
                      //AttDet.AttackRange, AttDet.TargetLayer);

                    RaycastHit2D LeftUpHit = Physics2D.Raycast(new Vector2(transform.position.x, YPos), Vector2.left,
                      AttDet.AttackRange, AttDet.TargetLayer);
                   // RaycastHit2D LeftDownHit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - CollDis), Vector2.left,
                    //  AttDet.AttackRange, AttDet.TargetLayer);

                    if (UpHit.collider != null || LeftUpHit.collider != null)
                    {
                        Attacking = true;
                        CanAim = true;
                        GetData(ObjectTag).EneAtt.MovBackSys(null, false, false);
                    }
                    else
                    {
                        if (AttDet.IsAirFoll)
                        {
                            UpDownMovApart(AttDet);
                            Attacking = false;
                        }
                        if (AttDet.IsJumpSys)
                        {
                            GetData(ObjectTag).EneFoll.StartJump();
                        }
                        else
                            Attacking = true;
                        CanAim = false;
                    }
                }
                else
                {
                    Attacking = true;
                    CanAim = true;
                }
            }
        }
        else
        {
            CanAim = false;
            Attacking = false;
        }

        if (selfData != null)
        {
            if (selfData.EneAtt != null) selfData.EneAtt.IsCallAttack(Attacking);
            if (selfData.EneDet != null) selfData.EneDet.StopDetectSys(Attacking);

            if (selfData.Mov != null) selfData.Mov.GadgIsMov(!Attacking, Target);
        }

        if (Attacking)
        {
            AttDetail = AttData;
        }
        else
        {
            if (IsDemoAim)
            {
                if (AttDetail.AimData.DemoData.Length > 0)
                    for (int i = 0; i < AttDetail.AimData.DemoData.Length; i++)
                        AttDetail.AimData.DemoData[i].DemoObj.SetActive(false);
                ResetParts();
            }

            if (targetType != TargetType.Player)
                AttDetail = null;
            CantSearchForAttData = false;
        }

        return Attacking;
    }


    private void RangeSearchTarget(ActionsInRange AttData)
    {
        AttSysManTarget.Clear();

        List<GameObject> List = new List<GameObject>();
        if (AttData.targetType == TargetType.Enemy)
        {
            List<GameObject> Enemies = PlayerManager.instance.GetEnemiesInGame();
            for (int i = 0; i < Enemies.Count; i++)
            {
                if (Enemies[i].gameObject != ObjectTag.gameObject)
                {
                    var go = Enemies[i];
                    if (go == null) continue;
                    var od = GetData(go);
                    if (IsCanCondiAtt(Enemies[i], AttData.TargAttackondi))
                    {
                        if (od != null && od.EneHp != null)
                            List.Add(go);
                    }
                }
            }
        }
        else if (AttData.targetType == TargetType.Player)
        {
            List<GameObject> Players = PlayerManager.instance.GetPlayersInGame();

            for (int i = 0; i < Players.Count; i++)
            {
                if (Players[i].gameObject != ObjectTag.gameObject)
                {
                    if (IsCanCondiAtt(Players[i], AttData.TargAttackondi))
                        if (GetData(Players[i].gameObject) != null)
                            if (GetData(Players[i].gameObject).Hp != null)
                                List.Add(Players[i]);
                }
            }
        }

        if (List.Count > 0)
        {
            for(int i = 0; i < List.Count; i++)
            {
                GameObject target = List[i].gameObject;

                bool CanDetect = false;

                Vector2 Direction = target.transform.position - ObjectTag.transform.position;

                float Attrange = AttData.AttackRange;
                float Range = Attrange * (1 + ObjData.AddAttXProjRangeEff);

                RaycastHit2D TargetsLine = Physics2D.Raycast(ObjectTag.transform.position, Direction, Range, AttData.TargetLayer);
                if (TargetsLine.collider != null)
                {
                    float TargDis = Vector2.Distance(target.transform.position, ObjectTag.transform.position);

                    RaycastHit2D ObsLine = Physics2D.Raycast(new Vector2(ObjectTag.transform.position.x, ObjectTag.transform.position.y),
                        Direction, Range, AttData.ObstLayers);

                    if (ObsLine.collider == null)
                    {
                        CanDetect = true;
                    }
                    else
                    {
                        float ObstDis = Vector2.Distance(ObsLine.point, transform.position);
                        if (ObstDis < TargDis)
                        {
                            CanDetect = true;
                        }
                    }
                    if (CanDetect)
                        AttSysManTarget.Add(target);
                }
            }
        }

        if (AttSysManTarget.Count > 0)
        {
            // Find nearest target without sorting to reduce CPU (O(n) instead of O(n log n))
            float bestDist = float.MaxValue;
            GameObject bestT = null;
            for (int i = 0; i < AttSysManTarget.Count; i++)
            {
                float d = Vector2.Distance(AttSysManTarget[i].transform.position, transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    bestT = AttSysManTarget[i];
                }
            }
            Target = bestT;
        }
        else
            Target = null;
    }

    public bool MovRightLeft, IsObstFlip;
    public bool  IsCantAtt, StartMovApart;
    public float MovApartRate;

    private void CantAttSys(ActionsInRange AttDet, Transform ObjToStartDet)
    {
        float CantAttrange = AttDet.CantAttRange;
        Vector2 FollPos = Vector2.zero;

        if (StartMovApart)
        {
            if (!MovRightLeft)
            {
                RaycastHit2D rightDet = Physics2D.Raycast(ObjToStartDet.position, Vector2.right, CantAttrange, AttDet.ObstLayers);

                if (rightDet.collider != null)
                {
                    Vector2 Pos = new Vector2(ObjToStartDet.position.x + CantAttrange, ObjToStartDet.position.y);
                    RaycastHit2D rightBox = Physics2D.BoxCast(Pos, BoxCol.size, 0, Vector2.right, 1, AttDet.ObstLayers);
                    if (rightBox.collider != null)
                    {
                        IsObstFlip = true;
                        MovRightLeft = true;
                    }
                }
            }
            if (MovRightLeft)
            {
                RaycastHit2D LeftDet = Physics2D.Raycast(ObjToStartDet.position, Vector2.left, CantAttrange, AttDet.ObstLayers);

                if (LeftDet.collider != null)
                {
                    Vector2 Pos = new Vector2(ObjToStartDet.position.x + CantAttrange, ObjToStartDet.position.y);
                    RaycastHit2D rightBox = Physics2D.BoxCast(Pos, BoxCol.size, 0, Vector2.right, 1, AttDet.ObstLayers);
                    if (rightBox.collider != null)
                    {
                        IsObstFlip = true;
                        MovRightLeft = false;
                    }
                }
            }

            Vector2 PosMinus = new Vector2(ObjToStartDet.position.x - CantAttrange, ObjToStartDet.position.y);
            Vector2 PosPlus = new Vector2(ObjToStartDet.position.x + CantAttrange, ObjToStartDet.position.y);
            if (!IsObstFlip)
            {
                if (Target.transform.position.x > transform.position.x)
                    FollPos = PosMinus;
                else
                    FollPos = PosPlus;
            }

            //Local Scale TFacing Pos Issues
            NewTarget.transform.parent = this.transform;
            NewTarget.transform.position = FollPos;
            GetData(ObjectTag).EneAtt.MovBackSys(NewTarget, true, true);
        }
    }


    GameObject UpDownDet;
    public bool IsUpDown;
    // Ajoutez ces champs (par exemple apr�s la d�claration de EneXNPCAttData)
    private int[] _onRangeIndices = new int[0];
    private int[] _randomRangeIndices = new int[0];
    private void UpDownMovApart(ActionsInRange AttDet)
    {
        float YPos = 0;
        if (Target.transform.position.y > transform.position.y)
            YPos = Target.transform.position.y + 2;
        else
            YPos = Target.transform.position.y - 2;
        Vector2 Pos = new Vector2(transform.position.x, YPos);
        UpDownDet.transform.position = Pos;
        UpDownDet.transform.parent = this.transform;

        GetData(ObjectTag).EneAtt.MovBackSys(UpDownDet, true, false);
        IsUpDown = true;
    }

    private void OnDrawGizmos()
    {
        ActionsInRange RangeData = DemoAttData.RangeData;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position, RangeData.AttackRange);
        if (RangeData.IsCantAttRan)
        {
            Gizmos.DrawWireSphere(transform.position, RangeData.CantAttRange);
            Gizmos.DrawWireSphere(transform.position, RangeData.MovBackRange);
        }

        if (RangeData.IsGrouAttRange)
        {
            Vector2 UpPos = new Vector2(transform.position.x, transform.position.y + RangeData.UpDownLimVal);
            Vector2 DownPos = new Vector2(transform.position.x, transform.position.y - RangeData.UpDownLimVal);

            Vector2 LineRange = new Vector2(transform.position.x + RangeData.AttackRange,
                transform.position.y + RangeData.UpDownLimVal);
            Vector2 DownLineRange = new Vector2(transform.position.x + RangeData.AttackRange,
                transform.position.y - RangeData.UpDownLimVal);

            Gizmos.DrawLine(UpPos, LineRange);
            Gizmos.DrawLine(DownPos, DownLineRange);
        }
        foreach(AttackTypeDet Det in DemoAttData.attackDet)
        {
            foreach(AttDataClass Class in Det.AttDatas)
            {
                if (Class.attackType == AttackType.PhysicalDamage)
                {
                    PhyDamDet PhyDam = Class.PhyDamDetails;

                    Gizmos.DrawWireCube(BoxCol.bounds.center + transform.right * transform.localScale.x * PhyDam.FirstcolliderDistance, new Vector3(BoxCol.bounds.size.x
                        * PhyDam.FirstDetRange.x, BoxCol.bounds.size.y * PhyDam.FirstDetRange.y, BoxCol.bounds.size.z));
                }
            }
        }
    }

    private void BuildRangeIndices()
    {
        if (EneXNPCAttData == null || EneXNPCAttData.attRangeData == null)
        {
            _onRangeIndices = new int[0];
            _randomRangeIndices = new int[0];
            return;
        }

        var onList = new List<int>();
        var randList = new List<int>();
        for (int i = 0; i < EneXNPCAttData.attRangeData.Length; i++)
        {
            var item = EneXNPCAttData.attRangeData[i];
            if (item == null) continue;
            if (item.RangeSys == RangeTypeSys.OnRangeSys) onList.Add(i);
            else if (item.RangeSys == RangeTypeSys.RandomRangeSys) randList.Add(i);
        }

        _onRangeIndices = onList.ToArray();
        _randomRangeIndices = randList.ToArray();
    }
}
