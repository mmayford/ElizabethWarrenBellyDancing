using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class BDButtonsScript: MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject startPage;
    public TMP_Text songTitle;
    public TMP_Text difficulty;
    public AudioSource audioObj;

    public bool isMusicSelection = false;
    public SongScriptableObject defaultSong;

    public void Awake()
    {
        // Set the default song if this is the music selection scene
        if (isMusicSelection && defaultSong != null)
        {
            SelectSong(defaultSong);
        }
    }
    // Start is called before the first frame update
    public void GoToStartPage()
    {
        mainMenu.SetActive(false);
        startPage.SetActive(true);
    }
    public void BackToMainMenu()
    {
        mainMenu.SetActive(true);
        startPage.SetActive(false);
    }
    public void BackToHome()
    {
        SceneManager.LoadScene(0);
    }
    public void StartMusicSelection(bool isCreative)
    {
        GameManager.isCreative = isCreative;
        SceneManager.LoadScene(1);
    }

    //public void StartCompetetive()
    //{
    //    SceneManager.LoadScene(3); 
    //}
    //public void StartCreative()
    //{
    //    SceneManager.LoadScene(4);
    //}
    public void LoadRules()
    {
        if (GameManager.isCreative)
        {
            SceneManager.LoadScene(6); // load creative controls
        }
        else
        {
            SceneManager.LoadScene(2); //load rules first
        }
    }
    public void StartSong()
    {
        if (GameManager.isCreative)
        {
            SceneManager.LoadScene(4);
        }
        else
        {
            SceneManager.LoadScene(3);
        }
    }
    public void Exit()
    {
        Debug.Log("quit");
        Application.Quit();
    }

    public void SelectSong(SongScriptableObject song)
    {
        songTitle.text = song.songName + " by " + song.songArtist;

        if(song.bpm < 100)
            difficulty.text = "Difficulty: Easy";
        else if(song.bpm < 150)
            difficulty.text = "Difficulty: Medium";
        else
            difficulty.text = "Difficulty: Hard";

        audioObj.clip = song.audioClip;
        audioObj.time = 60f * song.lengthInMinutes / 2; // Start the song halfway through
        audioObj.Play();

        GameManager.selectedSong = song;
    }
}
