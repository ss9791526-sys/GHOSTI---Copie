using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine.Events;
using static HealthBar;
using static PlayerManager;
using UnityEngine.SocialPlatforms;
using static GadgetsXNpcsBehav;
using System.Runtime.CompilerServices;

public class Movements2D : MonoBehaviour
{
    [Header("Moving Sys Sec")]
    public float InterDelay;

    private DialoguesManager DiaMan;
    Animator animate;

    [Header("Components")]
    private BoxCollider2D BoxCol;
    private Rigidbody2D _rb;
    private PlayerManager PlayerMan;
    private PlayerAttack PlayerAtt;
    private Health Hp;

    [Header("Layer Masks")]
    [SerializeField] private LayerMask _groundLayer;           // From Lev Env Data
    [SerializeField] private LayerMask _wallLayer;            // From Lev Env Data
    [SerializeField] private LayerMask GrassLayer;               // From Lev Env Data
    [SerializeField] private LayerMask ObstLayers;

   [Header("Character Type Section")]
    [SerializeField] MovType movType;
    [SerializeField] Transform GroundCheck;
    [Header("For Air Mov Type")]
    [SerializeField] Slider OnAirManaSlider; // Air Mov Type
    [SerializeField] private float _fallOnAirMult = 30f;
    public bool IsOnAir, IsAirMoving;
    private Joystick OnAirContrJoys;
    private float OnAirManaCount = 100;

    [Space]
    [SerializeField] private CharacterType characterType;
    [Header("For Player Chara Type")]
    [SerializeField] private PlayerData playerData;

    //===============NPC System=====================

    [Header("NPCXGadg Type")]
    public GadgetsXNpcsBehav.AirXGrouType GadgType;
    [SerializeField] HealthBar healthBar;

    [Header("Follow System")]
    [SerializeField] private bool CanMove;
    [SerializeField] private AirXGrouType MoveType;
    [SerializeField] LayerMask PlayerLayer;

    [Header("For Groud FollType")]
    [SerializeField] private Transform ObstDetObj;
    [SerializeField] private Transform UpJumpLimObj, DownGroundMaxDet;
    //For Air Mov Type
    public GameObject Target;

    private CharaInGameData CharaData;
    public enum CharacterType
    {
        Player,
        Gadgets, InGameChara
    }

    public enum MovType
    {
        GrouType,
        AirType
    }

    [Header("Movement Variables")]
    [SerializeField] private float _movementAcceleration = 50f;
    [SerializeField] private float _maxMoveSpeed = 12f;
    [SerializeField] private float _linearDrag = 10f;
    public bool IsMoving;
    public bool OnGround;
    public float _horizontalDirection;
    private float _verticalDirection;

    //For Gadget Air Move System
    Seeker seeker;
    private Path path;
    int currentWayPoint;
    float nextWayPointDistance = 3f;
    public int GraphNum;
    private bool _changingDirection => (_rb.linearVelocity.x > 0f && _horizontalDirection < 0f) || (_rb.linearVelocity.x < 0f && _horizontalDirection > 0f);
    Vector2 GrouInterPos, GrassInterPos;


    [Header("Jump Variables")]
    [SerializeField] private float _jumpForce = 50f;
    [SerializeField] private float _airLinearDrag = 2.5f;
    [SerializeField] private float _fallMultiple = 8f;
    [SerializeField] private float _lowJumpFallMultiple = 5f;
    [SerializeField] private int _extraJumps = 0;
    public float AirDeathTime;
    private bool OutRoom;
    public bool IsDeath;
    private bool _canJump => !StopJump && CoyotoTimeCounter > 0 && !_isJumping
        || _extraJumps == 1 && !OnGround || characterType == CharacterType.Gadgets;
    public bool StopJump; 
    public bool _isJumping;   // Bool For Landing In Ground Eff

    //Coyoto Jump Effect
    private float CoyotoTime = 0.2f, CoyotoTimeCounter;

    public bool StopMov;         // Called If The Player is Knocking or In Some Action
    public bool CantMovFace;

    //Wind Jump Effect
    public bool IsWindEff;           // For not Setting Gravity In Wind Effect

    [Header("Edge Detection Section")]
    [SerializeField] private BoxCollider2D UpRightEdgeDet;
    [SerializeField] private BoxCollider2D UpLeftEdgeDet, UpMidDet, DownEdgeDet, DownMidDet;
    public float EdgeVal;

    [Header("Grass Effect Section")]
    public List<InGameEffObjSys> DetectGrass = new List<InGameEffObjSys>();

    [Header("Add Jump Eff Section")]
    private bool IsJumpPad;
    //AddJumpEff System

    [Header("Wall Collision Variables")]
    private bool _onRightWall;
    private float NormalWallJumpDur, WallJumpVal, WallJumpX;
    public bool WallJump => OnWall() && Input.GetButtonDown("Jump");
   
    private bool _wallGrab => OnWall() && !OnGround;
    private bool _wallSlider => OnWall() && !OnGround && _rb.linearVelocity.y < 0f;

    private bool IsJumping;  // Bool For Wall Jumping


    [SerializeField] private float _wallSliderModifier = 0.5f;
    private ParticleSystem WallInterEff;
    private AudioClip WallInterSFX;
    Vector2 WallInterPos;

    [Header("Sounds")]
    private AudioSource AudioSou;
    private LvlAudioManagement AudioMan;
    [Header("SFX Throttle")]
    [SerializeField] private float _sfxInterval = 0.15f; // seconds between allowed SFX plays
    private float _sfxTimer, _sfxTimerCount;
    private UnityEngine.Events.UnityEvent _fallFinishEvent;

    [Header("SpeechSec")]
    private bool Moving;
    private float IdleTime;
    private bool IsMovSpe;


    //For Ground Det AND SFXXVFX Effects
    private AudioClip FollowSFX;

    public AudioClip GrouSFX, GrassSFX;

    AudioSource GrouSFXObj;
    public ParticleSystem GrouVFX, GrassVFX;

    //--------------Enemies Effects--------------


    //For Slow and Add Speed Val Eff
    [Range(0, 2)]
    float MovMul;


    ReachMovToPosData ReachPosData;


    [Header("SpeedUp Effect")]
    private float NorSpeed, NorAccSpeed;

    NPCContr NPCObj;
    private void OnEnable()
    {
        WallJumpVal = _jumpForce * 1.5f;
        WallJumpX = _jumpForce / 2;

        if(playerData != null) CharaData = playerData.CharaInfo;

        float MaxSpeeMul = .24f;
       if(playerData != null) _movementAcceleration = (CharaData.MovVal) * 10;

       float Acc = _movementAcceleration;
        _maxMoveSpeed = Acc * MaxSpeeMul;

        float Acc1 = _movementAcceleration;
        float InterDelMul = .05f;
        InterDelay = (100 - Acc1) * InterDelMul;

        //-----------Enemy Effects------------
        NorSpeed = _maxMoveSpeed;
        NorAccSpeed = _movementAcceleration;

        //To Initialze The Mv Dia In the Start of Lvl
        IsMovSpe = true;

        // Initialize reusable events to avoid per-frame allocations (lambdas/new UnityEvent)
        if (_fallFinishEvent == null)
        {
            _fallFinishEvent = new UnityEngine.Events.UnityEvent();
            _fallFinishEvent.AddListener(OnFallFinished);
        }
    }

