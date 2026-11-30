using UnityEngine;

[CreateAssetMenu(menuName = "ActLvlsHolderScrObj", fileName = "ActLvlsHolderScrObj")]
public class ActLvlsHolderScrObj : ScriptableObject
{
    public LevelData[] NormalLvls;
    public LevelData[] AbyssLvls;
    public LevelData[] OtherLvlTypeData;

    [Space]
    public string ActName;
    public int ActNum;
    public Sprite ActImg, ActBackGImg;
}
