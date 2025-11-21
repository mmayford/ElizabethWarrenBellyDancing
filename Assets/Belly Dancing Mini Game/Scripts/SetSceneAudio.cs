using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetSceneAudio : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if (GameManager.selectedSong == null)
        {
            return;
        }
        AudioSource audioSource = GetComponent<AudioSource>();
        audioSource.clip = GameManager.selectedSong.audioClip;
        audioSource.Play();
    }
}
