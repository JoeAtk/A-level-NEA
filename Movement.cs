using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using RootMotion;
using RootMotion.FinalIK;
public class Movement : MonoBehaviour
{
    public LimbIK leftArmIk;
    public LimbIK rightArmIk;
    public LimbIK leftFootIk;
    public LimbIK rightFootIk;
    public Transform leftArmTarget;
    public Transform rightArmTarget;
    public Transform leftFootTarget;
    public Transform rightFootTarget;
    public Transform target;
    public Transform staminabar;
    public float intspeed = 1f;
    public float incr;
    float backinc;
    public float forwardangle;
    public float groundDrag = 5f;
    public float speedCap;
    public float jumpforce;
    public float sprintmultiplier;
    float regenRate;
    public float airMultiplier;
    public float defaultRegenRate = 900f;
    public float moveSpeed;
    float maxSlopeAngle = 40f;
    public float aJumpSpeed;
    public float ledgePullRange;
    float lastPressed;
    public float jumpBuffer;
    float framesSince;
    public float autoJumpRange;
    public float autoJumpForce;
    public float autoJumpSpeed;
    public float autoJumpHeight;
    float ejectTime;
    public float minBeamLookDist;
    public float ledgeBuffer;
    public float ejectAngleRange;
    float ejectTimer;
    public float ejectBuffer;
    public float CombatMoveMultiplier;
    public float shimmySpeed;
    public float ledgeHangMulti;
    public float trueJRange;
    public float climbCheckMultiplier;
    public float shimmyBuffer;
    public static float shimmyAnimTimer;
    public bool resetoricheck = false;
    public bool lockrot = true;
    public bool groundcheck = false;
    bool poleClimbing;
    bool ledgeGrabbed;
    public bool climbing;
    public bool onLedge = false;
    private bool inAir;
    bool inAJump;
    bool justClimbed;
    bool aJump;
    bool grabbing;
    public static bool inParkour;
    bool canDrop;
    bool whenFinished;
    bool comb;
    bool canSwing;
    bool swinging;

    Vector3[] rightPathTemp = new Vector3[68];
    Vector3[] leftPathTemp = new Vector3[66];
    public Vector3 crouchamountposchange;
    Vector3 reset = new Vector3(1f, 1f, 1f);
    public Vector3 movedirection;

    Rigidbody rb;
    public Transform headLookGuide;
    public Animator animator;
    public Transform lookBox;
    RectTransform staminaloc;
    public LayerMask whatIsGround;
    private RaycastHit slopeHit;
    public LayerMask whatIsWall;
    public LayerMask whatIsSurroundings;
    RaycastHit rayHit;
    public LayerMask ledgesLayer;
    public static Collider ledgeOn = null;
    public LayerMask whatIsJumpable;
    public Transform paladin;
    public Transform nullLedge;
    public Transform testCube;
    public Transform testCapsule;
    public Material red;
    public Material white;
    public Material blue;
    public Material green;
    public Material orange;
    public Transform redSphere;
    public Transform blueSphere;
    public Transform barkSphere;
    public Transform whiteSphere;
    public Transform miniCubeA;
    public Transform miniCubeB;
    public Rig armRig;
    public Transform rightArm;
    public Transform leftArm;
    public Collider ledge2;
    Vector3 lastGroundPos;
    Collider lastNearLedge;
    Collider lastLedgeOn;
    Vector3 refDir;
    Vector3 handToPlayerPosDif;
    public float shimmyDist;
    public static string state;
    int inCombatHash;
    public float armApartOnLedge;
    public float armUpOnLedge;
    public float legsUpOnLedge;
    public float legsSidewaysOnLedge;

