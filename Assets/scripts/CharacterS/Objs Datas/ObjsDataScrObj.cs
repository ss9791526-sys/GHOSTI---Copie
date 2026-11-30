using UnityEngine;

[CreateAssetMenu(fileName = "ObjsDataScrObj", menuName = "ObjsDataScrObj")]
public class ObjsDataScrObj : ScriptableObject
{
    public string ObjNameKey;
    public GameObject ObjData;

    [Header("For NPC X Enemy Type")]
    public Sprite ObjImg, ObjAvatar;

    [Header("For NPC X Enemy Type")]
    public Sprite[] DemoImgs;

    [Header("private InGame Stats")]
    public int InGameDamVal;
    public int InGameSpeAttDamVal;
    public float  InGameAttAddSpeAttVal, InGameSpeAttAddSpeAttVal;

    [Space]
    public float AddProjSpeed, AddAttSpeed, ReduceAttSpeed, AddProjectCount, AddAttXProjeDur, AddRechargeTime, AddAttXProjRangeEff, AddSpeAttVal;

}

