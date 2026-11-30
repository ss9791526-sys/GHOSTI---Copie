using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageTextDestr : MonoBehaviour
{

    public float DestrTime;
    private float DestrTim;
    [SerializeField] private float Text1Time, Text2Time;


    private void Start()
    {
        if (DestrTime == 1)
        {
            DestrTim = Text1Time;
        }
        if (DestrTime == 2)
        {
            DestrTim = Text2Time;
        }
        StartCoroutine(Destroy());
      
    }


    private IEnumerator Destroy()
    {
        yield return new WaitForSeconds(DestrTim);
        Destroy(gameObject);
    }
}