    void Start()
    {

        handToPlayerPosDif = new Vector3(0.02f, -1.31f, -0.23f);
        //   leftPathTemp[0] = new Vector3(-0.001113892f, 0.0005226135f, -0.0001068115f); leftPathTemp[1] = new Vector3(-0.003471375f, 0.001846313f, -0.0006446838f); leftPathTemp[2] = new Vector3(-0.009754181f, 0.005786896f, -0.002700806f); leftPathTemp[3] = new Vector3(-0.0169487f, 0.01036072f, -0.005573273f); leftPathTemp[4] = new Vector3(-0.028862f, 0.01811218f, -0.0108223f); leftPathTemp[5] = new Vector3(-0.04395676f, 0.02782059f, -0.01644135f); leftPathTemp[6] = new Vector3(-0.06363297f, 0.04021454f, -0.02273941f); leftPathTemp[7] = new Vector3(-0.08840561f, 0.05567551f, -0.02818298f); leftPathTemp[8] = new Vector3(-0.1202545f, 0.07532501f, -0.03412247f); leftPathTemp[9] = new Vector3(-0.1757927f, 0.1097412f, -0.04350662f); leftPathTemp[10] = new Vector3(-0.2086334f, 0.1365128f, -0.0493927f); leftPathTemp[11] = new Vector3(-0.2386093f, 0.1655655f, -0.05413437f); leftPathTemp[12] = new Vector3(-0.269619f, 0.1955566f, -0.05875397f); leftPathTemp[13] = new Vector3(-0.3046799f, 0.2289734f, -0.06266403f); leftPathTemp[14] = new Vector3(-0.3387718f, 0.2603951f, -0.06573486f); leftPathTemp[15] = new Vector3(-0.3842468f, 0.3006477f, -0.06832504f); leftPathTemp[16] = new Vector3(-0.4188347f, 0.3298759f, -0.06889343f); leftPathTemp[17] = new Vector3(-0.4523621f, 0.3553734f, -0.06772995f); leftPathTemp[18] = new Vector3(-0.4879723f, 0.3804703f, -0.06646347f); leftPathTemp[19] = new Vector3(-0.5213165f, 0.4011116f, -0.06549835f); leftPathTemp[20] = new Vector3(-0.556736f, 0.4178772f, -0.06230927f); leftPathTemp[21] = new Vector3(-0.5936661f, 0.4318695f, -0.05799484f); leftPathTemp[22] = new Vector3(-0.6477203f, 0.4422684f, -0.05158234f); leftPathTemp[23] = new Vector3(-0.6853333f, 0.4427109f, -0.04954529f); leftPathTemp[24] = new Vector3(-0.7215958f, 0.4397812f, -0.04802322f); leftPathTemp[25] = new Vector3(-0.7593079f, 0.4343033f, -0.04700089f); leftPathTemp[26] = new Vector3(-0.798069f, 0.4238739f, -0.04468155f); leftPathTemp[27] = new Vector3(-0.842186f, 0.4098663f, -0.04127884f); leftPathTemp[28] = new Vector3(-0.8846474f, 0.3935814f, -0.03631592f); leftPathTemp[29] = new Vector3(-0.9394302f, 0.3669739f, -0.03071976f); leftPathTemp[30] = new Vector3(-0.9811935f, 0.3423958f, -0.02806854f); leftPathTemp[31] = new Vector3(-1.020237f, 0.3164024f, -0.02777481f); leftPathTemp[32] = new Vector3(-1.054459f, 0.2888756f, -0.02956772f); leftPathTemp[33] = new Vector3(-1.086143f, 0.260704f, -0.03229523f); leftPathTemp[34] = new Vector3(-1.116417f, 0.2313004f, -0.03568268f); leftPathTemp[35] = new Vector3(-1.145252f, 0.1989441f, -0.03909683f); leftPathTemp[36] = new Vector3(-1.185444f, 0.1500549f, -0.04383087f); leftPathTemp[37] = new Vector3(-1.209751f, 0.1184311f, -0.04637146f); leftPathTemp[38] = new Vector3(-1.23362f, 0.08547592f, -0.0488739f); leftPathTemp[39] = new Vector3(-1.254692f, 0.0561142f, -0.05035019f); leftPathTemp[40] = new Vector3(-1.276833f, 0.02501297f, -0.05119324f); leftPathTemp[41] = new Vector3(-1.296509f, -0.001598358f, -0.05076218f); leftPathTemp[42] = new Vector3(-1.31517f, -0.02614975f, -0.04921722f); leftPathTemp[43] = new Vector3(-1.338226f, -0.05451202f, -0.0446167f); leftPathTemp[44] = new Vector3(-1.3526f, -0.06945801f, -0.03799057f); leftPathTemp[45] = new Vector3(-1.366795f, -0.08251572f, -0.02971649f); leftPathTemp[46] = new Vector3(-1.378616f, -0.09179306f, -0.02137375f); leftPathTemp[47] = new Vector3(-1.387455f, -0.09744644f, -0.01525497f); leftPathTemp[48] = new Vector3(-1.395924f, -0.102417f, -0.009731293f); leftPathTemp[49] = new Vector3(-1.402447f, -0.1051788f, -0.006217957f); leftPathTemp[50] = new Vector3(-1.409863f, -0.106842f, -0.003890991f); leftPathTemp[51] = new Vector3(-1.413235f, -0.1064911f, -0.003997803f); leftPathTemp[52] = new Vector3(-1.415447f, -0.1050949f, -0.005226135f); leftPathTemp[53] = new Vector3(-1.416344f, -0.1026192f, -0.007511139f); leftPathTemp[54] = new Vector3(-1.416641f, -0.09973907f, -0.01015854f); leftPathTemp[55] = new Vector3(-1.415897f, -0.09632111f, -0.01421738f); leftPathTemp[56] = new Vector3(-1.414669f, -0.09312057f, -0.01939011f); leftPathTemp[57] = new Vector3(-1.412159f, -0.08895111f, -0.02607727f); leftPathTemp[58] = new Vector3(-1.41024f, -0.08673859f, -0.0297699f); leftPathTemp[59] = new Vector3(-1.408123f, -0.0848465f, -0.03317642f); leftPathTemp[60] = new Vector3(-1.406067f, -0.08328629f, -0.03610611f); leftPathTemp[61] = new Vector3(-1.404045f, -0.08200455f, -0.0385704f); leftPathTemp[62] = new Vector3(-1.402416f, -0.08106232f, -0.04037857f); leftPathTemp[63] = new Vector3(-1.401024f, -0.08033752f, -0.04177856f); leftPathTemp[64] = new Vector3(-1.399464f, -0.07965088f, -0.04317474f); leftPathTemp[65] = new Vector3(-1.398907f, -0.07945633f, -0.04359818f);
        // rightPathTemp[0] = new Vector3(0.001186371f, 0.001312256f, -8.392334E-05f); rightPathTemp[1] = new Vector3(0.004196167f, 0.003967285f, -0.000202179f); rightPathTemp[2] = new Vector3(0.0100708f, 0.009353638f, -0.0006828308f); rightPathTemp[3] = new Vector3(0.02243423f, 0.02244186f, -0.002433777f); rightPathTemp[4] = new Vector3(0.03419876f, 0.03620911f, -0.004558563f); rightPathTemp[5] = new Vector3(0.04934692f, 0.05501938f, -0.006813049f); rightPathTemp[6] = new Vector3(0.06922531f, 0.08008957f, -0.009223938f); rightPathTemp[7] = new Vector3(0.09458542f, 0.1118469f, -0.01161194f); rightPathTemp[8] = new Vector3(0.1250916f, 0.1492729f, -0.01394272f); rightPathTemp[9] = new Vector3(0.1741791f, 0.2048264f, -0.01781082f); rightPathTemp[10] = new Vector3(0.2150955f, 0.2546387f, -0.02374649f); rightPathTemp[11] = new Vector3(0.2732773f, 0.3119507f, -0.03256989f); rightPathTemp[12] = new Vector3(0.3239937f, 0.3548279f, -0.039608f); rightPathTemp[13] = new Vector3(0.377655f, 0.3901596f, -0.04514313f); rightPathTemp[14] = new Vector3(0.4300728f, 0.4200897f, -0.04999161f); rightPathTemp[15] = new Vector3(0.4864159f, 0.4457932f, -0.05530167f); rightPathTemp[16] = new Vector3(0.563076f, 0.469101f, -0.0675621f); rightPathTemp[17] = new Vector3(0.6162758f, 0.4780998f, -0.07823944f); rightPathTemp[18] = new Vector3(0.6700592f, 0.483284f, -0.08905029f); rightPathTemp[19] = new Vector3(0.7355576f, 0.4809761f, -0.09981537f); rightPathTemp[20] = new Vector3(0.7876129f, 0.471489f, -0.1055374f); rightPathTemp[21] = new Vector3(0.8362465f, 0.4582748f, -0.1088524f); rightPathTemp[22] = new Vector3(0.8972168f, 0.4311676f, -0.1098976f); rightPathTemp[23] = new Vector3(0.9357147f, 0.4045525f, -0.1084328f); rightPathTemp[24] = new Vector3(0.9676514f, 0.3740234f, -0.1057663f); rightPathTemp[25] = new Vector3(0.9953613f, 0.3419838f, -0.1023598f); rightPathTemp[26] = new Vector3(1.0173f, 0.3072548f, -0.09840775f); rightPathTemp[27] = new Vector3(1.037174f, 0.2688599f, -0.09374237f); rightPathTemp[28] = new Vector3(1.062595f, 0.208416f, -0.08543015f); rightPathTemp[29] = new Vector3(1.076866f, 0.1690407f, -0.07884216f); rightPathTemp[30] = new Vector3(1.08857f, 0.1319847f, -0.07037354f); rightPathTemp[31] = new Vector3(1.100056f, 0.09469223f, -0.0580101f); rightPathTemp[32] = new Vector3(1.1101f, 0.06233215f, -0.04347229f); rightPathTemp[33] = new Vector3(1.119034f, 0.0365448f, -0.02486801f); rightPathTemp[34] = new Vector3(1.12722f, 0.01699829f, -0.006484985f); rightPathTemp[35] = new Vector3(1.138527f, -0.005340576f, 0.02067184f); rightPathTemp[36] = new Vector3(1.14817f, -0.02007294f, 0.04460144f); rightPathTemp[37] = new Vector3(1.157688f, -0.02903366f, 0.06401062f); rightPathTemp[38] = new Vector3(1.168209f, -0.03584671f, 0.07999802f); rightPathTemp[39] = new Vector3(1.17981f, -0.04124832f, 0.09368515f); rightPathTemp[40] = new Vector3(1.193386f, -0.0448761f, 0.1077499f); rightPathTemp[41] = new Vector3(1.21426f, -0.04818726f, 0.1243401f); rightPathTemp[42] = new Vector3(1.230892f, -0.04932785f, 0.134697f); rightPathTemp[43] = new Vector3(1.248283f, -0.04866791f, 0.1463394f); rightPathTemp[44] = new Vector3(1.264675f, -0.04711533f, 0.1563072f); rightPathTemp[45] = new Vector3(1.285049f, -0.04400253f, 0.1677589f); rightPathTemp[46] = new Vector3(1.30048f, -0.04059601f, 0.1759415f); rightPathTemp[47] = new Vector3(1.313965f, -0.03701019f, 0.1828499f); rightPathTemp[48] = new Vector3(1.330994f, -0.03183746f, 0.1912994f); rightPathTemp[49] = new Vector3(1.342224f, -0.02805328f, 0.1967926f); rightPathTemp[50] = new Vector3(1.349873f, -0.02518463f, 0.1996536f); rightPathTemp[51] = new Vector3(1.355942f, -0.02299118f, 0.2018814f); rightPathTemp[52] = new Vector3(1.360737f, -0.02138519f, 0.2036057f); rightPathTemp[53] = new Vector3(1.362141f, -0.02172852f, 0.2047577f); rightPathTemp[54] = new Vector3(1.361252f, -0.02391052f, 0.2046852f); rightPathTemp[55] = new Vector3(1.35614f, -0.02923965f, 0.2023277f); rightPathTemp[56] = new Vector3(1.349525f, -0.03555298f, 0.1992226f); rightPathTemp[57] = new Vector3(1.339577f, -0.04340744f, 0.1952171f); rightPathTemp[58] = new Vector3(1.320114f, -0.05167007f, 0.1885109f); rightPathTemp[59] = new Vector3(1.301304f, -0.05842209f, 0.1831856f); rightPathTemp[60] = new Vector3(1.281666f, -0.06440353f, 0.1776161f); rightPathTemp[61] = new Vector3(1.25827f, -0.07092667f, 0.1696815f); rightPathTemp[62] = new Vector3(1.24036f, -0.07550049f, 0.1627502f); rightPathTemp[63] = new Vector3(1.228535f, -0.07833481f, 0.1581993f); rightPathTemp[64] = new Vector3(1.218662f, -0.08057785f, 0.1551857f); rightPathTemp[65] = new Vector3(1.211945f, -0.08207703f, 0.1535149f); rightPathTemp[66] = new Vector3(1.20771f, -0.08298492f, 0.1529694f); rightPathTemp[67] = new Vector3(1.205879f, -0.08338165f, 0.152813f);
        Cursor.lockState = CursorLockMode.Locked;
        Physics.IgnoreLayerCollision(6, 14);
        rb = GetComponent<Rigidbody>();
        staminaloc = staminabar.GetComponent<RectTransform>();
        PlayerInfo.cursorLock = true;
        rb.freezeRotation = true;
        rb.AddForce(transform.forward * 0.01f, ForceMode.Force);
    }
    void Update()
    {
        SpeedControl(); //Call speed control algorithm every update
        justClimbed = false;
        GravCheck();
        RaycastHit rHit6;
        groundcheck = Physics.SphereCast(transform.position, 0.34f, Vector3.down, out rHit6, 0.86f, whatIsGround | whatIsJumpable | whatIsWall | ledgesLayer);
        if (!inParkour && whenFinished)
        {
            Eject();
            whenFinished = false;
        }

        if (ledgeOn == null)
        {
            DisableIk();
            gameObject.GetComponent<Collider>().enabled = true;
        }
        else
        {
            EnableIk();
            gameObject.GetComponent<Collider>().enabled = false;
            leftArmTarget.position = Vector3.Lerp(paladin.transform.position, ledgeOn.ClosestPoint(transform.position) -armApartOnLedge* transform.right + armUpOnLedge * Vector3.up, 0.9f);
            rightArmTarget.position = Vector3.Lerp(paladin.transform.position, ledgeOn.ClosestPoint(transform.position) + armApartOnLedge* transform.right + armUpOnLedge * Vector3.up, 0.9f);
            leftFootTarget.position = Vector3.Lerp(paladin.transform.position, paladin.transform.position - legsSidewaysOnLedge * transform.right + legsUpOnLedge * Vector3.up, 0.9f);
            rightFootTarget.position = Vector3.Lerp(paladin.transform.position, paladin.transform.position + legsSidewaysOnLedge * transform.right + legsUpOnLedge * Vector3.up, 0.9f);
        }

        if (groundcheck)
        {
            framesSince = 0f;
            if (ledgeOn == null && DOTween.TotalPlayingTweens() == 0)
            {
                inParkour = false;
            }
            lastGroundPos = transform.position;
            state = "grounded";
        }
        else
        {
            framesSince += Time.deltaTime;
        }
        if (ledgeOn == null && Time.time - ejectTimer > ejectBuffer)
        {
            if (Input.GetButtonDown("Jump") && !inParkour)
            {
                Parkour();
            }
            else if (!groundcheck && Input.GetButton("Jump") && Time.time - ejectTime > 0.7f && !inParkour)
            {
                Parkour();
            }
        }
        else if (ledgeOn != null && Time.time - ejectTimer > ejectBuffer)
        {
            if (Input.GetButtonDown("Jump"))
            {
                ejectTimer = Time.time;
            }
            else if ((Input.GetAxis("Vertical") != 0f || Input.GetAxis("Horizontal") != 0f) && !inParkour)
            {
                Parkour();
            }
        }
        else if (ledgeOn != null)
        {
            if (inParkour)
            {
                Debug.Log("climbing");
                whenFinished = true;
            }
            else
            {
                Eject();
            }
            ejectTimer = 0f;
        }

        comb = animator.GetBool("InCombat");
        if (Input.GetKeyDown("o"))
        {
            transform.position = new Vector3(57.84762f, 38, 60.70103f);
        }
        if (ledgeOn != null)
        {
            state = "onledge";
            ledgeOn.GetComponent<MeshRenderer>().material = orange;
        }
        else
        {
            state = "other";
        }
    }
    private void FixedUpdate()
    {
        if (Input.GetKey("left shift"))
        {
            Move(sprintmultiplier);
        }
        else
        {
            Move(1);
        }
    }
    private void MoveBuffer()
    {
        if (DOTween.TotalPlayingTweens() == 0)
        {
            Parkour();
        }
    }
    private void EnableIk()
    {
        leftArmIk.enabled = true;
        rightArmIk.enabled = true;
        leftFootIk.enabled = true;
        rightFootIk.enabled = true;
    }
    private void DisableIk()
    {
        leftArmIk.enabled = false;
        rightArmIk.enabled = false;
        leftFootIk.enabled = false;
        rightFootIk.enabled = false;
    }
    private void Eject()
    {
        paladin.SendMessage("DropOffLedge");
        Debug.Log("ejectProc");
        Vector3 forwardDir = transform.forward;
        Vector3 sideDir = transform.right;
        lastLedgeOn = ledgeOn;
        ledgeOn = null;
        ledgeGrabbed = false;
        Vector3 direction = Input.GetAxisRaw("Horizontal") * Vector3.right + Input.GetAxisRaw("Vertical") * Vector3.up;
        inParkour = false;
        ejectTime = Time.time;
        if (direction.y == 1)
        {
            RaycastHit rHit7;
            RaycastHit rHit11 = new RaycastHit();
            if (Physics.SphereCast(transform.position + Vector3.up * 2.1f + transform.forward * 0.6f, 0.3f, Vector3.down, out rHit7, 1.2f) && !Physics.SphereCast(transform.position + 2 * Vector3.up, 0.3f, transform.forward, out rHit11, 2f, whatIsJumpable | whatIsGround | whatIsSurroundings | whatIsWall))
            {
                Vector3[] path = new Vector3[3];
                path[0] = transform.position;
                path[1] = transform.position + Vector3.up * 2;
                path[2] = rHit7.point + Vector3.up;
                transform.DOPath(path, 1, PathType.CatmullRom);
            }
            else
            {
                Debug.Log("upejectOther");
            }
        }
        else if (direction.y == -1)
        {
            rb.velocity = -forwardDir;
            refDir = -forwardDir;
            Invoke("Parkour", 0.05f);
            Invoke("J", 0.02f);
        }
        else
        {
            refDir = direction.x * sideDir;
            rb.velocity = transform.right * direction.x;
            Invoke("Parkour", 0.05f);
            Invoke("J", 0.02f);
        }

    }
    private void J()
    {
        if (DOTween.TotalPlayingTweens() == 0)
        {
            inParkour = true;
            RaycastHit rHit10;
            Physics.Raycast(transform.position + 3 * refDir, Vector3.down, out rHit10, 20f, whatIsSurroundings | whatIsGround | whatIsJumpable | whatIsWall);
            rb.AddForce(refDir + Vector3.up * 5f, ForceMode.Impulse);
        }
    }

