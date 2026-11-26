/// <summary>
/// Named constants for tags, PlayerPrefs keys and scene names.
/// Avoids repeating string literals across the project (UF5 good practices).
/// </summary>
public static class GameConstants
{
    public const string PlayerTag = "Player";
    public const string GroundTag = "Ground";

    public const string HighScoreKey = "HighScore";
    public const string Level2UnlockedKey = "Level2Unlocked";

    public const string MenuScene = "MenuPrincipal";
    public const string Level1Scene = "Level1";
    public const string Level2Scene = "Level2";
    public const string GameOverScene = "GameOver";
}
