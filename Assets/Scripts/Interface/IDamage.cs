using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamage
{
    public void Damage(float value);

    public void StepBack(Vector3 direction, float value = 5, float a = 2f, float t = 0.2f, float CDt = 1);
}
