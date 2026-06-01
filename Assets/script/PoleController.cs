using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UIElements.Experimental;

public class PoleController : MonoBehaviour
{
    public static float[] dispos = {0,0,0};
    public List<DiskController> disks = new List<DiskController>();
    public Transform topPoint;
    private Renderer rend;
    public GameObject pivot;
    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    public bool CanPlace(DiskController disk)
    {
        if (disks.Count == 0) return true;
        return disk.size < disks[disks.Count - 1].size;
    }

    public void AddDisk(DiskController disk)
    {
        disks.Add(disk);
        //disk.transform.position = topPoint.position;
        float q=dispos[3-disks.Count];
        disk.transform.position = new Vector3(topPoint.position.x,pivot.transform.position.y- dispos[3-disks.Count], topPoint.position.z);
        //Debug.Log("hanman"+disk.transform.position);
        disk.isHeld = false;
    }
    void Update()
    {
        
    }
    public void RemoveDisk(DiskController disk)
    {
        if (disks.Contains(disk)) disks.Remove(disk);
    }

    public DiskController PeekTop()
    {
        if (disks.Count == 0) return null;
        return disks[disks.Count - 1];
    }

    public void Highlight(bool valid)
    {
        rend.material.color = valid ? Color.green : Color.red;
    }

    public void ResetColor()
    {
        rend.material.color = Color.white;
    }
}
