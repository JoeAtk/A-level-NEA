using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mana : MonoBehaviour
{
    List<TreeInstance> treeInitialArray = new List<TreeInstance>();
    Collider[] treecol;
    public float treeNum;
    public float absorbRadius = 15f;
    public LayerMask whatIsSurroundings;
    public Terrain terrain;
    List<TreeInstance> instancesTmp = new List<TreeInstance>();
    void Start()
    {
        for (int d = terrain.terrainData.treeInstances.Length-1; d >= 0; d--)
        {
            treeInitialArray.Add(terrain.terrainData.treeInstances[d]);
        }
        
    }

    void Update()
    {
        treeNum = 0;
        treecol = Physics.OverlapSphere(transform.position,absorbRadius,whatIsSurroundings);
        foreach (var collider in treecol)
        {
            treeNum += 1f;
        }
        if (Input.GetKeyDown("m"))
        {
            TreePlace.treeDestroy = true;
           // deleteneartrees();
        }
    }

    void deleteneartrees()
    {
        instancesTmp.Clear();
        for (int d = terrain.terrainData.treeInstances.Length - 1; d >= 0; d--)
        {
            var treeInstancePos = terrain.terrainData.treeInstances[d].position;
            var localPos = new Vector3(treeInstancePos.x * terrain.terrainData.size.x, treeInstancePos.y * terrain.terrainData.size.y, treeInstancePos.z * terrain.terrainData.size.z);
            var worldPos = Terrain.activeTerrain.transform.TransformPoint(localPos);
            if (Vector3.Distance(worldPos,transform.position)>absorbRadius)
            {
                instancesTmp.Add(terrain.terrainData.GetTreeInstance(d));
            }
            else
            {
                TreePlace.treeDestroy = true;
            }
        }

        terrain.terrainData.treeInstances = instancesTmp.ToArray();
    }

    void OnApplicationQuit()
    {
        terrain.terrainData.treeInstances = treeInitialArray.ToArray();
    }
}
