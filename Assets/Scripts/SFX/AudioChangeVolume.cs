using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;
using System.Collections;

public class AudioChangeVolume : MonoBehaviour
{
    public AudioMixer group;
    public string floatParam = "MyExposedParam";
    
    public void ChangeValue(float f)
    {
       group.SetFloat(floatParam, f);
        
    }


}
