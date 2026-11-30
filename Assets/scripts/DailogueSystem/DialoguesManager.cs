using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;
using static DialoguesManager.CutScnMan;

public class DialoguesManager : MonoBehaviour
{
   // private bool ContinueDia;
    private bool SpeedDia, FinishAllDia;
    public GameObject Player;
    private PlayerManager PlaMan;
    private LvlCamManager CamMan;
    private InGameMissionsMan MissionsMan;
    private DailyQuestSys QuestMan;
    private LvlAudioManagement AudioMan;

    [Header("UI Elements")]
    [SerializeField] private Button PnlButt;
    [SerializeField] private GameObject DialoguePnl;
    [SerializeField] private GameObject TalkNPCIcon;
    [SerializeField] private ObjsAnimManager CloseScrPnlAnim;
    [SerializeField] private TextMeshProUGUI CharacterName, CharacterDialogue;
    [SerializeField] private TranslatorText CharaStepDirText;
    [SerializeField] private GameObject TapForNextDia;
    [SerializeField] private Button SkipDialogeButt, SkipAllDiaButt;
    [SerializeField] NPCContr MCTalkerPref;
    [SerializeField] ObjsDataScrObj MCData;
    public NPCContr TalkingMCObjPref, TalkingMCObj;
    private NPCContr TalkObj;

    [Header("Speech Dialogue Type")]
    [SerializeField] private GameObject SpeechDiaHold;
    [SerializeField] private TextMeshProUGUI CharaSpeechText;
    [SerializeField] private TextMeshProUGUI CharaSpeechName, CharaSpeechStepDir;

    public float InputDelay = .1f, NextDialogueDelay = 4;

    [Header("Choices Section")]
    [SerializeField] private GameObject AnsButHol;
    [SerializeField] private Button[] AnswerButtons;
    [SerializeField] private Gradient ImpQuestCol, NorQuestCol, QuitChoiceCol;
    public bool NextDia;

    [Header("In Game Items")]
    [SerializeField] private GameObject InGameObjPnl;
    [SerializeField] private Image ItemImg;
    [SerializeField] private TranslatorText ItemNameText, ItemDestText;

    [Header("Actions Behind The Scene Sec")]
    [SerializeField] private GameObject BTSBlackPnl;
    [SerializeField] private TranslatorText BTSText;
    private bool IsBTSscene;


    [Header("Dia Histor Sys")]
    [SerializeField] ObjsAnimManager OpenDiaHistPnl;
    [SerializeField] ObjsAnimManager CloseDiaHistPnl;
    [SerializeField] private Button OpenHistDiaButt, CloseHistDiaButt;
    [SerializeField] private GameObject DiaHistHolder, DiaHistPrefObj;
    public List<DiaData> DiaHist = new List<DiaData>();

    [System.Serializable]
    public class DiaData
    {
        public DialogueScrObj Diadata;
        public List<GameObject> DiaHoldObj = new List<GameObject>();
    }


    [Header("Next Dial Butt Sys")]
    [SerializeField] private Button ClickDiaBut, AutoDiaBut;
    [SerializeField] private bool AutoDia, SetChoices;

    [Header("In Game Characters Dia Holder")]
    [SerializeField] TextAsset[] InGameTextsData;
    [SerializeField] TextAsset IdleDiaHolder;
    [SerializeField] TextAsset LetsMovDiaHolder, AttackDiaHolder, HitTargDiaHolder, SpeAttDiaHolder, HurtDiaHolder,
        DieDiaHolder, BackToLifeHolder, FaceEneDiaHold, FinLvlHolder;
    private TextAsset DiaHolder;

    public enum SpeechType
    {
        Idle,
        LetsMov,
        Attack,
        HitTarg,
        SpeAtt,
        Hurt,
        Die,
        BackToLife, FaceEnemy,
        FinishLvl
    }


    [Header("CutScene")]
    public bool IsCutScn;

    [Header("InGame Miss Panel")]
    [SerializeField] private GameObject MissPnl;
    [SerializeField] private TranslatorText MissName, MissDescText;
    [SerializeField] private Button[] RewardsImgs;
    List<InGameItemsMan.RewButtCheckList> RewButtData = new List<InGameItemsMan.RewButtCheckList>();

   // private GameObject OnCamObj;

    //public DialogueNPCData MainDialogueinfo;
    //public DialogueScrObj MainDialogue;
    //public bool NextDia;

    [System.Serializable]
    public class DialogueNPCData
    {
        public bool ContinueDia, DiaDone;
        public bool CanShowNPCName, IsShowDiaHist;
        public DialogueScrObj Dialogue;
        public ObjsDataScrObj NpcHolder;
        public List<NPCContr> InGameNPCS = new List<NPCContr>();
    }

    [System.Serializable]
    public class DialogueInfos
    {
        public DialogueType dialogueType;
        //public DialogueSysType DiaType;
        public DiaRateType diaRateType;
        public DialogueScrObj[] Dialogue;

        [Header("Setting CutScenes")]
        public CutScnMan[] cutScnMan;

        [Header("Characters Infos")]
        public List<ObjsDataScrObj> CharaInfo = new List<ObjsDataScrObj>();

        [Header("Dialogue Actions")]
        public List<DialogueEvent> DialogueInAction = new List<DialogueEvent>();

        [Space]
        public UnityEvent FinishDiaEvent;
        [HideInInspector] public UnityEvent FinDiaEvent;

        [Space]
        public bool IsSetMcToPos;
        public Transform MCPos;
    }

    public enum DiaRateType
    {
        DiaWithRate,
        DiaWithNoRate
    }

    
    [System.Serializable]
    public class CutScnMan
    {
        public DialogueScrObj DiaData;
        public CutScnData[] cutScnData;

        [System.Serializable]
        public class CutScnData
        {
            public int DiaNum;
            public PlayableDirector CutScene;
            public float CutSceneDur;
        }

    }

