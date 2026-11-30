using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Assets.SimpleLocalization.Scripts;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using static TranslatorText;

public class TextTranslatorManager : MonoBehaviour
{ 
    [SerializeField] private TextAsset GlobalTextAss, TestAsset;
     [SerializeField] TMP_FontAsset TextsFont;

    [Header("For Main Menu Scn")]
    [SerializeField] private Button OpenLangPnlButt, CloseLangPnlButt;
    [SerializeField] private GameObject LangPnl;
    [SerializeField] private ButtData[] LanguagesButts;
    [SerializeField] TextMeshProUGUI SelLanText;
    private string Language;

    [System.Serializable]
    public class ButtData
    {
        public Button Butt;
        public LanguageType Language;
    }

   public static TextTranslatorManager instance;

    private void Awake()
    {
        instance = this;
        SetTextAssets(GlobalTextAss);
        if(TestAsset != null) SetTextAssets(TestAsset);
    }

    public TMP_FontAsset GetTextFont()
    {
        return TextsFont;
    }

    private void Start()
    {
        if(SelLanText != null) SelLanText.text = PlayerPrefs.GetString("Language", "English");

        if(LanguagesButts.Length > 0)
        {
            for (int i = 0; i < LanguagesButts.Length; i++)
            {
               SetButtFonct(LanguagesButts[i].Butt, i);
            }
        }

        if (OpenLangPnlButt != null)
            OpenLangPnlButt.onClick.AddListener(() => LangPnl.SetActive(true));
        if (CloseLangPnlButt != null)
            CloseLangPnlButt.onClick.AddListener(() => LangPnl.SetActive(false));
        
        if(LangPnl != null) LangPnl.SetActive(false);
    }

    public void SetButtFonct(Button Butt, int LanNum)
    {
          Butt.onClick.RemoveAllListeners();
          Butt.onClick.AddListener(() => ChangeLanguage(LanguagesButts[LanNum].Language));
          Butt.GetComponentInChildren<TextMeshProUGUI>().text = LanguagesButts[LanNum].Language.ToString();
    }


    private void SetButtLanguagesSys(Button Butt, string Lan)
    {
        Language = PlayerPrefs.GetString("Language");
        Language = Lan;

        PlayerPrefs.SetString("Language", Language);
        SelLanText.text = Lan;
        LangPnl.SetActive(false);
        LocalizationManager.AutoLanguage();
    }


    public void SetTextTranslator(TextMeshProUGUI Text, string TextKey)
    {
        //LocalizationManager.Read();

        //Text.text = LocalizationManager.Localize(TextKey);
    }






    // Solution For Not Inter Transltion

    [Header("Off Ligne Text Translation")]
    [SerializeField] private TextAsset fullTranslation;                          // Make This Serializable
    private LanguageType curSelectedLanguage = LanguageType.English;
    private const string LANGUAGE_KEY = "CurLanguageKey";



    public List<TextAsset> TextAssets = new List<TextAsset>();
    List<TransTexts> Texts = new List<TransTexts>();

    public enum LanguageType
    {
        English = 01,
        French = 02,
        Spanich = 03,
        Italian = 04,
        Portuguesse = 05,
        Russian = 06,
        Turkish = 07,
        Arabic = 08,
        Japanesse = 09,
        Chinesse = 010,
        Korean = 011
    }

    public Dictionary<string, string> GetTextList(TextAsset Asset)
    {
        Dictionary<string, string> TextList = new Dictionary<string, string>();

        for(int i = 0; i < Texts.Count; i++)
        {
            if (Texts[i].Asset == Asset)
            {
                TextList = Texts[i].InGametranslations;
                break;
            }
        }
        return TextList;
    }

    public void SetTextAssets(TextAsset Asset)
    {
        bool CantAdd = false;
        if(Texts.Count > 0)
        {
            for(int i = 0; i < Texts.Count; i++)
            {
                if (Texts[i].Asset == Asset)
                {
                    CantAdd = true;
                    break;
                }
            }
        }
        if (!CantAdd)
        {
            var document = Asset.text.Split('\t', '\n');
            var rowSize = Asset.text.Split('\n')[0].Split('\t').Length;
            var ColumSize = document.Length / rowSize;

            Dictionary<string, string> InGameTran = new Dictionary<string, string>();

            for (int i = 1; i < rowSize; i++)
            {
                for (int j = 0; j < ColumSize; j++)
                {
                    var content = document[i + rowSize * j];
                    var stringID = document[j * rowSize] + 0 + i;     // 0 To Fix Duplicating Keys Bug
                    Debug.Log(stringID);
                    InGameTran.Add(stringID, content);
                }
            }
            TransTexts NewText = new TransTexts();
            NewText.InGametranslations = InGameTran;
            NewText.Asset = Asset;
            Texts.Add(NewText);
        }
    }

    public TextAsset MainTextAss()
    {
        return GlobalTextAss;
    }

    public string GetTranslation(string stringID, TextAsset TextHolder)
    {
        if (stringID == "")
            return "";

        List<string> Texts = new List<string>();
       Dictionary<string, string> translations = new Dictionary<string, string>();          // Make This Public
        translations = GetTextList(TextHolder);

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
                var fullString = Texts[i] + 0 + (int)curSelectedLanguage;
                if (translations.ContainsKey(fullString))
                {
                    string TextTo = translations[fullString];
                    TextToTran += TextTo;

                    if (i < Texts.Count - 1)   // To Add Space Between Phrases{
                        TextToTran += " ";
                }
                else
                    TextToTran += Texts[i];

            }
            return TextToTran;
        }
        else
        {
            var fullStringID = stringID + 0 + (int)curSelectedLanguage;
            if (translations.ContainsKey(fullStringID))
            {
                return translations[fullStringID];
            }
            else
                return stringID;
        }
    }

    private void ReloadLan(bool needsReload = false)
    {
        if (PlayerPrefs.HasKey(LANGUAGE_KEY))
        {
            curSelectedLanguage = (LanguageType)PlayerPrefs.GetInt(LANGUAGE_KEY);
        }
        else
        {
            curSelectedLanguage = LanguageType.English;
        }

         LevelCounter.instance.BlinkPanelEff();
        if (needsReload)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void ChangeLanguage(LanguageType Lan)
    {
        SelectTextLanguage(Lan, true);
    }

    private void SelectTextLanguage(LanguageType Language, bool Reload = false)
    {
        curSelectedLanguage = Language;
        PlayerPrefs.SetString("Language", Language.ToString() );
        PlayerPrefs.SetInt(LANGUAGE_KEY, (int)Language);
        TranslatorText[] Texts = FindObjectsOfType<TranslatorText>(true);
        if (Texts.Length < 0)
        {
            for (int i = 0; i < Texts.Length; i++)
            {
                Texts[i].SelectTextLanguage(Language);
            }
        }

        ReloadLan(Reload);
    }

}
