using Pathfinding.Util;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static InGameMiss;
using static InGameMissionsMan;
using static PlayerManager;

public class InGameMissionsMan : MonoBehaviour
{
    private GameObject Player;
    AnotherChancePanelAnim LvlTime;
    PlayerManager PlaMan;

    [Header("In Game Missions")]
    [SerializeField] private GameObject InGameMissPanel;          //  For Pause Game Sys
    [SerializeField] private StartMissAnimData[] StartMissanimdata;
    [SerializeField] private ObjsAnimManager CloseInGameMissAnim, MissDoneAnim, MissFailedAnim, MissStepDoneAnim;
    [SerializeField] private TranslatorText MissTypeText, MissNameText;
    [SerializeField] private LayerMask PlayerLayer;
    private ObjsAnimManager StartMissAnim;

    [Space]
    [Header("Side Open or Close Quest")]
    [SerializeField] private GameObject MissDetailsPnl;
    [SerializeField] private TranslatorText SideMissNameText, SideMissDescText;
    [SerializeField] private DescTextData[] StepDescText;
    [SerializeField] private GameObject RewSecPnl;
    [SerializeField] private Button[] MissDetailsRewards;
    [SerializeField] GameObject RewHolder;
    [SerializeField] private Button OpenMissDesc, CloseMissDesc, LeaveMissButt;
    [SerializeField] Gradient NotFinishMissCol, FinMissCol;
    List<InGameItemsMan.RewButtCheckList> MissRewData = new List<InGameItemsMan.RewButtCheckList>();
    private bool MissDetPnlOpened;
    private float MissTimeToOpen;
    private UnityEvent FinMissEvent;

    [System.Serializable]
    public class DescTextData
    {
        public TranslatorText DescTranText;
        public TextMeshProUGUI Text;
    }

    public List<MissData> MissGame = new List<MissData>();

    [Header("InGame Normal Quests")]
    public List<MissData> Missions = new List<MissData>();


    // For Talk Miss
    private DialoguesManager DiaMan;
    private LevelCounter LvlItemsMan;
    private PauseLvlMan PauseMan;

    [System.Serializable]
    public class MissData
    {
        public InGameMiss Miss;

        public List<StepObjHold> StepObj = new List<StepObjHold>();
        public int MissStep;

        [Space]
        public bool IsChallMiss;
        public InGameSmallMissSys ChallHold;

        public int MissStepNum, MissStepMaxNum;

        [Header("For Step InOrder Type")]
        public bool StepsInOrder;
        public int StepOrderNum, OrderNum, OrderMaxNum;
    }

    [System.Serializable]
    public class StepObjHold
    {
        public MissReachType ReachType;
        public EnemyData enemiesData;
        public List<GameObject> MisObjs = new List<GameObject>();
    }

    [System.Serializable]
    public class StartMissAnimData
    {
        public InGameMiss.InGameMissType MissType;
        public ObjsAnimManager anim;
    }

    public void PauseMiss(bool Pause)
    {
        InGameMissPanel.SetActive(!Pause);
    }

    private void StartAnim(ObjsAnimManager Anim, InGameMiss Miss)
    {
        if (Miss != null)
            if (Miss.missType != InGameMissType.NormalQuest) 
                if(Anim != null)
                    Anim.StartAnim();
    }
    NPCContr[] NPCS;

    public static InGameMissionsMan instance;
    DailyQuestSys QuestsMan;
    InGameItemsMan ItemsMan;
    LvFinStarsCou StarsMan;
    private void Awake()
    {
        instance = this;
        StarsMan = FindObjectOfType<LvFinStarsCou>();
        DiaMan = FindObjectOfType<DialoguesManager>();
        LvlItemsMan = FindObjectOfType<LevelCounter>();
        PauseMan = FindObjectOfType<PauseLvlMan>();
        LvlTime = FindObjectOfType<AnotherChancePanelAnim>();
        PlaMan = FindObjectOfType<PlayerManager>();
        QuestsMan = FindObjectOfType<DailyQuestSys>();
        ItemsMan = FindObjectOfType<InGameItemsMan>();
    }

    private void Start()
    {

        CloseInGameMissAnim.StartAnim();
        NPCS = FindObjectsOfType<NPCContr>();

        MissRewData = ItemsMan.GetRewButtData(MissDetailsRewards);

        for (int Num = 0; Num < StepDescText.Length; Num++)
            StepDescText[Num].Text.gameObject.SetActive(false);
    }

    private void Update()
    {
        Player = PlaMan.GetMC();

        if(Player != null)
        {
            if(MissGame.Count > 0)
            {
                PlaMan.PlayerOnMiss(true);
                InGameMissMan(MissGame[0], MissGame);
            }
            else
                PlaMan.PlayerOnMiss(false);

            if(Missions.Count > 0)
                NormalMissMan();
        }
    }

    private void NormalMissMan()
    {
        foreach(MissData Miss in Missions)
        {
            InGameMissMan(Miss, Missions);
        }
    }


