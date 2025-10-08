using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreePlace : MonoBehaviour
{
    int cloneCount;
    public LayerMask whatIsSurroundings;
    public Transform player;
    public Vector3 playerQuadrant = new Vector3(0f,0f,0f);
    public float playerQuadNum;
    public Vector3 tempPos;
    public bool quadChange;
    bool checkingPos;
    public GameObject treeCollider;
    public TerrainData tData;
    List<Vector3> treeWorldPos = new List<Vector3>();
    public static bool treeDestroy;
    bool destroyedClone;
    List<TreeInstance> treesq1 = new List<TreeInstance>();  // q1 = 0 - 300x 0 - 300z q9 = 600-900 x and z
    List<TreeInstance> treesq2 = new List<TreeInstance>();
    List<TreeInstance> treesq3 = new List<TreeInstance>();
    List<TreeInstance> treesq4 = new List<TreeInstance>();
    List<TreeInstance> treesq5 = new List<TreeInstance>();
    List<TreeInstance> treesq6 = new List<TreeInstance>();
    List<TreeInstance> treesq7 = new List<TreeInstance>();
    List<TreeInstance> treesq8 = new List<TreeInstance>();
    List<TreeInstance> treesq9 = new List<TreeInstance>();
    List<Vector3> treesq1Positions = new List<Vector3>();
    List<Vector3> treesq2Positions = new List<Vector3>();
    List<Vector3> treesq3Positions = new List<Vector3>();
    List<Vector3> treesq4Positions = new List<Vector3>();
    List<Vector3> treesq5Positions = new List<Vector3>();
    List<Vector3> treesq6Positions = new List<Vector3>();
    List<Vector3> treesq7Positions = new List<Vector3>();
    List<Vector3> treesq8Positions = new List<Vector3>();
    List<Vector3> treesq9Positions = new List<Vector3>();
    float xq = 0f;
    float zq = 0f;

    void Start()
    {
        SetTreeQuadrants();
        LoadColliders();
        SetPlayerQuadNum();
    }

    void Update()
    {
        if (!checkingPos)
        {
            Invoke("PlayerPos", 1f);
            checkingPos = true;
        }
        if (treeDestroy)
        {
           SetTreeQuadrants();
           LoadColliders();
           deleteneartrees();
            treeDestroy = false;
        }
        if (quadChange)
        {
            LoadColliders();
            SetPlayerQuadNum();
            quadChange = false;
        }

   
    }

    void deleteneartrees()
    {
        //instancesTmp.Clear();
        var clones = GameObject.FindGameObjectsWithTag("clone");
        for (int d = tData.treeInstances.Length - 1; d >= 0; d--)
        {
            if (Physics.Raycast(player.position, player.forward, 10f, whatIsSurroundings))
            {
                
            }
           // var treeInstancePos = terrain.terrainData.treeInstances[d].position;
           // var localPos = new Vector3(treeInstancePos.x * terrain.terrainData.size.x, treeInstancePos.y * terrain.terrainData.size.y, treeInstancePos.z * terrain.terrainData.size.z);
           // var worldPos = Terrain.activeTerrain.transform.TransformPoint(localPos);
         //   if (Vector3.Distance(worldPos, transform.position) > absorbRadius)
          //  {
          //      instancesTmp.Add(terrain.terrainData.GetTreeInstance(d));
         //   }
          //  else
          //  {
          //      TreePlace.treeDestroy = true;
           // }
        }

       // terrain.terrainData.treeInstances = instancesTmp.ToArray();
    }

    private void LoadColliders()  //Load when tree is destroyed.
    {

        var clones = GameObject.FindGameObjectsWithTag("clone");
        foreach (var c in clones)
        {
            Destroy(c);
            Debug.Log("d");
        }
        
        if (playerQuadrant.x == 0 && playerQuadrant.z == 0)
        {
         
            for (int i = treesq1Positions.Count - 1; i >= 0; i--)
            {
                var clone = Instantiate(treeCollider, treesq1Positions[i], Quaternion.identity);
                clone.gameObject.tag = "clone";
            }
            cloneCount = treesq1Positions.Count;
        }
        else if (playerQuadrant.x == 1 && playerQuadrant.z == 0)
        {
            
        }
        else if (playerQuadrant.x == 2 && playerQuadrant.z == 0)
        {

        }
        else if (playerQuadrant.x == 0 && playerQuadrant.z == 1)
        {

        }
        else if (playerQuadrant.x == 1 && playerQuadrant.z == 1)
        {

        }
        else if (playerQuadrant.x == 2 && playerQuadrant.z == 1)
        {

        }
        else if (playerQuadrant.x == 0 && playerQuadrant.z == 2)
        {

        }
        else if (playerQuadrant.x == 1 && playerQuadrant.z == 0)
        {
            
        }
        else if (playerQuadrant.x == 2 && playerQuadrant.z == 0)
        {

        }
    }
    private void PlayerPos()
    {
        tempPos = new Vector3(Mathf.Floor(player.position.x / 300f), 0f, Mathf.Floor(player.position.z / 300f));
        if (tempPos == playerQuadrant)
        {
            quadChange = false;
        }else
        {
            quadChange = true;
        }
        playerQuadrant= tempPos;
        checkingPos= false;
    }
    private void SetTreeQuadrants()  //divide terrain into 9 quadrants. seperate each tree with tag. If player in same quadrant as tree add coll
    {
        treeWorldPos.Clear();
        treesq1.Clear();
        treesq2.Clear();
        treesq3.Clear();
        treesq4.Clear();
        treesq5.Clear();
        treesq6.Clear();
        treesq7.Clear();
        treesq8.Clear();
        treesq9.Clear();
        treesq1Positions.Clear();
        treesq2Positions.Clear();
        treesq3Positions.Clear();
        treesq4Positions.Clear();
        treesq5Positions.Clear();
        treesq6Positions.Clear();
        treesq7Positions.Clear();
        treesq8Positions.Clear();
        treesq9Positions.Clear();
        for (int d = tData.treeInstances.Length - 1; d >= 0; d--)
        {
            var treeInstancePos = tData.treeInstances[d].position;
            var localPos = new Vector3(treeInstancePos.x * tData.size.x, treeInstancePos.y * tData.size.y, treeInstancePos.z *tData.size.z);
            var worldPos = Terrain.activeTerrain.transform.TransformPoint(localPos);
            treeWorldPos.Add(worldPos);
        }

        for(int g = tData.treeInstances.Length - 1; g >= 0; g--)
        {
            xq = 0f;
            zq = 0f;
            switch (treeWorldPos[g].x)
            {
                   case < 300:
                    xq = 1f;
                    break;

                   case <600:
                    xq = 2f;
                    break;

                   default:
                    xq = 3f;
                    break;
            }
            switch (treeWorldPos[g].z)
            {
                case < 300:
                    zq = 1f;
                    break;

                case < 600:
                    zq = 2f;
                    break;

                default:
                    zq = 3f;
                    break;
            }

            switch (zq + xq)
            {
                case 2:
                    treesq1.Add(tData.treeInstances[g]);
                    treesq1Positions.Add(treeWorldPos[g]);
                    break;

                case 3:
                    if (xq == 2)
                    {
                        treesq2.Add(tData.treeInstances[g]);
                        treesq2Positions.Add(treeWorldPos[g]);
                    }
                    else
                    {
                        treesq4.Add(tData.treeInstances[g]);
                        treesq4Positions.Add(treeWorldPos[g]);
                    }
                    break;

                case 4:
                    if (xq == 1)
                    {
                        treesq7.Add(tData.treeInstances[g]);
                        treesq7Positions.Add(treeWorldPos[g]);
                    }
                    else if(xq == 2)
                    {
                        treesq5.Add(tData.treeInstances[g]);
                        treesq5Positions.Add(treeWorldPos[g]);
                    }
                    else
                    {
                        treesq3.Add(tData.treeInstances[g]);
                        treesq3Positions.Add(treeWorldPos[g]);
                    }
                    break;

                case 5:
                    if (xq == 2)
                    {
                        treesq8.Add(tData.treeInstances[g]);
                        treesq8Positions.Add(treeWorldPos[g]);
                    }
                    else
                    {
                        treesq6.Add(tData.treeInstances[g]);
                        treesq6Positions.Add(treeWorldPos[g]);
                    }
                    break;

                default:
                    treesq9.Add(tData.treeInstances[g]);
                    treesq9Positions.Add(treeWorldPos[g]);
                    break;
            }
        }

    }

    private void SetPlayerQuadNum()
    {
        if (playerQuadrant.x == 0 && playerQuadrant.z == 0)
        {
            playerQuadNum = 1f;
        }
        else if (playerQuadrant.x == 1 && playerQuadrant.z == 0)
        {
            playerQuadNum = 2f;
        }
        else if (playerQuadrant.x == 2 && playerQuadrant.z == 0)
        {
            playerQuadNum = 3f;
        }
        else if (playerQuadrant.x == 0 && playerQuadrant.z == 1)
        {
            playerQuadNum = 4f;
        }
        else if (playerQuadrant.x == 1 && playerQuadrant.z == 1)
        {
            playerQuadNum = 5f;
        }
        else if (playerQuadrant.x == 2 && playerQuadrant.z == 1)
        {
            playerQuadNum = 6f;
        }
        else if (playerQuadrant.x == 0 && playerQuadrant.z == 2)
        {
            playerQuadNum = 7f;
        }
        else if (playerQuadrant.x == 1 && playerQuadrant.z == 0)
        {
            playerQuadNum = 8f;
        }
        else if (playerQuadrant.x == 2 && playerQuadrant.z == 0)
        {
            playerQuadNum = 9f;
        }
    }
   
}
