using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Linq;
using UnityEngine.UI;
using static EnemuAttData;
using static InGameMiss;

public class InGameEffObjSys : MonoBehaviour
{
    public int ObjVal = 1;
    public bool InRange;
    BoxCollider2D BoxCol;
    PauseLvlMan PauseMan;

    [SerializeField] private ObjsDataScrObj ObjData;

    [Space]
    [SerializeField] private bool IsEffPerTime;
    [SerializeField] private float EffDur;
    private float EffDurCount;

    [Space]
    [SerializeField] AudioClip ObjSFX;
    [SerializeField] GameObject ObjEff;
    public List<GameObject> InRangeObjs = new List<GameObject>();


    [Header("Dest Objs Eff")]
    [SerializeField] AudioClip DestSFX;
    [SerializeField] GameObject DestEff;
    [Space]
    [SerializeField] bool IsDropItems;
    [SerializeField] List<DropObjectData> DropItems = new List<DropObjectData>();
    [Space]
    [SerializeField] private bool CanRespawn;
    [SerializeField] private GameObject RespEff;
    [SerializeField] private AudioClip RespSFX;
    [SerializeField] float RespawnRate;
    private int MaxHit;
    private Slider DestSlider;
    private bool IsHit;
    //For Slider Show Del
    private float HitTimeCount, HitTime = 10f;

    public float RateCount;
    bool StartResp;

    [System.Serializable]
    public class DropObjectData
    {
        public GameObject DropObj;
        [Range(0, 1)]
        public float DropRate;
    }

    [Header("Eff Type")]
    [SerializeField] ObjType Objtype;

    [Header("Star Eff Type")]
    [SerializeField] GameObject GetStarEff;
    [SerializeField] InGameMiss StarMiss;
    public string StarKey;

    [Header("Only For Wind Add Force")]
    [SerializeField] EffectDir WindDir;
    [SerializeField] float WindSpeedEff;
    Vector2 WindVect;
    GameObject InWindEff;

    [Header("Only For Self Effect")]
    [SerializeField] private Sprite EffImg;
    [SerializeField] ZoneEffectsSys SelfEff;
    [SerializeField] int EffBaseVal;

    [Header("Only For Dash Eff Type")]
    [SerializeField] float DashDur;
    [SerializeField] float DashPower;
    [SerializeField] EffectDir DashDir;

    [Header("Eff Type == JumpPadEff")]
    [SerializeField] EffectDir DirType;
    [SerializeField] float JumpVal;
    Vector3 JumpDir;
    GameObject JumpPadEff;

    [Header("Eff Type == Grass Effect")]
    [SerializeField] private ZoneEffectsSys GrassDiEff;
    [SerializeField] LayerMask ObjInterGrassEff;
    public Material GrassMat;
    ParticleSystemRenderer EffMAT;

    public float Speed, Scale, Strenght;
    private float StaSpeed, StaScale, StaStren;
    public float GrassEffCount;
    public bool StartGrassEff;
    public bool StopDisappear;

    [Header("Slow Motion Section")]
    [SerializeField] private float SlowMotDur;
    private GameObject Player;
    private bool IsSlowRange;

    [Header("Eff Type == PressButtAction")]
    [SerializeField] bool IsClickEvent;
    [SerializeField] private UnityEvent ClickEvent;

    [SerializeField] bool IsGetRew;
    [SerializeField] List<LevelCounter.RewData> RewList = new List<LevelCounter.RewData>();

    [SerializeField] bool GetInGameItem;
    [SerializeField] string ItemNameKey;
    [SerializeField] private Sprite ItemSprite;
    [Space]
    [SerializeField] string ClickDesc;

    [Header("Eff Type == TransfEff")]
    [SerializeField] float TranspForce;
    [SerializeField] float UpDashFor, UpDashDur;
    [SerializeField] GameObject TrailPosObj;
    [SerializeField] LineRenderer ObjLine;
    [SerializeField] LayerMask ObstLayer;
    GameObject EffVFX;

    [Header("Transform To Pos Eff")]
    [SerializeField] Transform TransformPos;
    [SerializeField] float TransfRate;
    bool StartTrans;
    float TransTime;

