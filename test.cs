using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test : MonoBehaviour
{
    Rigidbody rb;
    public Vector3 sqhereWalkto;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {

        rb.AddForce(sqhereWalkto, ForceMode.Force);
    }
}