    int playerLevel;
    public void SetObjLvl(int Level)
    {
        playerLevel = Level;
    }

    private void Start()
    {
        if (characterType == CharacterType.InGameChara)
            SetObjData();
    }

    [ MethodImpl(MethodImplOptions.NoInlining) ]
    public void SetObjData()
    {
        if (AudioSou == null)
            AudioSou = GetComponent<AudioSource>();
        if (AudioMan == null)
            AudioMan = FindObjectOfType<LvlAudioManagement>();
        if (PlayerAtt == null)
            PlayerAtt = GetComponent<PlayerAttack>();
        if (DiaMan == null)
            DiaMan = FindObjectOfType<DialoguesManager>();
        if (Hp == null)
            Hp = GetComponent<Health>();

        if (animate == null)
            animate = gameObject.GetComponent<Animator>();
        if (_rb == null)
            _rb = GetComponent<Rigidbody2D>();
        if (BoxCol == null)
            BoxCol = GetComponent<BoxCollider2D>();
        if (PlayerMan == null)
            PlayerMan = FindObjectOfType<PlayerManager>();

        GameObject Joystick = GameObject.FindGameObjectWithTag("OnAir Joystick");
        if (Joystick != null)
            OnAirContrJoys = Joystick.GetComponent<Joystick>();

        NPCObj = GetComponent<NPCContr>();

        if(characterType == CharacterType.Gadgets)
        {
            if (GadgType == GadgetsXNpcsBehav.AirXGrouType.GroundType)
                _rb.gravityScale = 1;
            else if (GadgType == GadgetsXNpcsBehav.AirXGrouType.AirType)
            {
                GraphNum = PlayerManager.instance.AddGraph(BoxCol.size.y, playerData.CharaData.ObjNameKey);
                seeker = GetComponent<Seeker>();
                InvokeRepeating("UpdatePath", 0f, .4f);
                _rb.gravityScale = 0;
            }
        }
        _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        _rb.interpolation = RigidbodyInterpolation2D.Interpolate;


        if (GroundCheck != null)
        {
            GrouSFXObj = GroundCheck.gameObject.AddComponent<AudioSource>();
            GrouSFXObj.spatialBlend = 1;

            GrouSFX = AudioMan.GetSFXData(InGameItemsDataMan.InGameSFXType.GrouMov).SFX;
            GrassSFX = AudioMan.GetSFXData(InGameItemsDataMan.InGameSFXType.GrassMov).SFX;

        if(AudioMan.GetSFXData(InGameItemsDataMan.InGameSFXType.GrassMov).InterEff != null)
        {
           GrassVFX = Instantiate(AudioMan.GetSFXData(InGameItemsDataMan.InGameSFXType.GrassMov).InterEff.gameObject, Vector2.zero, 
                  Quaternion.identity).GetComponent<ParticleSystem>();
            GrassVFX.transform.position = GroundCheck.transform.position;
            GrassVFX.transform.parent = GroundCheck.gameObject.transform;
        }

        if(AudioMan.GetSFXData(InGameItemsDataMan.InGameSFXType.GrouMov).InterEff != null)
        {
            GrouVFX = Instantiate(AudioMan.GetSFXData(InGameItemsDataMan.InGameSFXType.GrouMov).InterEff.gameObject, Vector2.zero, 
                  Quaternion.identity).GetComponent<ParticleSystem>();
            GrouVFX.transform.position = GroundCheck.transform.position;
            GrouVFX.transform.parent = GroundCheck.gameObject.transform;
        }
      }
    }

    bool CantIdleSpeech, CanIdleSpee;
    public void CloseIdle(bool CloseIdle)
    {
        CantIdleSpeech = CloseIdle;
    }

    bool CantMovAnim;
    string CurrName;

    public void IsCantAnim(bool cantAnim)
    {
        CantMovAnim = cantAnim;
    }

    private void ChangeAnim(string AnimName, UnityEvent FinishAnimEvent = null)
    {
        IEnumerator WaitEvent(UnityEvent Event)
        {
            yield return new WaitForSeconds(animate.GetCurrentAnimatorStateInfo(0).length);
            Event.Invoke();
        }

        bool CanAnim = false;
        if (CurrName != AnimName)
            CanAnim = true;

        if (CanAnim && !CantAnim)
        {
            animate.CrossFade(AnimName, 0f);
            CurrName = AnimName;

            if (FinishAnimEvent != null)
                StartCoroutine(WaitEvent(FinishAnimEvent));
        }
    }

    //Called To Disable The Anim Mul While Attacking
    bool CantAnim;
    public void StopAnimEff(bool StopAnim)
    {
        CantAnim = StopAnim;
        CurrName = "";
    }

    bool IsMovDia;
    DialoguesManager.DialogueInfos MissDia;
    public void SetOnMovMiss(DialoguesManager.DialogueInfos Dia)
    {
        MissDia = Dia;
        IsMovDia = true;
    }

    private void DisableObj(GameObject Obj)
    {
        if(Obj != null)
            PlayerManager.instance.DisableObject(Obj, false);
    }

    public void SetAnimSpeed(float Speed)
    {
        animate.speed = Speed;
    }

    public bool CharaIsMoving()
    {
        return IsSwitchSide;
    }

    float IsMovSwitchDel, CharaMovExpRate;
    bool IsSwitchSide; //For Better CanMov Condition

    public bool JumpCalled, SwitchDir;

    public void IsMovingFonct(bool _IsMoving, bool IsRightLeftMov)
    {
        if (characterType == CharacterType.Player)
        {
          if(!_IsMoving) _horizontalDirection = 0;
          else
          {
             if(IsRightLeftMov) _horizontalDirection = -1;
             else _horizontalDirection = 1;
          }

       }
    }

    public void IsCallJump()
    {
           JumpCalled = true;
           JumpBufferDet();
    }