    public void ChallengeFailed()
    {
        if(MissGame.Count > 0)
            CheckMiss(MissGame);
        if(Missions.Count > 0)
            CheckMiss(Missions);
    }

    private void CheckMiss(List<MissData> MissData)
    {
        foreach(MissData Data in MissData)
        {
            int Step = Data.MissStep;
            int MissStep = Step - 1;
            if (Data.Miss.InGameMissions[MissStep].IsFailInHitSpike)
                LeaveMissFonct(Data);
        }
    }


    public bool SetInGameMiss(InGameMiss GameMiss, UnityEvent FinMissEvent = null, bool IsChallengeMiss = false,
        InGameSmallMissSys ChallHold = null)
    {
        bool IsRan = true;
        bool CanAdd = true;

        if (GameMiss.IsRandomMiss)
        {
            //Chance Of 30% To Start Miss
            float RandomNum = Random.Range(0, 1);
            if (RandomNum >= .3f)
            {
                IsRan = false;
            }
        }

        if (IsRan)
        {
            if (GameMiss.missType != InGameMissType.NormalQuest)
            {
                if (MissGame.Count > 0)
                {
                    CanAdd = false;
                    LvlItemsMan.NoticeTextAction("_Finish the current quest first!");
                }
            }
        }

        if (CanAdd)
        {
            if (!GameMiss.IsStartMissDia)
            {
                AddInGameMiss(GameMiss, FinMissEvent, IsChallengeMiss, ChallHold);
            }
            else
            {
                UnityEvent CallEvent = new UnityEvent();
                CallEvent.AddListener(() => AddInGameMiss(GameMiss, FinMissEvent, IsChallengeMiss, ChallHold));
                SetDialogue(GameMiss.FirstTimeStartMissDia, GameMiss.SecTimeStartMissDia, GameMiss, CallEvent, IsChallengeMiss, ChallHold);
            }
        }
        return CanAdd;
    }

    public void MissOutOfRoomDet()
    {
        MissOutRoomSys(MissGame);
        MissOutRoomSys(Missions);
    }

    private void MissOutRoomSys(List<MissData> missData)
    {
        foreach (MissData Miss in missData)
            Miss.Miss.OutOfRoomMiss();
    }

    private void SetDialogue(DialoguesManager.DialogueInfos FirstTimeDia, DialoguesManager.DialogueInfos SecTimeDia, InGameMiss GameMiss,
        UnityEvent FinDiaEvent, bool IsChallengeMiss = false, InGameSmallMissSys ChallHold = null)
    {
        bool FirstTimeKill = false;
        if(GameMiss.MissDataName != null) FirstTimeKill = QuestsMan.PrefIsMissDone(GameMiss.MissDataName.MissName, false);

        DialoguesManager.DialogueInfos DiaInfos = null;
        if (!FirstTimeKill)
            DiaInfos = FirstTimeDia;
        else
            DiaInfos = SecTimeDia;

        if (DiaInfos != null)
        {
            DiaMan.SetDialogue(DiaInfos, null, FinDiaEvent);
        }
        else FinDiaEvent.Invoke();
    }

    public void AddInGameMiss(InGameMiss GameMiss, UnityEvent FinMissEvent = null, bool IsChallengeMiss = false, 
        InGameSmallMissSys ChallHold = null)
    {
        List<MissData> List = new List<MissData>();
        MissData NewMiss = new MissData();
        NewMiss.Miss = GameMiss;

        if(GameMiss.InGameMissions[0].missStepData[0].MissSteps.Length > 0)
            NewMiss.StepObj = new List<StepObjHold>(GameMiss.InGameMissions[0].missStepData[0].MissSteps.Length);

        NewMiss.IsChallMiss = IsChallengeMiss;
        NewMiss.ChallHold = ChallHold;

        if (IsChallengeMiss)
            ChallHold.OnMiss(true);

        if (FinMissEvent != null)
            GameMiss.FinMissEvent = FinMissEvent;

        if (GameMiss.missType != InGameMissType.NormalQuest)
        {
            if (MissGame.Count <= 0)
            {
                List = MissGame;

                TextAsset TextsHolder = GameMiss.TextsHolder;

                List.Add(NewMiss);

                //In Game Miss Like Boss Level Type or In Game Follow Quest Type
                if (GameMiss.IsShowMissData)
                {
                    MissNameText.gameObject.SetActive(GameMiss.MissDataName);
                    if (GameMiss.MissDataName != null)
                    {
                        MissNameText.ReadTextFile(TextsHolder, "_" + GameMiss.MissDataName.MissName);
                        SideMissNameText.ReadTextFile(TextsHolder, "_" + GameMiss.MissDataName.MissName);
                        OpenMissDesc.gameObject.SetActive(true);
                        OpenMissDesc.onClick.RemoveAllListeners();
                        OpenMissDesc.onClick.AddListener(() => OpenMissDetails(MissGame[0]));
                       string DescKey = GameMiss.MissDataName + ".desc";
                       SideMissDescText.ReadTextFile(TextsHolder, DescKey);
                    }
                    else
                        OpenMissDesc.gameObject.SetActive(false);

                    if (StepDescText.Length > 0)
                        for (int i = 0; i < StepDescText.Length; i++)
                            StepDescText[i].DescTranText.gameObject.SetActive(false);
                }
                else
                {
                    MissNameText.gameObject.SetActive(false);
                    OpenMissDesc.gameObject.SetActive(false);
                }

                RewSecPnl.SetActive(GameMiss.MissDataName != null);
                if (GameMiss.MissDataName != null)
                {
                    if (GameMiss.MissDataName.Rewards.Count > 0)
                    {
                           ItemsMan.ItemDataCheck(GameMiss.MissDataName.Rewards, MissRewData);
                            RewHolder.SetActive(true);
                    }
                    else
                        RewHolder.SetActive(false);
                }

                if (GameMiss.IsCanLeaveMiss)
                {
                    LeaveMissButt.gameObject.SetActive(true);
                    LeaveMissButt.onClick.RemoveAllListeners();
                    LeaveMissButt.onClick.AddListener(() => LeaveMissFonct(MissGame[0]));
                }
                else
                {
                    LeaveMissButt.gameObject.SetActive(false);
                }

                MissTypeText.ReadTextFile(TextsHolder, GameMiss.missType.ToString());
                SetMissStartAnim(GameMiss);
            }
        }
        else
        {
            List = Missions;
            List.Add(NewMiss);
        }
    }


