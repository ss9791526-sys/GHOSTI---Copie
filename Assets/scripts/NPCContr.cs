using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;
using TMPro;
using System.Collections.Generic;

public class NPCContr : MonoBehaviour
{
    private DialoguesManager DialogueMan;
    private PauseLvlMan PauseMan;
    private GameObject PlayerTag;
    private InGamePointerObjData PointerData;

    public enum NPCType
    {
        MainTalkingNPC,
        MissNPC,
        RegulaireNPC
    }

    public enum NPCQuestType
    {
        WorldQuestNPC,
        SideQuestNPC
    }

    public enum CharaType
    {
        NPC,
        InGameChara
    }

    [Header("Base Data")]
    [SerializeField] private GameObject IsTalkNPCIcon;
    [SerializeField] private Transform FaceTargIcon;
    [SerializeField] private ObjsDataScrObj NpcData;
    [SerializeField] private AnimParts[] PartsToAnim;

    public ObjsDataScrObj GetObjData()
    {
        return NpcData;
    }

    public Transform FaceTarPos()
    {
        return FaceTargIcon;
    }


    [Header("NPC Data")]
    [SerializeField] private CharaType charaType;
    [SerializeField] private NPCShowType NPCShowtype;
    [SerializeField] private TextAsset TextsHold;
    [SerializeField] private TranslatorText NameText;
    [SerializeField] NPCType _NPCType;
    public bool InDia;          // Called If The NPC Is On Dia Mode To Stop Idle Rand Behav Sys

    [Header("Only For MissNPCType")]
    [SerializeField] InGameMiss MissNPCData;


    [Header("Only For Main NPC Type")]
    [SerializeField] private FirstTimeDiaRange FirstDiaRange;
    private bool FirstTimeBool;  // To Check For The First Time Dia (Only For Ont Time Lock Type
    [SerializeField] private FirstTimeTalkType FirstTimeTalktype;
    [SerializeField] private List<LevelCounter.RewData> TalkToNpcRew = new List<LevelCounter.RewData>();

    [Header("Detection Section")]
    [SerializeField] private Vector2 DetRange;
    [SerializeField] private float CollDis;
    [SerializeField] private LayerMask PlayerLayer, ObstLayer;
    [SerializeField] private BoxCollider2D BoxCol;
    private int FirstTimeRange;

    [Header("Side Quest NPC Check")]
    [SerializeField] private DialoguesManager.DialogueInfos InMissDia;
    public bool OnMiss;    // Called If The NPC Has Initialze A Miss For In Miss Dialogue

    [Header("First Time Dialogue")]
    [SerializeField] private DialoguesManager.DialogueInfos FirstTalkDialogue;
    [SerializeField] private DialoguesManager.DialogueInfos FirstTalkNearByDia;

    [Header("Normal Dialogue Section")]
    [SerializeField] private DialoguesManager.DialogueInfos InLvlNorDia;
    [SerializeField] private DialoguesManager.DialogueInfos InLvlNearByDia;
    
    [Header("Fin Lvl Dialogue Section")]
    [SerializeField] private DialoguesManager.DialogueInfos FinLvlDia;
    [SerializeField] private DialoguesManager.DialogueInfos FinLvlNearByDia;
    bool LvlFinished;

    private UnityEvent TalkAction = new UnityEvent();

    [Header("Near By Section")]

    [SerializeField] private DialoguesManager.DialogueInfos NearByDia;

    public bool PlaInRange;  // To Set Butt Talk Action
    public bool FacingPla;   // If The Player Is Not Covering By Ground
                              // Bool To Make The NPCs Not Facing The Target Until the Player Leaves The Range And Back Over (After Fin Dia)
   
    //Facing Target Sys
    public Transform Target;
    public float TargRot;

    public enum NPCShowType
    {
        ShowInLvl,
        RandomShow
    }

    public enum FirstTimeTalkType
    {
        InRange,
        TalkButt
    }

    public enum FirstBoolLockType
    {
        OneTimeLock,
        LockByLevel
    }

    public enum FirstTimeDiaRange
    {
        OnRange,
        randomRange
    }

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

