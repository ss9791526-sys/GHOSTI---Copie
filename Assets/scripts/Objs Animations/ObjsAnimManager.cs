using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ObjsAnimManager : MonoBehaviour
{
    private LvlAudioManagement AudioMan;

    [SerializeField] private AnimObjsDetails[] AnimDetails;

    [SerializeField] private SetActiveObjs[] SetactiveObjs;

    [SerializeField] LvlAudioManagement.MultSFXClass SFXDetails;

    [SerializeField] private EffAnimObjs[] AnimEffDetails;

    [SerializeField] private ActionsDet[] AnimActions;

    public bool IsStartAnim;


    [System.Serializable]
    public class ActionsDet
    {
        public UnityEvent Actions;
        public float ActionDelay;
    }

    [System.Serializable]
    public class AnimObjsDetails
    {
        public string AnimPartName;
        public GameObject AnimPart;
        public AnimType animType;
        public LeanTweenType AnimationType;
        public Vector3 AnimVal;
        public float AnimDelay;
        public float AnimDuration;
    }

    public enum AnimType
    {
        ScaleAnim,
        MoveLocalAnim,
    }

    [System.Serializable]
    public class SetActiveObjs
    {
        public GameObject ActivePart;
        public SetActiveType SetactiveType;
        public float Delay;
    }

    public enum SetActiveType
    {
        SetActiveTrue,
        SetActiveFalse
    }

    [System.Serializable]
    public class EffAnimObjs
    {
        public GameObject EffObj;
        public ParticleSystem Eff;
        public float EffDelay;
    }

    [ContextMenu("StartAnim")]

    private void Start()
    {
        AudioMan = FindObjectOfType<LvlAudioManagement>();
    }

    private void Update()
    {
        if (IsStartAnim)
        {
            StartAnim();
            IsStartAnim = false;
        }
    }


    public void StartAnim()
    {
        AudioMan = FindObjectOfType<LvlAudioManagement>();

        for (int i = 0; i < AnimDetails.Length; i++)
        {
            SetAnimType(AnimDetails[i]);
        }
        if(SFXDetails.SFXdetails.Length > 0)
            AudioMan.PlayMultSFX(SFXDetails);


        if (AnimActions.Length > 0)
            for (int i = 0; i < AnimActions.Length; i++)
                StartCoroutine(SetActions(AnimActions[i]));

        if (SetactiveObjs.Length > 0)
            for (int i = 0; i < SetactiveObjs.Length; i++)
                StartCoroutine(SetActiveObj(SetactiveObjs[i]));

        if (AnimEffDetails.Length > 0)
            for (int i = 0; i < AnimEffDetails.Length; i++)
                StartCoroutine(SetEffSys(AnimEffDetails[i]));
    }


    private void SetAnimType(AnimObjsDetails AnimDet)
    {
        if(AnimDet.animType == AnimType.MoveLocalAnim)
        {
            if(AnimDet.AnimPart != null) LeanTween.moveLocal(AnimDet.AnimPart, AnimDet.AnimVal, AnimDet.AnimDuration).setDelay(AnimDet.AnimDelay).setEase(AnimDet.AnimationType).setIgnoreTimeScale(true);
        }
        else if (AnimDet.animType == AnimType.ScaleAnim)
        {
            if(AnimDet.AnimPart != null) LeanTween.scale(AnimDet.AnimPart, AnimDet.AnimVal, AnimDet.AnimDuration).setDelay(AnimDet.AnimDelay).setEase(AnimDet.AnimationType).setIgnoreTimeScale(true);
        }
    }

    private IEnumerator SetActions(ActionsDet Action)
    {
        yield return new WaitForSecondsRealtime(Action.ActionDelay);
        Action.Actions.Invoke();
     
    }

    private IEnumerator SetActiveObj(SetActiveObjs ObjData)
    {
        yield return new WaitForSecondsRealtime(ObjData.Delay);
        if (ObjData.SetactiveType == SetActiveType.SetActiveTrue)
            ObjData.ActivePart.SetActive(true);

        if (ObjData.SetactiveType == SetActiveType.SetActiveFalse)
            ObjData.ActivePart.SetActive(false);
    }


    private IEnumerator SetEffSys(EffAnimObjs EffData)
    {
        yield return new WaitForSecondsRealtime(EffData.EffDelay);
        GameObject Eff = Instantiate(EffData.Eff.gameObject, Vector3.zero, Quaternion.identity);
        Eff.transform.parent = EffData.EffObj.transform;
        Eff.transform.localPosition = Vector3.zero;
    }
}
