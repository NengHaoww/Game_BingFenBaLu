using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyDetectRange : MonoBehaviour
{
    public EnemyBase enemyScript;
    MeshCollider meshCollider;
    private void Awake()
    {
        meshCollider = GetComponent<MeshCollider>();
        if (meshCollider != null)
            Destroy(meshCollider);
        meshCollider = transform.AddComponent<MeshCollider>();
        meshCollider.convex = true;
        meshCollider.isTrigger = true;
        if (enemyScript == null)
            enemyScript = GetComponentInParent<EnemyBase>();
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.tag == TagName.Player.ToString())
        {
            if (enemyScript.targetPlayer == null)
            {
                enemyScript.targetPlayer = other.gameObject;
            }

            enemyScript.isDetectPlayer = true;

            //当前目标不相同
            if (enemyScript.targetPlayer != other.gameObject)
            {
                Debug.Log(other.name);
                //则判断更近目标
                if ((enemyScript.targetPlayer.transform.position - transform.position).magnitude < (other.transform.position - transform.position).magnitude)
                    return;
                enemyScript.targetPlayer = other.gameObject;
            }
        }
    }
}
