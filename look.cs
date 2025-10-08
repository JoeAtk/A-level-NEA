using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class look : MonoBehaviour
{
    public float xsens;
    public float ysens;
    public Transform t;
    public float xrotation;
    public float yrotation;
    bool rotate;
    public Vector3 offset;
    public float offsetYDefault;
    public float rotation;
    public float smoothSpeed = 0.125f;
    public bool crouchCamSet;
    private bool stopLook;
    public float startingCamRad;
    public float camCircleRad;
    public float yChangeAmount;
    bool lockV;
    float divi;
    bool turning;
    Vector3 turnAnchor;
    bool locked;
    Vector3 targetEnemy;

    public CombatV2 combScript;
    public Transform refLookObj;
    void Start()
    {
        offsetYDefault = offset.y;
        camCircleRad = startingCamRad;
    }
    void Update()
    {   
        divi = 1f;
        if (CombatV2.lockView)
        {
            divi = 0.2f;
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            stopLook = !stopLook;
        }
        rotation = transform.rotation.eulerAngles.y;
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime* xsens * divi;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * ysens * divi;
        yrotation += mouseX;
        xrotation -= mouseY;
        xrotation = Mathf.Clamp(xrotation, -30f, 30f);


        locked = SetCombatLock();

        if (!locked)
        {
            transform.rotation = Quaternion.Euler(xrotation, yrotation, 0f);
        }
        rotation = transform.rotation.eulerAngles.y;
    
    }

    private bool SetCombatLock()
    {
        CombatV2 cv2 =  combScript.GetComponent<CombatV2>();
        if (cv2.cLock)
        {
            targetEnemy = cv2.targetEnemy.GetComponentInChildren<Collider>().transform.position;
            transform.DOLookAt(targetEnemy + Vector3.up,0.4f);
            return true;
        }
        return false;
    }
    private void AddYOffsetNums()
    {
        camCircleRad = startingCamRad + cosdegrees(transform.rotation.eulerAngles.x) * yChangeAmount;
    }

    public void TurnChange(Vector3 turnA)
    {
        turning = !turning;
        turnAnchor = turnA;
    }

    float sindegrees(float angle)
    {
        return Mathf.Sin(angle * Mathf.PI / 180f);
    }
    float cosdegrees(float angle)
    {
        return Mathf.Cos(angle * Mathf.PI / 180f);
    }
    void LateUpdate()
    {
        Vector3 target = t.position - 2.6f * transform.forward + 1.8f * Vector3.up;
        if (locked)
        {
            target = t.position + 2f * (t.position-targetEnemy).normalized + 2f * Vector3.up + transform.right;
        }/*else if (turning)
        {
            target = turnAnchor - 2.6f * transform.forward + 1.8f * Vector3.up; ;
        }*/

        transform.position = Vector3.Lerp(transform.position,target, smoothSpeed);
    }
    private Vector2 XZVector2(Vector3 original)
    {
        return new Vector2(original.x, original.z);
    }
}