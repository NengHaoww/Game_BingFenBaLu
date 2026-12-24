using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWeapon : MonoBehaviour
{
    public float damageValue = 0;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == TagName.Player.ToString())
            if(other.TryGetComponent<IDamage>(out IDamage iDamage))
            {
                iDamage.Damage(damageValue);
                iDamage.StepBack(transform.forward);
            }
    }
}