    public enum DialogueType
    {
        MultipleDialogues,
        SingleDialogue
    }

    [System.Serializable]
    public class DialogueEvent
    {
        public DialogueScrObj Dialogues;

        [Space]
        public bool IsActionDia;
        public UnityEvent DialogueAction = new UnityEvent();

        [Space]
        public bool IsInGameMiss;
        public InGameMiss Mission;

        [Space]
        public bool IsFinishSpeech;
        public DialogueInfos FinDia;
    }

    public DialogueInfos SelDia;
    public static DialoguesManager instance;

    private void Awake()
    {
        AnimSys(CloseScrPnlAnim);
        instance = this;
    }

    TextTranslatorManager TextsMan;
    LevelCounter LvlCou;
    InGameItemsMan ItemsMan;


    NPCContr[] InGameNPCS;
    private void Start()
    {
        TextsMan = FindObjectOfType<TextTranslatorManager>();
        PlaMan = FindObjectOfType<PlayerManager>();
        CamMan = FindObjectOfType<LvlCamManager>();
        AudioMan = FindObjectOfType<LvlAudioManagement>();
        MissionsMan = FindObjectOfType<InGameMissionsMan>();
        LvlCou = FindObjectOfType<LevelCounter>(); 
        ItemsMan = FindObjectOfType<InGameItemsMan>();

        RewButtData = ItemsMan.GetRewButtData(RewardsImgs);

        TalkingMCObjPref = Instantiate(MCTalkerPref, Vector2.zero, Quaternion.identity).GetComponent<NPCContr>();
        TalkingMCObjPref.gameObject.SetActive(false);
        PlaMan.AddObjData(TalkingMCObjPref.gameObject, false, true, "");

        TranslaSys(IdleDiaHolder);
        TranslaSys(LetsMovDiaHolder);
        TranslaSys(AttackDiaHolder);
        TranslaSys(HitTargDiaHolder);
        TranslaSys(SpeAttDiaHolder);
        TranslaSys(HurtDiaHolder);
        TranslaSys(DieDiaHolder);
        TranslaSys(BackToLifeHolder);
        TranslaSys(FaceEneDiaHold);
        TranslaSys(FinLvlHolder);

        if(InGameTextsData.Length > 0) for(int i = 0; i < InGameTextsData.Length; i++) TranslaSys( InGameTextsData[i] );
        InGameNPCS = FindObjectsOfType<NPCContr>(true);
    }


    private void TranslaSys(TextAsset TextAss)
    {
        TextsMan.SetTextAssets(TextAss);
    }

    private void AnimSys(ObjsAnimManager Anim)
    {
        Anim.StartAnim();
    }

    public void SetMainPlayer(GameObject MainPlayer)     // Called From Player Manager Scr
    {
        Player = MainPlayer;
    }

    private void TextTranslate(TranslatorText Text, string Key, TextAsset TextHold, UnityEvent Event = null)
    {
        Text.ReadTextFile(TextHold, Key, Event);
    }

    private PlayerManager.ObjectData GetObjectData(GameObject Obj)
    {
        return PlaMan.GetPoolObjectInGameData(Obj);
    }

    public void CharaSpeech(PlayerData playerData, SpeechType speechType, NPCContr DiaObj)
    {
        int DiaRate = (int)Random.Range(0, 4);
        if(SelDia == null && playerData != null)
        {
            if (DiaRate == 1)
            {
                if (speechType == SpeechType.Idle)
                    DiaHolder = IdleDiaHolder;
                else if (speechType == SpeechType.LetsMov)
                    DiaHolder = LetsMovDiaHolder;
                else if (speechType == SpeechType.Attack)
                    DiaHolder = AttackDiaHolder;
                else if (speechType == SpeechType.HitTarg)
                    DiaHolder = HitTargDiaHolder;
                else if (speechType == SpeechType.SpeAtt)
                    DiaHolder = SpeAttDiaHolder;
                else if (speechType == SpeechType.Hurt)
                    DiaHolder = HurtDiaHolder;
                else if (speechType == SpeechType.Die)
                    DiaHolder = DieDiaHolder;
                else if (speechType == SpeechType.BackToLife)
                    DiaHolder = BackToLifeHolder;
                else if (speechType == SpeechType.FaceEnemy)
                    DiaHolder = FaceEneDiaHold;
                else if (speechType == SpeechType.FinishLvl)
                    DiaHolder = FinLvlHolder;

                int DiaNum = (int)Random.Range(0, 2);
                string TextKey = playerData.CharaData.ObjNameKey +"." + DiaNum;
                var Dia = TextsMan.GetTranslation(TextKey, DiaHolder);

                StartCoroutine(BulleDialogueSys(Dia, "", ""));
            }
        }
    }


    public void SetDialogue(DialogueInfos Dia, ObjsDataScrObj Npc = null, UnityEvent AddDiaEvent = null)     //  NPC = Called From The Npc That Hold The Dialogues
    {
        if (Dia != null && Dia.Dialogue.Length > 0)
        {
            bool RateDia = false;

            if (Dia.diaRateType == DiaRateType.DiaWithRate)
            {
                int DiaRate = (int)Random.Range(0, 4);
                if (DiaRate == 1)
                    RateDia = true;
            }
            else
                RateDia = true;


            if (RateDia)
            {
                DialogueNPCData DiaData = new DialogueNPCData();

                for (int i = 0; i < Dia.CharaInfo.Count; i++)
                {
                    foreach (NPCContr Data in InGameNPCS)
                        if (Data.GetObjData() == Dia.CharaInfo[i])
                            DiaData.InGameNPCS.Add(Data);
                }

                DiaData.NpcHolder = Npc;
                if (AddDiaEvent != null)
                    Dia.FinDiaEvent = AddDiaEvent;

                DialogueScrObj Dialogue = new DialogueScrObj();
                if (Dia.dialogueType == DialogueType.MultipleDialogues)
                    Dialogue = Dia.Dialogue[(int)Random.Range(0, Dia.Dialogue.Length)];
                else
                    Dialogue = Dia.Dialogue[0];

                StartingDia(Dialogue, Dia, DiaData);
                SelDia = Dia;
            }
        }
    }

