using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "CharactersData", fileName = "CharactersData")]
public class CharactersDataHolder : ScriptableObject
{
    public PlayerData[] CharactersData;
}
