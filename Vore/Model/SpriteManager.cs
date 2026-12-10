
using Raylib_cs;

public class SpriteManager
{
    /*Sprites and Textures*/
    public static Texture2D playerSprite;
    public static Texture2D wallSprite;
    public static Texture2D foodSprite;
    public static Texture2D enemySprite;

    public static bool isLoaded = false;

    /* Assets are copied next to the executable, so the game works from any folder */
    private static string AssetPath(string fileName) =>
        Path.Combine(AppContext.BaseDirectory, "Assets", fileName);

    public static void LoadSprites()
    {
        if (!isLoaded)
        {
            playerSprite = Raylib.LoadTexture(AssetPath("ThirdPlayer.png"));
            wallSprite = Raylib.LoadTexture(AssetPath("Wall3.png"));
            foodSprite = Raylib.LoadTexture(AssetPath("BlueFood.png"));
            enemySprite = Raylib.LoadTexture(AssetPath("EnemyPlayer.png"));
            isLoaded = true;
        }
    }

    public static void UnloadSprites()
    {
        if (isLoaded)
        {
            Raylib.UnloadTexture(playerSprite);
            Raylib.UnloadTexture(wallSprite);
            Raylib.UnloadTexture(foodSprite);
            Raylib.UnloadTexture(enemySprite);
            isLoaded = false;
        }
    }
}