using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

using UnityEngine.Animations.Rigging;
using System.IO;
using TMPro;
using Unity.UI;
using UnityEngine.Events;
public class CombatV2 : MonoBehaviour
{
    public float testNumber;
    public int whatIsEnemyWeaponIndex;
    public Transform leftFist, rightFist, paladin, testObj, head, playerCamera, testCube;
    public static bool lockView;
    float iFrameStart;
    public float perfectBlockWindow;
    public float hitIFrameDuration;
    public float healthRegenSpeed;
    float frameOfBlock;
    float blockActiveTime;
    //public Transform paladin;
    public float minTimeForHeavyAttack;
    float timeOfPress;
    public float atkSpeed;
    public Animator playerAnimator;
    bool isInvulnerable;
    float invunTimer;
    int jumpPunchHash;
    int punchHash;
    int combatHash;
    public GameObject targetEnemy;
    public float combatRange;
    public LayerMask whatIsEnemy;
    //  public Transform testObj;
    public float enemySelRad;
    public bool inCombat;
    public float atkRange;
    public static bool pubAtk;
    Rigidbody rb;
    public GameObject knight;
    float delay;
    public float cooldown;
    public float cooldownMultiplier;
    float chainAttackBuffer;
    //  public Transform head;
    public Material paladinMaterial;
    public float voidFormTimer;
    float iniTimer;
    public bool inVoid;
    public RawImage d;
    public RectTransform voidBar;
    float voidBarStartSize;
    public Material defaultMat;
    public Material ghostMat;
    public Material lightBlock;
    public GameObject body, headObj;
    Renderer rend, headRend;
    bool recharge;
    public ParticleSystem voidMist;
    public LayerMask whatIsFist;
    public int mCast;
    public RectTransform aimReticle;
    public ParticleSystem lance;
    //    public Transform playerCamera;
    public LayerMask nonPlayerLayer;
    public LayerMask playerLayer;
    public LayerMask standLayer;
    public float shiftSpeed;
    float rightFistCD;
    float leftFistCD;
    bool movingToEnemy;
    public float turnAmount;
    public Transform testBoxItem;
    bool KeepingOri;
    float oriOffSet = 0f;
    public bool atking = false;
    int weapontype; //type 1 = melee/fist type 2 = projectile/knife throw
    public bool wasInVoid;

    public float counterRange;
    public float minMouseMoveForCLockEnChange;
    float swapEnemCD;
    bool groundCheck;
    bool chainNext;
    Tween moveTween;
    Tween lookTween;
    public LayerMask whatIsStandable;
    public float maxAllowedBlockDuration;
    GameObject combatCollObj;
    public Vector3 startPos;
    public float rotTNum;
    public float moveBuffer;
    bool movingTo;
    string currentAnim;
    float lastOff;
    bool cLockEnabled;
    public bool cLock;
    RaycastHit rHit6;
    bool sprintComb;
    public bool rolling;
    int subHits;
    Color optHardenedVoid;
    Color optInvisVoid;
    bool voidInvisToggle;
    float health;
    public float maxHealth;
    public RectTransform healthBar;
    float iniHealthBarSize;
    public ParticleSystem hitParticle;
    int atkCounter;
    bool atkFinished;
    float frameOfCounter;
    bool allowCounter;
    public float counterWindow;
    public bool counterOnCooldown;
    public float counterActiveTime;
    public float counterCooldownStart;
    public float counterTimeSlowRate;
    public float counterTimeWindow;
    float counterStartsTime;
    bool combo;


