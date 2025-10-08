using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class Items : MonoBehaviour
{
    // Want to move to database eventually.
    // Item Text file is formatted like so: ID,Type(if "Weapon" then),subtype(e.g. melee,ranged),name,dmg,range,atkspeed             NO CAPS


    string filePath = @"C:\Unity Project\First3dGame\Assets\Weapons.txt";
    public string[] items;
    public float fnuasfd;
    List<string> itemList;
    void Start()
    {
        items = File.ReadAllLines(filePath);
        itemList = new List<string>(items);
        Invoke("WeaponStatSet", 0.3f);
    }
    
    void WeaponStatSet()
    {
        foreach (var t in itemList)
        {
            string[] stats = t.Split(',');
            if (float.Parse(stats[0]) == PlayerInfo.heldWeaponID)
            {
                PlayerInfo.heldWeaponType = stats[2];
                PlayerInfo.heldWeaponName = stats[3];
                PlayerInfo.heldWeaponDmg = float.Parse(stats[4]);
                PlayerInfo.heldWeaponRange = float.Parse(stats[5]);
                PlayerInfo.heldWeaponAtkSpeed = float.Parse(stats[6]);
            }
        }
    }
    void Update()
    {
    }
}
