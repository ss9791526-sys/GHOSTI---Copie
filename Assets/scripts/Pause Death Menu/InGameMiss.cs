using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using SpawnEneSys;
using Unity.VisualScripting;

public class InGameMiss : MonoBehaviour
{
    public InGameMissType missType;
    public bool IsSetInLvl, CantGetEneRew;
    public bool IsCanLeaveMiss;
    public QuestDataScrObj MissDataName;

    public bool IsRandomMiss;

    [Header("Only For WrldXInGame Quest Type")]
    public bool IsShowMissData;
    public TextAsset TextsHolder;

    [Space]
    public bool IsBackStartPosWhenFailed;
    public Transform StartPos;

    [Header("Range Start Miss")]
    public bool IsStartWithRange;
    public bool IsOneTimeMiss, IsOutRoomQuit;

    [Space]
    public bool IsStartMissDia;
    public DialoguesManager.DialogueInfos FirstTimeStartMissDia;
    public DialoguesManager.DialogueInfos SecTimeStartMissDia;

    public MissData[] InGameMissions;

    [Space]
    public UnityEvent FinMissEvent = new UnityEvent(), MissFailedEvent = new UnityEvent();

    [Space]
    public bool IsSetObjLvl;
    public int ObjsLvl;

    [Header("Finish Miss Dialogue")]
    public bool IsFinMissDia;
    public DialoguesManager.DialogueInfos FirstTimeFinMissDia;
    public DialoguesManager.DialogueInfos SecTimeFinMissDia;

    public InGameMissionsMan.MissData Miss;

    public enum InGameMissType
    {
        InGameMiss,
        WorldQuest,
        Challenge,
        NormalQuest
    }

    [System.Serializable]
    public class MissData
    {
        public bool IsSpawnEneSys;
        public SpawnEnemiesSystem WaveData;

        [Space]
        public bool IsReturnToMissStep;
        public Transform ReturnPos;

        [Space]
        public bool IsTimeMissStep;
        public float MissStepTime;

        [Space]
        public bool IsFailInHitSpike;

        [Space]
        public bool IsOneStepFailedSys;
        public UnityEvent StartMissEvent;

        [Space]
        public DialoguesManager.DialogueInfos StartMissStepDia;

        [Space]
        public bool IsStepDiaInOrder;
        public bool IsStepsInOrder;
        public MissStepData[] missStepData;

        [Header("Only == WRLDType =>Miss Type For Steps Text")]
        public InStepNPCData[] NPCSDia;
    }

    [System.Serializable] 
    public class MissStepData
    {
        public ObjData[] MissSteps;
        public MissReachType missReachType;

    }

    [System.Serializable]
    public class InStepNPCData
    {
        public NPCContr NPC;
        public DialoguesManager.DialogueInfos Dia;
    }

    [System.Serializable]
    public class ObjData
    {
        public MissType Misstype;
        public CallObjType callObjType;
        [Header("For SetActiveType")]
        public GameObject MissObj;

        public DialoguesManager.DialogueInfos StepDia;

        [Header("If The MissType Is OnClickType")]
        public string OnClickDesc;
        public bool IsTalkAction;
        public DialoguesManager.DialogueInfos TalkDia;

        [Header("For Follow Npc Miss Type")]
        public MissType ReachPosStepType;

        [Header("For Kill Miss Type")]
        public int NumberOfKills;
        public EnemyData enemDataToKill;

        [Header("Protect Obj Type Miss")]
        public PlayerData objData;
        public SpawnEnemiesSystem ProtectObjSpawnData;

        [Header("Follow NPC Data")]
        public Movements2D NPCToFollow;

        [Header("For Stay InZone Type")]
        public float MaxInZoneTime;

        [Header("Deal Damage Type")]
        public int DamVal;

        [HideInInspector] public MissObjMan MissMan;
        [HideInInspector] public Vector2 StartPos;
    }

    public enum CallObjType
    {
        SetActiveType, none
    }

    public enum MissType
    {
        none,
        DestObjs,
        CollectXReachObjs,
        OnClickType,
        FollowNPCType,
        KillEnemyType, ProtectObj, StayInZone, DealDam
    }

    public enum MissReachType
    {
        Collect, Reach, DestObj, Talk, ProtectObj, StayInZone, KillSpeEneData, FollowNPC, Survive, KillWhateverEnemy, DealDam
    }

    //Only Random Miss That Will Canceled If the Miss Initialize and The Player Is Out Room
    bool RanQuestSearch;
    public void OutOfRoomMiss()
    {
        if (IsOpen && IsOutRoomQuit)
        {
            MissMan.MissOutRoom(this);
            IsOpen = false;
        }
    }

    public void CloseMiss()
    {
        if (IsOpen)
        {
            MissMan.MissOutRoom(this);
            IsOpen = false;
        }
    }

    public void SetChest(bool StartMiss, RewChest Chest)
    {
        if (!StartMiss)
        {
            IsSetInLvl = true;
            FinMissEvent.AddListener(() => Chest.LockChest(true));
        }
    }

    public void SetFinishMissEvent(UnityEvent Event)
    {
        FinMissEvent.AddListener(() => Event.Invoke());
    }


    InGameMissionsMan MissMan;
    private void Start()
    {
        for(int i = 0; i < InGameMissions.Length; i++)
        {
            if(InGameMissions[i].missStepData.Length > 0)
                foreach(MissStepData Step in InGameMissions[i].missStepData)
                {
                    foreach(ObjData objData in Step.MissSteps)
                    {
                        if (objData.MissObj != null)
                        {
                            MissObjMan Man = objData.MissObj.AddComponent<MissObjMan>();
                            objData.MissMan = Man;
                            if (objData.Misstype == MissType.StayInZone) Man.Initialize(objData.MaxInZoneTime);

                            if (Step.missReachType != MissReachType.KillSpeEneData && Step.missReachType != MissReachType.KillWhateverEnemy)
                            {
                                objData.StartPos = objData.MissObj.transform.position;
                            }

                            PlayerManager.instance.AddObjData(objData.MissObj, false);
                            objData.MissObj.gameObject.SetActive(false);
                        }
                    }

                }
        }

        MissMan = FindObjectOfType<InGameMissionsMan>();

        if (IsSetInLvl)
            if (!IsStartWithRange)
                MissMan.SetInGameMiss(this);
    }

    public void StartMiss(bool isSetEneLvl = false, int eneLvl = 0)
    {
        IsSetObjLvl = isSetEneLvl;
        ObjsLvl = eneLvl;
        MissMan.SetInGameMiss(this);
    }

    public void StartMiss()   //Called In Game In UnityEvent System
    {
        MissMan.SetInGameMiss(this);
    }

   public bool IsOpen;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsStartWithRange)
        {
            if (!IsOpen)
            {
                if (collision.gameObject == PlayerManager.instance.GetMC())
                {
                    IsOpen = MissMan.SetInGameMiss(this);
                }
            }
        }
    }
}
