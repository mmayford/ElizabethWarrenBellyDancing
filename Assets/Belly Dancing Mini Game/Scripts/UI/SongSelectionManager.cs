using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SongSelectionManager : MonoBehaviour
{
    public SongScriptableObject song; 
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<TMP_Text>().text = song.songName;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