    private void StartingDia(DialogueScrObj Dialogue, DialogueInfos Dialogueinfo, DialogueNPCData NPCDiaData)
    {
        if (Dialogue.IsMainDiaType)
        {
            PlaMan.GetPoolObjectInGameData(Player).Mov.CloseIdle(true);

            if (Dialogue.IsClickForNextDia)
            {
                ClickDiaBut.gameObject.SetActive(true);
                AutoDiaBut.gameObject.SetActive(false);

                ClickDiaBut.onClick.RemoveAllListeners();
                AutoDiaBut.onClick.RemoveAllListeners();

                ClickDiaBut.onClick.AddListener(SetClickDia);
                AutoDiaBut.onClick.AddListener(SetAutoDia);
            }
            else
            {
                ClickDiaBut.gameObject.SetActive(false);
                AutoDiaBut.gameObject.SetActive(false);
            }
        }

        NPCDiaData.Dialogue = Dialogue;
       // SetDataToNull(NPCDiaData);
        NPCDiaData.IsShowDiaHist = Dialogue.ShowDiaHist;
        StartCoroutine(StartDialogue(Dialogue, Dialogueinfo, NPCDiaData));
    }


    private void SetClickDia()
    {
        ClickDiaBut.gameObject.SetActive(false);
        AutoDiaBut.gameObject.SetActive(true);

        AutoDia = false;
    }

    private void SetAutoDia()
    {
        ClickDiaBut.gameObject.SetActive(true);
        AutoDiaBut.gameObject.SetActive(false);

        AutoDia = true;
    }

    private IEnumerator StartDialogue(DialogueScrObj Dialogue, DialogueInfos Dialogueinfo, DialogueNPCData NPCDiaData)      // Called From The Npc That Hold The Dialogues
    {
        if (Dialogue.IsStopGame)
            PlaMan.IsTalkingPause(true);

        if (Dialogue.IsMainDiaType)
            LvlCou.BlinkPanelEff();

        if (Dialogue.CantMovDia)
            PlaMan.StopMainChara(true);

        DisablePlayer(Dialogue, Dialogueinfo, NPCDiaData);

        ResetLine(Dialogue.Dialogues[0], NPCDiaData, null);
        for (int i = 0; i < Dialogue.Dialogues.Length; i++)
        {
            //For Dialogue Text
            string TextKey = Dialogue.DialogueTextKey + ".dia" + i.ToString();
            var Dia = TextsMan.GetTranslation(TextKey, Dialogue.TextsHolder);

            string StepDirTextKey = Dialogue.DialogueTextKey + ".stepdir" + i.ToString();

            //====Set Player On Cam
            SetPlayerOnCam(Dialogue.Dialogues[i], i, Dialogue, Dialogueinfo, Dia, Dialogue.Dialogues[i].CharaData
                , StepDirTextKey, NPCDiaData);

            SFXSys(i, Dialogue);

            BTSMan(i, Dialogue);

            //Break This Coroutine If The Npc Is Starting A Dialogue With Another Npcs
            if (NPCDiaData.DiaDone)
                yield break;

            int MaxNum = Dialogue.Dialogues.Length;
            if (i < MaxNum && Dialogue.IsMainDiaType)
            {
                SkipAllDiaButt.gameObject.SetActive(true);
                SkipAllDiaButt.onClick.RemoveAllListeners();
                SkipAllDiaButt.onClick.AddListener(() => FinishAllDia = true);

                if (FinishAllDia)
                {
                    for (int Num = i; Num < MaxNum--; Num++)
                        AddDiaHist(Dialogue, Num, Dia, Dialogue.Dialogues[Num].CharaData.ObjNameKey, StepDirTextKey);

                    i = MaxNum--;
                    NPCDiaData.ContinueDia = true;
                }
            }
            else
            {
                SkipAllDiaButt.gameObject.SetActive(false);
            }

            yield return new WaitUntil(() => NPCDiaData.ContinueDia);
        }

        //if The Dialogue Is Finished

        if (Dialogue.Dialogues[Dialogue.Dialogues.Length - 1].DiaSys != DialogueScrObj.DialogueSys.BulleDia)
        {
            DialoguePnl.SetActive(false);
            SpeechDiaHold.SetActive(false);
            DialoguePnl.SetActive(false);
        }

        if (Dialogue.IsStopGame)
        {
            PlaMan.IsTalkingPause(false);
            AnimSys(CloseScrPnlAnim);
        }

        if (Dialogue.IsMainDiaType)
        {
            LvlCou.BlinkPanelEff();
            GetObjectData(Player).Mov.CloseIdle(false);
        }

        SetDialogueEvent(Dialogue, Dialogueinfo);

        for (int i = 0; i < NPCDiaData.InGameNPCS.Count; i++)
            NPCDiaData.InGameNPCS[i].DialogueFinished();

        if (Dialogue.showPlayertype != DialogueScrObj.ShowPlayerType.ShowPlayer)
        {
            if (TalkObj != null)
                TalkObj.gameObject.SetActive(false);

            Player.SetActive(true);
            if (GetObjectData(Player).Mov != null)
                GetObjectData(Player).Mov.CantMove(false);
            Player.transform.position = TalkingMCObj.transform.position;
        }
        else if (Dialogue.showPlayertype == DialogueScrObj.ShowPlayerType.ShowMC || 
            Dialogue.showPlayertype == DialogueScrObj.ShowPlayerType.NotShowingPlayer)
        {
            Player.SetActive(true);
            Player.transform.position = TalkObj.transform.position;

            GetObjectData(TalkingMCObj.gameObject).Anim.CrossFade("Idle", 0f);
            for (int Num = 0; Num < NPCDiaData.InGameNPCS.Count; Num++)
            {
                GetObjectData(NPCDiaData.InGameNPCS[Num].gameObject).Anim.CrossFade("Idle", 0f);
            }
        }

        if (Dialogueinfo.IsSetMcToPos)
        {
            Player.transform.position = Dialogueinfo.MCPos.position;
        }
        TalkingMCObj = null;

        if (Dialogue.IsMovCamDia)
        {
            CamMan.CamSetFollChara(Player);
            CamMan.CamBackToNor();
        }

        if (Dialogue.IsMainDiaType)
            AnimSys(CloseScrPnlAnim);

        if (Dialogue.CantMovDia)
            PlaMan.StopMainChara(false);

        SetDataToNull(NPCDiaData);
        SelDia = null;
 
        DialoguePnl.SetActive(false);
        SpeechDiaHold.SetActive(false);
        if (Dialogue.IsFinDiaSpeech)
            StartCoroutine( FinDiaSpeech(Dialogue) );
    }

