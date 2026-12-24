using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ItemRange : MonoBehaviour
{
    MeshCollider meshCollider;
    private void Awake()
    {
        if(TryGetComponent<MeshCollider>(out meshCollider))
        {
            Destroy(meshCollider);
            meshCollider = transform.AddComponent<MeshCollider>();
            meshCollider.convex = true;
            meshCollider.isTrigger = true;
        }
    }
}
