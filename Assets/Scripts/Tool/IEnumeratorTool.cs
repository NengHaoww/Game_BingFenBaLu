using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class YieldTool
{
    public static IEnumerator WaitForSeconds(float totalTime)
    {
        float time = 0;
        while (time < totalTime)
        {
            time += Time.deltaTime;
            yield return null;
        }
    }
}

class YieldToolExample : MonoBehaviour
{
    IEnumerator test(float setTime)
    {
        yield return YieldTool.WaitForSeconds(setTime);
    }
}
