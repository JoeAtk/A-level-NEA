using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class PlayerInfo : MonoBehaviour
{
    string filePath = @"C:\Unity Project\First3dGame\Assets\PlayerInformation.txt";
    public string[] info;
    string[] infoEntries;
    public List<string> infor;
    public static float health;
    public static float mana;
    public static float stamina;
    public static float heldWeaponID;
    public static string heldWeaponType;
    public static string heldWeaponName;
    public static float heldWeaponDmg;
    public static float heldWeaponRange;
    public static float heldWeaponAtkSpeed;
    public static float itemSlot2Held;
    public static string invString;  //4 didgit number (id) followed by 2 digit nummbe(count/amounmt held)
    public float entryNum;
    public static bool cursorLock;
    void Start()
    {
        info = File.ReadAllLines(filePath);

        foreach(var line in info)
        {
            infoEntries = line.Split(':');
            infor.Add(infoEntries[1]);
        }
        health = float.Parse(infor[0]);
        mana = float.Parse(infor[1]);
        stamina = float.Parse(infor[2]);
        heldWeaponID = float.Parse(infor[3]);
        invString = infor[4];

    }

    void OnApplicationQuit()
    {
        info[0] = $"health:{health}";
        info[1] = $"stamina:{stamina}";
        info[2] = $"mana:{mana}";
        File.WriteAllLines(filePath, info);
    }
    void  LockCursor()
    {
        if (cursorLock)
        {
           // Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
           // Cursor.lockState = CursorLockMode.None;
        }
    }
    void Update()
    {
        LockCursor();
    }
}