    private void Parkour()
    {
        if (AnimationCont.inShimmyAnim || Time.time - shimmyAnimTimer < shimmyBuffer) { Debug.Log("inshimmyanim"); return; }
        Collider LedgeLoc = CheckLedges(); //Call the checkledge function
        Vector3 JumpLoc = AutoJump(); //Call the autojump function
        // The above 2 return the closest ledge and jump-point respectively: "closest" meaning what the game thinks the player is trying to move to, primarily based off position, viewing angle and movement direction
        float lowestDistJ = float.PositiveInfinity;
        float lowestDistL = float.PositiveInfinity;
        if (LedgeLoc == null && JumpLoc.magnitude == float.PositiveInfinity && ledgeOn == null && (Time.time - ejectTime > 1.1))
        {
            //If no ledge or jumppoint is in range, and not attached to a ledge
            RaycastHit rHit9;
            if (Physics.Raycast(transform.position, paladin.forward, out rHit9, 4f, whatIsJumpable | whatIsWall) && groundcheck)
            {
                //If Looking at a wall
                Vector3[] path = new Vector3[6];
                path[0] = transform.position;
                path[1] = transform.position + rHit9.distance * 0.5f * paladin.forward;
                path[2] = rHit9.point - (0.5f * paladin.forward);
                path[3] = path[2] + Vector3.up;
                path[4] = path[2] + 3 * Vector3.up;
                path[5] = path[4] - paladin.forward;
                //Generate a path based off a calculated set of points that the player will move through. This results in a wall run.
            }
            else
            {
                inParkour = false;
                if (!comb)
                {
                    //If not in combat, just jump
                    Jump();
                }
            }
            return;
        }
        if (LedgeLoc != null || JumpLoc.magnitude != float.PositiveInfinity)
        {
            //If one of the two points is not null, are in parkour
            inParkour = true;
        }

        if (LedgeLoc == ledgeOn && ledgeOn != null)
        {
            Debug.Log("SHIMMEY");
            //Shimmy along current ledge
            List<Vector2> corners = Corners2D(ledgeOn);
            //Return a list of 2d vectors representing the corners positions(ignoring the height, only looking at x/z)
            float moveInput = Input.GetAxisRaw("Horizontal");
            Vector3 movePoint = LedgeLoc.ClosestPoint(transform.position + 1.5f * transform.right * moveInput);
            float moveDist = float.PositiveInfinity;
            Vector2 selectedCorner = Vector2.zero;
            Vector3 rotationDir;
            //Declare variables for use in the loop
            foreach (Vector2 corner in corners)
            {
                if (Vector2.Distance(XZVector2(transform.position + transform.right * moveInput), corner) < moveDist)
                {
                    moveDist = Vector2.Distance(XZVector2(transform.position + transform.right * moveInput), corner);
                    selectedCorner = corner;
                    //Find which corner the player is moving towards, and store it in selectedcorner
                }
            }

            if (Vector2.Distance(XZVector2(transform.position), selectedCorner) < 0.6f)
            {
                //If too close to nearest corner
                int selectedInt = 0;
                for (int i = 0; i < 4; i++)
                {
                    if (corners[i] == selectedCorner)
                    {
                        selectedInt = i;
                    }
                }
                //Find index of the selected corner
                int upper = selectedInt + 1;
                if (upper > 3) { upper = 0; }
                int lower = selectedInt - 1;
                if (lower < 0) { lower = 3; }
                //Get index of two adjacent corners
                Vector2 moveToPoint = XZVector2(transform.position + 100 * transform.right * moveInput);
                bool trueA = Vector2.Distance(moveToPoint, selectedCorner) < Vector2.Distance(moveToPoint, corners[lower]);
                bool trueB = Vector2.Distance(moveToPoint, selectedCorner) < Vector2.Distance(moveToPoint, corners[upper]);
                if (trueA && trueB)
                {
                    Debug.Log("dasd");
                    //Ensures that selectedcorner is closest corner to movetopoint
                    Vector3[] path = new Vector3[3];
                    path[0] = transform.position;
                    path[1] = transform.position + new Vector3((selectedCorner - XZVector2(transform.position)).x, 0, (selectedCorner - XZVector2(transform.position)).y) + 0.5f * transform.right * moveInput;
                    path[2] = path[1] + 0.3f * transform.forward;
                    //Creates a path around the corner of the ledge
                    bool allow = true;
                    foreach (Vector3 fd in path)
                    {
                        if (Physics.CheckCapsule(fd + 0.5f * Vector3.up, fd + 0.5f * Vector3.down, 0.3f, whatIsWall | whatIsJumpable | whatIsGround | whatIsSurroundings))
                        {
                            allow = false;
                        }
                        //Check that the path doesn't go through any objects/it is unobstructed
                    }
                    rotationDir = transform.rotation.eulerAngles + (new Vector3(0f, 90f, 0f) * -moveInput);
                    //Find which directiont the player will need to rotate after going around the corner, stored as a vector
                    if (allow)
                    {
                        Debug.Log("A");
                        bool moving = false;
                        float playerR = Mathf.Floor(transform.rotation.eulerAngles.y % 180);
                        float ledgeR = Mathf.Floor(ledgeOn.transform.rotation.eulerAngles.y % 180);
                        //Whether the player and ledge are facing the same direction/have the same "forward"
                        if (playerR == ledgeR)
                        {
                            if (ledgeOn.transform.localScale.z <= 0.5f)
                            {
                                path[2] = path[1] + transform.forward * ledgeOn.transform.localScale.z * 0.5f;
                                transform.DORotate(rotationDir, 0.5f);
                                transform.DOPath(path, 0.5f).OnComplete(() => { inParkour = false; transform.rotation = Quaternion.Euler(rotationDir); Debug.Log("FINISHED"); });
                            }
                        }
                        else
                        {
                            if (ledgeOn.transform.localScale.x <= 0.5f)
                            {
                                path[2] = path[1] + transform.forward * ledgeOn.transform.localScale.x * 0.5f;
                                transform.DORotate(rotationDir, 0.5f);
                                transform.DOPath(path, 0.5f).OnComplete(() => { inParkour = false; transform.rotation = Quaternion.Euler(rotationDir); Debug.Log("FINISHED"); });
                            }
                        }
                        //The two above cases deal with a situation where the ledge is thin, and alters the path according to this(calculate centre of edge of thin ledge, e.g. a log) which stops player hanging on edge
                        if (!moving)
                        {
                            transform.DORotate(rotationDir, 0.5f);
                            transform.DOPath(path, 0.5f).OnComplete(() => { inParkour = false; transform.rotation = Quaternion.Euler(rotationDir); });
                            //Go through the path/move rotate and go around corner
                        }
                    }
                    else
                    {
                        inParkour = false;
                    }
                }
                else
                {
                    transform.DOMove(transform.position + (moveInput * transform.right) /*+ handToPlayerPosDif*/, shimmySpeed, false).OnComplete(() => { inParkour = false; rb.velocity = new Vector3(0, 0, 0); }).SetEase(ease: Ease.OutExpo);
                    Debug.Log("Shimmy");
                    //Just shimmy otherwise
                }
            }
            else if (moveDist < 0.7f)
            {
                //Else if the point the player wants to move to is not past the corner, but is near to it, I will make the player move to perfectly align with the corner
                Vector3 fd = new Vector3(selectedCorner.x, transform.position.y, selectedCorner.y) - 0.5f * transform.forward - moveInput * 0.3f * transform.right;
                if (!Physics.CheckCapsule(fd + 0.5f * Vector3.up, fd + 0.2f * Vector3.down, 0.2f, whatIsWall | whatIsJumpable | whatIsGround | whatIsSurroundings))
                {
                    //If nothing obstructs the corner, move to the corner
                    transform.DOMove(new Vector3(selectedCorner.x, transform.position.y, selectedCorner.y) - 0.5f * transform.forward - moveInput * 0.3f * transform.right, 0.5f, false).OnComplete(() => { inParkour = false; });
                    AnimationCont.shimmyBool = true;
                }
                else
                {
                    //Else, calculate object that obstructs the player and move to that object
                    RaycastHit rHit14;
                    Physics.CapsuleCast(transform.position + 0.5f * Vector3.up, transform.position + .2f * Vector3.down, 0.3f, transform.right * moveInput, out rHit14, 5f, whatIsWall | whatIsJumpable | whatIsGround | whatIsSurroundings);
                    Vector3 tempPo = rHit14.point - (transform.right * moveInput) * 0.37f;
                    Vector3 moveToPoint = new Vector3(tempPo.x, transform.position.y, tempPo.z);
                    if (Vector3.Distance(transform.position, moveToPoint) > 0.2f)
                    {
                        transform.DOMove(moveToPoint, 0.5f, false).OnComplete(() => { inParkour = false; });
                        AnimationCont.shimmyBool = true;
                    }
                    else
                    {
                        inParkour = false;
                    }
                }
            }
            else
            {
                //Else just move to the movepoint, same logic as above
                Vector3 fd = transform.position + moveInput * transform.right;
                if (!Physics.CheckCapsule(fd + 0.5f * Vector3.up, fd + 0.5f * Vector3.down, 0.2f, whatIsWall | whatIsJumpable | whatIsGround | whatIsSurroundings))
                {
                    //If nothing obstructs the movepoint, move to the movepoint
                    transform.DOMove(transform.position + (moveInput * transform.right).normalized * shimmyDist, shimmySpeed, false).OnComplete(() => { inParkour = false; });
                    AnimationCont.shimmyBool = true;
                }
                else
                {
                    //Else, calculate object that obstructs the player and move to that object
                    RaycastHit rHit15;
                    Physics.CapsuleCast(transform.position + 0.5f * Vector3.up, transform.position + .2f * Vector3.down, 0.3f, transform.right * moveInput, out rHit15, 5f, whatIsWall | whatIsJumpable | whatIsGround | whatIsSurroundings);
                    Vector3 tempPo = rHit15.point - (transform.right * moveInput) * 0.37f;
                    Vector3 moveToPoint = new Vector3(tempPo.x, transform.position.y, tempPo.z);
                    if (Vector3.Distance(transform.position, moveToPoint) > 0.2f)
                    {
                        transform.DOMove(moveToPoint, 0.5f, false).OnComplete(() => { inParkour = false; });
                    }
                    else
                    {
                        inParkour = false;
                    }
                }
            }
            return;
        }
        else
        {
            if (LedgeLoc != null && JumpLoc.magnitude < float.PositiveInfinity)
            {
                // Find the point of the ledge which is closest to where the player is looking
                Vector2 minP;
                Vector2 lineDir;
                if (LedgeLoc.bounds.size.x > LedgeLoc.bounds.size.z)
                {
                    minP = new Vector2(LedgeLoc.transform.position.x - LedgeLoc.bounds.extents.x, LedgeLoc.transform.position.z);
                    lineDir = new Vector2(LedgeLoc.transform.position.x + LedgeLoc.bounds.extents.x, LedgeLoc.transform.position.z) - minP;
                }
                else
                {
                    minP = new Vector2(LedgeLoc.transform.position.x, LedgeLoc.transform.position.z - LedgeLoc.bounds.extents.z);
                    lineDir = new Vector2(LedgeLoc.transform.position.x, LedgeLoc.transform.position.z + LedgeLoc.bounds.extents.z) - minP;
                }

                Vector2 point = new Vector2(transform.position.x, transform.position.z);
                Vector2 dir = new Vector2(paladin.forward.x, paladin.forward.z);
                float mu = (minP.y * lineDir.x + lineDir.y * point.x - lineDir.y * minP.x - point.y * lineDir.x) / (lineDir.x * dir.y - lineDir.y * dir.x);
                Vector2 inter = dir * mu;



                Vector3 a = -1f * paladin.forward;
                Vector3 b = LedgeLoc.ClosestPoint(new Vector3(transform.position.x + inter.x, transform.position.y, transform.position.z + inter.y)) - (transform.position + paladin.forward);
                Vector3 c = JumpLoc - (transform.position + paladin.forward);
                Vector2 x = new Vector2(a.x, a.z);
                Vector2 y = new Vector2(b.x, b.z);
                Vector2 z = new Vector2(c.x, c.z);

                float angle = (Mathf.Acos((Vector3.Dot(x, y)) / (x.magnitude * y.magnitude)));
                lowestDistL = Mathf.Sin(angle) * y.magnitude;
                float angle2 = (Mathf.Acos((Vector3.Dot(x, z)) / (x.magnitude * z.magnitude)));
                lowestDistJ = Mathf.Sin(angle2) * z.magnitude;

                if (angle > Mathf.PI * 0.8f && angle2 > Mathf.PI * 0.8f)
                {
                    if (Vector3.Distance(transform.position, LedgeLoc.transform.position) < Vector3.Distance(JumpLoc, transform.position))
                    {
                        SetLedge(LedgeLoc);
                        return;
                    }
                    else
                    {
                        transform.DOJump(JumpLoc + Vector3.up, autoJumpForce, 1, autoJumpSpeed, false).OnComplete(() => { inParkour = false; rb.velocity = new Vector3(0f, 0f, 0f); });
                        return;
                    }
                }
                else
                {
                    if (lowestDistL < lowestDistJ)
                    {
                        SetLedge(LedgeLoc);
                        return;
                    }
                    else
                    {
                        transform.DOJump(JumpLoc + Vector3.up, autoJumpForce, 1, autoJumpSpeed, false).OnComplete(() => { inParkour = false; rb.velocity = new Vector3(0f, 0f, 0f); });
                        return;
                    }
                }
            }
            else if (LedgeLoc != null)
            {
                SetLedge(LedgeLoc);
                return;
            }
            else if (JumpLoc.magnitude < float.PositiveInfinity)
            {
                transform.DOJump(JumpLoc + Vector3.up, autoJumpForce, 1, autoJumpSpeed, false).OnComplete(() => { inParkour = false; rb.velocity = new Vector3(0f, 0f, 0f); }).SetEase(Ease.OutQuad);
                return;
            }

        }
    }
    private bool DisableWalkOff(Vector3 moveDirection)
    {
        RaycastHit rHit2;
        Vector3 moveDir = movedirection.normalized * 0.25f;
        if (!Physics.Raycast(transform.position + moveDir, Vector3.down, out rHit2, 1.5f, whatIsJumpable | whatIsGround | whatIsWall | ledgesLayer) && !Input.GetButton("Jump") && !Input.GetButtonDown("Jump"))
        {
            rb.velocity = new Vector3(0f, 0f, 0f);
            paladin.forward = moveDir;

            return false;
        }
        else
        {
            return true;
        }

    }
    private Vector3 AutoJump()
    {

        //Collider[] jumpSpots = Physics.OverlapBox(transform.position + 3.5f * paladin.forward + 4 * Vector3.down, new Vector3(10,10,10), paladin.rotation, whatIsJumpable);
        Collider[] jumpSpots = Physics.OverlapBox(transform.position + 3.5f * paladin.forward + 3 * Vector3.down, new Vector3(2f, 5f, 3.5f), paladin.rotation, whatIsJumpable);
        Collider chosen = null;
        float shortestDist = float.PositiveInfinity;
        Vector2 x = 0.01f * new Vector2(paladin.forward.x, paladin.forward.z);
        foreach (Collider j in jumpSpots)
        {
            j.GetComponent<MeshRenderer>().material = white;
            RaycastHit rHit2;
            Physics.Raycast(transform.position, Vector3.down, out rHit2, 3f);
            if (rHit2.collider != j && j.bounds.max.y - transform.position.y <= autoJumpHeight)
            {

                Vector3 a = j.ClosestPoint(transform.position) - (transform.position + 0.01f * paladin.forward);
                Vector2 y = new Vector2(a.x, a.z);
                float angle = (Mathf.Acos((Vector3.Dot(x, y)) / (x.magnitude * y.magnitude)));
                float distance = a.magnitude / Mathf.Cos(angle);
                j.GetComponent<MeshRenderer>().material = red;
                if (distance < shortestDist && angle < Mathf.PI * 0.5f)
                {
                    chosen = j;
                    shortestDist = distance;
                }
            }
        }
        if (chosen != null && (groundcheck || Time.time - ejectTime < 1.1f))
        {
            List<Vector2> cN = Corners2D(chosen);
            int closestInt = ClosestCorner(cN, XZVector2(transform.position));
            int plusOne = closestInt + 1;
            if (plusOne > 3) { plusOne = 0; }
            int minusOne = closestInt - 1;
            if (minusOne < 0) { minusOne = 3; }

            Vector2 tPA = ClosestPointOnLine(XZVector2(chosen.ClosestPoint(transform.position + paladin.forward)), cN[closestInt] + ((cN[plusOne] - cN[closestInt]) * 0.5f), cN[minusOne] - cN[closestInt]);
            Vector2 tPB = ClosestPointOnLine(XZVector2(chosen.ClosestPoint(transform.position + paladin.forward)), cN[closestInt] + ((cN[minusOne] - cN[closestInt]) * 0.5f), cN[plusOne] - cN[closestInt]);
            Vector3 pointA = new Vector3(tPA.x, chosen.bounds.max.y, tPA.y);
            Vector3 pointB = new Vector3(tPB.x, chosen.bounds.max.y, tPB.y);
            Vector3 changeV;
            if (Vector3.Distance(pointA, chosen.ClosestPoint(transform.position + paladin.forward)) < Vector3.Distance(pointB, chosen.ClosestPoint(transform.position + paladin.forward)))
            {
                //use pointA
                changeV = pointA;
            }
            else
            {
                //use pointB
                changeV = pointB;
            }


            Vector3 jumpPoint = chosen.ClosestPoint(transform.position + paladin.forward);
            jumpPoint = new Vector3(jumpPoint.x, chosen.bounds.max.y, jumpPoint.z);
            Vector3 movement = changeV - jumpPoint;
            //movement = new Vector3(chosen.transform.position.x, chosen.bounds.max.y, chosen.transform.position.z) - jumpPoint;
            if (movement.magnitude > 1)
            {
                movement = movement.normalized;
            }
            jumpPoint += movement;
            if (!Physics.CheckCapsule(jumpPoint + 1.5f * Vector3.up, jumpPoint + 0.6f * Vector3.up, 0.3f, whatIsGround | whatIsJumpable | whatIsWall | ledgesLayer))
            {
                Debug.Log("abc");
                return jumpPoint;
            }

            Vector3[] smallest = new Vector3[4];


            for (float f = 0; f < 3; f += 0.5f)
            {
                if (!Physics.CheckCapsule(jumpPoint + 1.5f * Vector3.up + (f * chosen.transform.forward), jumpPoint + 0.6f * Vector3.up + (f * chosen.transform.forward), 0.3f, whatIsGround | whatIsJumpable | whatIsWall | ledgesLayer) && smallest[0] == Vector3.zero && Physics.Raycast(jumpPoint + 0.5f * Vector3.up + (f * chosen.transform.forward), Vector3.down, 2f, whatIsJumpable))
                {
                    smallest[0] = jumpPoint + (f * chosen.transform.forward);
                }
                if (!Physics.CheckCapsule(jumpPoint + 1.5f * Vector3.up - (f * chosen.transform.forward), jumpPoint + 0.6f * Vector3.up - (f * chosen.transform.forward), 0.3f, whatIsGround | whatIsJumpable | whatIsWall | ledgesLayer) && smallest[1] == Vector3.zero && Physics.Raycast(jumpPoint + 0.5f * Vector3.up - (f * chosen.transform.forward), Vector3.down, 2f, whatIsJumpable))
                {
                    smallest[1] = jumpPoint - (f * chosen.transform.forward);
                }
                if (!Physics.CheckCapsule(jumpPoint + 1.5f * Vector3.up + (f * chosen.transform.right), jumpPoint + 0.6f * Vector3.up + (f * chosen.transform.right), 0.3f, whatIsGround | whatIsJumpable | whatIsWall | ledgesLayer) && smallest[2] == Vector3.zero && Physics.Raycast(jumpPoint + 0.5f * Vector3.up + (f * chosen.transform.right), Vector3.down, 2f, whatIsJumpable))
                {
                    smallest[2] = jumpPoint + (f * chosen.transform.right);
                }
                if (!Physics.CheckCapsule(jumpPoint + 1.5f * Vector3.up - (f * chosen.transform.right), jumpPoint + 0.6f * Vector3.up - (f * chosen.transform.right), 0.3f, whatIsGround | whatIsJumpable | whatIsWall | ledgesLayer) && smallest[3] == Vector3.zero && Physics.Raycast(jumpPoint + 0.5f * Vector3.up - (f * chosen.transform.right), Vector3.down, 2f, whatIsJumpable))
                {
                    smallest[3] = jumpPoint - (f * chosen.transform.right);
                }
            }
            int ind = 0;
            int num = 0;
            foreach (Vector3 g in smallest)
            {
                if (g != Vector3.zero)
                {
                    if (Vector3.Distance(transform.position, g) == Mathf.Min(Vector3.Distance(transform.position, smallest[0]), Vector3.Distance(transform.position, smallest[1]), Vector3.Distance(transform.position, smallest[2]), Vector3.Distance(transform.position, smallest[3])))
                    {
                        num = ind;
                    }
                    ind += 1;
                }
            }
            return smallest[num];
            // transform.position = jumpPoint + Vector3.up;
            //StartCoroutine(AutoJumpTo(jumpPoint));
            // aJump = true;
        }
        return Vector3.positiveInfinity;
    }
    private Collider CheckLedges()
    {
        float pullRange = 0;
        Collider[] ledges2 = null;
        List<Collider> ledgesList = new List<Collider>();
        Collider[] ledges = null;
        ; if (Time.time - ejectTime < 0.7)
        {
            ledges2 = Physics.OverlapBox(transform.position + (3f * paladin.forward), new Vector3(4, 3, 3), paladin.rotation, ledgesLayer); //get all colliders in ledge layer near player
        }
        else if ((!groundcheck && ledgeOn == null))
        {
            pullRange = 2f;
            ledges = Physics.OverlapBox(transform.position + Vector3.up + paladin.forward * (pullRange - 1), new Vector3(pullRange, pullRange, pullRange), paladin.rotation, ledgesLayer); //get all colliders in ledge layer near player
        }
        else if (groundcheck && ledgeOn == null)
        {
            ledges2 = Physics.OverlapBox(transform.position + 2 * Vector3.down + 4 * paladin.forward, new Vector3(ledgePullRange, 2f, 1f), paladin.rotation, ledgesLayer); //get all colliders in ledge layer near player
            pullRange = ledgePullRange;
            ledges = Physics.OverlapBox(transform.position + Vector3.up + paladin.forward * (pullRange - 1), new Vector3(pullRange, pullRange + 2, pullRange), paladin.rotation, ledgesLayer); //get all colliders in ledge layer near player
        }
        else if (ledgeOn != null)
        {
            ledges = Physics.OverlapBox(transform.position, new Vector3(3f, 5f, 1f), paladin.rotation, ledgesLayer);
        }

        Collider nearledge = null;
        if (ledges != null)
        {
            foreach (Collider j in ledges)
            {
                ledgesList.Add(j);
            }
        }
        if (ledges2 != null)
        {
            foreach (Collider k in ledges2)
            {
                ledgesList.Add(k);
            }
        }
        ledges = ledgesList.ToArray();
        Vector3 climbDirection = Input.GetAxisRaw("Vertical") * Vector3.up + Input.GetAxisRaw("Horizontal") * Vector3.right;
        foreach (Collider c in ledges)
        {
            float rotation = c.transform.rotation.eulerAngles.y;
            float playerRotation = paladin.rotation.eulerAngles.y;
            float totalAng = rotation + playerRotation;
            totalAng = totalAng % 180;
            if (Mathf.Abs(totalAng) > 90)
            {
                totalAng = 180 - totalAng;
            }
            float altAng = rotation + playerRotation + 90f;
            altAng = altAng % 180;
            if (Mathf.Abs(altAng) > 90)
            {
                altAng = 180 - altAng;
            }

            if (c.gameObject.transform.localScale.z == 0)
            {
                Debug.LogError("LEDGE WITH z == 0");
                c.gameObject.transform.localScale = new Vector3(c.gameObject.transform.localScale.x, c.gameObject.transform.localScale.y, 0.01f);
                return null;
            }
            if (c.gameObject.transform.localScale.x == 0)
            {
                Debug.LogError("LEDGE WITH x == 0");
                c.gameObject.transform.localScale = new Vector3(0.01f, c.gameObject.transform.localScale.y, c.gameObject.transform.localScale.z);
                return null;
            }

            c.GetComponent<MeshRenderer>().material = white;
            if (Time.time - ejectTime < 0.7f && c == lastLedgeOn)
            {
            }
            //  else if (!Physics.Linecast(transform.position,c.ClosestPoint(transform.position - 0.2f * transform.forward)))//Test that ledge is not out of players LOS
            else if (!Physics.Linecast(transform.position, c.ClosestPoint(transform.position) /*+ adjustPoint(c)*/))
            {
                if (ledgeOn != null)
                {
                    //Make sure the  ledge is in the same way as player input (above/below for w/s respectively)
                    //if W or A is held, then disallow same ledge or any ledge at same level. if they are not held then do not
                    if (climbDirection.magnitude != 0f && (((c.transform.position.y - (transform.position.y + 1)) / climbDirection.y > 0) || (c.transform.position.y - (transform.position.y + 1) < 0.1 && c.transform.position.y - (transform.position.y + 1) > -0.1)))
                    {
                        //   c.GetComponent<MeshRenderer>().material = blue;
                        if (c == ledgeOn && climbDirection.y != 0)
                        {
                        }
                        else if (nearledge == null)
                        {
                            nearledge = c;
                            c.GetComponent<MeshRenderer>().material = blue;
                        }
                        else
                        {
                            Vector3 pos = transform.position + Vector3.up + climbCheckMultiplier * climbDirection.x * transform.right;
                            if (Vector3.Distance(pos, c.ClosestPoint(pos)) < Vector3.Distance(pos, nearledge.ClosestPoint(pos)))
                            {
                                nearledge = c;
                            }
                        }
                    }

                }
                else
                {
                    if (Time.time - ejectTime < 0.7f)
                    {
                        c.GetComponent<MeshRenderer>().material = green;
                        if ((totalAng > -ejectAngleRange && totalAng < ejectAngleRange) || (altAng > -ejectAngleRange && altAng < ejectAngleRange))
                        {
                            c.GetComponent<MeshRenderer>().material = blue;
                            Vector3 a = c.ClosestPoint(transform.position) - (transform.position + 0.001f * paladin.forward);
                            Vector2 x = -0.001f * new Vector2(paladin.forward.x, paladin.forward.z);
                            Vector2 y = new Vector2(a.x, a.z);
                            float angle = (Mathf.Acos((Vector3.Dot(x, y)) / (x.magnitude * y.magnitude)));
                            if (angle > 1.1f)
                            {
                                if (nearledge == null)
                                {
                                    nearledge = c;
                                }
                                else
                                {
                                    if (Vector3.Distance(transform.position, c.ClosestPoint(transform.position)) < Vector3.Distance(transform.position, nearledge.ClosestPoint(transform.position)))
                                    {
                                        nearledge = c;
                                    }
                                }
                            }
                        }
                        //if ejected then only allow if rotation of the ledge is close to perpendicular to eject direction.
                    }
                    else
                    {
                        Vector3 a = c.ClosestPoint(transform.position) - (transform.position + 0.001f * paladin.forward);
                        Vector2 x = -0.001f * new Vector2(paladin.forward.x, paladin.forward.z);
                        Vector2 y = new Vector2(a.x, a.z);
                        float angle = (Mathf.Acos((Vector3.Dot(x, y)) / (x.magnitude * y.magnitude)));


                        if (angle > 1.1f)
                        {
                            if (nearledge == null)
                            {
                                nearledge = c;
                            }
                            else
                            {
                                if (Vector3.Distance(transform.position, c.ClosestPoint(transform.position)) < Vector3.Distance(transform.position, nearledge.ClosestPoint(transform.position)))
                                {
                                    nearledge = c;
                                }
                            }
                        }
                    }
                }
            }
            else { }
        }

        if (nearledge != null)
        {
            nearledge.GetComponent<MeshRenderer>().material = red;
            return nearledge;
        }
        else
        {
            return null;
        }
    }
    private void SetLedge(Collider coll)
    {
        if (ledgeOn == null)
        {
            paladin.SendMessage("AttachToLedge");
        }
        Vector3 onLine = Vector3.zero;
        List<Vector2> corners = Corners2D(coll);
        Vector2 closest = Vector2.positiveInfinity;
        int closInt = 1000;
        for (int i = 0; i < 4; i++)
        {
            if (Vector2.Distance(XZVector2(transform.position), corners[i]) < Vector2.Distance(XZVector2(transform.position), closest))
            {
                closest = corners[i];
                closInt = i;
            }
        }

        int plusOne = closInt + 1;
        int minusOne = closInt - 1;
        if (plusOne > 3) { plusOne = 0; }
        if (minusOne < 0) { minusOne = 3; }
        //find the two sides. find which perp to each side is closer to the paladin.forward. find offset ammoutn
        Vector3 closeP = coll.ClosestPoint(transform.position);
        Vector3 adjust = new Vector3(0f, 0f, 0f);
        Vector2 sideA = (corners[plusOne] - corners[closInt]).normalized;
        Vector2 sideB = (corners[minusOne] - corners[closInt]).normalized;
        if (XZVector2(coll.ClosestPoint(transform.position)) == closest)
        {
            Vector2 perp1 = FindPerp(sideA);
            Vector2 perp2 = FindPerp(sideB);
            Vector2 lookpoint;
            bool seeA = !Physics.Linecast(transform.position, new Vector3(closest.x, coll.transform.position.y, closest.y) + 0.6f * new Vector3(sideA.x, 0f, sideA.y), whatIsGround | whatIsWall | whatIsSurroundings | whatIsJumpable);
            bool seeB = !Physics.Linecast(transform.position, new Vector3(closest.x, coll.transform.position.y, closest.y) + 0.6f * new Vector3(sideB.x, 0f, sideB.y), whatIsGround | whatIsWall | whatIsSurroundings | whatIsJumpable);
            if (!seeA && seeB)
            {
                lookpoint = (ClosestPointOnLine(XZVector2(transform.position), corners[closInt], (corners[minusOne] - corners[closInt])));
                onLine = (corners[minusOne] - corners[closInt]);
                transform.LookAt(new Vector3(lookpoint.x, transform.position.y, lookpoint.y));
                adjust = new Vector3(sideB.x, 0f, sideB.y).normalized * 0.32f;
                //autoselectright
            }
            else if (seeA && !seeB)
            {
                lookpoint = (ClosestPointOnLine(XZVector2(transform.position), corners[closInt], (corners[plusOne] - corners[closInt])));
                onLine = (corners[plusOne] - corners[closInt]);
                transform.LookAt(new Vector3(lookpoint.x, transform.position.y, lookpoint.y));
                adjust = new Vector3(sideA.x, 0f, sideA.y).normalized * 0.32f;
                //autoselectfwrd
            }
            else if (seeA && seeB)
            {
                if (Mathf.Abs(Mathf.Atan2(perp1.x, perp1.y) - Mathf.Atan2(paladin.forward.x, paladin.forward.z)) > Mathf.Abs(Mathf.Atan2(perp2.x, perp2.y) - Mathf.Atan2(paladin.forward.x, paladin.forward.z)))
                {
                    lookpoint = (ClosestPointOnLine(XZVector2(transform.position), corners[closInt], (corners[minusOne] - corners[closInt])));
                    transform.LookAt(new Vector3(lookpoint.x, transform.position.y, lookpoint.y));
                    onLine = (corners[minusOne] - corners[closInt]);
                }
                else
                {
                    lookpoint = (ClosestPointOnLine(XZVector2(transform.position), corners[closInt], (corners[plusOne] - corners[closInt])));
                    transform.LookAt(new Vector3(lookpoint.x, transform.position.y, lookpoint.y));
                    onLine = (corners[plusOne] - corners[closInt]);
                }
                transform.LookAt(new Vector3(lookpoint.x, transform.position.y, lookpoint.y));
                Vector2 totalV = corners[closInt] - lookpoint;
                adjust = new Vector3(totalV.x, 0f, totalV.y).normalized * 0.32f;
            }
            else if (!seeB && !seeA)
            {
                inParkour = false;
                return;
            }
        }
        else
        {
            transform.LookAt(closeP);
        }
        bool onSmallSide = false;
        float playerR = Mathf.Floor(transform.rotation.eulerAngles.y % 180);
        float ledgeR = Mathf.Floor(coll.transform.rotation.eulerAngles.y % 180);
        if (playerR == ledgeR)
        {
            if (coll.transform.localScale.x < 0.5f)
            {
                adjust = adjust.normalized * coll.transform.localScale.x * 0.5f;
                onSmallSide = true;
            }
        }
        else
        {
            if (coll.transform.localScale.z < 0.5f)
            {
                adjust = adjust.normalized * coll.transform.localScale.z * 0.5f;
                onSmallSide = true;
            }
        }

        transform.rotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0);
        RaycastHit rHit5;
        Physics.Raycast(transform.position + Vector3.up, closeP - transform.position + Vector3.up, out rHit5, 3f);