    IEnumerator FinDiaSpeech(DialogueScrObj Dialogue)
    {
        yield return new WaitForSeconds(1);
        SetDialogue(Dialogue.FinDiaSpeech);
    }

    private void SetPlayerOnCam(DialogueScrObj.DialogueInfo dialogue, int DiaNum, DialogueScrObj Dialogue, 
        DialogueInfos Dialogueinfo, string Dia, ObjsDataScrObj Charaname, string StepDirTextKey, DialogueNPCData NPCDiaData)
    {
        NPCContr OnCamObj = null;

        ObjsDataScrObj NPCData = null;

        int CheckNum = DiaNum;
        int PrevNum = CheckNum - 1;
        if(PrevNum < 0) PrevNum = 0;
 
        if (Dialogue.Dialogues[PrevNum].IsAnimDailogue)
        {
            GetObjectData(TalkingMCObj.gameObject).Anim.CrossFade("Idle", 0f);
            for (int Num = 0; Num < NPCDiaData.InGameNPCS.Count; Num++)
            {
                GetObjectData(NPCDiaData.InGameNPCS[Num].gameObject).Anim.CrossFade("Idle", 0f);
            }
        }

        if (Dialogue.IsMovCamDia)
        {
            if (dialogue.characterType == DialogueScrObj.CharacterType.MC)
            {
                if (Dialogue.Dialogues[DiaNum].IsAnimDailogue)
                {
                    GetObjectData(TalkingMCObj.gameObject).Anim.CrossFade(Dialogue.Dialogues[DiaNum].AnimTriggerName, 0f);
                }
                OnCamObj = TalkingMCObj;
            }
            else
            {
                for (int i = 0; i < Dialogueinfo.CharaInfo.Count; i++)
                {
                    if (dialogue.CharaData == Dialogueinfo.CharaInfo[i])
                    {
                        if (Dialogue.Dialogues[DiaNum].IsAnimDailogue)
                        {
                            GetObjectData(NPCDiaData.InGameNPCS[i].gameObject).Anim.CrossFade(Dialogue.Dialogues[DiaNum].AnimTriggerName, 0f);
                        }

                        OnCamObj = NPCDiaData.InGameNPCS[i];
                        NPCData = Dialogueinfo.CharaInfo[i];
                    }
                }
            }

         if(OnCamObj != null)
         {

            if (dialogue.characterType == DialogueScrObj.CharacterType.SecondChara)
            {
               for (int i = 0; i < NPCDiaData.InGameNPCS.Count; i++)
              {
                   NPCContr NPC = NPCDiaData.InGameNPCS[i];
                   if (NPC.gameObject != OnCamObj)
                      NPC.SetTarget(OnCamObj, false);
                   else NPC.SetTarget(null, true);
              }
              TalkingMCObj.SetTarget(OnCamObj, false);
            }
            else
            {
               for (int i = 0; i < NPCDiaData.InGameNPCS.Count; i++)
               {
                   NPCContr NPC = NPCDiaData.InGameNPCS[i];
                    NPC.SetTarget(OnCamObj, false);
                }
            }
            if(dialogue.LookAtNPCType == DialogueScrObj.CharacterType.SecondChara)
            {
               for (int i = 0; i < Dialogueinfo.CharaInfo.Count; i++)
               {
                   if (dialogue.LookAtNPCData == Dialogueinfo.CharaInfo[i])
                   {
                      GetObjectData(OnCamObj.gameObject).NpcContr.SetTarget(NPCDiaData.InGameNPCS[i], true);
                      break;
                   }
                }
            }
            else GetObjectData(OnCamObj.gameObject).NpcContr.SetTarget(TalkingMCObj, true);
         }

            CamMan.CamSetFollChara(OnCamObj.gameObject);

            CamMan.CamZoomEff(Dialogue.Dialogues[DiaNum].CamVal);
       }

        string CharaName = "";
        if (Charaname != null)
            CharaName = Charaname.ObjNameKey;


        if (Dia.Length > 0)
            StartCoroutine(NextDiaSys(DiaNum, Dia, CharaName, StepDirTextKey, Dialogue.Dialogues[DiaNum], Dialogue, Dialogueinfo,
                OnCamObj, NPCDiaData, NPCData));
        else
            DialoguePnl.SetActive(false);

    }

    private void DisablePlayer(DialogueScrObj Dialogue, DialogueInfos Dialogueinfo, DialogueNPCData NPCDiaData)
    {
        if (Dialogue.showPlayertype == DialogueScrObj.ShowPlayerType.ShowMC)
        {
            Player.SetActive(false);
            TalkingMCObjPref.gameObject.SetActive(true);
            TalkObj = TalkingMCObjPref;
            TalkObj.transform.position = Player.transform.position;
            TalkingMCObj = TalkObj;
        }
        else if (Dialogue.showPlayertype == DialogueScrObj.ShowPlayerType.NotShowingPlayer)
        {
            foreach (NPCContr Data in InGameNPCS)
                 if (Data.GetObjData() == MCData && Data != TalkingMCObjPref)
                 {
                    TalkingMCObj = Data;
                    break;
                 }
            Player.SetActive(false);
        }
        else if (Dialogue.showPlayertype == DialogueScrObj.ShowPlayerType.ShowPlayer)
            TalkingMCObj = GetObjectData(Player).NpcContr;
    }