    private void Start()
    {
        IsTalkNPCIcon.SetActive(false);
       // IsTalkBullIcon.SetActive(false);

        if (charaType == CharaType.InGameChara)
            return;


        if (NPCShowtype == NPCShowType.RandomShow)
        {
            int ShowRate = Random.Range(0, 5);
            if (ShowRate != 1)
            {
                gameObject.SetActive(false);
                return;
            }
        }

        TextTranslatorManager TextsMan = FindObjectOfType<TextTranslatorManager>();
        if(TextsHold != null) TextsMan.SetTextAssets(TextsHold);
        PointerData = GetComponent<InGamePointerObjData>();

        DialogueMan = FindObjectOfType<DialoguesManager>();
        PauseMan = FindObjectOfType<PauseLvlMan>();
        anim = GetComponent<Animator>();

        FirstTimeBool = PlayerPrefs.GetInt(NpcData.ObjNameKey, 0) == 0 ? false : true;
        if (_NPCType == NPCType.MainTalkingNPC)
        {
            SetExploRate();
            if (!FirstTimeBool)
                SetPointerSys(true);
        }
        else if (_NPCType == NPCType.MissNPC)
        {
              bool MissFinished = PlayerPrefs.GetInt("MissDone" + NpcData.ObjNameKey, 0) == 0 ? false : true;
              if(!MissFinished)
             {
                UnityEvent Event = new UnityEvent();
                Event.AddListener(MissDoneEvent);
                MissNPCData.SetFinishMissEvent(Event);
                MissNPCData.gameObject.SetActive(true);
                SetPointerSys(true);
            }
             else
            {
               SetExploRate();
               MissNPCData.gameObject.SetActive(false);
             }
         }
        else
        {
            PlayerPrefs.SetInt(NpcData.ObjNameKey, 1);
            FirstTimeBool = true;
        }

        NPCNameSys();

        InvokeRepeating("InRangeSearch", 0.5f, .5f);
    }

    private void SetExploRate()
    {
         LvFinStarsCou.instance.SetExplorationObj(this.gameObject, true);
    }

    private void SetPointerSys(bool IsActive)
    {
        if(PointerData != null) PointerData.SetObjActiveSys(IsActive);
    }

    private void SetDia(DialoguesManager.DialogueInfos Dialogue, UnityEvent FinDiaEve)
    {
        if (_NPCType == NPCType.MainTalkingNPC)
            DialogueMan.SetDialogue(Dialogue, NpcData, FinDiaEve);
        else
            DialogueMan.SetDialogue(Dialogue, null, FinDiaEve);
    }

    private void NPCNameSys()
    {
        if(NpcData != null)
        {
            bool NpcIntroduced = PlayerPrefs.GetInt("Objs Data Locked" + NpcData.ObjNameKey, 0) == 0 ? false : true;

            if (NameText != null)
            {
                if (charaType == CharaType.NPC)
                {
                    if (NpcIntroduced)
                    {
                        if (NameText != null)
                            NameText.ReadTextFile(TextsHold, NpcData.ObjNameKey);
                    }
                    else
                        NameText.ReadTextFile(null, "???");
                }
                else
                    NameText.gameObject.SetActive(false);

            }
        }
    }

    private void Update()
    {
        PlayerTag = PlayerManager.instance.GetMC();

            NearByDiaSys();
            if (Target != null)
            {
                AnimSys();
            }
        //   IsTalkBullIcon.transform.localScale = new Vector2(Mathf.Abs(IsTalkBullIcon.transform.localScale.x) * transform.localScale.x,
        //   IsTalkBullIcon.transform.localScale.y);
        if (NameText != null)
            if (transform.localScale.x > 0)
                NameText.transform.localRotation = Quaternion.Euler(0, 0, 0);
            else
                NameText.transform.localRotation = Quaternion.Euler(0, 180, 0);

        if (_NPCType == NPCType.MainTalkingNPC && NpcData != null)
        {
            FirstTimeBool = PlayerPrefs.GetInt(NpcData.ObjNameKey, 0) == 0 ? false : true;
            if (FirstTimeBool)
                SetPointerSys(false);
        }
        else if (_NPCType == NPCType.MissNPC)
        {
              bool MissFinished = PlayerPrefs.GetInt("MissDone" + NpcData.ObjNameKey, 0) == 0 ? false : true;
              if(MissFinished)
             {
                SetPointerSys(false);
             }
         }
    }

