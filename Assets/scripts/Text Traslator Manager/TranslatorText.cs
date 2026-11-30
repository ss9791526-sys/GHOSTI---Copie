using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using static TextTranslatorManager;
using ArabicSupport;

public class TranslatorText : MonoBehaviour
{
    public bool ShowDataInStart;
    public TextMeshProUGUI Text;

    private TextTranslatorManager.LanguageType curSelectedLanguage = TextTranslatorManager.LanguageType.English;
    public const string LANGUAGE_KEY = "CurLanguageKey";

    public Dictionary<string, string> translations = new Dictionary<string, string>();          // Make This Public

    public List<string> Names;

    [System.Serializable]
    public class TransTexts
    {
        public TextAsset Asset;
        public Dictionary<string, string> InGametranslations = new Dictionary<string, string>();
    }

    TextTranslatorManager TextManager;
    private void Awake()
    {
        TextManager = FindObjectOfType<TextTranslatorManager>();
    }

    private void Start()
    {
        ReloadLan();
        Text.font = TextManager.GetTextFont();
        if (ShowDataInStart)
            ReadTextFile(null, Text.text);
    }

    private string GetStringID()
    {
        if(Text != null)
        {
            return Text.text;
        }

        Debug.LogError($"Get stringID failed on the: ");
        return "error";
    }

    public void ReadTextFile(TextAsset TextMan, string TextKey, UnityEvent EventIfTextIsNotNull = null)
    {
       if(TextManager == null) TextManager = FindObjectOfType<TextTranslatorManager>();
        if (TextMan == null) TextMan = TextManager.MainTextAss();

        translations = TextManager.GetTextList(TextMan);

        ReplaceText(TextKey, EventIfTextIsNotNull);
    }

    private void ReplaceText(string TextKey, UnityEvent Event = null)
    {
        var text = GetTranslation(TextKey, Event);

        if (Text != null)
            Text.text = text;

        if (curSelectedLanguage == LanguageType.Arabic)
        {
            Text.text = ArabicFixer.Fix(Text.text);
        }
    }

    private string GetTranslation(string stringID, UnityEvent Event)
    {
        // For Text Translation Between <>

        if (stringID == "")
            return "";

        List<string> Texts = new List<string>();

        for (int i = 0; i < stringID.Length; i++)
        {
            string Text = stringID[i].ToString();

            if (Text == "<")
            {
                string NewText = "";
                for (int Num = i + 1; Num < stringID.Length; Num++)
                {
                    if (stringID[Num].ToString() == ">")
                    {
                        Texts.Add(NewText);
                        break;
                    }
                    NewText += stringID[Num];
                }
            }
        }

        if (Texts.Count > 0)
        {
            string TextToTran = "";
            for (int i = 0; i < Texts.Count; i++)
            {
                var fullString = Texts[i] + 0 +(int)curSelectedLanguage;
                if (translations.ContainsKey(fullString))
                {
                    string TextTo = translations[fullString];
                    TextToTran += TextTo;

                    if (Event != null)
                        Event.Invoke();

                    if (i < Texts.Count - 1)   // To Add Space Between Phrases{
                        TextToTran += " ";
                }
                else
                    TextToTran += Texts[i];
                //Make Texts[i To ""

            }
            return TextToTran;
            //Make TextToTran To ""
        }
        else
        {
            var fullStringID = stringID + 0 +(int)curSelectedLanguage;
            if (translations.ContainsKey(fullStringID))
            {
                if (Event != null)
                    Event.Invoke();
                return translations[fullStringID];
            }
            else
                return fullStringID;
            //Make fullStringID To ""
        }
    }


    private void ReloadLan()
    {
        if (PlayerPrefs.HasKey(LANGUAGE_KEY))
        {
            curSelectedLanguage = (LanguageType)PlayerPrefs.GetInt(LANGUAGE_KEY);
        }
        else
        {
            curSelectedLanguage = LanguageType.English;
        }
    }

    public void SelectTextLanguage(LanguageType Language)  // Called From the Text Manager If The Language Has been Changed
    {
        curSelectedLanguage = Language;
        PlayerPrefs.SetInt(LANGUAGE_KEY, (int)Language);
        ReloadLan();
    }

}