    private void SetMissStartAnim(InGameMiss Miss)
    {
        foreach(StartMissAnimData anim in StartMissanimdata)
        {
            if (anim.MissType == Miss.missType)
                StartMissAnim = anim.anim;
        }
        StartAnim(StartMissAnim, Miss);
    }

    public void ObjectKilled(GameObject Object, EnemyData Data)
    {
        if(MissGame.Count > 0)
        {
            foreach(MissData data in MissGame)
            {
                int MissNum = data.MissStep;
                int CheckNum = MissNum - 1;
                if(CheckNum < 0)
                    CheckNum = 0;
                MissDone(Object, data, CheckNum, Data, 1);
            }
        }

        if (Missions.Count > 0)
        {
            foreach (MissData data in Missions)
            {
                int MissNum = data.MissStep;
                int CheckNum = MissNum - 1;
                MissDone(Object, data, CheckNum, Data, 1);
            }
        }
    }

    public void DealDamage(int DealDam)
    {
        if (MissGame.Count > 0)
        {
            foreach (MissData data in MissGame)
            {
                int MissNum = data.MissStep;
                int CheckNum = MissNum - 1;
                if (CheckNum < 0)
                    CheckNum = 0;
                MissDone(null, data, CheckNum, null, DealDam);
            }
        }

        if (Missions.Count > 0)
        {
            foreach (MissData data in Missions)
            {
                int MissNum = data.MissStep;
                int CheckNum = MissNum - 1;
                MissDone(null, data, CheckNum, null, DealDam);
            }
        }
    }

    private void InGameMissMan(MissData Miss, List<MissData> Missions)
    {
        if (Missions.Count > 0)
        {
            if (Miss.MissStep > Miss.Miss.InGameMissions.Length)
            {
                for (int i = 0; i < Miss.Miss.InGameMissions.Length; i++)
                    if (Miss.Miss.InGameMissions[i].IsSpawnEneSys)
                        Miss.Miss.InGameMissions[i].WaveData.FinishSpawn();

                for(int Num = 0; Num < Miss.Miss.InGameMissions.Length; Num++) 
                    if (Miss.Miss.InGameMissions[Num].NPCSDia.Length > 0)
                        for (int i = 0; i < Miss.Miss.InGameMissions[Num].NPCSDia.Length; i++)
                            Miss.Miss.InGameMissions[Num].NPCSDia[i].NPC.InActionNPC(false, false);

                GetMissRew(Miss, Missions);

                return;
            }

            //Checking MissRange
            MissStepsMan(Miss, Missions);
        }
    }