    private void SetDataToNull(DialogueNPCData Dialogueinfo)
    {
        if(Dialogueinfo.InGameNPCS.Count > 0)
        {
            for (int i = 0; i < Dialogueinfo.InGameNPCS.Count; i++)
            {
                Dialogueinfo.InGameNPCS[i].DialogueFinished();
                for (int Dia = 0; Dia < DiaHist.Count; Dia++)
                    CloseDiaHist(DiaHist[Dia].Diadata);
            }
        }
       if(TalkingMCObj != null) GetObjectData(TalkingMCObj.gameObject).NpcContr.DialogueFinished();
    }

    private void SetDialogueEvent(DialogueScrObj Dialogue, DialogueInfos Dialogueinfo)
    {
        bool InvokeEvent = false;    // To Set The finish event for the mission

        if(Dialogueinfo.DialogueInAction.Count > 0)
        {
            for(int i = 0; i < Dialogueinfo.DialogueInAction.Count; i++)
            {
                if(Dialogue == Dialogueinfo.DialogueInAction[i].Dialogues)
                {
                    if (Dialogueinfo.DialogueInAction[i].IsActionDia)
                        Dialogueinfo.DialogueInAction[i].DialogueAction.Invoke();

                    if (Dialogueinfo.DialogueInAction[i].IsInGameMiss)
                    {
                        MissionsMan.SetInGameMiss(Dialogueinfo.DialogueInAction[i].Mission, Dialogueinfo.FinishDiaEvent);
                        InvokeEvent = true;
                    }

                    if (Dialogueinfo.DialogueInAction[i].IsFinishSpeech)
                        SetDialogue(Dialogueinfo.DialogueInAction[i].FinDia);
                    break;
                }
            }
        }

        // if The Choice Is a Choice Dia, The Event Will be Invoke only if The Choice Is Not Leave Choice
        if(Dialogue.ChoiceType != DialogueScrObj.QuestionImportance.LeaveXRefChoice)
        {
            // The event will be invoked only if there is no mission in the finish dia
            if (!InvokeEvent)
            {
                if (Dialogueinfo.FinishDiaEvent != null)
                    Dialogueinfo.FinishDiaEvent.Invoke();

                if (Dialogueinfo.FinDiaEvent != null)
                    Dialogueinfo.FinDiaEvent.Invoke();
            }
        }
    }

    //======================= Dialogue Cut Scenes Manager=======================

    private void CutScnManSys(int DiaNum, DialogueScrObj Dialogue, DialogueInfos Dialogueinfo)
    {
        if (Dialogueinfo.cutScnMan.Length > 0)
        {
            for (int i = 0; i < Dialogueinfo.cutScnMan.Length; i++)
            {
                if (Dialogueinfo.cutScnMan[i].DiaData == Dialogue)
                {
                    for (int Num = 0; Num < Dialogueinfo.cutScnMan[i].cutScnData.Length; Num++)
                    {
                        if (Dialogueinfo.cutScnMan[i].cutScnData[Num].DiaNum == DiaNum)
                        {
                             StartCoroutine(SetCutScene(Dialogueinfo.cutScnMan[i].cutScnData[Num]));
                        }
                    }
                }
            }
        }
    }

    private IEnumerator SetCutScene(CutScnMan.CutScnData CutscnData)
    {
        TapForNextDia.SetActive(false);
        CutscnData.CutScene.gameObject.SetActive(true);
        IsCutScn = true;

        yield return new WaitForSeconds(CutscnData.CutSceneDur);

        TapForNextDia.SetActive(true);
        IsCutScn = false;
    }

    //===========================Dialogue Anim SFX==========================

    private void SFXSys(int DiaNum, DialogueScrObj Dialogue)
    {
        if (Dialogue.Dialogues[DiaNum].IsSFXDia)
            AudioMan.PlayMultSFX(Dialogue.Dialogues[DiaNum].DiaSFX);
    }

    //----------------------Bulle Dialogue Type=========================

    private IEnumerator BulleDialogueSys(string DiaText, string DiaName, string StepDir)
    {
        CharaSpeechText.text = DiaText;
        CharaSpeechName.text = DiaName;
        CharaSpeechStepDir.text = StepDir;
        DialoguePnl.SetActive(false);
        SpeechDiaHold.SetActive(true);

        yield return new WaitForSeconds(NextDialogueDelay);
        DialoguePnl.SetActive(false);
        SpeechDiaHold.SetActive(false);
        // OnCamChara.IsTalkBullType(false);
    }

    //------------------Text Settings Section-------------------------