    [Header("Fall Obj Type")]
    [SerializeField] float TimeToFall;
    [SerializeField] Collider2D ObjCollToFall;
    [SerializeField] PlatformEffector2D Effector;
   [SerializeField] private MovingObjsSys ObjToFall;
    GameObject FallObj;

    [Header("OnTrigger Type")]
    [SerializeField] UnityEvent TriggerEvent = new UnityEvent();

    public enum ObjType
    {
        none,
        AddJumpVal,
        SelfEff,
        StarObj,
        WindAddForce,
        DashEffObj, JumpPadEff, GrassEff, SlowMot, PressButEff, TranspEff, TransformToPos, FallObj, OnTriggerType
    }

    public enum EffectDir
    {
        up,
        down,
        left,
        right
    }

    [System.Serializable]
    public class DestObjData
    {
        public bool IsDestWithPerm;

        [Header("Effects")]
        public AudioClip HitSFX;
        public int MaxHitAttToDest;
        public Slider HitObjSlider;

        [Header("Drop Items Type")]
        public bool IsDropItems;
        public GameObject[] ItemsToDrop;

        [Header("InitializeEff")]
        public bool IsInitEff;
        public EnemuAttData Effect;
    }

    public void SetObjVal(int Val)
    {
        ObjVal = Val;
    }

    private void SetAnim(string AnimTag, UnityEvent FinEvent = null)
    {
        IEnumerator WaitEvent(UnityEvent Event)
        {
            yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
            Event.Invoke();
        }

        if(anim != null) anim.CrossFade(AnimTag, 0f);

        if (FinEvent != null) StartCoroutine(WaitEvent(FinEvent));
    }

    Animator anim;
    Sprite ObjSprite;
    InGameMissionsMan MissMan;

    public void Start()
    {
        if (anim == null)
            anim = GetComponent<Animator>();
        if(BoxCol == null)
            BoxCol = GetComponent<BoxCollider2D>();
        if(PauseMan == null)
            PauseMan = FindObjectOfType<PauseLvlMan>();
        if (MissMan == null)
            MissMan = FindObjectOfType<InGameMissionsMan>();

        if (ObjSprite == null)
            if (TryGetComponent<Sprite>(out Sprite Sprite))
                ObjSprite = Sprite;

        if(ObjEff != null)
            AddPoolObject(ObjData.ObjNameKey + "Obj Eff", ObjEff.gameObject);
        if (DestEff != null)
            AddPoolObject(ObjData.ObjNameKey + "Dest Eff", DestEff.gameObject);
        if(RespEff = null)
            AddPoolObject(ObjData.ObjNameKey + "Resp Eff", RespEff.gameObject);

        if(DropItems.Count > 0)
        {
            for (int i = 0; i < DropItems.Count; i++)
            {
                Queue<GameObject> ObjsList = PlayerManager.instance.AddPoolObject(ObjData.ObjNameKey + "DropItem" + i, 
                    DropItems[i].DropObj, 5);

                for (int Num = 0; Num < ObjsList.Count; Num++)
                {
                    KnockObjEff Eff = ObjsList.ElementAt(Num).AddComponent<KnockObjEff>();
                    Eff.Initialize(false);
                }
            }
        }

        if (Objtype == ObjType.GrassEff)
        {
            GrassMat = new Material(this.GetComponent<ParticleSystem>().GetComponent<ParticleSystemRenderer>().material);
            EffMAT = this.GetComponent<ParticleSystem>().GetComponent<ParticleSystemRenderer>();
            EffMAT.material = GrassMat;

            StaSpeed = EffMAT.material.GetFloat("_WindSpeed");
            StaScale = EffMAT.material.GetFloat("_WindScale");
            StaStren = EffMAT.material.GetFloat("_WindStrenght");
        }
        else if (Objtype == ObjType.FallObj)
        {
            FallObj = this.gameObject;
        }
        else if (Objtype == ObjType.StarObj)
        {
            //Check If the Star is Already Collected, The Star Will be Destroyed
            bool StarColl = PlayerPrefs.GetInt(SceneManager.GetActiveScene().name + gameObject.name + StarKey) == 0 ? false : true;

            if (StarColl)
                Destroy(gameObject);
            else
            {
                AddPoolObject(ObjData.ObjNameKey + "GetStarEff", GetStarEff);
            }
        }
        else if (Objtype == ObjType.SelfEff)
        {
            PlayerManager.instance.AddPoolObjectSelfEffVers(SelfEff, ObjData.ObjNameKey);
        }

       PlayerManager.instance.AddObjData(this.gameObject, false);

        Col = GetComponent<Collider2D>();
    }