    private void MissStepsMan(MissData Miss, List<MissData> MainList)
    {
        InGameMiss Missgame = Miss.Miss;
        int MissNumCheck = Miss.MissStep;
        int MissNum = Miss.MissStep;

        //For Miss Steps Contr
        if (Miss.MissStepNum >= Miss.MissStepMaxNum)
        {
            if (Miss.MissStep < Missgame.InGameMissions.Length)
            {
                Miss.MissStepNum = 0;
                Miss.MissStepMaxNum = 0;
                DiaMan.SetDialogue(Miss.Miss.InGameMissions[Miss.MissStep].StartMissStepDia);
                if (Missgame.InGameMissions[MissNum].NPCSDia.Length > 0)
                {
                    for (int i = 0; i < Missgame.InGameMissions[MissNum].NPCSDia.Length; i++)
                        Missgame.InGameMissions[MissNum].NPCSDia[i].NPC.InActionNPC(true, true,
                        Missgame.InGameMissions[MissNum].NPCSDia[i].Dia);
                }

                if (Miss.Miss.InGameMissions[MissNum].StartMissEvent != null)
                    Miss.Miss.InGameMissions[MissNum].StartMissEvent.Invoke();

                Miss.StepObj.Clear();
                Miss.OrderNum = 0;
                Miss.StepOrderNum = 0;
                Miss.OrderMaxNum = 0;
                Miss.StepsInOrder = Missgame.InGameMissions[MissNumCheck].IsStepsInOrder;
                if (!Missgame.InGameMissions[MissNumCheck].IsStepsInOrder)
                {
                    foreach (InGameMiss.MissStepData missData in Missgame.InGameMissions[MissNumCheck].missStepData)
                    {
                        foreach (InGameMiss.ObjData MissStep in missData.MissSteps)
                        {
                            AddMissObjs(MissStep, missData, MissNumCheck, Miss);
                        }
                    }
                }

                foreach (InGameMiss.MissStepData missData in Missgame.InGameMissions[MissNumCheck].missStepData)
                    foreach (InGameMiss.ObjData MissStep in missData.MissSteps)
                    {
                        if (MissStep.Misstype == MissType.KillEnemyType)
                        {
                            Miss.MissStepMaxNum = MissStep.NumberOfKills;
                            break;
                        }
                        else if (MissStep.Misstype == MissType.DealDam)
                        {
                            Miss.MissStepMaxNum = MissStep.DamVal;
                            break;
                        }
                        else
                            Miss.MissStepMaxNum++;
                    }

                if (Missgame.InGameMissions[Miss.MissStep].IsSpawnEneSys)
                {
                    Missgame.InGameMissions[Miss.MissStep].WaveData.InitializeScr(false, 0);
                }
                if (Missgame.InGameMissions[Miss.MissStep].IsTimeMissStep)
                {
                    UnityEvent Event = new UnityEvent();
                    Event.AddListener(() => SurviveFinStepMan(Miss));
                    LvlTime.StartingTimeCount(true, Missgame.InGameMissions[Miss.MissStep].MissStepTime, Event);
                }

                if (MainList == MissGame)
                    PauseMan.SetMissStepsPointerTarg(true);

                //To Set Step Desc Text
                SetStepDescText(Miss, MissNumCheck);
            }
            Miss.OrderNum = 0;
            Miss.MissStep++;
        }

        if (Miss.StepsInOrder)
        {
            if (Miss.OrderNum >= Miss.OrderMaxNum)
            {
                Miss.OrderNum = 0;
                Miss.StepsInOrder = true;
                Miss.StepObj.Clear();
                int OrderMissCheck = Miss.MissStep;
                int StepNum = OrderMissCheck - 1;
                foreach (InGameMiss.ObjData missData in Missgame.InGameMissions[StepNum].missStepData[Miss.StepOrderNum].MissSteps)
                    AddMissObjs(missData, Missgame.InGameMissions[StepNum].missStepData[Miss.StepOrderNum], StepNum, Miss);
                Miss.OrderMaxNum = Missgame.InGameMissions[StepNum].missStepData[Miss.OrderNum].MissSteps.Length;
                Miss.StepOrderNum++;
            }
        }

        // For Miss Desc and Name Open and Close Sys
        if (MissDetPnlOpened)
        {
            int MissDataShowDel = 20;
            MissTimeToOpen += Time.deltaTime;

            if (MissTimeToOpen >= MissDataShowDel)
            {
                CloseMissDet();
            }
        }
    }