    private void Update()
    {
        if (Input.GetButtonDown("Jump") && characterType == CharacterType.Player)
        {
           // JumpCalled = true;
          //  JumpBufferDet();
        }

        _movementAcceleration = NorAccSpeed * (1 + MovMul);
        _maxMoveSpeed = NorSpeed * (1 + MovMul);
        float Mov = _movementAcceleration;
        float MovDelay = (Mov * (1 + MovMul)) / 100;

        if (!CantAnim)
        {
            if(!IsMoving) animate.speed = 1 + MovMul;
            else animate.speed = MovDelay;
        }

        if (!StopMov)
        {
            if (characterType == CharacterType.Player)
            {
                //if (_canJump)
                // Jumping();
                if (Mathf.Abs(_horizontalDirection) > 0)
                {
                    IsMovSwitchDel = 0;
                    IsMoving = true;
                    IsSwitchSide = true;
                }
                else
                {
                    IsMoving = false;
                    if (IsSwitchSide)
                    {
                        IsMovSwitchDel += Time.deltaTime;
                        if (IsMovSwitchDel > .5)
                        {
                            IsMovSwitchDel = 0;
                            IsSwitchSide = false;
                        }
                    }
                }
                //For JumpBuffer Eff
            }
        }
        else
        {
            IsMovSwitchDel = 0;
            IsSwitchSide = false;
            IsMoving = false;
        }
        //Adding Chaea Exp For Moving and Traveling
        if (IsSwitchSide)
        {
            CharaMovExpRate += Time.deltaTime;
            if(CharaMovExpRate > 1)
            {
                LevelCounter.instance.AddCharaExpVal(1);
            }
        }


        if (!CantMovAnim)
        {
            if (OnGround)
            {
                if (!CallFall)
                {
                    if (IsMoving)
                        ChangeAnim("Moving");
                    else ChangeAnim("Idle");
                }
            }
            else
            {
                if (IsFalling)
                    ChangeAnim("Fall");
                else
                    ChangeAnim("Jump");
            }
        }
        if (characterType == CharacterType.Player)
        {
            //_horizontalDirection = GetInput().x;

            if (IsBufferTimeCallJump)
            {
                JumpBufferDelCount -= Time.deltaTime;
                if(JumpBufferDelCount <= 0)
                {
                    IsBufferTimeCallJump = false;
                    JumpBufferDelCount = 0;
                }
            }

            if (!CantMovFace)
            {
                //fliping left right
                if (_horizontalDirection > 0.01f)
                {
                    transform.localRotation = Quaternion.Euler(0, 0, 0);
                    SwitchDir = false;
                }

                else if (_horizontalDirection < -0.01f)
                {
                    if (!SwitchDir)
                    {
                        transform.localRotation = Quaternion.Euler(0, 180, 0);
                        SwitchDir = true;
                    }
                }
            }

            if (!StopMov)
            {

                //For Air Death System Manager
                if (OnGround || OutRoom)
                {
                    if (IsDeath || OutRoom)
                    {
                        if (characterType == CharacterType.Player)
                            PlayerMan.CheckPointsDam(this.gameObject);
                        else
                            Hp.DestroyObj();

                        IsDeath = false;
                        OutRoom = false;
                    }
                }

            }
        }

        //speechs

        if (!IsMoving && !_isJumping)
        {
            if (!CantIdleSpeech)
                CanIdleSpee = true;
            else
                CanIdleSpee = false;
        }
        else
        {
            CanIdleSpee = false;
        }

        if (CanIdleSpee)
        {
            IdleTime += Time.deltaTime;
            int TimeToSpeech = 30;
            if (IdleTime >= TimeToSpeech)
            {
                if (characterType == CharacterType.Player)
                    PlayerMan.PlayerOnIdleCamEff(true);

                DiaMan.CharaSpeech(playerData, DialoguesManager.SpeechType.Idle, NPCObj);

                IsMovSpe = true;
                IdleTime = 0;
            }
        }
        else
        {
            if (!IsMovDia)
            {
                if (IsMovSpe)
                {
                    DiaMan.CharaSpeech(playerData, DialoguesManager.SpeechType.LetsMov, NPCObj);
                    IsMovSpe = false;
                }
            }
            else
            {
                DiaMan.SetDialogue(MissDia);
                IsMovDia = false;
            }

            if (characterType == CharacterType.Player)
                PlayerMan.PlayerOnIdleCamEff(false);
            IdleTime = 0;
        }

        FallSFX();
        EffectMan();
        TransEffMan();

        IsOnGroundSFX();
    }

    private void FixedUpdate()
    {
        RayCastGroundCheck();

        if (!StopMov)
        {
            if (characterType == CharacterType.Player)
            {
                //if (_canJump)
                   // Jumping();
                MoveCharacter();
            }
            else
            {
                GadgMovSystem();
            }
        }

        if (!StopGravity)
        {
            if (characterType == CharacterType.Player)
            {
                if (OnGround)
                {
                    ApplyGroundLinearDrag();

                    //Coyoto Jump Eff
                    CoyotoTimeCounter = CoyotoTime;
                    _extraJumps = 0;

                    // To Stop Jump Pad Eff // To Stop Jump Pad Eff
                    IsJumpPad = false;
                    if (JumpEffObj != null)
                        DisableObj(JumpEffObj);
                    if (JumpPadEffObj != null)
                        DisableObj(JumpPadEffObj);

                    IsWindEff = false;
                    AirDeathTime = 0;

                    if (JumpBufferDelCount > 0)
                    {
                        _isJumping = false;
                        CoyotoTimeCounter = CoyotoTime;
                        JumpBufferDelCount= 0;
                        PauseLvlMan.instance.IsStartJumping();
                        IsBufferTimeCallJump = false;
                        return;
                    }
                    JumpBufferDelCount = 0;
                }
                else
                {
                    AirDeathContr();
                    FallMultiplier();

                    //Coyoto Jump Eff
                    if (!IsFalling)
                    {
                        CoyotoTimeCounter -= Time.deltaTime;
                        if (CoyotoTimeCounter <= 0)
                            CoyotoTimeCounter = 0;
                    }
                    //if (OnWall() || _rb.velocity.y < 0f) IsJumping = false;
                }


                //For Air Mov Type
                if (movType == MovType.AirType)
                    AirSysMov();

                if (_isJumping && !OnGround && !IsFalling)
                    EdgeDetections();
            }
            else
            {
                if (GadgType == GadgetsXNpcsBehav.AirXGrouType.GroundType)
                {
                    if (OnGround)
                        ApplyGroundLinearDrag();
                    else
                    {
                        AirDeathContr();
                        FallMultiplier();
                    }
                    _rb.gravityScale = 1;
                }
                else
                {
                    ApplyGroundLinearDrag();
                    _rb.gravityScale = 0;
                } 
            }
            if(JumpCalled)
                Jumping();
        }
      

        WallJumpin();
        
        if (!IsJumping)
        {
            if (_wallSlider) WallSlider();
            if (OnWall())
            {
                //InterEffSys(WallInterPos, WallInterEff, WallInterSFX);
                _extraJumps = 0;
            }
        }
    }

    bool StopGravity;
    public void CantMove(bool MovBool, bool GravityPause = false, bool CantJump = true, bool CantFaceInMov = true)
    {
        if (!IsDashing)
        {
            StopMov = MovBool;

            if (!MovBool)
            {
                StopJump = false;
                CantMovFace = false;
            }
            else
            {
                CantMovFace = CantFaceInMov;
                if (CantFaceInMov)
                    SwitchDir = false;
                StopJump = CantJump;
            }
            StopAirDeath = MovBool;
            StopGravity = GravityPause;

            if (GravityPause)
                _rb.gravityScale = 0;

            CloseIdle(MovBool);
        }
    }

    public void CantJump(bool CantJump)
    {
        StopJump = CantJump;
    }

    public void CantFaceInMov(bool CantFace)
    {
        CantMovFace = CantFace;
    }

