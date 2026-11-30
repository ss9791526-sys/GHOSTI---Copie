using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    public enum ShieldType
    {
        NormalShield,
        DamCoverShield
    }

    [SerializeField] ShieldType Shieldtype;
    [SerializeField] private ShieldMatInfo[] Shields;
    private float[] ShieldTimes;

    [System.Serializable]
    public class ShieldMatInfo
    {
        public GameObject ShieldObj;
        public Material ShieldMat;
        public float DissTime;
        public float DissTimeMul;
        public bool IsDiss;
    }

    private int ShieldHp;

    [Header("Dam Cov Shield Section")]
    [Range(0f, 1f)]
    [SerializeField] private float DamCovVal;
    [SerializeField] private float ShieldDur;


    private bool DestroyObj;

  private void Start()
    {
     
    }

    private void Update()
    {
        MatEff();
        if (Shieldtype == ShieldType.DamCoverShield)
        {
            ShieldDur -= Time.deltaTime;
        }
        if(ShieldDur <= 0)
        {
            DestroyObj = true;
        }
    }

    private void ShieldEff()
    {
        ShieldTimes = new float[Shields.Length];

        for(int i = 0; i < Shields.Length; i++)
        {
            Shields[i].ShieldObj.GetComponent<SpriteRenderer>().material = Shields[i].ShieldMat;
            ShieldTimes[i] = Shields[i].DissTime;
            Shields[i].IsDiss = true;
        }
    }

    private void MatEff()
    {
        for (int i = 0; i <= Shields.Length; i++)
        {
            if (Shields[i].IsDiss)
            {
                Shields[i].ShieldObj.GetComponent<SpriteRenderer>().material = Shields[i].ShieldMat;
                ShieldTimes[i] -= Shields[i].DissTimeMul;
                Shields[i].ShieldMat.SetFloat("_Alpha", ShieldTimes[i]);

                if (ShieldTimes[i] <= 0)
                {
                    ShieldTimes[i] = Shields[i].DissTime;
                    Shields[i].ShieldMat.SetFloat("_Alpha", ShieldTimes[i]);
                    Shields[i].IsDiss = false;
                }
            }

            if (DestroyObj)
            {
                Shields[i].IsDiss = false;
                Shields[i].ShieldObj.GetComponent<SpriteRenderer>().material = Shields[i].ShieldMat;
                ShieldTimes[i] -= Shields[i].DissTimeMul;
                Shields[i].ShieldMat.SetFloat("_Alpha", ShieldTimes[i]);

                if (ShieldTimes[i] <= 0)
                {
                    ShieldTimes[i] = Shields[i].DissTime;
                    Shields[i].ShieldMat.SetFloat("_Alpha", ShieldTimes[i]);
                    if (i == Shields.Length)
                        Destroy(gameObject);
                    
                }
            }
        }
    }

    public void ShieldDam(int Dam, Health PlaHp)
    {
        if(Shieldtype == ShieldType.NormalShield)
        {
            ShieldHp -= Dam;
            if (ShieldHp <= 0)
            {
                ShieldHp = 0;
                DestroyObj = true;
            }
        }
        else if (Shieldtype == ShieldType.DamCoverShield)
        {
            int Damage = (int)Mathf.Ceil(Dam / DamCovVal);
        }
        ShieldEff();
    }
}