    void Start()
    {
        hitParticle.Stop();
        iniHealthBarSize = healthBar.sizeDelta.x;
        optInvisVoid = new Color(200f/255f, 18f/255f, 255f/255f);
        optHardenedVoid = new Color(80f/255f,7f/255f,100f/255f);
        health = maxHealth;
        combatCollObj = GameObject.Find("PlayerCombatCollider");
        lance.Stop();
        voidMist.Stop();
        iniTimer = voidFormTimer;
        rb = GetComponent<Rigidbody>();
        jumpPunchHash = AnimationCont.jumpPunchHash;
        punchHash = AnimationCont.punchHash;
        combatHash = AnimationCont.combatHash;
        mCast = AnimationCont.mCast;
        for (int i = 0; i < 16; i++)
        {
            Vector3 rand = new Vector3(UnityEngine.Random.Range(0, 20), 0, UnityEngine.Random.Range(0, 20));
            // Instantiate(knight, new Vector3(82, 39, 44) + rand, transform.rotation);
        }
        voidBarStartSize = voidBar.sizeDelta.x;
        rend = body.GetComponent<Renderer>();
        headRend = headObj.GetComponent<Renderer>();
        InitializeAttackData();
    }

    void Update()
    {
        //Debug.Log(transform.position - (rightFist.transform.position + 0.5f * (leftFist.transform.position - rightFist.transform.position)));

        groundCheck = Physics.SphereCast(transform.position, 0.34f, Vector3.down, out rHit6, 0.86f, standLayer);
        AttackManager();
        VoidForm();
        enemySpawn();
        WeaponType();
        StopBumpingIntoEnemy();
        CombatLock();
        SetHealthBar();
        Counter();
        if (targetEnemy != null) { testCube.position = new Vector3(targetEnemy.transform.position.x, targetEnemy.GetComponentInChildren<Collider>().bounds.max.y + 1, targetEnemy.transform.position.z); }
    }
    IEnumerator Invulnerable()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(2f);
        isInvulnerable = false; 
    }
    private void HealthManage()
    {
        if (Time.time - iFrameStart > 3f)
        {
            health += healthRegenSpeed * Time.deltaTime;
        }
    }
    private void LateUpdate()
    {
        if (atkFinished) { atking = false; atkFinished = false; }
        sprintComb = !rolling && !atking && Input.GetKey("left shift");
        playerAnimator.SetBool("sprintComb", sprintComb);
    }
    private void SetHealthBar()
    {
        healthBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, iniHealthBarSize*(health / maxHealth));
    }
    private void CombatLock()
    {
        ToggleCombatLock();
        if(targetEnemy!= null && cLockEnabled)
        {
            cLock = true;
        }
        else
        {
            cLock = false;
        }
    }
    private void ToggleCombatLock()
    {
        if (Input.GetKeyDown("c"))
        {
            cLockEnabled = !cLockEnabled;
        }
    }
    public enum AttackType
    {
        LeadJab,
        HookPunch,
        Knee,
        JabCross,
        LightPunchB,
        RightLightPunch,
        LJ2,
        JumpPunch,
        // Add more attack types as needed
    }
    public class AttackData
    {
        public int[] dmg;
        public float animOffset;
        public Vector3[] hitPos;
        public float cooldown;
        public string[] hitForceDir;
        public int[] kbAmount;
    }
    private Dictionary<AttackType, AttackData> attackDataDict = new Dictionary<AttackType, AttackData>();
    private void InitializeAttackData()
    {
        attackDataDict.Add(AttackType.LeadJab, new AttackData { dmg = new int[] { 4 }, animOffset = -55f, hitForceDir = new string[] { "Forward" }, kbAmount = new int[] {1} }); ;
        attackDataDict.Add(AttackType.HookPunch, new AttackData { dmg = new int[] {20 }, animOffset = -55f, hitForceDir = new string[] { "Forward" }, kbAmount = new int[] { 2 } });
        attackDataDict.Add(AttackType.Knee, new AttackData { dmg = new int[] { 15 }, animOffset = -25f, hitForceDir = new string[] { "Up" }, kbAmount = new int[] { 1 } });
        attackDataDict.Add(AttackType.JabCross, new AttackData { dmg = new int[] { 8,12 }, animOffset = -55f, hitForceDir = new string[] { "Forward","Forward" }, kbAmount = new int[] { 0,1 } });
        attackDataDict.Add(AttackType.LightPunchB, new AttackData { dmg = new int[] { 7 }, animOffset = -55f, hitForceDir = new string[] { "Forward" }, kbAmount = new int[] { 1 } });
        attackDataDict.Add(AttackType.RightLightPunch, new AttackData { dmg = new int[] { 10}, animOffset = -40f, hitForceDir = new string[] { "Forward" }, kbAmount = new int[] { 1} });
        attackDataDict.Add(AttackType.LJ2, new AttackData { dmg = new int[] { 4 }, animOffset = -55f, hitForceDir = new string[] { "Forward" }, kbAmount = new int[] { 1 } }); ;
        attackDataDict.Add(AttackType.JumpPunch, new AttackData { dmg = new int[] { 8 }, animOffset = -55f, hitForceDir = new string[] { "Forward" }, kbAmount = new int[] { 1 } }); ;
        //attackDataDict.Add(AttackType., new AttackData { dmg = new int[] {  }, animOffset = -55f, hitForceDir = new string[] { "" }, kbAmount = new int[] { } });
    }
    private AttackType previousAttack;
    public AttackType GetAttackType(bool combo)
    {
        subHits = 0;
        float timeHeld = Time.time - timeOfPress;
        float weightNum = UnityEngine.Random.Range(0, 1000) * 0.001f;
        if(weightNum > 0.9f)
        {
            return AttackType.LightPunchB;
        }else if (weightNum > 0.7f)
        {
            return AttackType.JabCross;
        }else if(weightNum > 0.5f)
        {
            return AttackType.RightLightPunch;
        }else if(weightNum > 0.2f)
        {
            return AttackType.Knee;
        }
        return AttackType.Knee;
        return AttackType.LJ2;
        /* 
         if (!combo)
         {
             if(timeHeld < minTimeForHeavyAttack)
             {
                 //light attack
                 float weightNum = UnityEngine.Random.Range(0, 1000)* 0.001f;
                 if (weightNum > 0.7)
                 {
                     previousAttack = AttackType.LightPunchB;
                     return previousAttack;   
                 }else if (weightNum > 0.4)
                 {
                     previousAttack = AttackType.RightLightPunch;
                     return previousAttack;
                 }
                 previousAttack = AttackType.LJ2;
                 return previousAttack;
             }
             else
             {
                 float weightNum = UnityEngine.Random.Range(0, 1000);
                 weightNum = weightNum / 1000f;
                 if (previousAttack == AttackType.HookPunch)
                 {
                     //Debug.Log("a, wNum = " + weightNum);
                     if (weightNum > 0.2)
                     {
                         if (weightNum > 0.6)
                         {
                             if (weightNum > 0.8)
                             {
                                 previousAttack = AttackType.Knee;
                                 return previousAttack;
                             }
                             previousAttack = AttackType.JabCross;
                             return previousAttack;
                         }
                     }
                     previousAttack = AttackType.HookPunch;
                     return previousAttack;
                 }
                 else if (previousAttack == AttackType.LeadJab)
                 {
                     //Debug.Log("b, wNum = " + weightNum);
                     if (weightNum > 0.1f)
                     {
                         if (weightNum > 0.7)
                         {
                             if (weightNum > 0.9)
                             {
                                 previousAttack = AttackType.Knee;
                                 return previousAttack;
                             }
                             previousAttack = AttackType.HookPunch;
                             return previousAttack;
                         }
                         previousAttack = AttackType.JabCross;
                         return previousAttack;
                     }
                 }
                 else if (previousAttack == AttackType.JabCross)
                 {
                     previousAttack = AttackType.HookPunch;
                     return previousAttack;
                 }
                 else if (previousAttack == AttackType.Knee)
                 {
                     previousAttack = AttackType.HookPunch;
                     return previousAttack;
                 }
                 //heavy attack
             }

         }

         //Debug.Log("returns atk type LJ by default");
         return AttackType.LeadJab;*/
    }
    private void SetPlayerOri(float animOffset)
    {
        oriOffSet = animOffset;
        GetComponent<Movement>().enabled = false;
        LookAtWithOffset(paladin, targetEnemy.transform.position, animOffset, 0f, true);
    }
    private void RestartMovement()
    {
        if (chainNext)
        {
            chainNext = false;

        }
        else
        {
/*            KeepingOri = false;
            GetComponent<Movement>().enabled = true;
            atking = false;*/
            //re-enable move scripts
        }
        KeepingOri = false;
        GetComponent<Movement>().enabled = true;
        atkFinished = true;
    } 
    private void WeaponType()
    {
        if (Input.GetKeyDown("1"))
        {
            aimReticle.position = new Vector2(0f, -2000f);
            weapontype = 1;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            lockView = false;
            lance.Stop();
        }
        if (Input.GetKeyDown("2"))
        {
            lance.Play();
            lockView = true;
            weapontype = 2;
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = false;
        }
        if (weapontype == 1)
        {
            AttackManager();
        } else if (weapontype == 2)
        {
            Throw();
        }
    }
    private void Throw()
    {
        Vector3 mouseP = Input.mousePosition;
        aimReticle.position = mouseP;
        playerAnimator.SetTrigger(mCast);
        Camera mCam = Camera.main;
        Ray r = mCam.ScreenPointToRay(mouseP);
        RaycastHit r1;
        Physics.Raycast(r, out r1, 300f, nonPlayerLayer);
        if (r1.point != Vector3.zero)
        {
            lance.transform.LookAt(r1.point);
        }
        else
        {
            lance.transform.LookAt(r.origin + 50f * r.direction);
        }
    }
    private void enemySpawn()
    {
        if (Input.GetKeyDown("u"))
        {
            GameObject clone = Instantiate(knight, transform.position + (5 * Vector3.up) + (3 * transform.forward), transform.rotation);
            clone.SetActive(true);
        }
    }
    private void RightHandAttack()
    {
        if (rightFist.gameObject.GetComponent<Collider>().bounds.Intersects(targetEnemy.gameObject.GetComponent<Collider>().bounds))
        {
            
        }
    }
    private void Attack(string tag)
    {
        //dmg,kbamount,kbdirection
        Collider attackObj = GameObject.FindGameObjectWithTag(tag).GetComponent<Collider>();
        if (!attackObj.bounds.Intersects(targetEnemy.gameObject.GetComponent<Collider>().bounds))
        {
            return;
        }
        
        attackDataDict.TryGetValue(previousAttack, out var attackData);


        float dmga = attackData.dmg[subHits];
        int kba = attackData.kbAmount[subHits];
        string fdir = attackData.hitForceDir[subHits];

        hitParticle.transform.position = attackObj.transform.position;
        hitParticle.Play();
        hitParticle.transform.LookAt(Camera.main.transform.position);
        hitParticle.transform.DOMove(hitParticle.transform.position, 0.2f).OnComplete(() => { hitParticle.Stop();}) ;
        targetEnemy.GetComponent<Enemy>().Hit(dmga, kba, fdir);
        //subHits += 1;

    }
    private void Roll()
    {
        
        playerAnimator.SetTrigger("roll");
        //Vector3 inversed = transform.InverseTransformDirection((Input.GetAxisRaw("Horizontal") * transform.right) + (Input.GetAxisRaw("Vertical") * transform.forward));
        
      //  transform.rotation = Quaternion.Euler(0,(Mathf.Atan2((Input.GetAxisRaw("Horizontal")), (Input.GetAxisRaw("Vertical"))) / Mathf.PI) * 180,0);
    }
    private void AttackManager()
    {
        bool click = Input.GetMouseButtonUp(0);
        rightFistCD -= Time.deltaTime;
        leftFistCD -= Time.deltaTime;
        inCombat = Physics.CheckSphere(transform.position, combatRange, whatIsEnemy)&& groundCheck ;

        if (Input.GetMouseButtonDown(0)) { timeOfPress = Time.time; }
        if (inCombat)
        {
            playerAnimator.SetBool(combatHash, true);
            if (!atking && Input.GetButtonDown("Jump") && !rolling )
            {
                float vertiAxis = Input.GetAxisRaw("Vertical");
                float horiAxis = Input.GetAxisRaw("Horizontal");
                Camera cam = Camera.main;
                Vector3 move = 4.75f * (horiAxis * new Vector3(cam.transform.right.x, 0, cam.transform.right.z) + vertiAxis * new Vector3(cam.transform.forward.x, 0, cam.transform.forward.z)).normalized;
                Vector3 pos = Vector3.up + (transform.position) + move;
                RaycastHit rollCheckHit;
                bool ab = Physics.Raycast(pos, Vector3.down, out rollCheckHit, 4f, whatIsStandable);

                if (ab  && !Physics.CapsuleCast(transform.position + 0.2f * Vector3.up, transform.position - 0.2f * Vector3.up, 0.3f, rollCheckHit.point + Vector3.up - transform.position,4.75f, whatIsStandable))
                {
                    Roll();
                }
            }
        }
        if (inCombat && !atking)
        {
            float dist = float.PositiveInfinity;
            GetTargetEnemy();
            if (targetEnemy != null)
            {
                dist = Vector3.Distance(targetEnemy.transform.position, transform.position);
            }
            //Debug.Log(dist);
            if (targetEnemy != null && click &&!atking && dist < atkRange && !rolling  && !inVoid)
            {

                try
                {
                    atking = true;
                    delay = 0;
                    rb.velocity = Vector3.zero;
                    AttackType chosenAtk = GetAttackType(false);
                    attackDataDict.TryGetValue(chosenAtk, out var attackData);
                    string atkType = chosenAtk.ToString();
                    if(atkType == "LeadJab")
                    {
                        Debug.Log(atkCounter + "leadjabbed");
                    }
                    atkCounter++;
                    if (targetEnemy == null)
                    {
                        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y + attackData.animOffset, 0f);
                        transform.rotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y + attackData.animOffset, 0f);
                        playerAnimator.SetTrigger(atkType);
                        return;

                    }
                    else if (Vector3.Distance(transform.position, targetEnemy.transform.position) > 4f)
                    {
                        //GetComponent<Movement>().enabled = false;
                        transform.rotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y + attackData.animOffset, 0f);
                        playerAnimator.SetTrigger(atkType);
                        return;
                    }
                    else if(Vector3.Distance(transform.position, targetEnemy.transform.position) > 2.5f) 
                    {
                        StartAttack("JumpPunch", testNumber,false);
                    }
                    else
                    {
                        StartAttack(atkType, attackData.animOffset,true);
                    }
                }
                catch(Exception e) 
                {
                    Debug.Log("Attack failed and buggedd sadly");
                    Debug.Log(e);
                }
            }
            else if (atking && click)
            {
                //chainNext = true;
            }
        }
        else if(inCombat && atking)
        {
            combo = true;
        }
        else if (!inCombat)
        {
            playerAnimator.SetBool(combatHash, false);
        }
    }
    private void GetTargetEnemy()
    {

        if (!cLock)
        {
            RaycastHit hit;
            Vector3 dir = Input.GetAxis("Vertical") * transform.forward + Input.GetAxis("Horizontal") * transform.right;

            float range = 10f;
            float modi = 1f;
            if (targetEnemy != null) { range = 2f; modi = 0.5f; }
            Physics.SphereCast(transform.position, enemySelRad * modi, dir, out hit, range, whatIsEnemy);
            if (hit.collider != null)
            {
                targetEnemy = hit.collider.transform.parent.gameObject;
            }

        }
        else
        {
            if (swapEnemCD > 0.6f)
            {
                float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * 300;
                if (Mathf.Abs(mouseX) > minMouseMoveForCLockEnChange && Physics.OverlapSphere(transform.position, 15f, whatIsEnemy).Length > 1)
                {
                    GameObject selEn = null;
                    float nextAng = float.PositiveInfinity;
                    Collider[] enemies = Physics.OverlapSphere(transform.position, 15f, whatIsEnemy);

                    Vector2 fwd = -XZVector2(Camera.main.transform.forward);
                    Vector3 cameraPos = Camera.main.transform.position;
                    Vector3 cameraRight = Camera.main.transform.right;
                    foreach (Collider c in enemies)
                    {
                        if (c.transform.parent.gameObject != targetEnemy)
                        {
                            //check that it is in LOS
                            Vector3 camP = Camera.main.WorldToViewportPoint(c.transform.position);
                            if (camP.x >= 0 && camP.x <= 1 && camP.y >= 0 && camP.y <= 1) { /*in LOS*/} else {/*not in LOS*/ }
                            //Use dot product to find angle between vector and camera forward(aka angle compared to current target. as ang increases target is further to right, as decreases target further to left)

                            Vector2 eToP = XZVector2(cameraPos - c.transform.position);
                            float angToForward = Mathf.Acos(Vector2.Dot(eToP, fwd) / (eToP.magnitude) * (fwd.magnitude));

                            //ensure it is to the correct side, if not then ang=360-ang 
                            float distToCorrect = XZVector2(cameraPos + (Mathf.Sign(mouseX) * cameraRight) - c.transform.position).magnitude;
                            float distToWrong = XZVector2(cameraPos - (Mathf.Sign(mouseX) * cameraRight) - c.transform.position).magnitude;
                            if (distToCorrect > distToWrong)
                            {
                                angToForward = Mathf.PI - angToForward;
                            }
                            if (angToForward < nextAng)
                            {
                                nextAng = angToForward;
                                selEn = c.transform.parent.gameObject;
                            }
                        }
                    }

                    targetEnemy = selEn;
                    swapEnemCD = 0;
                    //selEn should now be the next en in dir of mouse move

                }
            }
            else
            {
                swapEnemCD += Time.deltaTime;
            }
        }
    }
    private void ResetTarget()
    {
        targetEnemy = null;
    }
    private void Freeze(float duration)
    {
       // transform.GetComponent<Movement>().enabled = false;
        //StartCoroutine(Unfreeze(duration));
    }
    IEnumerator Unfreeze(float duration)
    {
        yield return new WaitForSeconds(duration);
        //transform.GetComponent<Movement>().enabled = false;
    }
    private void StopBumpingIntoEnemy()
    {
        if (!movingTo)
        {
            return;
        }
        
        if (Vector2.Distance(XZVector2(transform.position),XZVector2(targetEnemy.transform.position))<moveBuffer)
        {
             Debug.Log("kill move");
            //moveTween.Kill();
            //rb.velocity = new Vector3(0, 0, 0); playerAnimator.SetTrigger(currentAnim);Debug.Log("SET TRIGGER)"); movingTo = false;
        }
    }
    private void StartAttack(string attackAnimName,float offsetVal,bool moveTo)
    {
        
        SetPlayerOri(offsetVal);
        paladin.SendMessage("StartOfAtkAnim");
        currentAnim = attackAnimName;
        Vector3 rcP = targetEnemy.transform.position - ((targetEnemy.transform.position - transform.position).normalized * moveBuffer);
        RaycastHit rayHit;
        Physics.Raycast(rcP, Vector3.down, out rayHit, 3f, standLayer);
        Vector3 mP = rayHit.point + Vector3.up;
        movingTo = true;
        if (moveTo && Vector3.Distance(transform.position, targetEnemy.transform.position) > moveBuffer)
        {
            moveTween = transform.DOMove(mP, shiftSpeed).SetSpeedBased().OnComplete(() => { rb.velocity = new Vector3(0, 0, 0); playerAnimator.SetTrigger(attackAnimName); movingTo = false;/*send trigger to target enem of hit*/ });
        }
        else
        {
            rb.velocity = new Vector3(0, 0, 0); 
            playerAnimator.SetTrigger(attackAnimName);
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        ContactPoint cPoint = collision.contacts[0];
        if (cPoint.otherCollider.gameObject.layer != whatIsEnemyWeaponIndex) { return; }
        Enemy attacker = collision.gameObject.GetComponent<Enemy>();
        if(Time.time - iFrameStart> hitIFrameDuration && !isInvulnerable)
        {
            if (inVoid)
            {
                if (!voidInvisToggle)
                {
                    if(frameOfBlock-Time.frameCount == 0) { Debug.Log("FRAME PERFECT BLOCK WOWW"); }
                    if(allowCounter)
                    {
                        attacker.Stun(true);
                        Debug.Log("COUNTER");
                    }
                    else
                    {
                        attacker.Stun(false);
                        Debug.Log("stun enemy");
                    }
                }
                else
                {
                    Debug.Log("Invismode");
                    //in invis mode so no damage taken.
                }
            }
            else
            {
                health -= attacker.currentAttackDamage ;
                iFrameStart = Time.time;
            }
        }
        else
        {
            Debug.Log("IFRAME");
        }
    }
    private void Counter()
    {
        bool inCounter = Time.unscaledTime - counterStartsTime < counterActiveTime;
        if (!inCounter && Input.GetKeyDown("7"))
        {
            Collider[] colls = Physics.OverlapSphere(transform.position, counterRange, whatIsEnemy);
            Debug.Log(colls.Length);
            bool counteredClosest;
            List<GameObject> enemiesInOrder;
            foreach(Collider c in colls)
            {
                if (c.transform.parent.gameObject.GetComponent<Enemy>().IsCounterable())
                {
                    c.transform.parent.gameObject.GetComponent<Enemy>().Countered(counterActiveTime);
                    Invulnerable();
                }
                else { Debug.Log("Enemy isn't counterable currently"); }
            }
        }else if (inCounter)
        {
            Debug.Log("incounter");
            Time.timeScale = counterTimeSlowRate;
        }
        else
        {
            //Debug.Log("hhah");  
            Time.timeScale = 1;
        }



    }
    public void CounterSlowTimeStart()
    {
        counterStartsTime = Time.unscaledTime;
    }
    private void VoidForm()
    {
      //  if (Input.GetMouseButton(1) && !voidInvisToggle) { blockActiveTime = Time.time; frameOfBlock = Time.frameCount; }
        //if (Input.GetKeyDown("y") && !Input.GetMouseButton(1)) { voidInvisToggle = !voidInvisToggle; }
        voidBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,(voidFormTimer/iniTimer)*voidBarStartSize);
        Material chosenMat = ghostMat;
       /* if (voidInvisToggle)
        {
            chosenMat = ghostMat;
            voidBar.GetComponent<RawImage>().color = optInvisVoid;
        }
        else 
        {
            chosenMat = lightBlock;
            voidBar.GetComponent<RawImage>().color = optHardenedVoid;
        }*/

        


        if (voidFormTimer >= iniTimer * 0.4f)
        {
            recharge = false;
        }
        if (Input.GetMouseButton(1)&& !recharge && (voidInvisToggle || Time.time-blockActiveTime < maxAllowedBlockDuration))
        {
            inVoid = true;
            float multi=1;
          //  if (!voidInvisToggle) { multi = 0.5f; }
            voidFormTimer -= Time.deltaTime * multi;
            //block form takes half as much meterage as invis, but is riskier as has to be timed correctly
            if(voidFormTimer <= 0)
            {
                recharge = true;
                inVoid = false;
            }
        }
        else { inVoid = false; }

        if(!inVoid)
        {
            if(voidFormTimer < iniTimer)
            {
                voidFormTimer += Time.deltaTime * 0.3f;
            }
            inVoid = false;
        }
        if (inVoid)
        {
            rend.material = chosenMat;
            headRend.material = chosenMat;
            if (!wasInVoid)
            {
                //combatCollObj.GetComponent<Collider>().enabled = false;
            }
            voidMist.Play();
            wasInVoid = true;
        }

        if (!inVoid)
        {
            voidMist.Stop();
            rend.material = defaultMat;
            headRend.material = defaultMat;
            if (wasInVoid)
            {
               // combatCollObj.GetComponent<Collider>().enabled = true;
            }
            wasInVoid = false;
        }


    }
    private Vector2 XZVector2(Vector3 original)
    {
        return new Vector2(original.x, original.z);
    }
    private Vector2 ClosestPointOnLine(Vector2 point, Vector2 lineStart, Vector2 lineDir)
    {
        Vector2 perp = Vector2.zero;
        if (lineDir.y == 0)
        {
            perp = new Vector2(0, 1);
        }
        else
        {
            perp = new Vector2(1, (lineDir.x) / (-lineDir.y));
        }
        perp = perp.normalized;
        float divN1 = (lineDir.x * perp.y);
        float divN2 = (lineDir.y * perp.x);
        float mu = (lineStart.y * lineDir.x + lineDir.y * point.x - lineDir.y * lineStart.x - point.y * lineDir.x) / (divN1 - divN2);
        return point + perp * mu;

    }
    private bool PlusOrMinus(float number, float target, float range)
    {
        if (number + range > target && number - range < target)
        {
            return true;
        }
        return false;
    }
    private float GetPlayerHeadOriDiff()
    {
        return head.eulerAngles.y - transform.eulerAngles.y;
    }
    private void LookAtWithOffset(Transform tForm, Vector3 target, float angleOffsetDegrees, float duration = 0.15f, bool callAnim = false)
    {
        //testCube.transform.position = target;
        //use dot product to find the vector required for offset look at : e.g. if want an offset of 
        //30 degrees, find vector "b" where a.b=mag(a)mag(b)cos(30)   set b.x as always being 5 as position of point is irelevant aslong as angle is e.g. 30
        Vector2 m = XZVector2(target) - XZVector2(transform.position);
        float x = m.x;
        float y = m.y;
        float b = Mathf.Sqrt(Vector2.Dot(m, m));
        float c = Mathf.Cos((angleOffsetDegrees / 180f) * Mathf.PI);
        float denom = 2f * ((b * b * c * c) - (y * y));
        float numer = (10f * x * y) + (Mathf.Sign(angleOffsetDegrees)) * Mathf.Sqrt((100f * x * x * y * y) - (4f * ((b * b * c * c) - y * y) * (25f * ((b * b * c * c) - x * x))));
        float a = numer / denom;
        float dotted = (5 * x) + (y * a);
        float magni = (Mathf.Sqrt(x * x + y * y)) * (Mathf.Sqrt(25 + a * a));
        float ang = (180 * Mathf.Acos(dotted / magni)) / Mathf.PI;
        if (Math.Abs(a) == float.PositiveInfinity)
        {
            a = Mathf.Sign(a) * 100000000f;
        }
        if (!(PlusOrMinus(ang, angleOffsetDegrees, 2) || PlusOrMinus(ang,-angleOffsetDegrees,2)))
        {
            
           // testCube.position = new Vector3(transform.position.x - 5, transform.position.y, transform.position.z - a);
            lookTween = tForm.DOLookAt(new Vector3(transform.position.x - 5, transform.position.y, transform.position.z - a), duration, AxisConstraint.Y).OnComplete(() => { });
        }
        else
        {
            
          //  testCube.position = new Vector3(transform.position.x + 5, transform.position.y, transform.position.z + a);
            lookTween= tForm.DOLookAt(new Vector3(transform.position.x + 5, transform.position.y, transform.position.z + a), duration, AxisConstraint.Y).OnComplete(() => {  });
        }
    }
}