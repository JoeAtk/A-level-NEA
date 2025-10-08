using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CurrentWeapon : MonoBehaviour
{
    public string currentWeapon = "";
    public Sprite bow;
    public Sprite sword;
    void Start()
    {
    }

    void Update()
    {
        weapontype();
        if (currentWeapon == "Shortsword")
        {
            gameObject.GetComponent<Image>().sprite = sword;
        }
        else if (currentWeapon == "Bow")
        {
            gameObject.GetComponent<Image>().sprite = bow;
        }

    }
    void weapontype()
    {
        if (Input.GetKeyDown("1"))
        {
            currentWeapon = "Shortsword";
        }else if (Input.GetKeyDown("2"))
        {
            currentWeapon = "Bow";
        }
    }
}
