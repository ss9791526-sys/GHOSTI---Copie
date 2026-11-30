using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using static EnemuAttData;
using static PlayerManager;

public class Projectile : MonoBehaviour
{
    public enum BulletTypeSys
    {
        Player,
        Enemy
    }

    public enum ProjectileType
    {
        NormalBullet,
        ThrowingBull,
        InRangeBullEff,
        DamPerDistance,
        BackToPlayerBull,
        PumpingEneToEne,
        PumpingBullet,
        DurEffBullType
    }

    public enum MultipleBullType
    {
        HitToInst,
        TimeToInst,
        TimeXHitToInst
    }

    public enum MultipleBullInstHitType
    {
        HitBull,
        NotHiBull
    }

    public enum IncrXDecrType
    {
        IncreasePerDis,
        DecreasePerDis
    }

    public enum BullFollowSys
    {
        NormalBull,
        FollowTargBull
    }

    public enum HitTag
    {
        Ground, Player, Enemy, InGameObj
    }

    public float SpeAttVal;

    public bool IsHit;

    [SerializeField] private ProjectileType BulletType;
    [SerializeField] private HitTag[] HitTargets ,DestXObstObjLayers, GrassLayer;
    [SerializeField] private float speed = 20f, LifeTime;
    [SerializeField] private GameObject HitEff, HitTargEff;
    [SerializeField] private AudioClip HitSFX, HitTargSFX;
    ObjsDataScrObj CharaData;

    [SerializeField] private BulletTypeSys bulletType;
    [Header("Only For Enemy Bull Type")]
    [SerializeField] LvlAudioManagement.SlowMotData slowMotData;

    [Space]
    [SerializeField] private BullFollowSys BullFollSys;
    [SerializeField] float FollowRate;

    [Space]
    [SerializeField] private bool IsDestIGameObjs;

    [Header("Follow Bull Section")]
    [SerializeField] FollowType FollowTargetType;
    GameObject FollTarget;

    public GameObject MC;
    public int damage;
    int ObjLvl;

    public PlayerAttack playerAtt;
    public PlayerData playerData;
    private EnemyAttack EnemyAtt;

    private Rigidbody2D rb;

    public List<GameObject> HitObjs = new List<GameObject>();
    bool IsHitting;

    // Enemy Knock Data
    [SerializeField] private EnemyData.KnockingDet KnockDet;

    [Header("InGame Effect System")]
    [SerializeField] string HitObjEff, DestObjEff;

    [Header("Effect Section")]
    [SerializeField] EnemuAttData EffData;
    [SerializeField] bool IsStickToObj, IsCallInDest;

    [Header("MulTiple Bullets Inst X Hit Multiple Bullets Inst")]
    [SerializeField] private MultipleBullType BullType;
    [SerializeField] private MultObjectData[] MulObjsPefab;
    private GameObject HitTarg;

    [Header("Pumping Bullet Effect")]
    public Vector2 direction = Vector2.one;
    private bool IsPump;

    [Header("Long Range Bullet")]
    [SerializeField] private IncrXDecrType DisBullType;
    [Range(0, 10)]
    [SerializeField] float DisMultiplier;
    [Range(0, 10)]
    [SerializeField] float SpeAttPorMultiplier;
    private int AddDam;
    public float AddSpeAttPor;
    public float AddDamRate = .1f, DamRate;

    [Header("Back To Player Bullet Section")]
    [SerializeField] private float WaitTime;
    private bool BackLock, BackToLock;

    [Header("In Range Bull Eff Type")]
    [SerializeField] private Vector2 DetRange;
    [SerializeField] float CollDis;

    [System.Serializable]
    public class MultObjectData
    {
        public GameObject Object;
        public Transform ObjPos;

        public GameObject HitEff;
        public AudioClip HitSFX;
    }

    [Header("Dur Eff Bull Type")]
    [SerializeField] private float EffRate;