    private void AddPoolObject(string ObjectTag, GameObject Pref)
    {
        PlayerManager.instance.AddPoolObject(ObjectTag, Pref, 20, true);
    }

    private GameObject CallPoolObject(string ObjTag, Vector2 ObjPos, bool IsSFX, AudioClip Clip)
    {
        return PlayerManager.instance.CallPoolObject(ObjTag, ObjPos, Quaternion.identity, IsSFX, Clip);
    }

    private PlayerManager.ObjectData GetObjData(GameObject Tag)
    {
        return PlayerManager.instance.GetPoolObjectInGameData(Tag);
    }

    private void Update()
    {
        Player = PlayerManager.instance.GetMC();
        if (InRangeObjs.Count > 0 && !StartResp)
        {
            InGameEffect();
        }

        //For Grass Effect

        if (Objtype == ObjType.GrassEff)
        {
            //Grass Effect
            if (StartGrassEff)
            {
                float GrassDur = .5f;
                GrassEffCount += Time.deltaTime / 5;
                Speed += Time.deltaTime / 5;
                Scale += Time.deltaTime / 5;
                Strenght += Time.deltaTime / 5;

                EffMAT.material.SetFloat("_WindSpeed", Speed);
                EffMAT.material.SetFloat("_WindScale", Scale);
                EffMAT.material.SetFloat("_WindStrenght", Strenght);

                if (GrassEffCount >= GrassDur)
                {
                    GrassEffCount = 0;
                    Speed = StaSpeed;
                    Scale = StaScale;
                    Strenght = StaStren;
                    EffMAT.material.SetFloat("_WindSpeed", Speed);
                    GrassMat.SetFloat("_WindScale", Scale);
                    GrassMat.SetFloat("_WindStrenght", Strenght);
                    StartGrassEff = false;
                }
            }

            else
            {
                GrassEffCount = 0;
                Speed = StaSpeed;
                Scale = StaScale;
                Strenght = StaStren;

                EffMAT.material.SetFloat("_WindSpeed", Speed);
                EffMAT.material.SetFloat("_WindScale", Scale);
                EffMAT.material.SetFloat("_WindStrenght", Strenght);
            }
        }
        if (Objtype == ObjType.FallObj)
        {
            if (StartFall)
            {
                SetAnim("Fall");
                FallRate += Time.deltaTime;
                if (FallRate >= TimeToFall)
                {
                    ObjCollToFall.enabled = false;
                    Effector.enabled = false;
                    if (ObjToFall != null)
                    {
                        // if The Object Is Moving Object The In Obj Parent Will be null To Avoid Detroying Them
                        ObjToFall.IsFallObj(true);
                    }
                    StartFall = false;
                    FallRate = 0;
                    DestroyObj();
                }
            }
        }

        //Transf To Obj Eff Man
        TransfToObjMan();

        if (IsEffPerTime)
        {
            EffDurCount += Time.deltaTime;
            if (EffDurCount >= EffDur)
            {
                DestroyObj();
                EffDurCount = 0;
            }
        }

        //For Slider Dest System
        if (IsHit)
        {
            HitTimeCount += Time.deltaTime;
            if(HitTimeCount >= HitTime)
            {
                DestSlider.gameObject.SetActive(false);
                HitTimeCount = 0;
                IsHit = false;
            }
        }

        //For Respawn System

        if (StartResp)
        {
            RateCount += Time.deltaTime;
            //To Disable The Transport To Pos Eff
            CantTran = true;
            if(RateCount > RespawnRate)
            {
                if (RespEff != null)
                    CallPoolObject(ObjData.ObjNameKey + "Resp Eff", transform.position, false, null);
                if (RespSFX != null)
                    CallPoolObject("SFx", transform.position, true, RespSFX);

                if (Objtype == ObjType.FallObj)
                {
                    ObjCollToFall.enabled = true;
                    Effector.enabled = true;
                    if (ObjToFall != null)
                    {
                        // if The Object Is Moving Object The In Obj Parent Will be null To Avoid Detroying Them
                        ObjToFall.IsFallObj(false);
                    }
                }
                SetAnim("Respawn");
                BoxCol.enabled = true;
                StartResp = false;
                RateCount = 0;
                CantTran = false;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        bool InRange = false;

        PlayerManager.ObjectData objData = GetObjData(collision.gameObject);

        if (Objtype == ObjType.GrassEff)
        {
            GrassInterVFX();
        }

        if (!StartResp)
        {
            if (objData != null && Objtype == ObjType.GrassEff)
                if (objData.PointerData != null)
                    InRangeObjs.Add(collision.gameObject);

            if (collision.gameObject == Player)
                InRange = true;
            for (int i = 0; i < InRangeObjs.Count; i++)
            {
                if (InRangeObjs[i] == collision.gameObject)
                    return;
            }
        }

        if (InRange)
        {
            if (Objtype == ObjType.AddJumpVal)
            {
                GameObject Eff = CallPoolObject(ObjData.ObjNameKey + "Obj Eff", transform.position, false, null);
                CallPoolObject("SFX", transform.position, true, ObjSFX);
                SetAnim("Destroy");

                if (objData != null)
                    objData.Mov.AddJumpEff(Eff);
            }
            else if (Objtype == ObjType.DashEffObj)
            {
                GameObject Eff = CallPoolObject(ObjData.ObjNameKey + "Obj Eff", transform.position, false, null);
                Vector2 dir = Vector2.zero;

                if (DashDir == EffectDir.up)
                    dir = Vector2.up;
                else if (DashDir == EffectDir.down)
                    dir = Vector2.down;
                else if (DashDir == EffectDir.left)
                    dir = Vector2.left;
                else if (DashDir == EffectDir.right)
                    dir = Vector2.right;

                if (objData != null)
                {
                    objData.Mov.DashEffect(DashDur, DashPower, dir, Eff);
                    StartScanSystem();
                }
            }
            else if (Objtype == ObjType.JumpPadEff)
                JumpPadEff = null;
            else if (Objtype == ObjType.WindAddForce)
                InWindEff = null;
            else if (Objtype == ObjType.StarObj)
            {
                if (StarMiss != null)
                {
                    CallPoolObject(ObjData.ObjNameKey + "Dest Eff", transform.position, false, null);

                    CallPoolObject("SFX", transform.position, true, DestSFX);
                    SetAnim("Destroy");

                    GetStareffInst = CallPoolObject(ObjData.ObjNameKey + "GetStarEff", transform.position, false, null);
                    GetStareffInst.transform.parent = Player.transform;
                    GetStareffInst.transform.localPosition = Vector2.zero;

                    StarScr = GetObjData(Player).StarChallSys;
                    StarScr.StartEff(this);

                    UnityEvent GetStarMiss = new UnityEvent();
                    GetStarMiss.AddListener(StarCollected);
                    InGameMissionsMan.instance.SetInGameMiss(StarMiss, GetStarMiss);
                }
                else
                {
                    CallPoolObject(ObjData.ObjNameKey + "Dest Eff", transform.position, false, null);
                    CallPoolObject("SFX", transform.position, true, DestSFX);

                    SetAnim("Destroy");
                    StarCollected();
                }
            }
            else if (Objtype == ObjType.SelfEff)
            {
                UnityEvent Event = new UnityEvent();
                Event.AddListener(() => PlayerManager.instance.StartEff(SelfEff, EffBaseVal, this.gameObject, collision.gameObject, Player.transform.position));
                Event.AddListener(DestroyObj);
                PauseMan.ActionButtSet(Event, "_Start effect", "Start Effect" + gameObject.name, false, collision.gameObject, false, GetComponent<SpriteRenderer>().sprite);
            }
            else if (Objtype == ObjType.SlowMot)
            {
                if (!IsSlowRange)
                {
                    LvlAudioManagement.instance.DoSlowMotion(SlowMotDur, collision.gameObject);
                    IsSlowRange = true;
                }
            }
            else if (Objtype == ObjType.PressButEff)
            {
                UnityEvent Event = new UnityEvent();
                Event.AddListener(() => ClickEvent.Invoke());
                if(IsGetRew)
                    Event.AddListener(() => LevelCounter.instance.SetRewards(RewList, null, true));
                if(GetInGameItem)
                    Event.AddListener(() => InGameSpeItemsMan.instance.AddItem(ItemNameKey));

                PauseMan.ActionButtSet(Event, ClickDesc, ClickDesc, true, collision.gameObject, false, ItemSprite);
            }
            else if (Objtype == ObjType.TranspEff)
            {
                StartTranseff = false;
                CantTran = true;
            }
            else if (Objtype == ObjType.TransformToPos)
            {
                UnityEvent Event = new UnityEvent();
                Event.AddListener(() => PauseMan.TransToPoseff(TransformPos.position, Player));
                Event.AddListener(DestroyObj);
                PauseMan.ActionButtSet(Event, "_Transport", "Transport" + gameObject.name, false, collision.gameObject, false, GetComponent<SpriteRenderer>().sprite);

               // SetAnim("Transform");
               // StartTrans = true;
            }
            else if(Objtype == ObjType.OnTriggerType)
            {
                if (TriggerEvent != null)
                    TriggerEvent.Invoke();
                DestroyObj();
            }
            InRangeObjs.Add(collision.gameObject);
        }
    }

    public void DestroyObj()
    {
        if (DropItems.Count > 0)
            for (int i = 0; i < DropItems.Count; i++)
                if (DropItems[i].DropRate >= Random.Range(0, 1))
                    PlayerManager.instance.CallPoolObject(ObjData.ObjNameKey + "DropItem" + i, transform.position,
                        Quaternion.identity);

        if (DestSFX != null)
            CallPoolObject("SFX", transform.position, true, DestSFX);

        if (DestEff != null)
            CallPoolObject(ObjData.ObjNameKey = "Dest Eff", transform.position, false, null);
        if (Objtype == ObjType.PressButEff)
            PauseMan.ActionButtClose(ClickDesc, this.gameObject);
        else if (Objtype == ObjType.SelfEff)
        {
            PauseMan.ActionButtClose("Start effect" + gameObject.name, Player);
        }
        if (CanRespawn)
        {
            SetAnim("Destroy");
            BoxCol.enabled = false;
            RateCount = 0;
            StartResp = true;

        }
        else
        {
            InGameMissionsMan.instance.ObjectKilled(this.gameObject, null);
            UnityEvent DestEvent = new UnityEvent();
            DestEvent.AddListener(() => gameObject.SetActive(false));
            SetAnim("Destroy", DestEvent);
        }
      
        InRangeObjs.Clear();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        //Called Only One Time

        if (InRangeObjs.Count > 0)
        {
            for (int i = 0; i < InRangeObjs.Count; i++)
            {
                if (InRangeObjs[i] == collision.gameObject)
                {
                    InRangeObjs.Remove(collision.gameObject);

                    PlayerManager.ObjectData objData = GetObjData(collision.gameObject);

                    if (Objtype == ObjType.WindAddForce)
                    {
                        if (InWindEff != null)
                            PlayerManager.instance.DisableObject(InWindEff, false);
                        if (objData.Mov != null)
                            objData.Mov.WindAddJump(false, Vector2.right, WindSpeedEff);
                    }
                    else if (Objtype == ObjType.GrassEff)
                    {
                        if (objData.PlaAtt != null)
                            objData.PlaAtt.OnGrass(false);

                        if (!StopDisappear)
                            if (objData != null)
                                if (objData.PointerData != null)
                                    objData.PointerData.OnGrassEffect(false);
                    }
                    else if (Objtype == ObjType.PressButEff)
                    {
                        PauseMan.ActionButtClose(ClickDesc, collision.gameObject);
                    }
                    else if (Objtype == ObjType.SelfEff)
                    {
                        PauseMan.ActionButtClose("Start effect", collision.gameObject);
                    }
                    else if (Objtype == ObjType.SlowMot)
                    {
                        if (IsSlowRange)
                            if (collision.gameObject == Player)
                                IsSlowRange = false;
                    }
                    else if (Objtype == ObjType.TransformToPos)
                    {
                       // StartTrans = false;
                       // TransTime = 0;
                        SetAnim("Idle");

                        PauseMan.ActionButtClose("Transport" + gameObject.name, collision.gameObject);
                    }

                    else if (Objtype == ObjType.TranspEff)
                        CantTran = false;
                    break;
                }
            }
        }
    }

    //================Star Obj Type====================================

    GameObject GetStareffInst;
    StarGetSys StarScr;
    public void StarNotColl()
    {
         SetAnim("Idle");
        if (GetStareffInst != null)
            Destroy(GetStareffInst);
        Destroy(StarScr);

        MissMan.MissOutRoom(StarMiss);
    }

    public void StarCollected()
    {
        LvFinStarsCou.instance.AddStar();
        if (GetStareffInst != null)
            Destroy(GetStareffInst);
        if(StarScr != null)
            Destroy(StarScr);

        if(ObjEff != null)
        {
            GameObject destEff = CallPoolObject(ObjData.ObjNameKey + "Obj Eff", transform.position, false, null);
            destEff.transform.parent = Player.transform;
            destEff.transform.localPosition = Vector2.zero;
        }
        if(ObjSFX != null)
            CallPoolObject("SFX", Player.transform.position, true, ObjSFX);

        PlayerPrefs.SetInt(SceneManager.GetActiveScene().name + gameObject.name + StarKey, 1);
        gameObject.SetActive(false);
    }

    //========================Effect System =========================

    private void InGameEffect()
    {
        for (int i = 0; i < InRangeObjs.Count; i++)
        {
            GameObject collision = InRangeObjs[i];
            PlayerManager.ObjectData Data = GetObjData(InRangeObjs[i]);

            if(collision == Player)
            {
                if (Objtype == ObjType.WindAddForce)
                {
                    if (WindDir == EffectDir.up)
                        WindVect = Vector2.up;
                    else if (WindDir == EffectDir.down)
                        WindVect = Vector2.down;
                    else if (WindDir == EffectDir.right)
                        WindVect = Vector2.right;
                    else if (WindDir == EffectDir.left)
                        WindVect = Vector2.left;

                    if (Data != null)
                        if (Data.Mov != null)
                            if (Data.Mov.CanWindEff())
                            {
                                if(InWindEff == null)
                                {
                                    GameObject Eff = CallPoolObject(ObjData.ObjNameKey + "Obj Eff", transform.position, false, null);
                                    CallPoolObject("SFX", transform.position, true, ObjSFX);
                                    InWindEff = Eff;
                                    InWindEff.transform.parent = Player.transform;
                                    InWindEff.transform.localPosition = Vector2.zero;
                                }
                                Data.Mov.WindAddJump(true, WindVect, WindSpeedEff);
                            }
                }
                else if (Objtype == ObjType.FallObj)
                {
                    if (Player == collision.gameObject)
                    {
                        if (!StartFall)
                        {
                            PlayerManager.ObjectData objData = GetObjData(collision.gameObject);
                            if (objData != null)
                                if (objData.Mov != null)
                                    if (objData.Mov.IsOnFall())
                                        StartFall = true;
                        }
                    }
                }
                else if (Objtype == ObjType.JumpPadEff)
                {
                    if (DirType == EffectDir.up)
                        JumpDir = Vector2.up;
                    else if (DirType == EffectDir.down)
                        JumpDir = Vector2.down;
                    else if (DirType == EffectDir.right)
                        JumpDir = Vector2.right;
                    else if (DirType == EffectDir.left)
                        JumpDir = Vector2.left;

                    if (Data != null)
                        if (Data.Mov != null)
                            if(Data.Mov.IsOnFall())
                            {
                                if (JumpPadEff == null)
                                {
                                    StartScanSystem();
                                    GameObject Eff = CallPoolObject(ObjData.ObjNameKey + "Obj Eff", transform.position, false, null);
                                    JumpPadEff = Eff;
                                    CallPoolObject("SFX", transform.position, true, ObjSFX);
                                    JumpPadEff.transform.parent = Player.transform;
                                    JumpPadEff.transform.localPosition = Vector2.zero;
                                    Data.Mov.JumpPadEff(JumpVal, JumpDir, Eff);
                                }
                            }
                }
                else if (Objtype == ObjType.TransformToPos)
                {
                    if (StartTrans)
                    {
                        TransTime += Time.deltaTime;
                        if (TransTime > TransfRate)
                        {
                            PauseMan.TransToPoseff(TransformPos.position, Player);
                            TransTime = 0;
                            StartTrans = false;
                        }
                    }
                }
            }
            else
            {
                if (Objtype == ObjType.GrassEff)
                {
                    if (Data != null)
                    {
                        if(Data.PlaAtt != null) Data.PlaAtt.OnGrass(true);
                        if (Data.PointerData != null)
                        {
                            if (StopDisappear)
                                Data.PointerData.OnGrassEffect(false);
                            else
                                Data.PointerData.OnGrassEffect(true);
                        }
                    }
                }
            }

            if (Objtype == ObjType.GrassEff)
            {
                if(Data.PlaAtt != null) Data.PlaAtt.OnGrass(true);
            }
        }
    }

    //=============================== Jump Pad Effect =====================================

    Collider2D Col;
    private void StartScanSystem()
    {
        if (Col != null)
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.useTriggers = false;

            Collider2D[] results = new Collider2D[200];

            int count = Col.Overlap(filter, results);

            for (int i = 0; i < count; i++)
            {
                var other = results[i];
                if (other == null) continue;
                if (GetObjData(other.gameObject) != null)
                    if (GetObjData(other.gameObject).InGameEffsys != null)
                        GetObjData(other.gameObject).InGameEffsys.DestroyObj();
            }

        }
    }

    //=======Transfport To Pos Eff=========

    public bool EffOnRange()
    {
        bool OnRange = false;
       if (Objtype == ObjType.TranspEff && !CantTran)
        {
            if(Player != null)
            {
                Vector2 Dir = transform.position - Player.transform.position;
                float Dis = Vector2.Distance(Player.transform.position, transform.position);
                RaycastHit2D ObstHit = Physics2D.Raycast(this.transform.position, Dir, Dis, ObstLayer);
                if (ObstHit.collider == null)
                    OnRange = true;
            }
        }
        return OnRange;
    }

    public void OpenTransfEff(bool IsOpen)
    {
        if (Objtype == ObjType.TranspEff)
        {
            if (IsOpen)
            {
                if (EffVFX == null)
                {
                    EffVFX = CallPoolObject("SFX", transform.position, true, ObjSFX);
                }
            }
            else
            {
                if (EffVFX != null)
                    EffVFX = null;
                ObjLine.gameObject.SetActive(false);
            }
        }
    }

    public ObjType GetobjType()
    {
        return Objtype;
    }

    public bool StartTranseff, CanTransp, CantTran;
    public void StartTransfEff()
    {
        StartTranseff = true;
        CanTransp = true;
        CantTran = true;

        PauseMan.IsTransporting(true);
    }

    private void TransfToObjMan()
    {
        if (CanTransp)
        {
            if (StartTranseff)
            {
                Player.SetActive(false);
                Player.transform.position = Vector2.MoveTowards(Player.transform.position, transform.position, TranspForce * Time.deltaTime);
                ObjLine.gameObject.SetActive(true);

                Vector2 n1 = transform.position;
                Vector2 n2 = Player.transform.position;
                float Rot = Mathf.Rad2Deg * (Mathf.Atan2(n2.y - n1.y, n2.x - n1.x));
                transform.localRotation = Quaternion.Euler(0, 0, Rot);

                float Dis = Vector2.Distance(Player.transform.position, transform.position);
                ObjLine.SetPosition(1, new Vector3(Dis, 0, 0));

                TrailPosObj.SetActive(true);
                TrailPosObj.transform.position = Player.transform.position;

                BoxCol.enabled = false;
                RateCount = 0;

                float Distance = Vector2.Distance(Player.transform.position, transform.position);
                if (Distance < 1)
                {
                    StartResp = true;

                    Player.SetActive(true);
                    TrailPosObj.SetActive(false);
                    SetAnim("Idle");
                    PauseMan.IsTransporting(false);

                    GetObjData(Player).Mov.DashEffect(UpDashDur, UpDashFor, Vector2.up, null);
                    StartTranseff = false;
                    DestroyObj();
                    CanTransp = false;
                }
            }
        }
    }

    //=================Falling Obj Data====================

   public bool StartFall;
   public float FallRate;
    //================================ Grass Effect=========================

    public void DisableGrassEff(bool IsDetect)          // Called From Pla Mov If The Player Is Near The Grass
    {
        if(Objtype == ObjType.GrassEff)
        {
            StopDisappear = IsDetect;

            if (IsDetect)
            {
                EffMAT.material.SetFloat("_Alpha", .2f);
            }
            else
                EffMAT.material.SetFloat("_Alpha", 1f);
        }
    }

    private void GrassInterVFX()
    {
        RaycastHit2D BoxHit = Physics2D.BoxCast(transform.position, BoxCol.size, 0, Vector2.right, 0, ObjInterGrassEff);
        if(BoxHit.collider != null)
        {
            GrassEffCount = 0;
            Speed = StaSpeed;
            Scale = StaScale;
            Strenght = StaStren;

            EffMAT.material.SetFloat("_WindSpeed", Speed);
            EffMAT.material.SetFloat("_WindScale", Scale);
            EffMAT.material.SetFloat("_WindStrenght", Strenght);

            CallPoolObject(ObjData.ObjNameKey + "Obj Eff", transform.position, false, null);
            CallPoolObject("SFX", transform.position, true, ObjSFX);

            StartGrassEff = true;
        }
    }
}


public class GrassDetector : MonoBehaviour
{
    public List<GameObject> Grass = new List<GameObject>();

