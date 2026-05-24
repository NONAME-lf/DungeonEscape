using UnityEngine;

public static class GameState
{
    public static float playerHP = 100f;
    public static bool hasShield = false;
    public static bool isFirstRoom = true;

    public static void Reset()
    {
        playerHP = 100f;
        hasShield = false;
        isFirstRoom = true;
    }
}