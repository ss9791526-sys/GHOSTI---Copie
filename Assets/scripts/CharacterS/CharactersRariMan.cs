using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "CharactersRariMan", fileName = "CharactersRariMan")]
public class CharactersRariMan : ScriptableObject
{
    public RariDetails[] RarityData;

    [System.Serializable]
    public class RariDetails
    {
        public LevelCounter.RariItem CharaType;

        public Sprite AvatarBackImg, BackGroundImg, PriceIconImg;
        public string RarityName;

        public Color MainRariCol, SecRariCol;
    }
}
