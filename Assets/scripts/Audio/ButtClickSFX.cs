using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


[RequireComponent(typeof(Button))]
public class ButtClickSFX : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] InGameItemsDataMan.InGameSFXType clickType;
    [SerializeField] Button Butt;
    AudioClip Clip;

    private void Start()
    {
        Clip = LvlAudioManagement.instance.SetClickSFX(clickType, Butt);
    }


    public void OnPointerClick(PointerEventData eventData)
    {
       LvlAudioManagement.instance.ButtonXCamSFX(Clip);
    }
}
