using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;
using System.Collections;

public class AudioTransition : MonoBehaviour
{
    public AudioMixerSnapshot snapshot;
    public float transitionTime = .1f;
    
    public void MakeTransition()
    {
            snapshot.TransitionTo(transitionTime);
        
    }


}