    private void AddMissObjs(InGameMiss.ObjData MissStep, InGameMiss.MissStepData missData, int MissNumCheck, MissData Miss)
    {
        StepObjHold Hold = new StepObjHold();

        UnityEvent Event = new UnityEvent();
        Event.AddListener(() => MissDone(MissStep.MissMan.gameObject, Miss, MissNumCheck, Hold.enemiesData, 1));

        if (MissStep.MissMan != null)
            MissStep.MissMan.SetMissData(MissStep, Event, PauseMan, DiaMan);

       GameObject MissObj = MissStep.MissObj;
       PlaMan.AddObjScrSys(MissObj);
        Hold.ReachType = missData.missReachType;
        if (missData.missReachType == MissReachType.KillSpeEneData)
        {
            Hold.enemiesData = MissStep.enemDataToKill;
        }

        if (MissStep.Misstype == MissType.ProtectObj)
        {
            PlaMan.CallPoolObject(MissStep.objData.CharaData.ObjNameKey, MissStep.MissObj.transform.position,
                MissStep.MissObj.transform.rotation);
            if(MissStep.ProtectObjSpawnData != null)
            {
                UnityEvent MissEvent = new UnityEvent();

                MissEvent.AddListener(() => MissDone(MissObj, Miss, MissNumCheck, null, 1));
                MissStep.ProtectObjSpawnData.InitializeScr(false, 0, MissEvent);
            }
        }
        if (MissStep.callObjType == CallObjType.SetActiveType)
        {
            MissObj.SetActive(true);
            PlaMan.AddObjectInGame(MissObj);
        }

        if (MissObj != null)
        {
            if (Miss.Miss.IsSetObjLvl)
            {
                ObjectData Data = PlaMan.GetPoolObjectInGameData(MissObj);
                if (Data != null)
                {
                    if (Data.EneHp != null) Data.EneHp.SetEneLevel(Miss.Miss.ObjsLvl);
                    if (Data.Hp != null) Data.Hp.SetGadgetLvl(Miss.Miss.ObjsLvl);
                }
            }
            Hold.MisObjs.Add(MissObj);
        }

        if (missData.missReachType == MissReachType.FollowNPC)
        {
            MissStep.NPCToFollow.GadgIsMov(true, MissObj);
        }
        Miss.StepObj.Add(Hold);
    }

    // To Set Step Desc Text
    private void SetStepDescText(MissData Miss, int MissNum)
    {
        InGameMiss Missgame = Miss.Miss;
        int StepDescNum = 1;
        if (!Miss.StepsInOrder)
        {
            StepDescNum = Missgame.InGameMissions[MissNum].missStepData.Length;
        }

        for (int i = 0; i < StepDescNum; i++)
        {
            TextAsset TextHolder = Missgame.TextsHolder;
            string StepDes = "";
            string ObjLeftDesc = "";

            int ObjLeft = Miss.MissStepMaxNum;

            if (Missgame.InGameMissions[MissNum].missStepData[i].missReachType == InGameMiss.MissReachType.StayInZone)
            {
                float AddPor = 0;

                for (int Por = 0; Por < Missgame.InGameMissions[MissNum].missStepData[i].MissSteps.Length; Por++)
                    AddPor += Missgame.InGameMissions[MissNum].missStepData[i].MissSteps[Por].MissMan.GetSliderPor();

                float MaxPor = AddPor / Missgame.InGameMissions[MissNum].missStepData[i].MissSteps.Length;
                ObjLeftDesc = " (" + MaxPor.ToString("F0") + "%)";
            }
            else
                ObjLeftDesc = " (" + Miss.MissStepNum.ToString() + " / " + ObjLeft + ")";

            if (Miss.MissStepNum >= Miss.MissStepMaxNum)
            {
                StepDescText[i].Text.color = NotFinishMissCol.Evaluate(0);
            }
            else
                StepDescText[i].Text.color = FinMissCol.Evaluate(0);

            if (Missgame.TextsHolder == null)
            {
                if (Missgame.InGameMissions[MissNum].missStepData[i].missReachType == InGameMiss.MissReachType.Collect)
                    StepDes = "<_Collect all objects>";
                else if (Missgame.InGameMissions[MissNum].missStepData[i].missReachType == InGameMiss.MissReachType.Reach)
                    StepDes = "<_Reach the target>";
                else if (Missgame.InGameMissions[MissNum].missStepData[i].missReachType == InGameMiss.MissReachType.DestObj)
                    StepDes = "<_Destroy all objects>";
                else if (Missgame.InGameMissions[MissNum].missStepData[i].missReachType == InGameMiss.MissReachType.Talk)
                    StepDes = "<_Talk to target>";
                else if (Missgame.InGameMissions[MissNum].missStepData[i].missReachType == InGameMiss.MissReachType.ProtectObj)
                    StepDes = "<_Protect target>";
                else if (Missgame.InGameMissions[MissNum].missStepData[i].missReachType == InGameMiss.MissReachType.Survive)
                    StepDes = "<_Survive>";
                else if (Missgame.InGameMissions[MissNum].missStepData[i].missReachType == InGameMiss.MissReachType.FollowNPC)
                    StepDes = "<_Follow NPC>";

                if (Missgame.InGameMissions[MissNum].missStepData[i].missReachType == InGameMiss.MissReachType.StayInZone)
                {
                    StepDes = "<_Stay in zone>";
                }
                else if (Missgame.InGameMissions[MissNum].missStepData[i].missReachType == InGameMiss.MissReachType.KillSpeEneData)
                    StepDes = "<_Kill> < >" + Miss.MissStepNum.ToString() + "< >" +
                        "<_" + Missgame.InGameMissions[MissNum].missStepData[i].MissSteps[0].enemDataToKill.ObjData.ObjNameKey + ">";


                else if (Missgame.InGameMissions[MissNum].missStepData[i].missReachType == InGameMiss.MissReachType.KillWhateverEnemy)
                    StepDes = "<_Kill enemies>";

                else if (Missgame.InGameMissions[MissNum].missStepData[i].missReachType == InGameMiss.MissReachType.DealDam)
                    StepDes = "<_Deal damage>";
            }
            else
            {
                if (Missgame.TextsHolder != null)
                    StepDes = "step" + MissNum + "." + i;
            }

            StepDescText[i].Text.gameObject.SetActive(Missgame.IsShowMissData);

            StepDescText[i].DescTranText.ReadTextFile(TextHolder, StepDes);

            StepDescText[i].Text.text += ObjLeftDesc;
        }

        for(int Num = StepDescNum; Num < StepDescText.Length; Num++)
            StepDescText[Num].Text.gameObject.SetActive(false);
    }