    public float NearBySpeeRate;

    private void NearBySys()
    {
        float Rate = 10;
        NearBySpeeRate += Time.deltaTime;
        if(NearBySpeeRate >= Rate)
        {
            SetDia(NearByDia, null);
            NearBySpeeRate = 0;
        }
    }

    private void NearByDiaSys()
    {
        if (FacingPla)
        {
            InRangeDiaSys();
            NearBySys();
        }
        else
        {
            if (PlaInRange)
                PauseMan.ActionButtClose("<_Talk to >" + "<_" + NpcData.ObjNameKey + ">", null);
            PlaInRange = false;
        }
    }


    //=====================In Range Player Search====================

    private void InRangeSearch()
    {
        if (charaType == CharaType.NPC)
        {
            if (!InDia)
            {
      if(BoxCol != null)
      {
                RaycastHit2D Hit = Physics2D.BoxCast(BoxCol.bounds.center + transform.right * transform.localScale.x * CollDis,
           new Vector3(BoxCol.bounds.size.x * DetRange.x, BoxCol.bounds.size.y * DetRange.y, BoxCol.bounds.size.z), 0, Vector2.right, 0, PlayerLayer);

                if (Hit.collider != null)
                    FacingPlayerSys();
                else
                    FacingPla = false;
       }
            }
            else
            {
                FacingPla = false;
                NearBySpeeRate = 0;

                if (PlaInRange)
                {
                    TalkAction.RemoveAllListeners();
                    PauseMan.ActionButtClose("<_Talk to >" + "<_" + NpcData.ObjNameKey + ">", null);
                    PlaInRange = false;
                    Target = null;
                }
            }
        }
    }

    //=================Facing Target Section====

    public void SetTarget(NPCContr target, bool IsTalking)
    {
        ResetParts();
        PlaInRange = false;
        InDia = true;
        if (NameText != null)
            NameText.gameObject.SetActive(false);

        if (!IsTalking)
        {
            IsTalkNPCIcon.SetActive(false);
        }
        else
        {
            IsTalkNPCIcon.SetActive(true);
        }
        if (target != null) Target = target.FaceTarPos();
    }

    public TextMeshProUGUI IsTalkBullType(bool CanTalk)
    {
        if (CanTalk)
        {
            IsTalkNPCIcon.SetActive(false);
          //  IsTalkBullIcon.SetActive(true);
        }
        else
        {
            IsTalkNPCIcon.SetActive(false);
          //  IsTalkBullIcon.SetActive(false); 
          //  IsTalkBullIcon.GetComponentInChildren<TextMeshProUGUI>().text = "";
        }
        //   return IsTalkBullIcon.GetComponentInChildren<TextMeshProUGUI>();
        return null;
    }

    public void ShowNPCName()
    {
        if (charaType == CharaType.NPC)
        {
            if(TextsHold != null) NameText.ReadTextFile(TextsHold, NpcData.ObjNameKey);
        }
    }

    public void DialogueFinished()
    {
        FacingPla = false;
        InDia = false;

        if (NameText != null)
            NameText.gameObject.SetActive(true);

        if(anim != null)
            anim.CrossFade("Idle", 0);

        ResetParts();
        IsTalkNPCIcon.SetActive(false);
       // IsTalkBullIcon.SetActive(false);
        NPCNameSys();
    }


    private void FacingPlayerSys()
    {
        float DistanceFromPla = Vector2.Distance(PlayerTag.transform.position, transform.position);
        Vector2 Dir = PlayerTag.transform.position - transform.position;
        RaycastHit2D Hit = Physics2D.Raycast(transform.position, Dir, DistanceFromPla, ObstLayer);
        if (Hit.collider != null)
        {
            FacingPla = false;
            Target = null;
            transform.localScale = Vector3.one;
            return;
        }
        else
        {
            FacingTarget(PlayerTag.transform);
            FacingPla = true;
        }
    }