    private IEnumerator NextDiaSys(int DiaNum, string DiaString, string CharaName, string CharaStepDir,DialogueScrObj.DialogueInfo 
        dialogue, DialogueScrObj Dialogue, DialogueInfos Dialogueinfo, NPCContr OnCamObj, DialogueNPCData NPCDiaData, ObjsDataScrObj NpcData)
    {
        CharaStepDirText.gameObject.SetActive(true);
        UnityEvent SetFalseText = new UnityEvent();
        SetFalseText.AddListener(() => CharaStepDirText.gameObject.SetActive(true));
        TextTranslate(CharaStepDirText, CharaStepDir, Dialogue.TextsHolder, SetFalseText);

        IsBTSscene = false;
        NextDia = false;
        BTSMan(DiaNum, Dialogue);

        TextMeshProUGUI DiaText = null;
        TextMeshProUGUI NameText = null;

        if (dialogue.DiaSys == DialogueScrObj.DialogueSys.MainDia)
        {
            SkipDialogeButt.onClick.RemoveAllListeners();
            SkipDialogeButt.onClick.AddListener(() => SpeedDia = true);
            SpeedDia = false;
            DialoguePnl.SetActive(true);
            DiaText = CharacterDialogue;
            NameText = CharacterName;
        }
        else if (dialogue.DiaSys == DialogueScrObj.DialogueSys.Speech)
        {
            NameText = CharaSpeechName;
            DiaText = CharaSpeechText;
          //  BulleDialogueSys(DiaString, CharaName, CharaStepDir);
        }
        else if (dialogue.DiaSys == DialogueScrObj.DialogueSys.BulleDia)
        {
            DiaText = OnCamObj.IsTalkBullType(false);
        }

        ResetLine(dialogue, NPCDiaData, DiaText);
        if (dialogue.DiaSys == DialogueScrObj.DialogueSys.MainDia)
            DialoguePnl.SetActive(true);
        else if (dialogue.DiaSys == DialogueScrObj.DialogueSys.Speech)
            SpeechDiaHold.SetActive(true);

        if (dialogue.DiaSys == DialogueScrObj.DialogueSys.BulleDia)
        {
            DiaText = OnCamObj.IsTalkBullType(true);
        }

        string NameString = "";
        if (dialogue.characterType == DialogueScrObj.CharacterType.SecondChara)
        {
            bool NpcIntroduced =  PlayerPrefs.GetInt("Objs Data Locked" + CharaName, 0) == 0 ? false : true;
            if(NPCDiaData.NpcHolder != null)
            {
                if (!NpcIntroduced)
                {
                    if (dialogue.ShowNpcData)
                    {
                        ItemsMan.SetObjData(NpcData, ObjDemoInfoSys.ObjType.PlayerXNPCXEnemy);
                        NPCDiaData.CanShowNPCName = true;
                    }
                }
                else
                    NPCDiaData.CanShowNPCName = true;

                if (NPCDiaData.CanShowNPCName)
                {
                    if(OnCamObj != null) OnCamObj.ShowNPCName();

                    //For Dialogue CharaName
                    string CharaTextKey = "_" + CharaName;
                    var Charaname = TextsMan.GetTranslation(CharaTextKey, Dialogue.TextsHolder);
                    NameString = Charaname;
                }
                else
                    NameString = "???";
            }
            else
            {
                if(OnCamObj != null) OnCamObj.ShowNPCName();

                //For Dialogue CharaName
                string CharaTextKey = "_" + CharaName;
                var Charaname = TextsMan.GetTranslation(CharaTextKey, Dialogue.TextsHolder);
                NameString = Charaname;
            }
        }
        else
            NameString = "";

        if (NameText != null)
            NameText.text = NameString;
        //Cut Scn Check To Continue Dia Step HERE
        CutScnManSys(DiaNum, Dialogue, Dialogueinfo);

        if (dialogue.IsAddInputEff)
        {
            for (int Num = 0; Num < DiaString.Length; Num++)
            {
                DiaText.text += DiaString[Num];
                AddDiaHist(Dialogue, DiaNum, DiaText.text, NameText.text, CharaStepDirText.GetComponent<TextMeshProUGUI>().text);

                yield return new WaitForSeconds(InputDelay);
                if (SpeedDia)
                {
                    CharacterDialogue.text = DiaString;
                    AddDiaHist(Dialogue, DiaNum, DiaString, NameString, CharaStepDirText.GetComponent<TextMeshProUGUI>().text);
                    break;
                }
                if (!IsCutScn)
                {
                    SkipDialogeButt.gameObject.SetActive(true);
                }
            }
        }
        else
        {
            DiaText.text = DiaString;
            AddDiaHist(Dialogue, DiaNum, DiaString, NameString, CharaStepDirText.GetComponent<TextMeshProUGUI>().text);
        }
        if (dialogue.DiaSys == DialogueScrObj.DialogueSys.MainDia)
            DialoguePnl.SetActive(true);
        else if (dialogue.DiaSys == DialogueScrObj.DialogueSys.Speech)
            SpeechDiaHold.SetActive(true);

        //For InGame Items
        if (dialogue.IsItemObj)
            GetItemSys(DiaNum, Dialogue);

        SkipDialogeButt.gameObject.SetActive(false);

        yield return new WaitUntil(() => !IsCutScn && !IsBTSscene);

        if (!IsCutScn && !IsBTSscene)
        {
            if (dialogue.dialogueType == DialogueScrObj.DialogueType.ChoicesDialogue)
            {
                if (!SetChoices)
                {
                    if (dialogue.IsMissChoice)
                    {
                        QuestDataScrObj Miss =dialogue.MissData;
                        MissPnl.SetActive(true);

                        MissName.ReadTextFile(Dialogue.TextsHolder, "_" + Miss.MissName);
                        MissDescText.ReadTextFile(Dialogue.TextsHolder, Miss.MissName + ".desc");

                        ItemsMan.ItemDataCheck(Miss.Rewards, RewButtData);
                    }
                }
                CheckForChoicesDia(dialogue, Dialogue, Dialogueinfo, DiaNum);

                NextDia = false;
            }
            else
                NextDia = true;
        }

        if (NextDia)
        {
            if (dialogue.dialogueType == DialogueScrObj.DialogueType.NormalDialogue)
            {
                if (Dialogue.IsClickForNextDia)
                {
                    if (!AutoDia)
                    {
                        TapForNextDia.SetActive(true);
                        PnlButt.onClick.AddListener(() => NPCDiaData.ContinueDia = true);
                    }

                    else
                    {
                        TapForNextDia.SetActive(false);
                        yield return new WaitForSeconds(NextDialogueDelay);
                        NPCDiaData.ContinueDia = true;
                    }
                }
                else
                {
                    TapForNextDia.SetActive(false);
                    yield return new WaitForSeconds(NextDialogueDelay);
                    NPCDiaData.ContinueDia = true;
                }
            }
        }
        if (dialogue.DiaSys == DialogueScrObj.DialogueSys.MainDia)
            DialoguePnl.SetActive(true);
        else if (dialogue.DiaSys == DialogueScrObj.DialogueSys.Speech)
            SpeechDiaHold.SetActive(true);
    }

