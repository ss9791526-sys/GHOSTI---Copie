using UnityEngine;

[CreateAssetMenu(menuName = "CharaInGameData", fileName = "CharaInGameata")]
public class CharaInGameData : ScriptableObject
{
    [Header("Health Sec Data")]
    public int BaseHp;
    public int AddHpVal;
    public bool IsTransObjType;

    [Header("Movements Det Section")]
    [Range(0, 10)]
    public float MovVal;

    [Header("Ammo X Recharge Section")]
    public int AmmoNum;
    public float RechargeTime;

    [Header("Attack Data Section")]
    public PlayerData.AttackInfos attackInfodet, SpeAttDet;
}
