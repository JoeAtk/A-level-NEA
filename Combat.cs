using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Combat : MonoBehaviour
{
    public bool attacked;
    public float attackRange;
    public string weaponType;
    public float weaponDamage ;
    public float attackSpeed;
    public string weaponName;
    public LayerMask whatIsEnemy;
    public static bool isInCombat;
    public float combatSensitivity = 7f;
    public float combatLockRange = 5f;
    public Transform enemyLocked;
    bool resettingAttack;
    public float inf;
    public bool attackHits;
    public bool lockReady;
    void SetStats()
    {
             attackRange = PlayerInfo.heldWeaponRange;
             weaponType = PlayerInfo.heldWeaponType;
             weaponDamage = PlayerInfo.heldWeaponDmg;
             attackSpeed = PlayerInfo.heldWeaponAtkSpeed;
             weaponName = PlayerInfo.heldWeaponName;
    }

    void Start()
    {
        lockReady = true;
        if (combatLockRange < attackRange)
        {
            combatLockRange = attackRange;

        }
        Invoke("SetStats", 0.5f);
    }

    void Update()
    {
        InCombatCheck();
        CombatLock();
        Attacks();
    }
        private void Attacks()
        {
           if (Input.GetMouseButtonDown(0))
           {
               if (!attacked)
               {
                  attacked = true;
                  Debug.Log("Attack");
                  if (Vector3.Distance(transform.position, enemyLocked.position) < attackRange)
                  {
                      lockReady = true;
                      attackHits = true;
                      Debug.Log("AttackEnemyTrue");
                  }

               }
               if (!resettingAttack)
               {
                Invoke("ResetAttack", 10 / (attackSpeed * Time.deltaTime));
                resettingAttack = true;
               }
               
            }
        }
        private void CombatLock()
        {
            if (isInCombat)
            {
                if (Vector3.Distance(transform.position, enemyLocked.position) < combatLockRange)
                {
                    float ylock = 180 + enemyLocked.rotation.eulerAngles.y;
                    if (ylock > 360f)
                    {
                        ylock -= 360f;
                    }
                    transform.rotation = Quaternion.Euler(0f, ylock, 0f);
               //     PlayerInfo.cursorLock = false;
                }
                else
                {
                    isInCombat = false;
                //    PlayerInfo.cursorLock = true;
                }

            }
        }
        private void InCombatCheck()
        {
            if (attacked && lockReady) //check if left click is pressed
            {
               // for (float atk = -combatSensitivity; atk < (combatSensitivity + 1); atk++)
               // {
                 //   if (Physics.Raycast(transform.position, new Vector3(Mathf.Sin(atk * 0.0872665f), 0f, Mathf.Cos(atk * 0.0872665f)), attackRange, whatIsEnemy))  // Sin/Cos atk x 5 degrees(0.0872665 radians)
                  //  {
                      isInCombat = true; 
                                   //  }
                                           // }
            Invoke("DetachLock", 3);
            }
            
        }

        private void DetachLock()
        {
            lockReady = false;
            isInCombat= false;
            
        }
        private void ResetAttack()
        {
            if (resettingAttack)
            {
                attacked = false;
                resettingAttack = false;
                
            }
        }

        private void intadd()
        {
            inf += 1f;
        }

}