    private void AddDiaHist(DialogueScrObj DiaData, int DiaNum, string Text, string Name, string StepDir, bool IsChoiceText = false)
    {
        if (DiaData.ShowDiaHist)
        {
            GameObject TextPref = null;

            bool CantAdd = false;
            if (DiaHist.Count > 0)
            {
                for (int i = 0; i < DiaHist.Count; i++)
                {
                    if (DiaHist[i].Diadata == DiaData)
                    {
                        if (DiaNum >= DiaHist[i].DiaHoldObj.Count)
                        {
                            GameObject Pref = Instantiate(DiaHistPrefObj, Vector2.zero, Quaternion.identity);
                            Pref.transform.SetParent(DiaHistHolder.transform);
                            TextPref = Pref;
                            DiaHist[i].DiaHoldObj.Add(Pref);
                        }
                        else
                        {
                            TextPref = DiaHist[i].DiaHoldObj[DiaNum];
                        }
                        CantAdd = true;
                        break;
                    }
                }
            }
            else
            {
                OpenHistDiaButt.gameObject.SetActive(true);
                OpenHistDiaButt.onClick.RemoveAllListeners();
                OpenHistDiaButt.onClick.AddListener( () => AnimSys(OpenDiaHistPnl) );
                CloseHistDiaButt.onClick.RemoveAllListeners();
                CloseHistDiaButt.onClick.AddListener( () => AnimSys(CloseDiaHistPnl) );
            }

            if (!CantAdd)
            {
                GameObject Pref = Instantiate(DiaHistPrefObj, Vector2.zero, Quaternion.identity);
                Pref.transform.parent = DiaHistHolder.transform;
                TextPref = Pref;

                DiaData NewData = new DiaData();
                NewData.DiaHoldObj.Add(Pref);
                NewData.Diadata = DiaData;
                DiaHist.Add(NewData);
            }

            if (IsChoiceText)
                TextPref.transform.GetChild(0).GetComponent<TranslatorText>().ReadTextFile(null, "_Choice");
            else
                TextPref.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = Name;
            TextPref.GetComponent<TextMeshProUGUI>().text = "(" + StepDir + ") \n" + Text;
            DiaHistMan();
        }
    }

    private void DiaHistMan()
    {
        for(int i = 0; i < DiaHist.Count; i++)
        {
            for(int Num = 0; Num < DiaHist[i].DiaHoldObj.Count; Num++)
            {
                GameObject Pref = DiaHist[i].DiaHoldObj[Num];
                Pref.transform.localScale = Vector2.one;
                Pref.transform.position = new Vector3(Pref.transform.position.x, Pref.transform.position.y, 0);

                Pref.GetComponent<RectTransform>().localScale = Vector3.one;
                Pref.GetComponent<RectTransform>().localPosition = new Vector3(Pref.GetComponent<RectTransform>().position.x,
                    Pref.GetComponent<RectTransform>().position.y, 0);
            }

        }
        DiaHistHolder.transform.localPosition = Vector2.one;
    }

    private void CloseDiaHist(DialogueScrObj DiaData)
    {
        for(int i = 0; i < DiaHist.Count; i++)
        {
            if (DiaHist[i].Diadata == DiaData)
            {
                for(int Num = 0; Num < DiaHist[i].DiaHoldObj.Count; Num++)
                {
                    Destroy(DiaHist[i].DiaHoldObj[Num]);
                }
                DiaHist.RemoveAt(i);
                break;
            }
        }
        DiaHistHolder.transform.localPosition = Vector2.one;
    }

    //=============== Open Items System===============

    private void GetItemSys(int DiaNum, DialogueScrObj Dialogue)
    {
        string NameKey = Dialogue.DialogueTextKey + ".InGameItemName" + DiaNum;
        string DescKey = Dialogue.DialogueTextKey + ".InGameItemDesc" + DiaNum;
        ItemNameText.ReadTextFile(Dialogue.TextsHolder, NameKey);
        ItemDestText.ReadTextFile(Dialogue.TextsHolder, DescKey);
        ItemImg.gameObject.SetActive(true);
        ItemImg.sprite = Dialogue.Dialogues[DiaNum].ItemImg;
        InGameObjPnl.SetActive(true);
    }

    //=============BTS System================
    private void BTSMan(int DiaNum, DialogueScrObj Dialogue)
    {
        string Key = Dialogue.DialogueTextKey + ".BTS" + DiaNum;
        BTSBlackPnl.gameObject.SetActive(false);
        UnityEvent Event = new UnityEvent();
        Event.AddListener(() => StartCoroutine(BTSEvent()));
        TextTranslate(BTSText, Key, Dialogue.TextsHolder, Event);
    }

    private IEnumerator BTSEvent()
    {
        BTSBlackPnl.SetActive(true);
        IsBTSscene = true;
        string text = BTSText.GetComponent<TextMeshProUGUI>().text;
        float Del = text.Length;
        yield return new WaitForSecondsRealtime(.1f * Del);

        TapForNextDia.SetActive(true);
        //NextDia = true;
    }