    [Header("Pumping Ene To Ene Bull Section")]
    [SerializeField] PumpingEneClass[] PumpingEneData;
    public float ChangeEneDel, ChangeEneDelCount;
    bool IsChange;
    Vector2 HitObj;
    public int HitRate;
    public float  LifeTimeAft;
    private int BaseDam;
    public List<GameObject> PumpHitObjs = new List<GameObject>();

    [System.Serializable]
    public class PumpingEneClass
    {
        [Range(0, 1)]
        public float IncrXDecrVal;
        public FollowType followType;
        public IncrXDecrType incrXDecrType;
    }

    [Header("Stick To Obj Bull Type")]
    [SerializeField] private ZoneEffectsSys StickToObjEff;

    public enum FollowType
    {
        Player,
        Enemies
    }

   public void OnDisable()
   {
      HitObjs.Clear();
      HitTarg = null;
   }

    private void PlaySFX(AudioClip Clip)
    {
        CallPoolObject("SFX", transform.position, Quaternion.identity, true, Clip);
    }

    public void NotInRoomDestProj()
    {
        BoxCol.enabled = false;
    }

    private GameObject CallPoolObject(string Tag, Vector2 Pos, Quaternion Rot, bool IsSfxObj = false,AudioClip Clip = null)
    {
        return PlayerManager.instance.CallPoolObject(Tag, Pos, Rot, IsSfxObj, Clip);
    }

    private Queue<GameObject> AddPoolObject(string Tag, GameObject Object, bool IsSFXXVFXObj)
    {
        return PlayerManager.instance.AddPoolObject(Tag, Object, 80, IsSFXXVFXObj);
    }

    private ObjectData GetDataObj(GameObject ObjData)
    {
        return PlayerManager.instance.GetPoolObjectInGameData(ObjData);
    }

    //-----------Setting Damage--------------

    EnemuAttData.AttackSys AttSys;
    bool IsPlayerBull;
    string ObjKey;

    public void SetData(string Key)
    {
        ObjKey = Key;
        rb = GetComponent<Rigidbody2D>();

        BoxCol = GetComponent<BoxCollider2D>();

        AddPoolObject(Key + "HitEff", HitEff, true);
        AddPoolObject(Key + "TargHitEff", HitTargEff, true);
        ObjScale = transform.localScale;
        BaseSpeed = speed;
        BaseLifeTime = LifeTime;
        EffData.Initialize(this.gameObject, Key + "EffectData", null);
    }


    //========For Hit Mult Targets Section===============
    string ObjTag;
    bool IsHitMultObjTag;
    EnemuAttData attData;
    Vector2 ObjScale;
    float BaseSpeed, BaseLifeTime;
    public void SetPoolBullData(ObjsDataScrObj ObjData, GameObject BullMC, int objLvl, EnemyAttack enemyAtt, bool IsMultTarg = false, string MultTarTag = "", EnemuAttData AttData = null,
        bool IsPlayerBool = false, PlayerData plaData = null, float SpeAttAddPor = 0,  PlayerAttack PlaAtt = null, AttackSys AttType = AttackSys.none)
    {
       // StartScanSystem();
        SpeAttVal = SpeAttAddPor;
        playerData = plaData;
        playerAtt = PlaAtt;
        ObjLvl = objLvl;
        CharaData = ObjData;

        AttSys = AttType;
        MC = BullMC;

        attData = AttData;
        IsHitMultObjTag = IsMultTarg;
        ObjTag = MultTarTag;
        if (IsMultTarg)
            AttData.AddMulTarg(MultTarTag, this.gameObject);

        if (!IsPlayerBool)
            EnemyAtt = enemyAtt;

        if (!IsMulBull)
            if (AttSys == AttackSys.SpecialAttack)
                damage = CharaData.InGameSpeAttDamVal;
            else
                damage = CharaData.InGameDamVal;

        //AddProjeSpped Eff
        float Speed = BaseSpeed;
        float AddSpeed = (Speed * (1 + CharaData.AddProjSpeed));

        float AddLifeTime = BaseLifeTime;
        float LifeTi = AddLifeTime * (1 + CharaData.AddAttXProjeDur);
        float DistCal = (LifeTi * AddSpeed) / Speed;

        Vector2 Scale = ObjScale;
        transform.localScale = new Vector2(Scale.x * (1 + CharaData.AddAttXProjRangeEff), Scale.y * (1 + CharaData.AddAttXProjRangeEff));

        float GetSpeed = BaseSpeed;
        speed = GetSpeed * (1 + CharaData.AddProjSpeed);
        LifeTime = DistCal;
        rb.linearVelocity = transform.right * speed;

        BoxCol.enabled = true;

        if (BulletType == ProjectileType.DamPerDistance)
        {
            CalculingAddDam();
        }
        if (BullFollSys == BullFollowSys.FollowTargBull)
            FollowObjBullSys();
        if (BulletType == ProjectileType.ThrowingBull)
            rb.gravityScale = 1 + (speed / 100);
        else rb.gravityScale = 0;


            LifeTimeAft = LifeTime;
        BaseDam = damage;
    }
    BoxCollider2D BoxCol;  

