using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    Rigidbody rb;
    public float Speed = 5f;
    public float minDistance = 2f;
    public NavMeshAgent Enemy;
    public Transform Player;
    public Transform Camera;
    public LayerMask whatIsGround, whatIsPlayer;
    public Vector3 walkpoint;
    public float attackRange;
    public float sightRange;
    public bool canSeePlayer;
    public bool canAttack;
    public float walkPointRange;
    public float walkpointsearchnum;
    public bool walkPointSet;
    public bool alreadyAttacked;
    public float attackspeed;
    public Transform hpbar;
    public Vector3 barOffset;
    public Combat playerAttack;
    public float health = 100f;
    public Vector3 direction;
    public float moveSpeed = 5f;
    NavMeshAgent navMeshAgent;
    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }
    void Update()
    {
        healthBar();
        SeePlayerCheck();
        if (canSeePlayer & !canAttack)
        {
            FollowPlayer();
        }
        else if (canAttack)
        {
            Attack();
        }
        else if (!canAttack & !canSeePlayer)
        {
            Patrol();
        }
        TakeDamage();
        HpBarChange();
        SpeedControl();
    }

    private void HpBarChange()
    {
        hpbar.localScale = new Vector3(0.3f,((0.65f/100f)*health) ,0.25f);
    }

    private void TakeDamage()
    {
        if (playerAttack.attackHits)
        {
            playerAttack.attackHits = false;
            health -= playerAttack.weaponDamage;
        }
    }
    private void SeePlayerCheck()
    {
        canSeePlayer = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        canAttack = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);
    }
    private void healthBar()
    {
        hpbar.position = transform.position + barOffset;

        hpbar.rotation = Quaternion.Euler(0f, 180f + Camera.rotation.eulerAngles.y, 90f); 
    }
    private void Patrol()
    {
        if (!walkPointSet)
        {
            SearchWalkPoint();
        }
        navMeshAgent.destination = walkpoint;
        if (Vector3.Distance(transform.position, walkpoint) < 1) { walkPointSet = false; }
    }
    private void Attack()
    {
        transform.position = transform.position;
        transform.LookAt(Player);
        if (!alreadyAttacked)
        {
            alreadyAttacked= true;
            Invoke("ResetAttack", 10 / attackspeed);
        }


    }
    private void ResetAttack() 
    {
        alreadyAttacked= false;
    }
    private void FollowPlayer()
    {
        transform.LookAt(Player);
        if (Vector3.Distance(transform.position, Player.position) > minDistance)
        {
            navMeshAgent.destination = Player.position;
        }
        else
        {
            rb.velocity = new Vector3(0f,0f,0f);
        }
    }
    private void SearchWalkPoint()
    {
        walkpointsearchnum += 1;
        if (walkpointsearchnum > 5000)
        {

        }
        else
        {
            walkpoint = new Vector3(transform.position.x + (Random.Range(-walkPointRange, walkPointRange)),100f, transform.position.z + Random.Range(-walkPointRange, walkPointRange));
            //direction = new Vector3(walkpoint.x - transform.position.x, 0f, walkpoint.z - transform.position.z);
            for (float d = 0f;d < 200f; d++)
            {
                if (Physics.Raycast(walkpoint, Vector3.down, d, whatIsGround))
                {
                    walkPointSet = true;
                    walkpoint = new Vector3(walkpoint.x, 101.5f - d, walkpoint.z);
                    d = 201;
                }
            }
            
            if (!walkPointSet)
            {
                SearchWalkPoint();
            }
        }
    }

    private void SpeedControl()
    {
        
        Vector3 currspeed = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        if (currspeed.magnitude > 7f)
        {
            Vector3 limitedspeed = currspeed.normalized * 7f;
            rb.velocity = new Vector3(limitedspeed.x, rb.velocity.y, limitedspeed.z);
        }

    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Camera = GameObject.Find("Camera2").transform;
        Player = GameObject.Find("Player").transform;
        whatIsPlayer = LayerMask.GetMask("whatIsPlayer");
        whatIsGround = LayerMask.GetMask("whatisGround");
        sightRange = 35f;
        walkPointRange = 50f;
        attackRange = 1.75f;
        attackspeed = 5f;
        
    }

}
