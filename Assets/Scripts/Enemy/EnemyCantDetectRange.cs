using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCantDetectRange : MonoBehaviour
{
    public EnemyBase enemyScript;
    private void Awake()
    {
        if (enemyScript == null)
            enemyScript = GetComponentInParent<EnemyBase>();
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == TagName.Player.ToString())
            enemyScript.isDetectPlayer = false;
    }
}
