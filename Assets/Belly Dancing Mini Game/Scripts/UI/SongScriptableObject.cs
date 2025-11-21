using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSong", menuName = "ScriptableObjects/Song")]
public class SongScriptableObject : ScriptableObject
{
    public string songName;
    public string songArtist;
    public AudioClip audioClip;
    public int bpm;
    public float lengthInMinutes;

}
