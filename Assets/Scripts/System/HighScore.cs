using UnityEngine;

/// <summary>
/// Persists the best score between sessions using PlayerPrefs.
/// </summary>
public static class HighScore
{
    public static int Get()
    {
        return PlayerPrefs.GetInt(GameConstants.HighScoreKey, 0);
    }

    /// <summary>Stores the score only if it beats the record.</summary>
    /// <returns>True when a new record was set.</returns>
    public static bool TrySet(int score)
    {
        if (score <= Get())
        {
            return false;
        }

        PlayerPrefs.SetInt(GameConstants.HighScoreKey, score);
        PlayerPrefs.Save();
        return true;
    }
}
