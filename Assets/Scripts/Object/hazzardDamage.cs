using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hazzardDamage : MonoBehaviour
{
    public float damage = 7f;
    public float value = 5;
    public float a = 2f;
    public float t = 0.2f;
    public float CDt = 1;
    private void OnTriggerStay(Collider other)
    {
        if (other.tag == TagName.Enemy.ToString() ||
            other.tag == TagName.Player.ToString())
        {
            other.GetComponent<IDamage>().Damage(damage);
            other.GetComponent<IDamage>().StepBack(-other.GetComponent<Animator>().velocity.normalized, 5, 2f, 0.2f, CDt);
        }
    }
}
