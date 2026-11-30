using UnityEngine;

[CreateAssetMenu(fileName = "DialogueScrObj", menuName = "DialogueScrObj")]
public class DialogueScrObj : ScriptableObject
{
    [Header("Text Settings")]
    public string DialogueTextKey;
    public TextAsset TextsHolder;
    public ShowPlayerType showPlayertype;

    public bool IsStopGame;

    public bool IsClickForNextDia;

    public bool IsMovCamDia;

    public bool CantMovDia;

    public bool IsMainDiaType;

    public bool ShowDiaHist;

    public QuesXAnsweType DiaChoiceType;
    [Header("For Rep Dia Type")]


    // if The Choice Is a Choice Dia, The Event Will be Invoke only if The Choice Is Not Leave Choice
    [Space]
    public QuestionImportance ChoiceType;

    [Space]
    public DialogueInfo[] Dialogues;

    [Space]
    public bool IsFinDiaSpeech;
    public DialoguesManager.DialogueInfos FinDiaSpeech;

    public enum CharacterType
    {
        MC,
        SecondChara
    }

    public enum ShowPlayerType
    {
        ShowPlayer, ShowMC, NotShowingPlayer
    }

    [System.Serializable]
    public class DialogueInfo
    {
        public DialogueType dialogueType;
        public CharacterType characterType;
        public DialogueSys DiaSys;
        public bool ShowNpcData;

        [Header("Only Sec Chara Type")]
        public ObjsDataScrObj CharaData;

        [Header("For Talking NPC FaceData")]
        public CharacterType LookAtNPCType;
        [Header("Only For SecNPCType")]
        public ObjsDataScrObj LookAtNPCData;
        public float CamVal;

        [Space]
        public bool IsAnimDailogue;
        public string AnimTriggerName;

        [Space]
        public bool IsAddInputEff;

        [Space]
        public bool IsSFXDia;
        public LvlAudioManagement.MultSFXClass DiaSFX;

        [Space]
        public bool IsItemObj;
        public Sprite ItemImg;

        [Space]
        [Header("Only For Choice Question Section")]
        public bool IsMissChoice;
        public QuestDataScrObj MissData;
        public QuestionXMCDialogue[] QuestionXRespoDia;
    }


    [System.Serializable]
    public class QuestionXMCDialogue
    {
        public QuestionImportance QuestionType;

        public DialogueScrObj ResponseDialogue;
    }
    public enum QuesXAnsweType
    {
        OnGoingQuestionDialogue,
        RepeatedQuestionDialogue,
    }

    public enum QuestionImportance
    {
        ImporQuestion,
        NorQuestion,
        LeaveXRefChoice
    }

    public enum DialogueType
    {
        NormalDialogue,
        ChoicesDialogue
    }

    public enum DialogueSys
    {
        MainDia,
        Speech,
        BulleDia
    }

}