    private void StartScanSystem()
    {
        if(BoxCol != null)
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.useTriggers = false;

            Collider2D[] results = new Collider2D[20];

            int count = BoxCol.Overlap(filter, results);

            for (int i = 0; i < count; i++)
            {
                var other = results[i];
                if (other == null) continue;
                //if(other.gameObject == PlayerManager.instance.GetRoomData().gameObject) PlayerManager.instance.GetRoomData().ProjInRoom(this.gameObject);
            }

        }
    }


    private void FollowObjBullSys()
    {
        List<GameObject> Targets = new List<GameObject>();
        List<GameObject> InRangeTar = new List<GameObject>();

        if (FollowTargetType == FollowType.Player)
            Targets = PlayerManager.instance.GetPlayersInGame();
        else if (FollowTargetType == FollowType.Enemies)
            Targets = PlayerManager.instance.GetEnemiesInGame();

        if (Targets.Count > 0)
        {
            for(int i = 0; i < Targets.Count; i++)
                InRangeTar.Add(Targets[i].gameObject);

            InRangeTar.Sort(SortingPos);
        }

        if (InRangeTar.Count > 0)
        {
            InvokeRepeating("FollowTarg", 0, FollowRate);
        }
    }

    private void FollowTarg()
    {
        Vector2 n1 = transform.position;
        Vector2 n2 = FollTarget.transform.position;

        float Rot = Mathf.Rad2Deg * (Mathf.Atan2(n2.y - n1.y, n2.x - n1.x));
        transform.localRotation = Quaternion.Euler(0, 0, Rot);
    }

    private void Update()
    {
        LvlAudioManagement.instance.DoSlowMotion(1, this.gameObject, slowMotData);

        if (BulletType == ProjectileType.DamPerDistance)
        {
            AddingDam();
        }
        else if (BulletType == ProjectileType.BackToPlayerBull)
            BackTo();
        if (BulletType != ProjectileType.ThrowingBull)
        {
            LifeTime -= Time.deltaTime;
            if (LifeTime <= 0)
            {
                DestroyObj(transform.position, true);
            }
        }

        if (IsChange)
        {
            ChangeEneDelCount += Time.deltaTime;
            if(ChangeEneDel < ChangeEneDelCount)
            {
                IsChange = false;
                ChangeEneDelCount = 0;
            }
            else
            {
                transform.position = HitObj;
                LifeTime = LifeTimeAft;
            }
        }
    }


    //--------------RotatingBullet----------------

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (BackLock)
            if (collision.gameObject == MC.gameObject)
            {
                DestroyObj(transform.position, true);
                return;
            }


        ObjectData Data = PlayerManager.instance.GetPoolObjectInGameData(collision.gameObject);

        EffectCheck(collision.gameObject);
    }

    private void EffectCheck(GameObject Target)
    {
        bool BoxHitTarg = false;
        if(HitTargets.Length > 0)
          for (int i = 0; i < HitTargets.Length; i++)
            if (Target.CompareTag(HitTargets[i].ToString()))
                BoxHitTarg = true;


        bool DestHit = false;
        if(DestXObstObjLayers.Length > 0)
          for (int i = 0; i < DestXObstObjLayers.Length; i++)
            if (Target.CompareTag(DestXObstObjLayers[i].ToString()))
                DestHit = true;

        if (BoxHitTarg)
        {
            GameObject HitObj = Target;

            bool CantHit = false;
            if(HitObj == MC.gameObject)
                CantHit = true;

            //ForInst In Hit Bull Ttype
            if (HitObj == HitTarg)
               CantHit = true;

            //Check If the Hit Obj Is Already Damaged By The Projectile If Yes Return The Script

            if (BigRangeSys(HitObj))
               CantHit = true;
            //Check If the Hit Obj Is Already Damaged By The Projectile If Yes Return The Script

            if (HitObjs.Count > 0)
            {
                for (int i = 0; i < HitObjs.Count; i++)
                {
                    if (HitObj.gameObject == HitObjs[i])
                        CantHit = true;
                }
            }

            if (!CantHit)
            {
                HitObjs.Add(HitObj);

                CallPoolObject(ObjKey + "TargHitEff", transform.position, Quaternion.identity);

                PlaySFX(HitTargSFX);

                if (IsStickToObj)
                    EffData.transform.parent = this.transform;
                EffData.StartAttacking(damage, ObjLvl, CharaData, MC, Target, playerData, playerData, playerAtt, playerAtt, SpeAttVal, true);

                if (GetDataObj(Target) != null)
                {
                    if (bulletType == BulletTypeSys.Player)
                    {
                        EnemyHealth EneHp = GetDataObj(Target).EneHp;
                        if (EneHp != null)
                            EneHp.AttCloseGhostMode();
                    }
                    else if (bulletType == BulletTypeSys.Enemy)
                    {
                        Health Hp = GetDataObj(Target).Hp;
                        if (Hp != null)
                            Hp.AttCloseGhostMode();
                    }
                }

                if (BulletType == ProjectileType.PumpingEneToEne)
                {
                    PumpingEneSys(HitObj, transform.position);   // Return If The Target Is == To Hit Enemy

                }

                else if (BulletType == ProjectileType.PumpingBullet)
                    if (!IsPump)
                        IsPump = true;

                IsHitting = true;
                if (playerAtt != null)
                    playerAtt.InGameEffectCall(HitObjEff);

                if (DestHit)
                 {
                    if (BulletType == ProjectileType.BackToPlayerBull)
                    {
                       if (!BackLock)
                        DestroyObj(transform.position);
                    }
                    else DestroyObj(transform.position);
                 }
                 return;

            }
        }

        if (DestHit)
        {
            if (BulletType == ProjectileType.BackToPlayerBull)
            {
                if (!BackLock)
                    DestroyObj(transform.position, true, Target);
            }
            else DestroyObj(transform.position, true, Target);
        }
    }

    //-------------Multiple Bullet Bullet Type---------

    private void HitMultipleBullInstSys(GameObject HitTarg)
    {
        for (int i = 0; i < MulObjsPefab.Length; i++)
        {
            int bullNum = BullNum;
            int maxBull = MaxMulBullNum;
            int DataNum = bullNum + maxBull;

            GameObject Bull = CallPoolObject(CharaData.ObjNameKey + BulletType + DataNum, MulObjsPefab[i].ObjPos.position, MulObjsPefab[i].ObjPos.rotation);

            PlayerManager.instance.GetPoolObjectInGameData(Bull);
            Projectile Proj = PlayerManager.instance.GetPoolObjectInGameData(Bull).Proj;
          //  Proj.SetPoolBullData(MC, ObjLvl, EnemyAtt, false, "", null, IsPlayerBull,playerData, SpeAttVal, playerAtt, AttSys);
            Proj.SetHitTarg(HitTarg, damage / MulObjsPefab.Length);
        }
    }

    int BullNum, MaxMulBullNum;
    bool IsMulBull;
    public void SetHitTarg(GameObject HitObj, int DamVal)
    {
        HitTarg = HitObj;
        damage = DamVal;
        IsMulBull = true;
    }

    public void SetMulBullData(int MaxBull, int bullNum)
    {
        BullNum = bullNum;
        MaxMulBullNum = MaxBull;
    }

    // --------------Long Range Bullet------------------------

    private void CalculingAddDam()
    {
        float lifeTime = LifeTime;
        int Dam = damage;
        int addDam = (int)Mathf.Floor(Dam * DisMultiplier);
        AddDam = (int)Mathf.Floor((addDam / lifeTime) * AddDamRate);

        float SpeAtt = SpeAttVal;
        int addPor = (int)Mathf.Floor(SpeAtt * SpeAttPorMultiplier);
        AddSpeAttPor = (int)Mathf.Floor((addPor / lifeTime) * AddDamRate);
    }

    private void AddingDam()
    {
        DamRate += Time.deltaTime;

        if (DamRate >= AddDamRate)
        {
            if (DisBullType == IncrXDecrType.IncreasePerDis)
            {
                damage += AddDam;
                SpeAttVal += AddSpeAttPor;
            }
            else
            {
                damage -= AddDam;
                SpeAttVal -= AddSpeAttPor;
            }
            DamRate = 0;
        }
    }

    //---------------Stick and Explo Section---------

    //========================= Pumping Effect===================

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsPump)
        {
            Vector2 Reflect = collision.contacts[0].normal;
            direction = Vector2.Reflect(direction, Reflect);
            transform.right = direction;
            rb.linearVelocity = transform.right * speed;
        }
    }

    //--------------------------Back To Player Bullet Type System---------------------

    private void BackTo()
    {
        if (BackToLock)
        {
            LifeTime = LifeTimeAft;
            if (!BackLock)
            {
                rb.bodyType = RigidbodyType2D.Static;
                WaitTime -= Time.deltaTime;
                if (WaitTime <= 0)
                {
                    BackLock = true;
                    if (HitObjs != null)
                        HitObjs.Clear();
                    BackToLock = false;

                    Vector2 n1 = transform.position;
                    Vector2 n2 = MC.transform.position;
                    float Rot = Mathf.Rad2Deg * (Mathf.Atan2(n2.y - n1.y, n2.x - n1.x));

                    transform.position = Vector2.MoveTowards(transform.position, MC.transform.position, speed * Time.deltaTime);
                    transform.localRotation = Quaternion.Euler(0, 0, Rot);

                    GameObject Obj = CallPoolObject(ObjKey, transform.position, transform.rotation);
                    PlayerManager.instance.GetPoolObjectInGameData(Obj).Proj.BackToPlayer();
                    PlayerManager.instance.GetPoolObjectInGameData(Obj).Proj.SetPoolBullData(CharaData, MC, ObjLvl, EnemyAtt,
                        IsHitMultObjTag, ObjTag, attData, IsPlayerBull, playerData, SpeAttVal, playerAtt, AttSys);

                    PlayerManager.instance.DisableObject(this.gameObject, false);
                }
            }
        }
        if (BackLock)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;

            if (rb.linearVelocity.x > 0)
                transform.rotation = Quaternion.Euler(0, 0, 0);
            else
                transform.rotation = Quaternion.Euler(0, 180, 0);


            Vector2 n1 = transform.position;
            Vector2 n2 = MC.transform.position;
            float Rot = Mathf.Rad2Deg * (Mathf.Atan2(n2.y - n1.y, n2.x - n1.x));

            transform.position = Vector2.MoveTowards(transform.position, MC.transform.position, speed * Time.deltaTime);
            transform.localRotation = Quaternion.Euler(0, 0, Rot);
        }
    }

    public void BackToPlayer()
    {
        BackLock = true;
    }

    //-----------------------Pumping Enemy To Enemy Bullet Sys--------------------

    private void PumpingEneSys(GameObject HitEne, Vector2 HitPos)
    {
        SearchingForNextEne(HitPos, HitEne);
    }

    private void SearchingForNextEne(Vector2 HitPos, GameObject HitEne)
    {
        if (PumpingEneData.Length <= HitRate)
        {
            DestroyObj(HitPos);
            return;
        }
        else
        {
            SetTarg(HitEne, PumpingEneData[HitRate]);
            PumpingEneClass Class = PumpingEneData[HitRate];
            int Basedam = BaseDam;
            int DamMul = (int)Mathf.Ceil(Basedam * Class.IncrXDecrVal);
            if (Class.incrXDecrType == IncrXDecrType.IncreasePerDis)
                damage += DamMul;
            else
                damage -= DamMul;

            LifeTime = LifeTimeAft;
            HitRate++;
            IsChange = true;
            HitObj = HitPos;
        }
    }

    private void SetTarg(GameObject HitEne, PumpingEneClass Class)
    {
        List<GameObject> Enemy = PlayerManager.instance.GetEnemiesInGame();
        List<GameObject> Players = PlayerManager.instance.GetPlayersInGame();

        FollowType followType = Class.followType;
        if (Enemy.Count > 0 || Players.Count > 0)
        {

            if (followType == FollowType.Player)
            {
                for (int i = 0; i < Players.Count; i++)
                    PumpHitObjs.Add(Players[i].gameObject);
            }
            else if(followType == FollowType.Enemies)
                for (int i = 0; i < Enemy.Count; i++)
                    PumpHitObjs.Add(Enemy[i].gameObject);

            PumpHitObjs.Sort(SortingPos);

            for (int i = 0; i < PumpHitObjs.Count; i++)
                if (PumpHitObjs[i].gameObject == HitEne)
                    PumpHitObjs.Remove(PumpHitObjs[i]);

            if(PumpHitObjs.Count > 0)
            {
                Vector2 n1 = transform.position;
                Vector2 n2 = PumpHitObjs[0].gameObject.transform.position;
                float Rot = Mathf.Rad2Deg * (Mathf.Atan2(n2.y - n1.y, n2.x - n1.x));

                transform.rotation = Quaternion.Euler(0, 0, Rot);
            }
            transform.position = transform.position;
        }
        else
        {
            if(HitEne.transform.position.x < transform.position.x)
            {
                transform.localRotation = Quaternion.Euler(0, 180, 0);
            }
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        rb.linearVelocity = transform.right * speed;
    }

    private int SortingPos(GameObject PosA, GameObject PosB)
    {
        float DistanceA = Vector2.Distance(PosA.gameObject.transform.position, transform.position);
        float DistanceB = Vector2.Distance(PosB.gameObject.transform.position, transform.position);

        return DistanceA.CompareTo(DistanceB);
    }

    //------------------BigRange Damage Sys------------------

    private bool BigRangeSys(GameObject HitEne)
    {
        return attData.CheckIsHitTarg(ObjTag, HitEne);
    }


    private void DestroyObj(Vector2 HitPos, bool IsDestObj = false, GameObject Target = null)
    {
        bool CantDest = false;
        if(BulletType == ProjectileType.BackToPlayerBull)
        {
            if (!BackLock)
            {
                BackToLock = true;
                CantDest = true;
            }
        }

        //Bullet With BackToPlayer Type Will Instan The Same Object That Return To MC
        if (!CantDest)
        {
            if (playerAtt != null)
                playerAtt.InGameEffectCall(DestObjEff);

            if (IsDestObj)
            {
                 GameObject Tar = Target;
                if(Tar == null) Tar = this.gameObject;
                if (IsCallInDest)
                    EffData.StartAttacking(damage, ObjLvl, CharaData, MC, Target, playerData, playerData, playerAtt, playerAtt, SpeAttVal, true);
                //CallPoo
                PlaySFX(HitSFX);

                CallPoolObject(ObjKey + "HitEff", HitPos, Quaternion.identity);
            }

            if (IsHitMultObjTag)
                attData.RemoveMultTarObj(this.gameObject);

            PlayerManager.instance.DisableObject(this.gameObject, false);
        }
    }

}