    private void AnimSys()
    {
        FacingTarget(Target);

        float JoyStickY = TargRot;   // Cos Formula Here

        if(PartsToAnim.Length > 0)
        {
            foreach (AnimParts animParts in PartsToAnim)
            {
                if (animParts.animType == AnimParts.AnimType.PosXMov)
                {
                    if (Target.transform.position.y >= transform.position.y)
                        animParts.PartToanim.transform.localPosition = new Vector2(animParts.AnimMaxVal * JoyStickY, animParts.PartToanim.transform.localPosition.y);
                    else
                        animParts.PartToanim.transform.localPosition = new Vector2(animParts.AnimDownMaxVal * JoyStickY, animParts.PartToanim.transform.localPosition.y);
                }

                if (animParts.animType == AnimParts.AnimType.PosYMov)
                {
                    if (Target.transform.position.y >= transform.position.y)
                        animParts.PartToanim.transform.localPosition = new Vector2(animParts.PartToanim.transform.localPosition.x, animParts.AnimMaxVal * JoyStickY);
                    else
                        animParts.PartToanim.transform.localPosition = new Vector2(animParts.PartToanim.transform.localPosition.x, animParts.AnimDownMaxVal * JoyStickY);
                }

                if (animParts.animType == AnimParts.AnimType.RotationZMov)
                {
                    float animRotX = animParts.PartToanim.transform.localRotation.x;
                    float animRotY = animParts.PartToanim.transform.localRotation.y;
                    if (Target.transform.position.y >= transform.position.y)
                        animParts.PartToanim.transform.localRotation = Quaternion.Euler(animRotX, animRotY, animParts.AnimMaxVal * JoyStickY);
                    else
                        animParts.PartToanim.transform.localRotation = Quaternion.Euler(animRotX, animRotY, animParts.AnimDownMaxVal * JoyStickY);
                }
            }
        }
      
    }

    private void ResetParts()
    {
        if(Target != null)
        {
            if (PartsToAnim.Length > 0)
            {
                foreach (AnimParts animParts in PartsToAnim)
                {
                    if (animParts.animType == AnimParts.AnimType.PosXMov)
                        animParts.PartToanim.transform.localPosition = Vector2.zero;

                    if (animParts.animType == AnimParts.AnimType.PosYMov)
                        animParts.PartToanim.transform.localPosition = Vector2.zero;

                    if (animParts.animType == AnimParts.AnimType.RotationZMov)
                        animParts.PartToanim.transform.localRotation = Quaternion.Euler(0, 0, 0);

                }
            }
        }
        Target = null;
     
    }

    private void FacingTarget(Transform Target)
    {
        if(Target != FaceTarPos())
        {
            Vector2 n1 = transform.position;

            Vector2 n2 = Target.position;

            float Rot = Mathf.Rad2Deg * (Mathf.Atan2(n2.y - n1.y, n2.x - n1.x));
            float Rotation;

            if (Mathf.Abs(Rot) <= 90)
                Rotation = Rot / 90;
            else
            {
                if (Rot >= 0)
                    Rotation = (180 - Rot) / 90;
                else
                    Rotation = (180 - Mathf.Abs(Rot)) / 90;
            }
            MoveRot(Rotation);

            if (Target.transform.position.x >= transform.position.x)
                transform.localScale = Vector3.one;
            else
                transform.localScale = new Vector3(-1, 1, 1);
        }
        else
            MoveRot(0);
    }

    private void MoveRot(float MovFloat)
    {
        float MovSpeed = .6f;
        TargRot = Mathf.MoveTowards(TargRot, MovFloat, MovSpeed * Time.deltaTime);
    }

    //===========Range Detection and Dialogue===============

