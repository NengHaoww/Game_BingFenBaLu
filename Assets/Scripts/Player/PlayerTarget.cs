using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTarget : MonoBehaviour
{
    public Transform playerTransform;
    public CharacterName.PlayerEnum character = CharacterName.PlayerEnum.Human;
    private void Awake()
    {
        if (playerTransform == null)
        {
            playerTransform = GameObject.Find(character.ToString()).GetComponent<Transform>();
        }
    }
    void Update()
    {
        transform.position = playerTransform.position;
        transform.Translate(Vector3.up * 1.314f, Space.World);
    }
}
