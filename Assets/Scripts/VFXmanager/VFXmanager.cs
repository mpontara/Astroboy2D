using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Pontara.Core.Singleton;

public class VFXmanager : Singleton<VFXmanager>
{

    public enum VFXtype
    {
        JUMP,
        VAGALUME
    }

    public List<VFXmanagerSetup> fvxSetups;

    public void PlayVFXbyType(VFXtype vfxType, Vector3 position)
    {
        foreach (var i in fvxSetups)
        {
            if(i.vfxType == vfxType)
            {
                var item = Instantiate(i.prefab);
                item.transform.position = position;
                Destroy(item.gameObject, 3f);
                break;
            }
            
        }

    }

}

[System.Serializable]
public class VFXmanagerSetup 
{
    public VFXmanager.VFXtype vfxType;
    public GameObject prefab;
}