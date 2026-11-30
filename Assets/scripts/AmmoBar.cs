using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AmmoBar : MonoBehaviour
{

    [SerializeField] private float MaxAmmo, currentAmmo;
    private GameObject player;
    [SerializeField] private Image[] Ammos;
    [SerializeField] private Sprite FullAmmoImg;
    [SerializeField] private Sprite EmptyAmmoImg;
    [SerializeField] private Slider slider;
    
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        slider.maxValue = MaxAmmo;
        //currentAmmo = player.GetComponent<PlayerAttack>().CurrentAmmos;
    }

    void Update()
    {
        slider.value = currentAmmo;
        //currentAmmo = player.GetComponent<PlayerAttack>().CurrentAmmos;

  

        foreach (Image Img in Ammos)
        {
            Img.sprite = EmptyAmmoImg;
        }
        for (int i = 0; i < (int)currentAmmo; i++)
        {
            Ammos[i].gameObject.SetActive(true);
        }
        for (int i = 0; i < (int)currentAmmo; i++)
        {
            Ammos[i].sprite = FullAmmoImg;
        }
    }


    public void AmmoSetting(float MaxAmmos, GameObject Player)
    {
        MaxAmmo = MaxAmmos;
        player = Player;
    }

    public void SetCurrAmmo(float CurrAmmo)
    {
        currentAmmo = CurrAmmo;
    }
}

