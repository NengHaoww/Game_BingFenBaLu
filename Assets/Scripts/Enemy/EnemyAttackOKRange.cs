using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackOKRange : MonoBehaviour
{
    public EnemyBase enemyScript;
    private void Awake()
    {
        if (enemyScript == null)
            enemyScript = GetComponentInParent<EnemyBase>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == TagName.Player.ToString())
            enemyScript.isAttackOK = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == TagName.Player.ToString())
            enemyScript.isAttackOK = false;
    }
}
