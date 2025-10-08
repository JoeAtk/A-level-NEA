using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewMana : MonoBehaviour
{
    private RaycastHit Treehit;
    public LayerMask whatIsSurroundings;
    bool frozen;
    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKeyDown("t"))
        {
            ToggleTimeFreeze();
        }
        if (Input.GetKeyDown("m"))
        {
            if (Physics.Raycast(transform.position, transform.forward, out Treehit, 5f, whatIsSurroundings))
            {
                Destroy(Treehit.transform.gameObject);
                PlayerInfo.mana += 30f;
            } 
        }
    }

    void ToggleTimeFreeze()
    {
        if (!frozen)
        {
            Time.timeScale = 0f;
            frozen = true;
        }
        else
        {
            Time.timeScale = 1f;
            frozen = false;
        }
    }
}