    private void InRangeDiaSys()
    {
        if (!PlaInRange)
        {
            Target = PlayerManager.instance.GetPoolObjectInGameData(PlayerTag).NpcContr.FaceTarPos();

            TalkAction.RemoveAllListeners();

            if (!OnMiss)
            {
                if (!FirstTimeBool)
                {
                    if (FirstDiaRange == FirstTimeDiaRange.randomRange && FirstTimeRange == 5 ||
               FirstDiaRange == FirstTimeDiaRange.OnRange)
                    {
                        if (FirstTalkDialogue.Dialogue != null)
                        {
                            if (FirstTimeTalktype == FirstTimeTalkType.InRange)
                            {
                                TalkAction.AddListener(() => TalkActionSys(FirstTalkDialogue));
                                TalkAction.Invoke();
                                return;
                            }
                            else
                            {
                                NearByDia = FirstTalkNearByDia;
                                TalkAction.AddListener(() => TalkActionSys(FirstTalkDialogue));
                            }
                        }
                    }
                }
                else
                {
                    if (_NPCType == NPCType.MainTalkingNPC)
                        LvlFinished = PlayerManager.instance.GetLvlLockBool();
                    else if (_NPCType == NPCType.MissNPC)
                        LvlFinished = PlayerPrefs.GetInt("MissDone" + NpcData.ObjNameKey, 0) == 0 ? false : true;

                    if (!LvlFinished)
                    {
                        TalkAction.AddListener(() => TalkActionSys(InLvlNorDia));
                        NearByDia = InLvlNearByDia;
                    }
                    else
                    {
                        TalkAction.AddListener(() => TalkActionSys(FinLvlDia));
                        NearByDia = FinLvlNearByDia;
                    }
                }

                PauseMan.ActionButtSet(TalkAction, "<_Talk to> < >" + "<_" + NpcData.ObjNameKey + ">", "<_Talk to >" + "<_" + NpcData.ObjNameKey + ">"
                    , true, PlayerTag, false, null);
            }
            else
            {
                TalkAction.AddListener(() => TalkActionSys(InMissDia));
                if(!IsMissNPC)
                    MissCheck = true;
                else
                    MissCheck = false;
                PauseMan.ActionButtSet(TalkAction, "<_Talk to>" + "< > <_" + NpcData.ObjNameKey + ">", "<_Talk to>" + "<_" + NpcData.ObjNameKey + ">",
                    true, PlayerTag, MissCheck, null);
            }
            PlaInRange = true;
        }
    }

    private void FirstTimeDiaLock()           // called When The Dialogue Is Finished
    {
        if (_NPCType == NPCType.MainTalkingNPC && !FirstTimeBool)
        {
            DailyQuestSys.instance.TalkToNpcManager(NpcData);
            LevelCounter.instance.SetRewards(TalkToNpcRew, null, true);
            SetExploRate();
            SetPointerSys(false);
        }
        PlayerPrefs.SetInt(NpcData.ObjNameKey, 1);
        FirstTimeBool = true;
        NPCNameSys();       
    }

   private void MissDoneEvent()
   {
          PlayerPrefs.SetInt("MissDone" + NpcData.ObjNameKey, 1);
          SetExploRate();
           SetPointerSys(false);
    }

    public bool IsMissNPC, MissCheck;
    public void InActionNPC(bool Onmiss, bool isMissNPC = false, DialoguesManager.DialogueInfos StepQuestDia = null)  // Called From Player Pause Scr If The Player Is On Game Miss To Stop In Range Dialogue Sys
    {
        OnMiss = Onmiss;

        if (Onmiss)
        {
            IsMissNPC = isMissNPC;
            InMissDia = StepQuestDia;
        }
        else
        {
            IsMissNPC = false;
            InMissDia = null;
        }
        PlaInRange = false;
    }

    private void TalkActionSys(DialoguesManager.DialogueInfos Dialogue)
    {
        UnityEvent DiaEve = new UnityEvent();
        DiaEve.AddListener(FirstTimeDiaLock);
        SetDia(Dialogue, DiaEve);
        FacingPla = true;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        if(BoxCol != null)
        {
            Gizmos.DrawWireCube(BoxCol.bounds.center + transform.right * transform.localScale.x * CollDis,
                new Vector3(BoxCol.bounds.size.x * DetRange.x, BoxCol.bounds.size.y * DetRange.y, BoxCol.bounds.size.z));
        }
    }

}