    private void OpenMissDetails(MissData Miss)
    {
        MissDetailsPnl.SetActive(true);
        InGameMiss Missgame = Miss.Miss;

        MissDetPnlOpened = true;
        CloseMissDesc.onClick.AddListener(CloseMissDet);
        StartCoroutine(OpenMissCD());
    }

    private void SurviveFinStepMan(MissData Miss)
    {
        int StepNum =  Miss.MissStep - 1;
        foreach(MissStepData Step in Miss.Miss.InGameMissions[StepNum].missStepData)
        {
            if (Step.missReachType == MissReachType.Survive)
                Miss.MissStepNum++;
        }

        if (Miss.MissStepNum >= Miss.MissStepMaxNum)
            Miss.MissStep++;
        else LeaveMissFonct(Miss);
    }

    private void CloseMissDet()
    {
        MissDetailsPnl.SetActive(false);
        MissDetPnlOpened = false;
        StopCoroutine(OpenMissCD());
    }

    private IEnumerator OpenMissCD()
    {
        float CD = 10;
        yield return new WaitForSeconds(CD);
        CloseMissDet();
    }

    private void LeaveMissFonct(MissData Miss)
    {
        int StepNum = Miss.MissStep - 1;
        if(Miss.Miss.InGameMissions[StepNum].IsTimeMissStep)
            LvlTime.StartingTimeCount(false, 0, null);

        if (Miss.Miss.missType == InGameMiss.InGameMissType.NormalQuest)
        {
            CloseMiss(Miss, MissGame, false, StepNum);
        }
        else
            CloseMiss(Miss, Missions, true, StepNum);
    }

    private void CloseMiss(MissData Miss, List<MissData> MissList, bool IsFailedMiss, int MissStepNum)
    {
        foreach (StepObjHold Hold in Miss.StepObj)
            foreach (GameObject Obj in Hold.MisObjs)
                PlaMan.DisableObject(Obj, false);

        for (int i = 0; i < Miss.Miss.InGameMissions.Length; i++)
            if (Miss.Miss.InGameMissions[i].IsSpawnEneSys)
                Miss.Miss.InGameMissions[i].WaveData.FinishSpawn();

        for (int Num = 0; Num < Miss.Miss.InGameMissions.Length; Num++)
            if (Miss.Miss.InGameMissions[Num].NPCSDia.Length > 0)
                for (int i = 0; i < Miss.Miss.InGameMissions[Num].NPCSDia.Length; i++)
                    Miss.Miss.InGameMissions[Num].NPCSDia[i].NPC.InActionNPC(false, false);

        if (Miss.Miss.InGameMissions[MissStepNum].IsReturnToMissStep)
        {
            foreach (MissStepData missStep in Miss.Miss.InGameMissions[MissStepNum].missStepData)
            {
                foreach (ObjData StepData in missStep.MissSteps)
                {
                    if (StepData.ProtectObjSpawnData != null)
                        StepData.ProtectObjSpawnData.FinishSpawn();
                    StepData.MissObj.transform.position = StepData.StartPos;
                }
            }

            Player.transform.position = Miss.Miss.InGameMissions[MissStepNum].ReturnPos.position;
            Miss.MissStepNum = 0;
            Miss.MissStepMaxNum = 0;

            if (FinMissEvent != null)
                FinMissEvent = null;
        }
        else
        {
            MissList.Remove(Miss);

            if (IsFailedMiss)
            {
                if(Miss.Miss.MissFailedEvent != null)
                    Miss.Miss.MissFailedEvent.Invoke();

                StartAnim(MissFailedAnim, Miss.Miss);

                if (Miss.Miss.MissFailedEvent != null)
                    Miss.Miss.MissFailedEvent.Invoke();

                //If The Player Has Collecte A Start and hit a spike The Star Will be Respawned
                if(PlaMan.GetPoolObjectInGameData(Player).StarChallSys != null) 
                    PlaMan.GetPoolObjectInGameData(Player).StarChallSys.StarNotCollected();

                if (Miss.Miss.IsBackStartPosWhenFailed)
                    Player.transform.position = Miss.Miss.StartPos.position;
            }
            if (Miss.IsChallMiss)
                Miss.ChallHold.OnMiss(false);

            foreach (InGameMiss.MissData Data in Miss.Miss.InGameMissions)
            {
                foreach (MissStepData Step in Data.missStepData)
                {
                    foreach (ObjData StepData in Step.MissSteps)
                    {
                        StepData.MissObj.transform.position = StepData.StartPos;
                    }
                }
            }
        }
        return;
    }

