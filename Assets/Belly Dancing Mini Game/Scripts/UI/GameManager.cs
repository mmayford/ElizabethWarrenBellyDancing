using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameManager
{
    public static List<string> Scores = new List<string> { "F", "D", "C", "B", "A", "A++" };

    public static int bestScore = 0;

    public static int currentScore = 0;

    public static SongScriptableObject selectedSong;

    public static bool isCreative;

}