    PlayerManager.ObjectData GetObjData(GameObject Obj)
    {
        return PlayerManager.instance.GetPoolObjectInGameData(Obj);
    }

    float Rad;
    LayerMask GrassLayer, ObstLayer;
    public void Initialize(LayerMask grassLayer, LayerMask obstLayer, float Radius)
    {
        GrassLayer = grassLayer;
        Rad = Radius;
        ObstLayer = obstLayer;
    }

    List<InGameEffObjSys> GrassList = new List<InGameEffObjSys>();

    public void GrassDet()
    {
        if(GrassList.Count > 0)
        foreach (InGameEffObjSys grass in GrassList)
            grass.DisableGrassEff(false);
        GrassList.Clear();

        RaycastHit2D[] Hit = new RaycastHit2D[10];
            
         int HitCount = Physics2D.CircleCastNonAlloc(transform.position, Rad, Vector2.right, Hit, GrassLayer);
        if(HitCount > 0)
        {
            foreach(RaycastHit2D Obj in Hit)
            {
                if (Obj.collider != null)
                {
                    Vector2 Dir = Obj.collider.gameObject.transform.position - transform.position;
                    float Dis = Vector2.Distance(Obj.collider.gameObject.transform.position, transform.position);
                    RaycastHit2D Line = Physics2D.Raycast(transform.position, Dir, Dis, ObstLayer);

                    if (Line.collider == null)
                        if (GetObjData(Obj.collider.gameObject) != null)
                        {
                            if (GetObjData(Obj.collider.gameObject).EffData != null)
                            {
                                GetObjData(Obj.collider.gameObject).EffData.DisableGrassEff(true);
                                GrassList.Add(GetObjData(Obj.collider.gameObject).EffData);
                            }
                        }
                }
            }
        }
    }
}
