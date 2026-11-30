using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EffValText : MonoBehaviour
{
    public enum EffTextType
    {
        AddValText,
        RedValText
    }

    [SerializeField] private EffTextType effTextType;
    [SerializeField] private TextMeshProUGUI Text;
    public float destTime;
    private GameObject MainChara;
    private int Value;

    [Header("Multiple Bull Text Only")]
    private int MaxBulNum;
    private int EffVal = 1;

    public void SetTextValHarWay(Color TextCol, int EffValue, GameObject MC, int BullMaxNum, float EffTextScale, bool IsDamXAddType)       // Called To Add Scale For Multiple Bull Dam Sys
    {

        if(MC != null)
        {
            MaxBulNum = BullMaxNum;

            if (MainChara == MC)
            {
                EffVal++;
            }
            else
            {
                MainChara = MC;
                Invoke("DestroyObj", destTime);
            }

            float Scale = (EffVal / MaxBulNum) * EffTextScale;
            gameObject.transform.localScale = new Vector2(Scale, Scale);
            Value = EffVal * EffValue;
            Text.color = TextCol;
        }
        else
        {
            Invoke("DestroyObj", destTime);
            gameObject.transform.localScale = new Vector2(EffTextScale, EffTextScale);
            Text.color = TextCol;
            Value = EffValue;
        }

        if (effTextType == EffTextType.AddValText)
            Text.text = "- " + Value.ToString();
        else
            Text.text = "+ " + Value.ToString();

    }

    public void SetTextVal(Color TextCol, int EffValue, float EffTextScale, bool IsDamXAddType)
    {
        Invoke("DestroyObj", destTime);
        gameObject.transform.localScale = new Vector2(EffTextScale, EffTextScale);
        Text.color = TextCol;
        Value = EffValue;

        if (!IsDamXAddType)
            Text.text = Value.ToString();
        else
            Text.text = "+ " + Value.ToString();
    }

    private void DestroyObj()
    {
        PlayerManager.instance.DisableObject(this.gameObject, false);
    }
}
