using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartPartTouchAudio : MonoBehaviour
{
    public AudioManager audioManager;
    public int audioClipIndex; // Assign the index corresponding to the desired audio clip

    private void OnMouseDown()
    {
        if (audioManager != null)
        {
            audioManager.PlayAudioClip(audioClipIndex);
        }
    }
}