    public void MissOutRoom(InGameMiss Miss)
    {
        if (MissGame.Count > 0)
        {
            for (int i = 0; i < MissGame.Count; i++)
            {
                if (MissGame[i].Miss == Miss)
                {
                    LeaveMissFonct(MissGame[i]);
                    break;
                }
            }
        }
        if (Missions.Count > 0)
        {
            for(int i = 0; i < Missions.Count; i++)
            {
                if (Missions[i].Miss == Miss)
                    {
                        LeaveMissFonct(Missions[i]);
                        break;
                    }
            }
        }
    }

    private void SetOnMovDia(DialoguesManager.DialogueInfos Dia)
    {
       PlayerManager.ObjectData Data = PlaMan.GetPoolObjectInGameData(Player);
        Data.Mov.SetOnMovMiss(Dia);
    }

    private void MissDone(GameObject MissObj, MissData Miss, int StepNum, EnemyData data, int AddVal)
    {
        bool IsMissDone = false;
        int StepOrderNum = Miss.StepOrderNum;
        int OrderCheck = StepOrderNum - 1;
        if(OrderCheck <= 0) OrderCheck = 0;
        MissReachType Type = Miss.Miss.InGameMissions[StepNum].missStepData[OrderCheck].missReachType;

        if (Type != MissReachType.DealDam)
        {
            for (int i = 0; i < Miss.StepObj.Count; i++)
            {
                if (Type == MissReachType.KillSpeEneData)
                {
                    if (Miss.StepObj[i].enemiesData != null)
                    {
                        if (Miss.StepObj[i].enemiesData == data)
                        {
                            IsMissDone = false;
                            break;
                        }
                    }
                }
                else
                {
                    foreach (GameObject Obj in Miss.StepObj[i].MisObjs)
                        if (Obj == MissObj)
                        {
                            IsMissDone = true;
                            break;
                        }
                }
            }
        }
        else IsMissDone = true;

        if (IsMissDone)
        {
            int MissStepCal = 0;
            int MissNum = StepNum;
            foreach (MissStepData Data in Miss.Miss.InGameMissions[MissNum].missStepData)
                foreach (ObjData objData in Data.MissSteps)
                {
                    bool BreakLoop = false;

                    if (Miss.Miss.InGameMissions[MissNum].IsStepDiaInOrder)
                    {
                        if (MissStepCal == Miss.MissStepNum)
                            BreakLoop = true;
                        MissStepCal++;
                    }
                    else
                      if (objData.MissObj == MissObj)
                        BreakLoop = true;

                    if (BreakLoop)
                    {
                        if (objData.StepDia.Dialogue.Length > 0)
                            SetOnMovDia(objData.StepDia);
                        break;
                    }
                }

            Miss.MissStepNum += AddVal;
            Miss.OrderNum++;
            SetStepDescText(Miss, MissNum);
            if(MissObj != null)
                MissObj.SetActive(false);
            PlaMan.AddObjectInGame(MissObj, true);
            StartAnim(MissStepDoneAnim, Miss.Miss);
        }
    }

    private void GetMissRew(MissData Miss, List<MissData> Missions)
    {
        StartAnim(MissDoneAnim, Miss.Miss);

        if(Missions == MissGame)
            PauseMan.SetMissStepsPointerTarg(false);

        if (Miss.Miss.missType != InGameMiss.InGameMissType.NormalQuest)
        {
            StarsMan.SetExplorationObj(Miss.Miss.gameObject, true);
        }

        UnityEvent FirstTimeDiaEvent = new UnityEvent();
        if (Miss.Miss.MissDataName != null)
       {
            FinishingScreenAnimation.RewType Type = FinishingScreenAnimation.RewType.StoryQuest;
            FirstTimeDiaEvent.AddListener(() => QuestsMan.PrefIsMissDone(Miss.Miss.MissDataName.MissName, true));
            if (Miss.Miss.missType == InGameMiss.InGameMissType.WorldQuest)
                Type = FinishingScreenAnimation.RewType.StoryQuest;
            else if (Miss.Miss.missType == InGameMiss.InGameMissType.NormalQuest)
                Type = FinishingScreenAnimation.RewType.InGameQuest;

            QuestsMan.InGameMissManager(Miss.Miss.MissDataName.MissName);
            LvlItemsMan.SetRewards(Miss.Miss.MissDataName.Rewards, null, true, Type);
        }

        if (Miss.Miss.FinMissEvent != null)
            Miss.Miss.FinMissEvent.Invoke();

        if (Miss.Miss.IsFinMissDia)
        {
            SetDialogue(Miss.Miss.FirstTimeFinMissDia, Miss.Miss.SecTimeFinMissDia, Miss.Miss, null);
        }

        int StepNum = Miss.MissStep;
        int Num = StepNum - 2;
        if (Miss.Miss.InGameMissions[Num].IsTimeMissStep)
            LvlTime.StartingTimeCount(false, 0, null);

        CloseMiss(Miss, Missions, false, Num);
    }
}


