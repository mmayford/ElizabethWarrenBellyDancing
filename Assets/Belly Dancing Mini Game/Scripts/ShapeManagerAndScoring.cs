using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ShapeManagerAndScoring : MonoBehaviour
{
    public static List<string> Scores = new List<string> { "Fail", "Bad", "Okay", "Good", "Great", "Perfect" };
    public static List<Color> scoreColors = new List<Color> { Color.red, new Color(1f, 0.1f, 0f), Color.yellow, new Color(0.3f, 1f, 0f), new Color(0f, 1f, 0.1f), new Color(0f, 1f, 0.1f) };
    public float perfectScoreCutoff = 0.15f;
    public float greatScoreCutoff = 0.3f;
    public float goodScoreCutoff = 0.5f;
    public float okayScoreCutoff = 0.8f;
    public float badScoreCutoff = 1f;

    public Image fill;
    public ParticleSystem coinParticleSystem;
    public AudioSource chime;
    public AudioSource wrong;
    public CameraShake cameraShakeScript;
    public TMP_Text scoreText;
    public LineRenderer lineRenderer;
    public LineRenderer arrowRenderer;
    public LineRenderer outlineRenderer;
    public LineRenderer arrowOutlineRenderer;
    public GameObject hipsTarget;
    public float maxRadius = 1f;
    public float minRadius = 1f;

    Shape shape;
    int bpm;
    float songLengthMin;

    int maxScore;
    float minPassed = 0;
    int scoreIndex = 0;
    int totalScore = 0;
    int numScoreCounted = 0;
    float halfBPM;
    float timeSinceLastBeat = 0f;
    float currentRawScore = 0f;
    int pointsAdded = 0;
    bool drawShape = true; // only draw shape on every other beat
    Color color;


    //test:
    //float angle = 0f;
    //float time = 0f;

    void Start()
    {
        if (GameManager.selectedSong != null)
        {
            bpm = GameManager.selectedSong.bpm;
            songLengthMin = GameManager.selectedSong.lengthInMinutes;
        }
        else
        {
            bpm = 97; // default value if no song is selected
            songLengthMin = 1.67f; // default value if no song is selected
        }

        if (bpm == 0) { bpm = 97; }
        if (songLengthMin == 0) { songLengthMin = 1f; }

        halfBPM = bpm / 2f;

        fill.fillAmount = 0f; // reset fill amount
        
        maxScore = Mathf.FloorToInt(songLengthMin * halfBPM * 5f / 2f); // max score is 5 points per beat, multiplied by the number of beats in the song divided by 2 (because we only draw shapes every other beat)

        float randomRadius = Random.Range(minRadius, maxRadius);
        shape = new Circle(lineRenderer, arrowRenderer, outlineRenderer, arrowOutlineRenderer, lineRenderer.gameObject.transform.position, Vector3.up, randomRadius, true, 60f / halfBPM);
    }


    void Update()
    {
        CheckSceneChange();

        CheckPoint(hipsTarget.transform.position); // check the current position of the hips target and add it to the score

        timeSinceLastBeat += Time.deltaTime;

        if (timeSinceLastBeat >= 60f / halfBPM)
        {

            drawShape = !drawShape; // toggle drawing the shape every other beat

            if(drawShape)
            {
                ComputeScore(); // score computed from last beat
                CreateRandomShape(); // start fading in a new shape
            }
            else
            {
                shape.ClearShape(60f / halfBPM); // waits for half a beat and then clears the shape for the rest of the beat
                scoreText.text = ""; // clear the score text
            }
            Reset();
            minPassed += (1 / halfBPM);
        }
    }

    // Switch scenes if the song is over or if the player presses 1
    void CheckSceneChange()
    {
        if (minPassed >= songLengthMin)
        {
            GameManager.currentScore = totalScore / numScoreCounted;
            if (GameManager.currentScore > GameManager.bestScore)
            {
                GameManager.bestScore = GameManager.currentScore;
            }
            SceneManager.LoadScene(5); // load the end scene if the song is over
            return;
        }
        //TestHipMovement(); //test
        if (BDInputScript.is1Pressed)
        {
            SceneManager.LoadScene(2); // go back to rules
            return;
        }
    }

    void CreateRandomShape()
    {
        // create a new shape
        float randomRadius = Random.Range(minRadius, maxRadius);
        int randomShape = Random.Range(0, 2);
        bool clockwise = Random.Range(0, 2) == 1; // 0 = counter-clockwise, 1 = clockwise

        switch (randomShape)
        {
            case 0:
                shape = new Circle(lineRenderer, arrowRenderer, outlineRenderer, arrowOutlineRenderer, lineRenderer.gameObject.transform.position, Vector3.up, randomRadius, clockwise, 60f / halfBPM);
                break;
            case 1:
                shape = new Circle(lineRenderer, arrowRenderer, outlineRenderer, arrowOutlineRenderer, lineRenderer.gameObject.transform.position, Vector3.forward, randomRadius, clockwise, 60f / halfBPM);
                break;
            //case 2:
            //    shape = new Hourglass(lineRenderer, arrowRenderer, outlineRenderer, arrowOutlineRenderer, lineRenderer.gameObject.transform.position, Vector3.forward, randomRadius, clockwise, 60f / halfBPM);
            //    break;
            default:
                // Fallback to Circle if something goes wrong
                Debug.LogWarning("Random shape selection failed");
                break;
        }
    }

    //Add points to raw score each frame
    void CheckPoint(Vector3 targetObjectPosition)
    {
        //if(drawShape)
        //{
        //    return; // don't add points if the shape is currently being drawn
        //}

        // Give the player a 1/5th of the time to react to the new shape
        //bool switching = timeSinceLastBeat >= 0.2f * 60f / halfBPM;
        float distance = shape.DistanceToPoint(targetObjectPosition, drawShape);

        // Dont add points if method returns -1
        if (distance < 0f)
        {
            return;
        }

        currentRawScore += distance;
        pointsAdded++;
    }

    void ComputeScore()
    {
        numScoreCounted++;
        float percentComplete = shape.PercentCompleted();

        if (shape.WrongDirection() || percentComplete < 0.6f)
        {
            scoreIndex = 0;
            SetScore();
            return;
        }

        float finalScore = currentRawScore / pointsAdded;

        switch (finalScore)
        {
            case float n when (n <= perfectScoreCutoff):
                scoreIndex = 5;
                //color = new Color(0f, 1f, 0.1f);
                break;
            case float n when (n <= greatScoreCutoff):
                scoreIndex = 4;
                //color = new Color(0f, 1f, 0.1f);
                break;
            case float n when (n <= goodScoreCutoff):
                scoreIndex = 3;
                //color = new Color(0.1f, 1f, 0f);
                break;
            case float n when (n <= okayScoreCutoff):
                scoreIndex = 2;
                //color = Color.yellow;
                break;
            case float n when (n <= badScoreCutoff):
                //color = new Color(1f, 0.1f, 0f);
                scoreIndex = 1;
                break;
            default:
                //color = Color.red;
                scoreIndex = 0;
                break;
        }
        
        if(percentComplete < 0.8f && scoreIndex > 0)
        {
            scoreIndex--; // if the shape is not completed, lower the score by one
        }

        SetScore(); // set the score based on the score index
    }

    void SetScore(){

        AudioVisualFeedback();
        totalScore += scoreIndex;
        scoreText.text = Scores[scoreIndex];
        scoreText.color = scoreColors[scoreIndex];

        float percentIncrease = scoreIndex / (float)maxScore;
        fill.fillAmount += percentIncrease;
    }

    void AudioVisualFeedback()
    {
        if (scoreIndex > 2)
        {
            coinParticleSystem.Emit(scoreIndex * 2); // increase particle emission based on score
            chime.time = 1f;
            chime.Play();
        }
        else if (scoreIndex < 2)
        {
            cameraShakeScript.start = true;
            wrong.Play();
        }
    }

    // Resets all the values after each beat
    void Reset()
    {
        pointsAdded = 0;
        currentRawScore = 0f;
        timeSinceLastBeat = 0f;
        scoreIndex = 0;

        //test
        //angle = 0f;
    }

    //forcefully moves the hips in a perfect target to check if it gets a perfect score
    //void TestHipMovement()
    //{
    //    time += Time.deltaTime;

    //    int segments = 50; // number of segments in the circle

    //    //move hipsTarget in a circle
    //    if (time >= 60f / halfBPM / segments)
    //    {

    //        time = 0f;
    //        float x = Mathf.Sin(Mathf.Deg2Rad * angle) * radius;
    //        float z = Mathf.Cos(Mathf.Deg2Rad * angle) * radius;

    //        hipsTarget.transform.position = new Vector3(x, 0, z) + transform.position;


    //        angle += (360f / segments);
    //    }
    //}

}