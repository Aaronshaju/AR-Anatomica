using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Array to hold the audio clips
    public AudioClip[] audioClips = new AudioClip[7]; // Assuming you have 7 audio clips

    // Audio source component
    private AudioSource audioSource;

    private void Start()
    {
        // Get the AudioSource component attached to this GameObject
        audioSource = GetComponent<AudioSource>();
    }

    // Method to play audio clip based on index
    public void PlayAudioClip(int index)
    {
        // Check if the index is valid
        if (index >= 0 && index < audioClips.Length)
        {
            // Play the audio clip corresponding to the index
            audioSource.clip = audioClips[index];
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("Invalid audio clip index.");
        }
    }
}