        //check that point is not obscured. if it is, then change point
        float moveInput = Input.GetAxisRaw("Horizontal");
        Vector3 moveP1 = closeP + Vector3.down + adjust - transform.forward * 0.5f;

        if (Physics.CheckCapsule(moveP1 + 0.5f * Vector3.up, moveP1 + 0.5f * Vector3.down, 0.3f, whatIsWall | whatIsJumpable | whatIsGround | whatIsSurroundings))
        {
            if (onLine == Vector3.zero)
            {
                float dist1 = Vector3.Distance(closeP, ClosestPointOnLine(closeP, corners[closInt], corners[closInt] - corners[minusOne]));
                float dist2 = Vector3.Distance(closeP, ClosestPointOnLine(closeP, corners[closInt], corners[closInt] - corners[plusOne]));
                if (dist1 < dist2)
                {
                    onLine = corners[closInt] - corners[minusOne];
                }
                else
                {
                    onLine = corners[closInt] - corners[plusOne];
                }
            }
            barkSphere.position = moveP1 + onLine;
        }
        if (closeP.y > transform.position.y)
        {
            //paladin.SendMessage("climbUp");
        }
        Vector3 pointToGo = closeP + Vector3.down + adjust - transform.forward * ledgeHangMulti;

        if (groundcheck)
        {
            //final =0.72
            //max reached = 0.95

            RaycastHit rHit8;
            if (ledgeOn == null && closeP.y - transform.position.y > 3f && Physics.Raycast(transform.position, transform.forward, out rHit8, 6f, whatIsWall | whatIsJumpable))
            {
                Vector3[] path = new Vector3[5];
                path[0] = transform.position;
                path[1] = transform.position + rHit8.distance * 0.5f * transform.forward;
                path[2] = rHit8.point - (0.5f * transform.forward);
                path[3] = path[2] + Vector3.up;
                path[4] = path[2] + 3 * Vector3.up;
                transform.DOPath(path, 1, PathType.CatmullRom).OnComplete(() => { inParkour = false; rb.velocity = new Vector3(0f, 0f, 0f); transform.DOJump(closeP + Vector3.down + adjust - transform.forward * 0.5f, autoJumpForce, 1, autoJumpSpeed, false).OnComplete(() => { inParkour = false; rb.velocity = new Vector3(0f, 0f, 0f); }); });
                Debug.Log("pathing");
            }
            else if (!Physics.CheckBox(coll.transform.position + Vector3.down, coll.bounds.extents + Vector3.up, coll.transform.rotation, whatIsWall | whatIsJumpable) && !onSmallSide)
            {
                //   Swing(closeP + Vector3.down + adjust - transform.forward * 0.5f);
                Debug.Log("1");
                transform.DOMove(pointToGo, autoJumpSpeed, false).OnComplete(() => { inParkour = false; rb.velocity = new Vector3(0f, 0f, 0f); });
            }
            else
            {
                Debug.Log("2");
                transform.DOJump(pointToGo, autoJumpForce, 1, autoJumpSpeed, false).OnComplete(() => { inParkour = false; rb.velocity = new Vector3(0f, 0f, 0f); });
            }
        }
        else if (!Physics.CheckBox(coll.transform.position + Vector3.down, coll.bounds.extents + Vector3.up, coll.transform.rotation, whatIsWall | whatIsJumpable) && !onSmallSide)
        {
            Debug.Log("3");
            //   Swing(closeP + Vector3.down + adjust - transform.forward * 0.5f);
            transform.DOMove(pointToGo, autoJumpSpeed, false).OnComplete(() => { inParkour = false; rb.velocity = new Vector3(0f, 0f, 0f); });
        }
        else
        {
            Debug.Log("4");
            transform.DOMove(pointToGo, autoJumpSpeed, false).OnComplete(() => { inParkour = false; rb.velocity = new Vector3(0f, 0f, 0f); });
        }
        ledgeOn = coll;
        ledgeGrabbed = true;

    }
    private void Swing(Vector3 moveP)
    {
        Debug.Log("f");
        if (Vector3.Distance(transform.position, moveP) < 1.5f && Input.GetButton("Jump"))
        {
            DOTween.KillAll();
            SwingLeap(moveP);
            Debug.Log("Cancel");
        }
        else if (Vector3.Distance(transform.position, moveP) > 1.5f)
        {
            Swing(moveP);
            //transform.DOMove(moveP,0.2f,false).OnComplete(() => { Swing(moveP); });
        }
        else
        {
            return;
        }
    }
    private void SwingLeap(Vector3 moveP)
    {
        if (Input.GetButtonUp("Jump"))
        {
            Debug.Log("leap");
        }
        else
        {

        }

        //ADDD CODE HERE FOR SWING LEPAIGN
    }

    private void Slide()
    { 

    }
    private void GravCheck()
    {
        if (ledgeGrabbed || poleClimbing)
        {
            rb.useGravity = false;

        }
        else
        {
            rb.useGravity = !OnSlope();

        }
    }
    private bool OnSlope()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit, 1.2f, whatIsGround | whatIsJumpable | whatIsWall | ledgesLayer))
        {
            float angleOfSlope = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angleOfSlope < maxSlopeAngle && angleOfSlope != 0f;
        }

        return false;

    }
    private void Jump()
    {
        if (groundcheck)
        {

            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

            if (OnSlope())
            {
                rb.AddForce((transform.up * jumpforce) + (Vector3.up * 10f), ForceMode.Impulse);
            }
            else
            {
                rb.AddForce(transform.up * jumpforce, ForceMode.Impulse);
            }
            groundcheck = false;
            inAir = true;
        }
    }

    private void ResetJump()
    {
        inAir = false;
    }
    private void ParkourReset()
    {
        inParkour = false;
    }
    private void Move(float multiplier)
    {
        if (!poleClimbing && ledgeOn == null)
        {
            forwardangle = target.transform.rotation.eulerAngles.y;
            if (!Input.GetMouseButton(1) && !poleClimbing && !ledgeGrabbed && !swinging)
            {
                transform.rotation = Quaternion.Euler(0f, forwardangle, 0f);
            }
            float horizontalinput = Input.GetAxis("Horizontal");
            float verticalinput = Input.GetAxis("Vertical");
            movedirection = transform.forward * verticalinput + transform.right * horizontalinput;
            RaycastHit rHit9;
            Physics.SphereCast(transform.position, 0.34f, Vector3.down, out rHit9, 0.86f, whatIsGround | whatIsJumpable | whatIsWall | ledgesLayer);
            if (groundcheck)
            {
                Vector3 movingDir = Input.GetAxisRaw("Horizontal") * transform.right + Input.GetAxisRaw("Vertical") * transform.forward;
                try
                {
                    if (rHit9.transform.localScale.x < 0.3f || rHit9.transform.localScale.z < 0.3f)
                    {
                        headLookGuide.transform.position = transform.position + 0.5f * Vector3.up + transform.forward;
                        List<Vector2> beamC = Corners2D(rHit9.collider);
                        int closestInt = ClosestCorner(beamC, XZVector2(rHit9.collider.gameObject.transform.position + movingDir));
                        int plusOne = closestInt + 1;
                        if (plusOne > 3) { plusOne = 0; }
                        int minusOne = closestInt - 1;
                        if (minusOne < 0) { minusOne = 3; }
                        Vector3 beamMoveDirection = Vector3.zero;
                        bool check = Input.GetAxisRaw("Vertical") != 0 || Input.GetAxisRaw("Horizontal") != 0;
                        if (check)
                        {
                            if (Vector2.Distance(beamC[closestInt], beamC[plusOne]) < 0.3f)
                            {
                                float an1 = Vector2.Angle(XZVector2(movingDir), beamC[closestInt] - beamC[plusOne]);
                                beamMoveDirection = new Vector3(beamC[closestInt].x - beamC[minusOne].x, 0, beamC[closestInt].y - beamC[minusOne].y);
                                if (an1 < 45)
                                {
                                    beamMoveDirection = beamMoveDirection.normalized * (100 - (Vector2.Angle(XZVector2(movingDir), beamC[closestInt] - beamC[minusOne]))) * 0.01f;
                                }
                                else
                                {
                                    //    paladin.rotation = Quaternion.Euler(0, 30, 0);
                                    beamMoveDirection = Vector3.zero;
                                }
                            }
                            else
                            {
                                float an2 = Vector2.Angle(XZVector2(movingDir), beamC[closestInt] - beamC[plusOne]);
                                beamMoveDirection = new Vector3(beamC[closestInt].x - beamC[plusOne].x, 0, beamC[closestInt].y - beamC[plusOne].y);
                                if (an2 < 45)
                                {
                                    beamMoveDirection = beamMoveDirection.normalized * (100 - (Vector2.Angle(XZVector2(movingDir), beamC[closestInt] - beamC[plusOne]))) * 0.01f;
                                }
                                else
                                {
                                    paladin.rotation = Quaternion.Euler(0, 30, 0);
                                    beamMoveDirection = Vector3.zero;
                                }
                            }
                            rb.AddForce(beamMoveDirection * 5f * multiplier * moveSpeed * Time.deltaTime, ForceMode.Force);
                        }
    ;
                    }
                    else if (DisableWalkOff(movedirection))
                    {
                        if (movedirection.magnitude != 0)
                        {

                        }
                        if (OnSlope())
                        {
                            rb.AddForce(getSlopeDirection() * 5f * multiplier * moveSpeed * Time.deltaTime, ForceMode.Force);

                            if (rb.velocity.y > 0) { rb.AddForce(Vector3.down * 10f, ForceMode.Force); }
                        }
                        else
                        {
                            rb.AddForce(movedirection.normalized * 5f * multiplier * moveSpeed * Time.deltaTime, ForceMode.Force);
                        }
                    }
                }
                catch { Debug.Log("Moveerror"); }
            }
            else if (!groundcheck)
            {
                rb.AddForce(movedirection.normalized * multiplier * airMultiplier * moveSpeed * Time.deltaTime, ForceMode.Force);
            }
        }
        else if (ledgeOn != null)
        {
            //climbing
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
    private Vector2 IntersectPointV2(Vector2 linePoint, Vector2 lineDir, Vector2 line2Point, Vector2 line2Dir)
    {
        float mu = (line2Point.y * line2Dir.x + line2Dir.y * linePoint.x - line2Dir.y * line2Point.x - linePoint.y * line2Dir.x) / (line2Dir.x * lineDir.y - line2Dir.y * lineDir.x);
        return linePoint + lineDir * mu;
    }
    private Vector2 FindPerp(Vector2 lineDir)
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
        return perp;
    }
    private void SpeedControl()
    {
        if (groundcheck)
        {
            rb.drag = groundDrag;
        }
        else
        {
            rb.drag = 0;
        }
        int speedMax;
        if (Input.GetKey("left shift"))
        {
            speedMax = 7;
        }
        else
        {
            speedMax = 3;
        }
        Vector3 currspeed = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        if (OnSlope() && rb.velocity.magnitude > speedMax)
        {
            rb.velocity = rb.velocity.normalized * speedMax;
        }
        else if (currspeed.magnitude > speedMax)
        {
            Vector3 limitedspeed = currspeed.normalized * speedMax;
            rb.velocity = new Vector3(limitedspeed.x, rb.velocity.y, limitedspeed.z);
        }
    }
    private Vector3 getSlopeDirection()
    {
        return Vector3.ProjectOnPlane(movedirection, slopeHit.normal).normalized;
    }
    private List<Vector2> Corners2D(Collider collider)
    {
        float ang = collider.transform.rotation.eulerAngles.y;
        if (ang > 180) { ang = 360 - ang; }
        else if (ang > 90) { ang = 180 - ang; }
        else if (ang > 0) { ang = 180 - ang; }
        ang = Mathf.PI * ang / 180f;
        Vector2 maxP = transform.position;
        Vector2 minP = transform.position;
        float xLedgeAmount = collider.gameObject.transform.localScale.x * 0.5f;
        float zLedgeAmount = collider.gameObject.transform.localScale.z * 0.5f;
        float hyp = Mathf.Sqrt(xLedgeAmount * xLedgeAmount + zLedgeAmount * zLedgeAmount);
        float y = Mathf.Atan2(zLedgeAmount, xLedgeAmount);
        float angA = Mathf.Abs(ang) + y;
        float angB = Mathf.Abs(ang) - y;
        List<Vector2> corners = new List<Vector2>();
        corners.Add(new Vector2(collider.transform.position.x, collider.transform.position.z) + new Vector2(Mathf.Cos(angA) * hyp, Mathf.Sin(angA) * hyp));
        corners.Add(new Vector2(collider.transform.position.x, collider.transform.position.z) - new Vector2(Mathf.Cos(angB) * hyp, Mathf.Sin(angB) * hyp));
        corners.Add(new Vector2(collider.transform.position.x, collider.transform.position.z) - new Vector2(Mathf.Cos(angA) * hyp, Mathf.Sin(angA) * hyp));
        corners.Add(new Vector2(collider.transform.position.x, collider.transform.position.z) + new Vector2(Mathf.Cos(angB) * hyp, Mathf.Sin(angB) * hyp));
        return corners;
    }
    private int ClosestCorner(List<Vector2> corners, Vector2 pos)
    {
        float closestDis = float.PositiveInfinity;
        int closestNum = 100000;
        int count = 0;
        foreach (Vector2 C in corners)
        {
            if (Vector2.Distance(pos, C) < closestDis)
            {
                closestDis = Vector2.Distance(pos, C);
                closestNum = count;
            }
            count += 1;
        }
        return closestNum;
    }
    private bool PlusOrMinus(float number, float target, float range)
    {
        if (number + range > target && number - range < target)
        {
            return true;
        }
        return false;
    }
    private Vector3 adjustPoint(Collider coll)
    {
        List<Vector2> corners = Corners2D(coll);
        Vector2 closest = Vector2.positiveInfinity;
        int closInt = 1000;
        for (int i = 0; i < 4; i++)
        {
            if (Vector2.Distance(XZVector2(transform.position), corners[i]) < Vector2.Distance(XZVector2(transform.position), closest))
            {
                closest = corners[i];
                closInt = i;
            }
        }
        int plusOne = closInt + 1;
        int minusOne = closInt - 1;
        if (plusOne > 3) { plusOne = 0; }
        if (minusOne < 0) { minusOne = 3; }
        //find the two sides. find which perp to each side is closer to the paladin.forward. find offset ammoutn
        Vector3 closeP = coll.ClosestPoint(transform.position);
        Vector3 adjust = new Vector3(0f, 0f, 0f);
        Vector2 sideA = (corners[plusOne] - corners[closInt]).normalized;
        Vector2 sideB = (corners[minusOne] - corners[closInt]).normalized;
        if (XZVector2(coll.ClosestPoint(transform.position)) == closest)
        {
            Vector2 perp1 = FindPerp(sideA);
            Vector2 perp2 = FindPerp(sideB);
            Vector2 lookpoint;
            if (Physics.Linecast(transform.position, new Vector3(closest.x, coll.transform.position.y, closest.y) + 0.6f * new Vector3(sideA.x, 0f, sideA.y)) && (!Physics.Linecast(transform.position, new Vector3(closest.x, coll.transform.position.y, closest.y) + 0.6f * new Vector3(sideB.x, 0f, sideB.y))))
            {
                lookpoint = (ClosestPointOnLine(XZVector2(transform.position), corners[closInt], (corners[minusOne] - corners[closInt])));
                //transform.LookAt(new Vector3(lookpoint.x, transform.position.y, lookpoint.y));
                adjust = new Vector3(sideB.x, 0f, sideB.y).normalized * 0.32f;

                //autoselectright
            }
            else if (!Physics.Linecast(transform.position, new Vector3(closest.x, coll.transform.position.y, closest.y) + 0.6f * new Vector3(sideA.x, 0f, sideA.y)) && (Physics.Linecast(transform.position, new Vector3(closest.x, coll.transform.position.y, closest.y) + 0.6f * new Vector3(sideB.x, 0f, sideB.y))))
            {
                lookpoint = (ClosestPointOnLine(XZVector2(transform.position), corners[closInt], (corners[plusOne] - corners[closInt])));
                //  transform.LookAt(new Vector3(lookpoint.x, transform.position.y, lookpoint.y));
                adjust = new Vector3(sideA.x, 0f, sideA.y).normalized * 0.32f;

                //autoselectfwrd
            }
            else if ((!Physics.Linecast(transform.position, new Vector3(closest.x, coll.transform.position.y, closest.y) + 0.6f * new Vector3(sideA.x, 0f, sideA.y)) && (!Physics.Linecast(transform.position, new Vector3(closest.x, coll.transform.position.y, closest.y) + 0.6f * new Vector3(sideB.x, 0f, sideB.y)))))
            {
                if (Mathf.Abs(Mathf.Atan2(perp1.x, perp1.y) - Mathf.Atan2(paladin.forward.x, paladin.forward.z)) > Mathf.Abs(Mathf.Atan2(perp2.x, perp2.y) - Mathf.Atan2(paladin.forward.x, paladin.forward.z)))
                {
                    lookpoint = (ClosestPointOnLine(XZVector2(transform.position), corners[closInt], (corners[minusOne] - corners[closInt])));
                    transform.LookAt(new Vector3(lookpoint.x, transform.position.y, lookpoint.y));
                }
                else
                {
                    lookpoint = (ClosestPointOnLine(XZVector2(transform.position), corners[closInt], (corners[plusOne] - corners[closInt])));
                    //transform.LookAt(new Vector3(lookpoint.x, transform.position.y, lookpoint.y));
                }
                Vector2 totalV = corners[closInt] - lookpoint;
                adjust = new Vector3(totalV.x, 0f, totalV.y).normalized * 0.32f;
            }
        }
        float playerR = Mathf.Floor(transform.rotation.eulerAngles.y % 180);
        float ledgeR = Mathf.Floor(coll.transform.rotation.eulerAngles.y % 180);
        if (playerR == ledgeR)
        {
            if (coll.transform.localScale.x < 0.5f)
            {
                adjust = adjust.normalized * coll.transform.localScale.x * 0.5f;
            }
        }
        else
        {
            if (coll.transform.localScale.z < 0.5f)
            {
                adjust = adjust.normalized * coll.transform.localScale.z * 0.5f; Debug.Log("u r a ho");
            }
        }
        return adjust;
    }
    public Vector3 CloseClosestPoint(Collider coll, Vector3 pos, Vector3 dir)
    {
        float lowest = float.PositiveInfinity;
        Vector3 point = transform.position;
        for (float x = 0; x < 7; x += 0.2f)
        {
            if (Vector3.Distance(coll.ClosestPoint(pos + x * dir), pos + x * dir) < lowest)
            {
                point = coll.ClosestPoint(pos + x * dir);
                lowest = Vector3.Distance(coll.ClosestPoint(pos + x * dir), pos + x * dir);
            }
        }
        return point;
    }
}