    //===========Choices Manager=======================
    private void CheckForChoicesDia(DialogueScrObj.DialogueInfo dialogue, DialogueScrObj Dialogue, DialogueInfos Dialogueinfo,
        int DiaNum)
    {
        AnsButHol.gameObject.SetActive(true);
        List<DialogueScrObj> ChoicesDiaDatas = new List<DialogueScrObj>();

        for (int i = 0; i < dialogue.QuestionXRespoDia.Length; i++)
            ChoicesDiaDatas.Add(dialogue.QuestionXRespoDia[i].ResponseDialogue);

        for (int i = 0; i < dialogue.QuestionXRespoDia.Length; i++)
        {
            AnswerButtons[i].gameObject.SetActive(true);

            string ChoiceTextKey = dialogue.QuestionXRespoDia[i].ResponseDialogue.DialogueTextKey + ".choice" + i;
            var ChoiceText = TextsMan.GetTranslation(ChoiceTextKey, Dialogue.TextsHolder);

            AnswerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = ChoiceText.ToString();

            if (dialogue.QuestionXRespoDia[i].QuestionType == DialogueScrObj.QuestionImportance.ImporQuestion)
                AnswerButtons[i].GetComponent<Image>().color = ImpQuestCol.Evaluate(1);
            else if (dialogue.QuestionXRespoDia[i].QuestionType == DialogueScrObj.QuestionImportance.NorQuestion)
                AnswerButtons[i].GetComponent<Image>().color = NorQuestCol.Evaluate(1);
            else AnswerButtons[i].GetComponent<Image>().color = QuitChoiceCol.Evaluate(1);

            SetButtFonct(i, dialogue, Dialogueinfo, ChoiceText, ChoicesDiaDatas, DiaNum);
        }
        for(int Num = dialogue.QuestionXRespoDia.Length; Num < AnswerButtons.Length; Num++)
        {
            AnswerButtons[Num].gameObject.SetActive(false);
        }
        SetChoices = true;
    }

    private void SetButtFonct(int i, DialogueScrObj.DialogueInfo dialogue, DialogueInfos Dialogueinfo,
        string ChoiceText, List<DialogueScrObj> ChoicesDia, int DiaNum)
    {
        AnswerButtons[i].onClick.AddListener(() => SetChoiceOnGoingDia(dialogue.QuestionXRespoDia[i].ResponseDialogue,
            Dialogueinfo, DiaNum, ChoiceText));

      //  if (dialogue.QuestionXRespoDia[i].QuewsXAnswtype == DialogueScrObj.QuesXAnsweType.OnGoingQuestionDialogue)
        //{
          //  AnswerButtons[i].onClick.AddListener(() => SetChoiceOnGoingDia(dialogue.QuestionXRespoDia[i].ResponseDialogue,
            //    Dialogueinfo, NpcDiaData, DiaNum, ChoiceText, ChoicesDia));
        //}
        //if (dialogue.QuestionXRespoDia[i].QuewsXAnswtype == DialogueScrObj.QuesXAnsweType.RepeatedQuestionDialogue)
       // {
           // AnswerButtons[i].onClick.AddListener(() => SetChoiceRepDia(ChoicesDia, dialogue.QuestionXRespoDia[i].ResponseDialogue,
              //  dialogue, Dialogueinfo, NpcDiaData, DiaNum, ChoiceText));
        //}
    }

    private void SetChoiceOnGoingDia(DialogueScrObj Dia, DialogueInfos Dialogueinfo, int DiaNum, 
        string ChoiceText)
    {
        MissPnl.SetActive(false);

        AnsButHol.gameObject.SetActive(false);
        DialogueNPCData DiaData = new DialogueNPCData();
        for (int i = 0; i < Dialogueinfo.CharaInfo.Count; i++)
        {
            foreach (NPCContr Data in InGameNPCS)
                if (Data.GetObjData() == Dialogueinfo.CharaInfo[i])
                    DiaData.InGameNPCS.Add(Data);
        }
        if(Dia.DiaChoiceType == DialogueScrObj.QuesXAnsweType.RepeatedQuestionDialogue)
            CloseDiaHist(Dia);

        AddDiaHist(Dia, DiaNum, ChoiceText, "", "", true);
        StartingDia(Dia, Dialogueinfo, DiaData);
    }

    private void SetChoiceRepDia(List<DialogueScrObj> ChoiceDiaData, DialogueScrObj Dia, DialogueScrObj.DialogueInfo RepeatedDia, DialogueInfos Dialogueinfo, 
        DialogueNPCData NpcDiaData, int DiaNum, string ChoiceText)
    {
        DialogueScrObj Dialo = Dia;
        Dialo.Dialogues = new DialogueScrObj.DialogueInfo[Dia.Dialogues.Length + 1];
        for(int i = 0; i < Dialo.Dialogues.Length - 1; i++)
        {
            Dialo.Dialogues[i] = Dia.Dialogues[i];
        }
        Dialo.Dialogues[Dialo.Dialogues.Length - 1] = RepeatedDia;

        MissPnl.SetActive(false);
        AnsButHol.gameObject.SetActive(false);
        DialogueNPCData DiaData = new DialogueNPCData();

        for (int i = 0; i < Dialogueinfo.CharaInfo.Count; i++)
        {
            foreach (NPCContr Data in InGameNPCS)
                if (Data.GetObjData() == Dialogueinfo.CharaInfo[i])
                    DiaData.InGameNPCS.Add(Data);
        }

        if (Dia.DiaChoiceType == DialogueScrObj.QuesXAnsweType.RepeatedQuestionDialogue)
            CloseDiaHist(Dia);
        AddDiaHist(Dia, DiaNum, ChoiceText, "", "", true);
        StartingDia(Dialo, Dialogueinfo, DiaData);
    }

    private void ResetLine(DialogueScrObj.DialogueInfo dialogue, DialogueNPCData NPCDiaData, TextMeshProUGUI DiaText)
    {
        if (DiaText != null)
            DiaText.text = "";

        if (dialogue.DiaSys == DialogueScrObj.DialogueSys.MainDia)
        {
            TapForNextDia.SetActive(false);
            for (int i = 0; i < AnswerButtons.Length; i++)
            {
                AnswerButtons[i].onClick.RemoveAllListeners();
            }

            InGameObjPnl.SetActive(false);
        }

        if (dialogue.DiaSys == DialogueScrObj.DialogueSys.Speech)
        {
            SetChoices = false;
            //ContinueDia = false;

            InGameObjPnl.SetActive(false);
        }
       

        PnlButt.onClick.RemoveAllListeners();
        NPCDiaData.ContinueDia = false;
    }
}
