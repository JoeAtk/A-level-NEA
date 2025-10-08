using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using TMPro;
using Unity.UI;

public class Inventory : MonoBehaviour
{
    string filePath = @"C:\Unity Project\First3dGame\Assets\Items.txt";
    public string[] allItems;
    public bool inventoryActive;
    RectTransform inv;
    public List<string> invItemNumbers;
    string[] invTempArray;
    public List<string> items;
    public List<string> hasItems;
    public List<string> itemIndex;
    public TextMeshProUGUI invText;
    public string selectedMenu;
    public GameObject toolTip;
    public TextMeshProUGUI toolTipTextComponent;
    private RectTransform invTransform;
    public bool inInv;
    public bool inEq;
    public bool inSkills;
    public int toolTipIndex;
    public float mousex;
    public float mousey;
    bool menuSwap;
    public RectTransform skTree;
    string invStringCheck;

    void Start()
    {
        invTransform = invText.GetComponent<RectTransform>();
        allItems = File.ReadAllLines(filePath);
        inv = GetComponent<RectTransform>();
        invTempArray = PlayerPrefs.GetString("inventory").Split(',');
        foreach (var l in invTempArray)
        {
            invItemNumbers.Add(l);
        }
        Invoke("LoadInventory", 0.2f);
        Invoke("WriteInvText", 0.4f);


        invStringCheck = PlayerPrefs.GetString("inventory");
    }
    private void WriteInvText()
    {
        for (int i = 0; i < hasItems.Count; i++)
        {
            invText.text += hasItems[i] + "<br>";
        }
    }

 
    private void LoadInventory()
    {
        for (int g = invItemNumbers.Count - 1; g >= 0; g--)
        {
            if (float.Parse(invItemNumbers[g].Substring(4, 2)) > 0)
            {
                for (int i = allItems.Length - 1; i >= 0; i--)
                {
                    if (float.Parse(allItems[i].Substring(0, 4)) == float.Parse(invItemNumbers[g].Substring(0, 4)))
                    {
                        hasItems.Add($"{(allItems[i].Split(','))[2]} x {float.Parse(invItemNumbers[g].Substring(4, 2))}");
                        itemIndex.Add(allItems[i].Substring(0, 4));  //List of index of item in allitems list, i.e. top inv item index = stored at 0 of this list
                    }
                }
            }
        }
    }

    void Update()
    {
        if(invStringCheck != PlayerPrefs.GetString("inventory")) 
        {
            
        }
        mousex = Input.mousePosition.x;
        mousey = Input.mousePosition.y;
        ActiveCheck();
        if (inventoryActive)
        {
            inv.anchoredPosition3D = new Vector3(0, 0, 0);
        }
        else
        {
            inv.anchoredPosition3D = new Vector3(-1930f, 0, 0);
        }

        if(inventoryActive)
        {
            if (inInv)
            {
               // SetToolTip(SelectedInvItem());

            }
            else if (inEq)
            {
  
            }
            else if (inSkills)
            {

            }
        }
        MenuSwap();
    }
    private void Pickup()
    {
        if (Input.GetKeyDown("o"))
        {
            Collider[] vegetation = Physics.OverlapSphere(transform.position, 10f);
            foreach(Collider x in vegetation)
            {
                if(x.gameObject.tag == "mushroom")
                {
                    Debug.Log("shroom");
                }
            }
        }
    }
    private void MenuSwap()
    {
        if (menuSwap)
        {
            menuSwap= false;
            if(inInv)
            {
                invTransform.anchoredPosition3D = new Vector3(-150, 263,0);
                skTree.anchoredPosition3D = new Vector3(-2000, 0, 0);
            }
            else if(inEq)
            {
                invTransform.anchoredPosition3D = new Vector3(-2000, 100, 0);
                skTree.anchoredPosition3D = new Vector3(-2000, 0, 0);
            }
            else if(inSkills)
            {
                invTransform.anchoredPosition3D = new Vector3(-2000, 100, 0);
                skTree.anchoredPosition3D = new Vector3(960, 540, 0);
                
            }
        }
    }

    private int SelectedInvItem()
    {
        if (Input.mousePosition.x > 260 && Input.mousePosition.x <500)
        {
            if (Input.mousePosition.y < 1010 && Input.mousePosition.y > 980)
            {
                return int.Parse(itemIndex[0]) - 1;
            }
            else if (Input.mousePosition.y < 960 && Input.mousePosition.y > 940)
            {
                return int.Parse(itemIndex[1]) -1 ;
            }
            else if (Input.mousePosition.y < 920 && Input.mousePosition.y > 900)
            {
                return int.Parse(itemIndex[2]) - 1;
            }
            else
            {
                return 10000;
            }
        }
        else
        {
            return 10000;
        }
    }
    public void CheckButon()
    {
        Debug.Log("hello");
    }
    public void SetInv()
    {
        inEq = false;
        inSkills = false;
        inInv = true;
        menuSwap = true;
        Debug.Log("SetInv");
    }
    public void SetEq()
    {
        inEq = true;
        inSkills = false;
        inInv = false;
        menuSwap = true;
        Debug.Log("SetEq");
    }
    public void SetSkills()
    {
        inEq = false;
        inSkills = true;
        inInv = false;
        menuSwap = true;
        Debug.Log("SetSkills");
    }
    private void SetToolTip(int x)
    {
        if(x < 5000)
        {
            toolTip.transform.position = Input.mousePosition;
            toolTipTextComponent.text = allItems[x].Split(',')[3];
        }
        else
        {
            toolTip.transform.position = new Vector2(0f,0f);
        }
    }

    private void ActiveCheck()
    {
        if (Input.GetButtonDown("Inventory"))
        {
            if (inventoryActive)
            {
                Cursor.lockState = CursorLockMode.Locked;
                inventoryActive = false;
                PlayerInfo.cursorLock = true;
                Time.timeScale = 1f;
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                inventoryActive = true;
                PlayerInfo.cursorLock = false;
                Time.timeScale = 0.01f;
            }
        }

    }

    private void loadInv()
    {

    }

    /*
     * load inv on start
     * when playerprefs changes:
     * reload it.
     * 
     */

    private void OnApplicationQuit()
    {

    }
}







