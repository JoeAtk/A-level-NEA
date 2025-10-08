using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationScript : MonoBehaviour
{
    private Animator knightAnimator;
    public bool sprinting;
    public bool walking;
    public string currently;
    public Combat attackedCheck;
    void Start()
    {
        knightAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        InputCheck();
        if (knightAnimator != null)
        {

            if ((Input.GetMouseButtonDown(0)) && (!attackedCheck.attacked))
            {
                knightAnimator.SetTrigger("TriggerAttack");
                currently = "Attack";
            }
            else if (walking && sprinting)
            {
                if (currently != "Charge")
                {
                    knightAnimator.SetTrigger("TriggerCharge");
                    currently = "Charge";
                }
            }
            else if (walking && !sprinting)
            {
                if (currently != "Walk")
                { 
                     knightAnimator.SetTrigger("TriggerWalk");
                     currently = "Walk";
                }
            }
            else
            {
                if (currently != "Idle")
                {

                    knightAnimator.SetTrigger("TriggerIdle");
                    currently = "Idle";
                }
            }
        }
       

    }
    private void InputCheck()
    {
        if (Input.GetKeyDown("left shift"))
        {
            sprinting= true;
        }
        if (Input.GetKeyUp("left shift"))
        {
            sprinting = false;
        }

        if (Input.GetKeyDown("w") || Input.GetKeyDown("a") || Input.GetKeyDown("s") || Input.GetKeyDown("d"))
        {
            walking = true;
        }
        if (!Input.GetKey("w") && !Input.GetKey("a") && !Input.GetKey("s") && !Input.GetKey("d"))
        {
            walking = false;
        }
    }
}