    public void ResetInGameEff()     // Called If The Player Is On Main Dialogue Sys (Dialogue Manager Scr)
    {
        if (effectData.Count > 0)
            for (int i = 0; i < effectData.Count; i++)
                CloseEff(effectData[i].CloseEffObj);

        _rb.gravityScale = 1;

        _maxMoveSpeed = NorSpeed;
        _movementAcceleration = NorAccSpeed;

        animate.speed = 1;
    }

    public void AimMovSlowSys(bool AimBool)
    {
        if (AimBool)
        {
            _movementAcceleration = NorAccSpeed * .7f;
            _maxMoveSpeed = NorSpeed * .7f;
        }
        else
        {
            _movementAcceleration = NorAccSpeed;
            _maxMoveSpeed = NorSpeed;
        }
    }

    //-----------------------Movemnets Sys------------------------------------

    private Vector2 GetInput()
    {
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }

    private void UpdatePath()
    {
        if (Target != null)
        {
            if (seeker.IsDone())
            {
                seeker.StartPath(_rb.position, Target.transform.position, OnPathComplete, 1 << GraphNum);
            }
        }
    }

    private void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWayPoint = 0;
        }
    }

    private void GadgMovSystem()
    {   
        if (GadgCanMove)
        {
            if (Target != null)
            {
                if (GadgType == GadgetsXNpcsBehav.AirXGrouType.GroundType)
                {
                    if (Target.transform.position.x >= transform.position.x)
                    {
                        _horizontalDirection = 1;
                        transform.localRotation = Quaternion.Euler(0, 0, 0);
                    }
                    else
                    {
                        _horizontalDirection = -1;
                        transform.localRotation = Quaternion.Euler(0, 180, 0);
                    }
                }
                else
                {
                    if (_rb.linearVelocity.x >= 0.01f)
                        _horizontalDirection = -1;
                    else if (_rb.linearVelocity.x < 0.01f)
                        _horizontalDirection = 1;
                    if (_rb.linearVelocity.x >= 0.01f)
                        transform.localRotation = Quaternion.Euler(0, 0, 0);
                    else if (_rb.linearVelocity.x < +0.01f)
                        transform.localRotation = Quaternion.Euler(0, 180, 0);
                }
            }
            else
                _horizontalDirection = 0;

            if (GadgType == GadgetsXNpcsBehav.AirXGrouType.GroundType)
            {
                _rb.AddForce(new Vector2(_horizontalDirection, _verticalDirection) * _movementAcceleration, ForceMode2D.Force);

                if (Mathf.Abs(_rb.linearVelocity.x) > _maxMoveSpeed)
                {
                    _rb.linearVelocity = new Vector2(Mathf.Sign(_rb.linearVelocity.x) * _maxMoveSpeed, _rb.linearVelocity.y);
                    IsMoving = true;
                }
                else IsMoving = false;
            }
            else
            {
                if (path != null)
                {
                    if (currentWayPoint < path.vectorPath.Count)
                    {
                        Vector2 direction = ((Vector2)path.vectorPath[currentWayPoint] - _rb.position).normalized;
                        Vector2 force = direction * (_movementAcceleration * 100) * Time.deltaTime;

                        _rb.AddForce(force);

                        if (Mathf.Abs(_rb.linearVelocity.x) > _maxMoveSpeed || Mathf.Abs(_rb.linearVelocity.y) > _maxMoveSpeed)
                        {
                            IsMoving = true;
                            _rb.linearVelocity = new Vector2(Mathf.Sign(_rb.linearVelocity.x) * (_maxMoveSpeed * 100), Mathf.Sign(_rb.linearVelocity.y) * _maxMoveSpeed);
                        }
                        else
                            IsMoving = false;

                        float distance = Vector2.Distance(_rb.position, path.vectorPath[currentWayPoint]);
                        if (distance < nextWayPointDistance)
                        {
                            currentWayPoint++;
                        }
                    }
                }
                else IsMoving = false;
            }
            SidesObstaclesDetection();
        }
        else
        {
            IsMoving = false;
            _horizontalDirection = 0;
        }
    }

    private void MoveCharacter()
    {
        _rb.AddForce(new Vector2(_horizontalDirection, 0) * _movementAcceleration, ForceMode2D.Force);

        if (Mathf.Abs(_rb.linearVelocity.x) > _maxMoveSpeed)
        {
            //_rb.velocity = new Vector2(Mathf.Clamp(_rb.velocity.x, -_maxMoveSpeed, _maxMoveSpeed), _rb.velocity.y);
            _rb.linearVelocity = new Vector2(Mathf.Sign(_rb.linearVelocity.x) * _maxMoveSpeed, _rb.linearVelocity.y);
        }
    }

    private void ApplyGroundLinearDrag()
    {
        if (!_isJumping)
        {
            if (Mathf.Abs(_horizontalDirection) < 0.4f || _changingDirection)
            {
                _rb.linearDamping = _linearDrag;
                AudioSou.clip = null;
                AudioSou.loop = false;
            }
            else
            {
                _rb.linearDamping = 0f;
            }
        }
    }

    //===================Jumping Section===============

    private void JumpEff()
    {
        AirDeathTime = 0;
        _isJumping = true;
    }

    public bool IsOnFall()
    {
        return IsFalling;
    }


    public bool IsCanJump()
    {
        JumpBufferDet();
        return _canJump;
    }

    [Range(0, 1)]
    public float AddJumpForceMul = .4f;
    public void Jumping()
    {
        bool Stop = false;
        if (!_canJump)
            Stop = true;

        if (!Stop)
        {
            //Coyoto Jump Eff
            CoyotoTimeCounter = CoyotoTime;
            _extraJumps = 0;

            // To Stop Jump Pad Eff // To Stop Jump Pad Eff
            IsJumpPad = false;
            if (JumpEffObj != null)
                DisableObj(JumpEffObj);
            if (JumpPadEffObj != null)
                DisableObj(JumpPadEffObj);

            IsWindEff = false;
            AirDeathTime = 0;

            IsBufferTimeCallJump = false;
            JumpBufferDelCount = 0;

            float Force = _jumpForce;
            float AddFor = 0;
            if (!IsMoving)
                AddFor = Force * (1 + AddJumpForceMul);
            else AddFor = Force;


             _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0);
             _rb.gravityScale = 1f;
             
             _rb.linearDamping = 0;
             _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, AddFor);
           
          //  _rb.AddForce(Vector2.up * AddForce, ForceMode2D.Impulse);
            //  _velocity.y = _jumpForce;

            JumpEff();
            AudioMan.JumpSFX(transform.position);

            if (JumpEffObj != null)
                DisableObj(JumpEffObj);

            StartCoroutine(JumpPadEffCD());
        }
        JumpCalled = false;
    }

    public bool IsBufferTimeCallJump;
    public float JumpBufferDel = .5f, JumpBufferDelCount;
    public void JumpBufferDet()
    {
        if (IsFalling)
        {
            JumpBufferDelCount = JumpBufferDel;
            IsBufferTimeCallJump = true;
        }
    }


    private bool StopAirDeath;
    private void AirDeathContr()
    {
        if (!IsJumpPad && !IsWindEff || !IsOnAir)
        {
            if (!StopAirDeath)
            {
                float MaxTimeOnAir = 50;
                AirDeathTime += Time.deltaTime;
                if (AirDeathTime >= MaxTimeOnAir)
                {
                    AirDeathTime = 0;
                    IsDeath = true;
                }
            }
        }
    }

    GameObject JumpEffObj;
    public void AddJumpEff(GameObject Effect)      // Called From In Game Eff Obj Sys For Adding Jump
    {
        _extraJumps = 1;
      //  ResetJump();
        if(JumpEffObj != null)
            DisableObj(JumpEffObj);

        JumpEffObj = Effect;
    }

    bool JumpPadOn;  // To Call The Effect Only One Time
    GameObject JumpPadEffObj;
    public void JumpPadEff(float JumpForce, Vector2 Dir, GameObject jumpEff)
    {
        JumpPadOn = true;
        JumpPadEffObj = jumpEff;
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);
        _rb.gravityScale = 1f;
        _rb.linearVelocity = (Dir * JumpForce);
        ResetJump();
        JumpEff();
        _extraJumps = 1;

        StartCoroutine(JumpPadEffCD());
        IsJumpPad = true;
    }


    private IEnumerator JumpPadEffCD()
    {
        yield return new WaitForSeconds(.5f);
    }


    //============================Wind Effect====================================

    public void WindAddJump(bool StartEff, Vector2 Dir, float Force)
    {
        if (StartEff)
        {
            if (!IsWindEff)
                JumpEff();
            ResetJump();
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);
            _rb.linearVelocity = (Dir * Force);
        }
        _extraJumps = 1;
        IsWindEff = StartEff;
        StopJump = StartEff;
    }

    public bool CanWindEff()
    {
        return IsFalling;
    }

    //========================Dashing Effect================================
    public bool IsDashing;
    GameObject DashEff;
    public void DashEffect(float DashDur, float DashPower, Vector2 Dir, GameObject Effect)
    {
        if (Effect != null)
        {
            Effect.transform.parent = this.transform;
            Effect.transform.position = Vector2.zero;
            DashEff = Effect;
        }
        StartCoroutine(StartDash(DashDur, DashPower, Dir));
        _extraJumps = 1;
    }

    private IEnumerator StartDash(float DashDur, float DashPower, Vector2 Dir)
    {
        _rb.linearVelocity = Dir * DashPower;
        CantMove(true, true);
        IsDashing = true;
        _rb.gravityScale = 0;
        ResetJump();

        yield return new WaitForSeconds(DashDur);
        IsDashing = false;
        DisableObj(DashEff);
        CantMove(false, false);
    }

    //If the Transp Eff Done Tha Player Can Jump in Air
    public void ResetJump()
    {
        _isJumping = false;
        AirDeathTime = 0;
    }

    //====================Edge Detection Section================

    private void EdgeDeteSys()
    {
        Vector2 BoxYSize = new Vector2(BoxCol.size.x, BoxCol.size.y - (EdgeVal * 2));
        RaycastHit2D RightHit = Physics2D.BoxCast(BoxCol.bounds.center, BoxYSize, 0, Vector2.right, 1,
                       _groundLayer);
        RaycastHit2D LeftHit = Physics2D.BoxCast(BoxCol.bounds.center, BoxYSize, 0, Vector2.left, 1,
                      _groundLayer);

        if (RightHit.collider == null && LeftHit.collider == null)
        {
            RaycastHit2D UpNorBoxHit = Physics2D.BoxCast(BoxCol.bounds.center, BoxCol.size, 0, Vector2.up, 1, _groundLayer);
            if (UpNorBoxHit.collider != null)
            {
                Vector2 BoxXSize = new Vector2(BoxCol.size.x - (EdgeVal * 2), BoxCol.size.y);
                RaycastHit2D UpEdgeDet = Physics2D.BoxCast(BoxCol.bounds.center, BoxXSize, 0, Vector2.up, 1, _groundLayer);

              
                if (UpEdgeDet.collider == null)
                {
                    Vector2 DetPos = new Vector2(BoxCol.bounds.center.x, BoxCol.bounds.center.y + ((BoxCol.size.y - EdgeVal) / 1.5f));
                    Vector2 DetSize = new Vector2(BoxCol.size.x, EdgeVal);
                    RaycastHit2D RightDetHit = Physics2D.BoxCast(DetPos, DetSize, 0, Vector2.right, 1, _groundLayer);
                    RaycastHit2D LeftDetHit = Physics2D.BoxCast(DetPos, DetSize, 0, Vector2.left, 1, _groundLayer);


                    var Dir = Vector3.zero;
                    if (RightDetHit.collider != null)
                    {
                      //  float PushBack = RightDetHit.distance;
                      //  transform.position += Vector3.left * PushBack;

                        if(transform.localScale.x > 0)
                            Dir = transform.position - RightDetHit.transform.position;
                        else
                            Dir = RightDetHit.transform.position - transform.position;

                    }
                    else if(LeftDetHit.collider != null)
                    {
                     //   float PushBack = LeftDetHit.distance;
                      //  transform.position += Vector3.right * PushBack;

                        if (transform.localScale.x > 0)
                            Dir = LeftDetHit.transform.position - transform.position;
                        else
                            Dir = transform.position - LeftDetHit.transform.position;
                    }

                    Vector3 targetPos = transform.position + (Vector3)Dir.normalized;
                    transform.position = Vector3.Lerp(transform.position, targetPos, 20 * Time.deltaTime);
                }
            }
            else
            {
                if (_horizontalDirection != 0)   // Only If The Player is Moving Forwards
                {
                    Vector2 DetPos = new Vector2(BoxCol.bounds.center.x, BoxCol.bounds.center.y -(BoxCol.size.y - EdgeVal) / 1.5f);
                    Vector2 DetSize = new Vector2(BoxCol.size.x, EdgeVal);
                    RaycastHit2D RightDetHit = Physics2D.BoxCast(DetPos, DetSize, 0, Vector2.right, 1, _groundLayer);
                    RaycastHit2D LeftDetHit = Physics2D.BoxCast(DetPos, DetSize, 0, Vector2.left, 1, _groundLayer);

                    var Dir = Vector3.zero;
                    if (RightDetHit.collider != null)
                    {
                        // float PushBack = RightDetHit.distance;
                        //  transform.position += Vector3.left * PushBack;

                        Dir = RightDetHit.transform.position - transform.position;

                    }
                    if (LeftDetHit.collider != null && _horizontalDirection < 0)
                    {
                        //  float PushBack = LeftDetHit.distance;
                        //    transform.position += Vector3.right * PushBack;

                        Dir = transform.position - LeftDetHit.transform.position;
                    }

                    Vector3 targetPos = transform.position + (Vector3)Dir.normalized;
                    //transform.position += Vector3.Lerp(transform.position, targetPos, 50 * Time.deltaTime);
                    transform.position += (Vector3)Dir.normalized * 10 * Time.deltaTime;
                }
            }
        }
    }

    public float UpEdgeForce;
    private void EdgeDetections()
    {
       // RaycastHit2D UpLeftHit = Physics2D.BoxCast(UpLeftEdgeDet.bounds.center, UpLeftEdgeDet.size, 0, Vector2.up, 1,
        //              _groundLayer);
       // RaycastHit2D UpRightHit = Physics2D.BoxCast(UpRightEdgeDet.bounds.center, UpRightEdgeDet.size, 0, Vector2.up, 1,
                   //  _groundLayer);
      //  RaycastHit2D UpHit = Physics2D.BoxCast(UpMidDet.bounds.center, UpMidDet.size, 0, Vector2.up, 1,
                  //   _groundLayer);


        RaycastHit2D DownLeftHit = Physics2D.BoxCast(DownEdgeDet.bounds.center, DownEdgeDet.size, 0, Vector2.left, 1,
                      _groundLayer);
        RaycastHit2D DownRightHit = Physics2D.BoxCast(DownEdgeDet.bounds.center, DownEdgeDet.size, 0, Vector2.right, 1,
                    _groundLayer);
        RaycastHit2D MidRightHit = Physics2D.BoxCast(DownMidDet.bounds.center, DownMidDet.size, 0, Vector2.right, 1,
                     _groundLayer);
        RaycastHit2D MidLeftHit = Physics2D.BoxCast(DownMidDet.bounds.center, DownMidDet.size, 0, Vector2.left, 1,
                   _groundLayer);

        if (DownLeftHit.collider != null && MidLeftHit.collider == null || DownRightHit.collider != null && MidRightHit.collider == null)
        {
            transform.position += Vector3.up * UpEdgeForce;
        }
    }

    //========On Air Mov Sys====================

    int MaxMana = 100;
    float AddManaDelCou;
    bool IsRestor;
    private void AirSysMov()
    {
        float CountMul = 2;
        if (IsOnAir)
        {
            OnAirManaCount -= Time.deltaTime / CountMul;
            OnAirManaSlider.value = OnAirManaCount;

            IsRestor = false;  // Mana Cnat Be Restor In Air
            AddManaDelCou = 0;

            if (OnAirContrJoys.Vertical != 0)
            {
                _rb.linearVelocity = new Vector2(OnAirContrJoys.Horizontal * _movementAcceleration,
                    OnAirContrJoys.Vertical * _movementAcceleration);

               // AudioMan.PlayAirMovSFX(ref MovDel, InterDelay, transform.position);

                //  animate.SetBool("OnAir Mov", true);
            IsAirMoving = true;
            }
            else
            {
                IsAirMoving = false;
                _rb.linearVelocity = Vector2.zero;
              //  animate.SetBool("OnAir Mov", false);
            }

            if (OnGround || OnAirManaCount <= 0)
            {
                OnAirManaCount = 100;
                OnAirContrJoys.gameObject.SetActive(false);
                OnAirManaSlider.gameObject.SetActive(false);
            //    animate.SetBool("OnAir Mov", false);
              //  animate.SetTrigger("BackToIdle");
                IsOnAir = false;
            }
        }
        else
        {
            // How Mana Will Be Restor = when The Player Stand On Ground for 5 Sec

            float AddmanaDel = 5f;
            if (!IsRestor)
            {
                AddManaDelCou += Time.deltaTime;
                if (AddManaDelCou >= AddmanaDel)
                {
                    AddManaDelCou = AddmanaDel;
                    IsRestor = true;
                }
            }
            else
            {
                if (OnAirManaCount >= MaxMana)
                {
                    OnAirManaCount = MaxMana;
                    IsRestor = false;
                    OnAirManaSlider.gameObject.SetActive(false);
                }
                else
                    OnAirManaCount += Time.deltaTime;
            }
        }
    }

    private void OnAir()
    {
        OnAirManaCount = MaxMana;
        IsOnAir = true;
        OnAirContrJoys.gameObject.SetActive(true);
        OnAirManaSlider.gameObject.SetActive(true);
    //    animate.SetTrigger("OnAir");
        AirDeathTime = 0;
    }

    //===========================Wall Jump System=====================================

    private void WallJumpin()
    {
        if (OnWall() && !OnGround && Input.GetButtonDown("Jump"))
        {
            WallJumping();
        }
    }

    private void FallMultiplier()
    {
        _rb.linearDamping = _airLinearDrag;


        if (!IsOnAir && !IsWindEff && !IsDashing)
        {
            if (_rb.linearVelocity.y < 0)
            {
                _rb.gravityScale = _fallMultiple;
            }
         //   else if (_rb.velocity.y > 0 && _canJump)   // For Still Pressing The Button For More Jump Value
            //{
               // _rb.gravityScale = _lowJumpFallMultiple;
         //   }
            else
            {
                _rb.gravityScale = 1f;
            }
        }
        else
        {
            if (!IsAirMoving)
                _rb.gravityScale = _fallOnAirMult;
        }
    }

    // ==========================Detection System===================


    public bool IsOnGround()
    {
        return OnGround;
    }

    public bool IsFalling => !OnGround && _rb.linearVelocity.y <= 0;
    bool IsFall, CallFall;
    private void FallSFX()
    {
        if (IsFalling)
        {
            CallFall = true;
            IsFall = true;

            if (IsJumpPad)
            {
                _extraJumps = 1;
                IsJumpPad = false;
                ResetJump();
            }
        }
        else
        {
            if (OnGround && IsFall)
            {
                _isJumping = false;
                CantMovAnim = false;
                // Use a pre-created UnityEvent listener to avoid allocating a new delegate each landing
                ChangeAnim("IsFalling", _fallFinishEvent);
                AudioMan.FallSFX(GroundCheck.transform.position);
                IsFall = false;
            }
        }
    }

    private void OnFallFinished()
    {
        CallFall = false;
    }


    private void PlaySFX(AudioClip Clip, ParticleSystem VFX = null)
    { 
        float Mov = _movementAcceleration;
        float MovDelay = (Mov * (1 + MovMul)) / 100;

        InterDelay = (2 - MovDelay) / 2;
        AudioMan.PlayInTimeSFX(ref MovSFXDel, InterDelay, GrouSFXObj, Clip, VFX);
    }

    float MovSFXDel;
    [Space]
    public bool IsGrouXGrass;
    private void IsOnGroundSFX()
    {
        // Throttle SFX calls to avoid allocations and heavy work every frame
       // if (_sfxTimer > 0f)
          //  _sfxTimer -= Time.deltaTime;

      //   else
       //      PlaySFX(GrassSFX, GrassVFX);


        if (OnGround && IsMoving && _sfxTimer <= 0f)
        {
            if (!IsGrouXGrass)
                PlaySFX(GrouSFX, GrouVFX);
            else
                PlaySFX(GrassSFX, GrassVFX);

           // _sfxTimer = _sfxInterval;
        }
    }

    private void RayCastGroundCheck()
    {
        OnGround = IsGrounded();
    }

    private bool IsGrounded()
    {
        bool IsGround = false;
        RaycastHit2D Box = Physics2D.BoxCast(transform.position, BoxCol.size, 0, Vector2.down, 1, _groundLayer);
        RaycastHit2D GrassDet = Physics2D.BoxCast(transform.position, BoxCol.size, 0, Vector2.down, 1, GrassLayer);

        if (Box.collider != null)
        {
            IsGround = true;
        }

        if (GrassDet.collider != null)
            IsGrouXGrass = true;
        else if (Box.collider != null)
            IsGrouXGrass = false;
        return IsGround;
    }

    // -----------------wall detection-------------------------------

    private bool OnWall()
    {
        //_onWall = Physics2D.Raycast(transform.position, Vector2.right, _wallRaycastLength, _wallLayer) || Physics2D.Raycast(transform.position, Vector2.left, _wallRaycastLength, _wallLayer);
        //_onRightWall = Physics2D.Raycast(transform.position, Vector2.right, _wallRaycastLength, _wallLayer);

        float extraHeightText = 1f;
        RaycastHit2D RightHit2D = Physics2D.BoxCast(BoxCol.bounds.center, BoxCol.bounds.size, 0f, Vector2.right, extraHeightText, _wallLayer);
        RaycastHit2D LeftHit2D = Physics2D.BoxCast(BoxCol.bounds.center, BoxCol.bounds.size, 0f, Vector2.left, extraHeightText, _wallLayer);

        if (RightHit2D.collider != null)
        {
            WallInterPos = RightHit2D.point;
            _onRightWall = false;
        }
        else if(LeftHit2D.collider != null)
        {
            WallInterPos = LeftHit2D.point;
            _onRightWall = true;
        }

        return RightHit2D.collider != null || LeftHit2D.collider != null;
    }

    void WallGrab()
    {
        _rb.gravityScale = 0f;
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);
    }

    void WallSlider()
    {
        _rb.linearDamping = 2.5f;
        _extraJumps = 0;
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, -_maxMoveSpeed * _wallSliderModifier);
        if (!_onRightWall)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else
            transform.localScale = new Vector3(-1, 1, 1);
    }

    private void WallJumping()
    {
        _extraJumps = 0;
        Vector2 jumpDirection = _onRightWall ? Vector2.left : Vector2.right;
   
        _rb.AddForce(Vector2.up * WallJumpVal, ForceMode2D.Impulse);
        _rb.AddForce(jumpDirection * WallJumpX , ForceMode2D.Impulse);

    }

    private IEnumerator NormalWallJump()
    {
        Vector2 jumpDirection = _onRightWall ? Vector2.left : Vector2.right;
        _rb.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
        _rb.AddForce(jumpDirection * (_jumpForce / 2), ForceMode2D.Impulse);
        yield return new WaitForSeconds(NormalWallJumpDur);
        _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
    }


    void SticktoWall()
    {
        if (_onRightWall && _horizontalDirection <= 0f)
        {
            _rb.linearVelocity = new Vector2(1f, _rb.linearVelocity.y);
        }
        else if (!_onRightWall && _horizontalDirection >= 0f)
        {
            _rb.linearVelocity = new Vector2(-1f, _rb.linearVelocity.y);
        }

        if (_onRightWall)
        {
            transform.localScale = Vector3.one;
        }
        else if (!_onRightWall)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    //------------------------Npc X Gadgets Sys----------------

    public bool GadgCanMove;

    public void GadgIsMov(bool IsMoving, GameObject target)
    {
        GadgCanMove = IsMoving;
        Target = target;
    }

    private void SidesObstaclesDetection()
    {
        if (MoveType == AirXGrouType.GroundType)
        {
            float SideDetLength = 1f;
            //RaycastHit2D RightSideDet = Physics2D.BoxCast(BoxCol.bounds.center, BoxCol.bounds.size, 0f, Vector2.right, SideDetLength, ObstLayers);
            //RaycastHit2D LeftSideDet = Physics2D.BoxCast(BoxCol.bounds.center, BoxCol.bounds.size, 0f, Vector2.left, SideDetLength, ObstLayers);

            //RaycastHit2D UpObstDetSide = Physics2D.Raycast(UpObstDetObj.position, Vector2.right, SideDetLength, ObstLayers);
            RaycastHit2D RightObstDetSide = Physics2D.Raycast(ObstDetObj.position, Vector2.right, SideDetLength, ObstLayers);
            float MaxDownObstLim = Vector2.Distance(DownGroundMaxDet.position, ObstDetObj.position);
            RaycastHit2D DownObstDet = Physics2D.Raycast(ObstDetObj.position, Vector2.down, MaxDownObstLim, ObstLayers);

            bool CanJump = false;
            if (DownGroundMaxDet != null)
            {
                if (DownObstDet.collider != null)   // If There The Ground Is not Far away
                    CanJump = true;
            }
            else CanJump = true;

            if (CanJump)
            {
                if (RightObstDetSide.collider != null)
                {
                    if (UpJumpLimObj != null)
                    {
                        CanJump = true;
                        RaycastHit2D UpJumpSide = Physics2D.Raycast(UpJumpLimObj.position, Vector2.right, SideDetLength, ObstLayers);

                        if (UpJumpSide.collider == null)
                        {
                            Jumping();
                        }
                    }
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        // Gizmos.DrawLine(transform.position, transform.position + Vector3.right * _wallRaycastLength);
        // Gizmos.DrawLine(transform.position, transform.position + Vector3.left * _wallRaycastLength);

        if(BoxCol != null)
        {
            //For Edge Add Jump Val System Effect
            Vector2 BoxYSize = new Vector2(BoxCol.size.x, BoxCol.size.y - (EdgeVal * 2));
            Gizmos.DrawWireCube(BoxCol.bounds.center, BoxYSize);

            Vector2 BoxXSize = new Vector2(BoxCol.size.x - (EdgeVal * 2), BoxCol.size.y);
            Gizmos.DrawWireCube(BoxCol.bounds.center, BoxXSize);

            //For Ground Det
            Vector2 GrouDownPos = new Vector2(BoxCol.bounds.center.x, BoxCol.bounds.center.y - (BoxCol.size.y / 2));
            Vector2 GrouDownSize = new Vector2(BoxCol.size.x - .1f, 1);
            Gizmos.DrawWireCube(GrouDownPos, GrouDownSize);
        }
    }

    //========================Scripts Effects=========================

    public List<EffectData> effectData = new List<EffectData>();
    private List<ReachMovToPosData> MovToPosEffList = new List<ReachMovToPosData>();

    public void SetHpBar(HealthBar HpBar)
    {
        healthBar = HpBar;
    }

    private void EffectMan()
    {
        if (effectData.Count > 0)
        {
            // Use index-based loop to avoid allocating an enumerator each frame
            for (int i = 0; i < effectData.Count; i++)
            {
                var effData = effectData[i];
                if (effData.effectType == EffType.EffPerSec)
                {
                    effData.TimeCount += Time.deltaTime;

                    if (effData.TimeCount >= effData.EffTime)
                    {
                        CloseEffSys(effData.EffectObjKey);
                        // CloseEffSys will handle removing from lists. Return to avoid modifying collection during iteration.
                        return;
                    }
                }
            }
        }

        //Check For Mov To Pos Eff i--

        if (MovToPosEffList.Count > 0)
            ReachPosData = MovToPosEffList[MovToPosEffList.Count - 1];
        else ReachPosData = null;
    }

    public void AddEff(EffectData Data)
    {
        EffectSystem effSys = Data.effectSystem;
        bool CantAdd = true;

        if (effSys == EffectSystem.MovXTranType || effSys == EffectSystem.SlowMov || effSys == EffectSystem.AddSpeed)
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

        if (effSys == EffectSystem.SlowMov)
            MovMul -= EffMul;
        else if (effSys == EffectSystem.AddSpeed)
            MovMul += EffMul;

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
        if(effectData.Count > 0)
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

    //---------------- Transform Eff System-----------------------


    public void TransfEffMovType(Vector2 Transpos, ReachMovToPosData ReachMovEffdata, GameObject hitObj,
        int baseDam, string EffTag, bool IsEffByObj)
    {
        ReachMovToPosData Data = ReachMovEffdata;
        Data.TranPos = TranXMovPos(Transpos);
        Data.TranEff = EffTag;
        MovToPosEffList.Add(Data);
    }

    public void TransfEffGhostType(Vector2 Transpos, ReachMovToPosData ReachMovEffdata, GameObject hitObj,
        int baseDam, string EffTag, bool IsEffByObj)
    {
        float XPos = 0;
        float YPos = 0;

        float PosX = 0;
        float PosY = 0;

        if (Mathf.Abs(Transpos.x - transform.position.x) > BoxCol.size.x)
        {
            if (Transpos.x > transform.position.x)
                XPos = Transpos.x - BoxCol.size.x;
            else
                XPos = Transpos.x + BoxCol.size.x;

            Vector2 XPosition = new Vector2(XPos, BoxCol.bounds.center.y - (BoxCol.bounds.center.y * .2f));

            RaycastHit2D RightDet = Physics2D.BoxCast(XPosition, BoxCol.size, 0, Vector2.right, 1, ObstLayers);
            RaycastHit2D LeftDet = Physics2D.BoxCast(XPosition, BoxCol.size, 0, Vector2.left, 1, ObstLayers);
            if (LeftDet.collider != null || RightDet.collider != null)
                PosX = XPos;
            else if (LeftDet.collider == null && RightDet.collider == null)
                PosX = Transpos.x;
        }
        else
            PosX = transform.position.x;

        if (Mathf.Abs(Transpos.y - transform.position.y) > BoxCol.size.y)
        {
            if (Transpos.y > transform.position.y)
                YPos = Transpos.y - BoxCol.size.y;
            else
                YPos = Transpos.y + BoxCol.size.y;

            Vector2 YPosition = new Vector2(BoxCol.bounds.center.x - (BoxCol.bounds.center.x * .2f), YPos);

            RaycastHit2D UpDet = Physics2D.BoxCast(YPosition, BoxCol.size, 0, Vector2.up, 1, ObstLayers);
            RaycastHit2D DownDet = Physics2D.BoxCast(YPosition, BoxCol.size, 0, Vector2.down, 1, ObstLayers);
            if (DownDet.collider != null || UpDet.collider != null)
                PosY = YPos;
            else if (DownDet.collider == null && UpDet.collider == null)
                PosY = Transpos.y;
        }
        else
            PosY = transform.position.y;

        ReachMovToPosData Data = ReachMovEffdata;
        Data.TransformPos = new Vector2(PosX, PosY);
        Data.TranEff = EffTag;
        MovToPosEffList.Add(Data);
    }

    private Vector2 TranXMovPos(Vector2 Transpos)
    {
        float YDiff = Transpos.y - transform.position.y;
        float XDiff = Transpos.x - transform.position.x;

        float XPos = 0;
        float YPos = 0;
        if(Mathf.Abs(YDiff) > BoxCol.size.y)
        {
            float yPos = 0;
            if (Transpos.y > transform.position.y)
                yPos = -BoxCol.size.y;
            else
                yPos = BoxCol.size.y;
            YPos = Transpos.y + (yPos / 1.5f);
        }
        else
        {
            YPos = transform.position.y;
        }

        if (Mathf.Abs(XDiff) > BoxCol.size.x)
        {
            float xPos = 0;
            if (Transpos.x > transform.position.x)
                xPos = -BoxCol.size.x;
            else
                xPos = BoxCol.size.x;
            XPos = Transpos.x + (xPos / 1.5f);
        }
        else
        {
            XPos = transform.position.x;
        }

        Vector2 TranPos = new Vector2(XPos, YPos);
        return TranPos;
    }

    private void TransEffMan()
    {
        if (ReachPosData != null)
        {
            if (ReachPosData.effType == MovToPosType.MovToPos || ReachPosData.effType == MovToPosType.GetObjToPos)
            {
                transform.position = Vector2.Lerp(transform.position, ReachPosData.TranPos, ReachPosData.MovSpeed * Time.deltaTime);

                bool CancelEff = false;

                if (ReachPosData.effDurType == EffType.Onehit)
                {  //  healthBar.CallEffect(EffectSystem.TransToPos, false, false, true);
                    float Dis = Vector2.Distance(ReachPosData.TranPos, transform.position);
                    if (Dis <= 2)
                    {
                        CancelEff = true;
                    }
                }
                else
                {
                    ReachPosData.Data.EffTime -= Time.deltaTime;
                    if (ReachPosData.Data.EffTime <= 0)
                    {
                        CancelEff = true;
                    }
                }

                if (CancelEff)
                {
                    PlayerAtt.CantAttack(false);
                    CantMove(false, false);
                    if (ReachPosData.ReachPosAttData != null)
                        ReachPosData.ReachPosAttData.StartAttacking(ReachPosData.BaseDam, playerLevel, null, this.gameObject,
                        this.gameObject);

                    PlayerManager.instance.CallPoolObject(ReachPosData.TranEff, transform.position, Quaternion.identity);
                    MovToPosEffList.Remove(ReachPosData);
                    CloseEffMul(ReachPosData.Data);
                }
                else
                {
                    //  healthBar.CallEffect(EffectSystem.TransToPos, false, false, true);
                    CantMove(true, true);
                    PlayerAtt.CantAttack(true);
                }
            }
            if (ReachPosData.effType == MovToPosType.TransfToPos || ReachPosData.effType == MovToPosType.GetObjTransfToPos)
            {
                ReachPosData.TransTime -= Time.deltaTime;
                if (ReachPosData.TransTime <= 0)
                {
                    transform.position = ReachPosData.TransformPos;
                    transform.localScale = Vector2.one;
                    if (ReachPosData.ReachPosAttData != null)
                        ReachPosData.ReachPosAttData.StartAttacking(ReachPosData.BaseDam, playerLevel, null, this.gameObject,
                            this.gameObject);
                    PlayerManager.instance.CallPoolObject(ReachPosData.TranEff, transform.position, Quaternion.identity);
             
                    MovToPosEffList.Remove(ReachPosData);
                    CloseEffMul(ReachPosData.Data);
                    return;
                }
            }
        }
    }
}
