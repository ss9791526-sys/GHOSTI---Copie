using Assets.SimpleLocalization.Scripts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

public class MovingObjsSys : MonoBehaviour
{
    public bool StartMov; 

    [Header("Patrol Points")]
    [SerializeField] private bool CanMov;

    [Header("For Can Mov bool")]
    [SerializeField] GameObject ObjToPatrol;
    [SerializeField] private float idleDuration, MovSFXRate;
    [SerializeField] private Transform StartPos;
    [SerializeField] private AudioClip MovSFX;
    [SerializeField] private PatrolPosData[] PatrolPos;
    [SerializeField] private float MovSpeed;
    [SerializeField] LeanTweenType MoveType;
    [SerializeField] AudioSource AudSource;
    public bool AddXReduce;

    [Header("Mov Per PermType")]
    [SerializeField] bool IsMovByPerm;
    [SerializeField] private TransPos[] TranPosDet;

    [Header("Return Section")]
    [SerializeField] private ReturnType BackToStartPosType;
    [Range(0, 1)]
    [SerializeField] private float ReturnMovMul;
    [SerializeField] private bool CanBeDestInReturn, IsDamObject;
    bool IsReturnBack, CanPatrol;

    [Header("PatrolType")]
    [SerializeField] private PatrolType Patroltype;
    [SerializeField] private AudioClip DetSFX;
    Collider2D Coll;
    float StartMovDur;
    public bool CantDetect;

    public Transform CallMovPosNum;

    [System.Serializable]
    private class PatrolPosData
    {
        public bool IsIdlePos;
        public Transform PatrolPos;
    }
    public enum PatrolType
    {
        NormalType, InRangeType
    }

    public enum ReturnType
    {
        Normal, TransToStartPos
    }

    [System.Serializable]
    public class TransPos
    {
        public CircleCollider2D TranPermisionObj;
        public Transform TranPos;
    }

    public enum PatrolSysType
    {
        PatrolByPerm,
         NorPatrol
    }

    public Transform Target;
    private Vector2 Startpos;
    private Vector2[] Patrolpos;
    public bool CantPatrol, BackToStrt;

    public int PatrolPosNum;

    public float idleTimer;

    Animator anim;
    GameObject Player;
    PauseLvlMan PauseMan;
    private void Start()
    {
        if (anim == null)
            anim = GetComponent<Animator>();
        if(PauseMan == null) PauseMan = FindObjectOfType<PauseLvlMan>();
        Coll = GetComponent<Collider2D>();

        if (CanMov)
        {
            Startpos = StartPos.gameObject.transform.position;
            Patrolpos = new Vector2[PatrolPos.Length];
            ObjToPatrol.transform.position = StartPos.gameObject.transform.position;
            StartMovDur = MovSpeed;
            
             AudSource = gameObject.AddComponent<AudioSource>();

            if (IsMovByPerm)
            {
                MovForwAction.AddListener(MovForwards);
                MovBackAction.AddListener(MovBackSys);
                MovAction.AddListener(MovObjAction);
            }
            for (int i = 0; i < PatrolPos.Length; i++)
                Patrolpos[i] = PatrolPos[i].PatrolPos.gameObject.transform.position;

            for (int i = 0; i < PatrolPos.Length; i++)
                if (StartPos == PatrolPos[i].PatrolPos)
                {
                    PatrolPosNum = i;
                    Target = PatrolPos[i].PatrolPos;
                }

            if(TranPosDet.Length > 0)
            {
                for (int i = 0; i < TranPosDet.Length; i++)
                {
                    MovingPerObjSys Data = TranPosDet[i].TranPermisionObj.gameObject.AddComponent<MovingPerObjSys>();
                    Data.SetData(TranPosDet[i].TranPos, this);
                }
            }

            Target = PatrolPos[PatrolPosNum].PatrolPos;
        }
    }

