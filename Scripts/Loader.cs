using UnityEngine;
using UnityEngine.SceneManagement;

public static class Loader
{
    public enum Sence
    {
        GameMenuSence,
        LoadingSence,
        GameSence
    }
    private static Sence targetSence;
    public static void Load(Sence target)
    {
        Time.timeScale = 1;
        targetSence = target;
        SceneManager.LoadScene((int)Sence.LoadingSence);
    }
    public static void LoadBack()
    {
        SceneManager.LoadScene((int)targetSence);
    }
}
