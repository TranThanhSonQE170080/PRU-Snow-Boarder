using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    private int gems = 0;
    private int score = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddGem()
    {
        gems++;
        score += 100;
        UnityEngine.Debug.Log("Gem: " + gems + " | Score: " + score);  // ← SỬA RỒI!
    }

    public int GetGems() { return gems; }
    public int GetScore() { return score; }

    public void Reset()
    {
        gems = 0;
        score = 0;
    }
}