    string CurrName;
    private void ChangeAnim(string AnimName, UnityEvent FinEvent = null)
    {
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
                    anim.CrossFade(AnimName, 0.2f);
                }
                else FinEvent.Invoke();
            }
            else FinEvent.Invoke();

            CurrName = AnimName;
        }
    }

    private void StartMoving()
    {
        if(Target != null)
        {
            float Distance = Vector2.Distance(Target.transform.position, transform.position);
            float Dur = Distance / MovSpeed;
            if(Distance > 2)
                LeanTween.moveLocal(ObjToPatrol, Target.transform.position, Dur).setDelay(.1f).setEase(MoveType);
        }
    }

    private void Update()
    {
        for (int i = 0; i < PatrolPos.Length; i++)
        {
            PatrolPos[i].PatrolPos.gameObject.transform.position = Patrolpos[i];
        }
        StartPos.transform.position = Startpos;

        if (!CantPatrol)
        {
            if (Target != null)
            {
                float Dis = Vector2.Distance(Target.transform.position, ObjToPatrol.transform.position);
                if (Dis > 1)
                    LvlAudioManagement.instance.PlayInTimeSFX(ref MovSFXDel, MovSFXRate, AudSource, MovSFX);
            }

             PatrolSys();
        }
        Player = PlayerManager.instance.GetMC();
    }

    float MovSFXDel;

    private void PatrolSys()
    {
        bool Patrol = false;

        if (IsMovByPerm)
        {
            MovByPerSys();
        }
        else
        {
            if (Patroltype == PatrolType.InRangeType)
            {
                Patrol = CanPatrol;
            }
            else Patrol = true;
        }

        if (Patrol)
        {
            if (IsDamObject)
            {
                Coll.enabled = false;
            }
            if (PatrolPos.Length > 0)
            {
                float Dis = Vector2.Distance(PatrolPos[PatrolPosNum].PatrolPos.transform.position, transform.position);

                if (Dis <= 1)
                    DirectionChange(PatrolPos[PatrolPosNum].IsIdlePos);
                else
                    Target = PatrolPos[PatrolPosNum].PatrolPos;
            }
        }
        else
        {
            if (IsDamObject) Coll.enabled = false;
        }
    }

    //======Moving Obj Type System =======================

    public List<GameObject> InObj = new List<GameObject>();

    private void OnTriggerEnter2D(Collider2D Coll)
    {
        List<GameObject> Players = PlayerManager.instance.GetPlayersInGame();
        bool StartDet = false;


        if (Players.Contains(Coll.gameObject))
        {
            if (Patroltype == PatrolType.InRangeType)
            {
                if (!CantDetect)
                {
                    CanPatrol = true;
                    ChangeAnim("StartMoving");
                    PlayerManager.instance.CallPoolObject("SFX", transform.position, Quaternion.identity, true, DetSFX, true);
                    CantDetect = true;
                }
            }
            else
                StartDet = true;
        }

        if (StartDet)
        {

            if (Coll.gameObject == Player)
                IsTriggerByPlayer = true;

            InObj.Add(Coll.gameObject);
            Coll.gameObject.transform.parent = this.transform;
        }
    }

    public void IsFallObj(bool isFall)
    {
        if (isFall)
        {
            LeanTween.moveLocal(ObjToPatrol, ObjToPatrol.transform.position, 0).setDelay(0f).setEase(MoveType);
            if (InObj.Count > 0)
            {
                for (int i = 0; i < InObj.Count; i++)
                {
                    InObj[i].transform.parent = null;
                }
            }
        }
        else
        {
            StartMoving();
        }
    }

    private void OnTriggerExit2D(Collider2D Coll)
    {
        if (InObj.Count > 0)
        {
            for (int i = 0; i < InObj.Count; i++)
            {
                if (Coll.gameObject == InObj[i])
                {
                    if (Player == Coll.gameObject)
                    {
                        IsTriggerByPlayer = false;
                    }

                    Coll.gameObject.transform.parent = null;
                    InObj.RemoveAt(i);
                    return;
                }
            }
        }
    }

    UnityEvent MovForwAction = new UnityEvent();
    UnityEvent MovBackAction = new UnityEvent();
    UnityEvent MovAction = new UnityEvent();
    bool IsTriggerByPlayer;
    bool CantCallMovObj;
    private void MovByPerSys()
    {
        if (IsTriggerByPlayer && !CantCallMovObj)
        {
            int Num = PatrolPosNum;
            bool MovForw = false;
            bool MovBack = false;

            if (Num + 1 >= TranPosDet.Length)
                MovForw = false;
            else
                MovForw = true;

            if (Num - 1 < 0)
                MovBack = false;
            else
                MovBack = true;

            if (MovForw)
                OpenButtData(MovForwAction, "_Go to next destination", Player);
            else
                CloseButtData("_Go to next destination");

            if (MovBack)
                OpenButtData(MovBackAction, "_Go to previous destination", Player);
            else
                CloseButtData("_Go to previous destination");
        }
        else
        {
            CloseButtData("_Go to previous destination");
            CloseButtData("_Go to next destination");
        }

        if (Target != null)
        {
            float Dis = Vector2.Distance(Target.gameObject.transform.position, transform.position);
            if (Dis <= 1)
                CantCallMovObj = false;
            else
                CantCallMovObj = true;
        }

    }

    public void CallMovObj(Transform Pos, bool IsCloseEff)
    {
        if (Target != Pos)
        {
            if (!IsCloseEff)
            {
                CallMovPosNum = Pos;
                OpenButtData(MovAction, "_Call moving obj", Player);
            }
            else
            {
                CloseButtData("_Call moving obj");
            }
        }
    }

    private void OpenButtData(UnityEvent Event, string Text, GameObject Coll)
    {
        PauseMan.ActionButtSet(Event, Text, Text + gameObject.name, false, Coll, false, null);
    }

    private void CloseButtData(string Text)
    {
        PauseMan.ActionButtClose(Text + gameObject.name, null);
    }

    private void MovForwards()
    {
        PatrolPosNum++;
        Target = PatrolPos[PatrolPosNum].PatrolPos;
        CloseButtData("_Go to previous destination");
        CloseButtData("_Go to next destination");
        StartMoving();
    }

    private void MovBackSys()
    {
        PatrolPosNum--;
        Target = PatrolPos[PatrolPosNum].PatrolPos;

        CloseButtData("_Go to previous destination");
        CloseButtData("_Go to next destination");
        StartMoving();
    }

    private void MovObjAction()
    {
        for (int i = 0; i < TranPosDet.Length; i++)
            if (TranPosDet[i].TranPos == CallMovPosNum)
                PatrolPosNum = i;
        Target = CallMovPosNum;
        CloseButtData("_Call moving obj");
        StartMoving();
    }

    //=========================Changing Direction Sec======================

    private void DirectionChange(bool CanIdle)
    {
        bool StopIdle = false;
        if (CanIdle)
        {
            idleTimer += Time.deltaTime;

            if (idleTimer > idleDuration)
            {
                idleTimer = 0;
                StopIdle = true;
            }
        }
        else
            StopIdle = true;

        if (StopIdle)
        {
            int PatrolNum = PatrolPosNum;
            int Num = 0;
            if (!AddXReduce)
                Num = PatrolNum += 1;
            else
                Num = PatrolNum -= 1;

            if (Num >= PatrolPos.Length)
            {
                if (CanBeDestInReturn)
                    gameObject.SetActive(false);

                if (BackToStartPosType == ReturnType.TransToStartPos)
                {
                    PatrolPosNum = 0;
                    ObjToPatrol.transform.position = PatrolPos[PatrolPosNum].PatrolPos.transform.position;
                }
                else
                {
                    if (Patroltype == PatrolType.InRangeType)
                        IsReturnBack = true;

                    MovSpeed = (StartMovDur * ReturnMovMul);
                }
                AddXReduce = true;
                PatrolPosNum--;
            }
            else if (Num < 0)
            {
                AddXReduce = false;
          
                MovSpeed = StartMovDur;

                if (Patroltype == PatrolType.InRangeType)
                {
                    if (IsReturnBack)
                        CanPatrol = false;
                    CantDetect = false;
                    IsReturnBack = false;
                }
                else PatrolPosNum++;
            }
            else
                PatrolPosNum = Num;

            Target = PatrolPos[PatrolPosNum].PatrolPos;

            StartMoving();

            idleTimer = 0;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
    }
}

public class MovingPerObjSys : MonoBehaviour
{
    Transform ObjPos;
    MovingObjsSys MovObj;

    public void SetData(Transform Pos, MovingObjsSys MovingObj)
    {
        ObjPos = Pos;
        MovObj = MovingObj;
    }

    private void OnTriggerEnter2D(Collider2D Coll)
    {
        if(Coll.gameObject == PlayerManager.instance.GetMC())
        {
            MovObj.CallMovObj(ObjPos, false);
        }
    }

    private void OnTriggerExit2D(Collider2D Coll)
    {
        if (Coll.gameObject == PlayerManager.instance.GetMC())
        {
            MovObj.CallMovObj(ObjPos, true);
        }
    }

}
