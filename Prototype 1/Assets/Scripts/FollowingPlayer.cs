using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FollowingPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject player;
    private Vector3 offset = new Vector3(0, 5, -7);


    void LateUpdate()
    {
        transform.position = player.transform.position + offset;
    }
}
