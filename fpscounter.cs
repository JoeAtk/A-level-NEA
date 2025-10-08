using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class fpscounter : MonoBehaviour
{
    public float fps;
    void Start()
    {
        
    }

    void Update()
    {
       fps = (1/Time.deltaTime);
    }
}