public class MissObjMan : MonoBehaviour
{
    public InGameMiss.ObjData miss;
    UnityEvent MissEvent;
    PauseLvlMan PauseMan;
    DialoguesManager DiaMan;
    PlayerManager PlaMan;

    Slider StayInZoneSlider;
    float MaxSliderTime;
    float AddPor;
    bool IsReachMaxPor, InRange;

    public void Initialize(float maxSliderTime)
    {
        MaxSliderTime = maxSliderTime;
        if(PlaMan == null) PlaMan = FindObjectOfType<PlayerManager>();       

        if(StayInZoneSlider == null)
        {
            Canvas Canva = GetComponentInChildren<Canvas>();
            if (Canva != null)
            {
                GameObject Obj = Canva.gameObject;
                StayInZoneSlider = Obj.GetComponentInChildren<Slider>();

                if(StayInZoneSlider != null)
                {
                    StayInZoneSlider.value = 0;
                    StayInZoneSlider.maxValue = MaxSliderTime;
                    StayInZoneSlider.gameObject.SetActive(false);
                }
            }
        }
    }

    public float GetSliderPor()
    {
        float Por = AddPor;
        return (Por / MaxSliderTime) * 100;
    }

    public void SetMissData(InGameMiss.ObjData Miss, UnityEvent Missevent, PauseLvlMan pauseMan, DialoguesManager diaMan)
    {
        miss = Miss;
        MissEvent = Missevent;
        PauseMan = pauseMan;
        DiaMan = diaMan;
        if (miss.Misstype == MissType.StayInZone)
        {
            StayInZoneSlider.maxValue = 100;
            StayInZoneSlider.value = 0;
            StayInZoneSlider.gameObject.SetActive(false);
            IsReachMaxPor = false;
        }
    }

    private void OnDisable()
    {
        if(miss != null) if (miss.Misstype == MissType.ProtectObj) MissEvent.Invoke();            
    }

    private void OnTriggerEnter2D(Collider2D coll)
    {
      if(PlaMan == null) PlaMan = FindObjectOfType<PlayerManager>();  
     if(PauseMan == null) PauseMan = FindObjectOfType<PauseLvlMan>();

  if(PlaMan != null)
  {
     if(coll.gameObject == PlaMan.GetMC().gameObject)
     {
        if (miss.Misstype == InGameMiss.MissType.CollectXReachObjs)
        {
            if (coll.gameObject == PlaMan.GetMC())
                MissEvent.Invoke();
        }
        else if (miss.Misstype == InGameMiss.MissType.OnClickType)
        {
            if (miss.IsTalkAction)
            {
                UnityEvent Talkevent = new UnityEvent();
                Talkevent.AddListener(() => DiaMan.SetDialogue(miss.TalkDia, null, MissEvent));
                PauseMan.ActionButtSet(Talkevent, miss.OnClickDesc, miss.OnClickDesc, true, coll.gameObject, false, null);
            }
            else
                PauseMan.ActionButtSet(MissEvent, miss.OnClickDesc, miss.OnClickDesc, true, coll.gameObject, false, null);
        }
        else if (miss.Misstype == MissType.StayInZone)
        {
            InRange = true;
            StayInZoneSlider.gameObject.SetActive(true);
        }
      }
      if (miss.Misstype == InGameMiss.MissType.FollowNPCType)
        {
            if(coll.gameObject == miss.NPCToFollow.gameObject)
            {
               miss.NPCToFollow.GadgIsMov(false, null);
                MissEvent.Invoke();
            }
        }
      }
        
    }


    private void Update()
    {
         if (InRange)
            {
                AddPor += Time.deltaTime;
                if (AddPor >= MaxSliderTime)   MissEvent.Invoke();
                
                StayInZoneSlider.gameObject.SetActive(true);
                StayInZoneSlider.maxValue = MaxSliderTime;        
                StayInZoneSlider.value = AddPor;              
                
            }
    }

    private void OnTriggerExit2D(Collider2D Coll)
    {
        if(PlaMan == null) PlaMan = FindObjectOfType<PlayerManager>();  
        if(PauseMan == null) PauseMan = FindObjectOfType<PauseLvlMan>();

     if(PlaMan != null)
     {
       if(Coll.gameObject == PlaMan.GetMC().gameObject)
       {
           if (miss.Misstype == InGameMiss.MissType.OnClickType) PauseMan.ActionButtClose(miss.OnClickDesc, Coll.gameObject);

           else if (miss.Misstype == MissType.StayInZone) InRange = false;
       }
     }
   }
}
