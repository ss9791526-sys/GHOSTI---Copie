using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "EnemyData", fileName = "EnemyData")]
public class EnemyData : ScriptableObject
{
    public ObjsDataScrObj ObjData;

    public EnemyHealthDetails EnemyHpDet;

    [Space]
    public EnemyDetectionDetails EnemyDetectionDet;

    [Space]
    public EnemyFollowDetails EnemyFollowDet;

    [Space]
    public EnemyAttackDetails EnemyAttackDet;


    [System.Serializable]
    public class EnemyHealthDetails
    {
        public bool IsEffectByKnock;
        public bool IsCanMovToPosEff;

        public bool IsStopAttackWhenIsDamaging;
        [Range(0, 1)]
        public float StopAttRate;

        public int EnemyBaseLvl;

        public int BaseHpVal;
        public int HpAddVal;

        public float DeadTime;

        public Material DissolveXStartMAT, DamMat;

        public KillEnemyItems[] KillItems;

        [Space]
        public DialoguesManager.DialogueInfos HurtDia;

        public DialoguesManager.DialogueInfos DeadDia;
    }

    [System.Serializable]
    public class KillEnemyItems
    {
        public int BaseItemVal;
        public int AddVal;
        public LevelCounter.RewData Item;
    }


    [System.Serializable]
    public class EnemyDetectionDetails
    {
        [Range (0f, 50f)]
        public float DetectionTime;
        public AudioClip DetectionSFX;
    }

    [System.Serializable]
    public class EnemyFollowDetails
    {
        public float PatrolSpeed;
        public float FollowSpeed;
        public AudioClip FollowSFX, PatrolSFX;
    }


    [System.Serializable]
    public class EnemyAttackDetails
    {
        public int BaseAttVal;
        public int AttAddVal;

        public DialoguesManager.DialogueInfos AttackDia, HitDialogues;
    }


    [System.Serializable]
    public class KnockingDet
    {
        public bool IsKnockAtt;
        public Vector2 KnockForces;
        public float KnockDur;
        public bool KnockRightLeftDir;

        [Header("Knock With Mat Eff Section")]
        public bool IsMatKnock;
        public Material KnockMat;
    }

}
