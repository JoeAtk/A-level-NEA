using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class AnimationState : MonoBehaviour
{
    public GameObject playerObj;
    Rigidbody playerRb;
    public Transform player;
    Animator animator;
    int blendHashX;
    int blendHashZ;
    int turnHash;
    public float velocity;
    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
        blendHashX = Animator.StringToHash("VelocityX");
        blendHashZ = Animator.StringToHash("VelocityZ");
        turnHash = Animator.StringToHash("Turn");
        playerRb = playerObj.GetComponent<Rigidbody>();
    }

    void Update()
    {
        transform.rotation = player.rotation;
        Vector3 vVector = playerRb.velocity;
        transform.position = player.position + Vector3.down;
        animator.SetFloat(blendHashX, vVector.x );
        animator.SetFloat(blendHashZ, vVector.z );
    }
        
    
}
