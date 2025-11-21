using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CreativeSceneManager : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (BDInputScript.is1Pressed)
        {
            SceneManager.LoadScene(6);
        }
    }
}
