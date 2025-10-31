using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [SerializeField] float loadDelay = 1f;
    [SerializeField] ParticleSystem finishEffect;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            finishEffect.Play();
            if (GetComponent<AudioSource>() != null)
                GetComponent<AudioSource>().Play();

            // TỰ ĐỘNG NHẬN BIẾT LEVEL
            string currentScene = SceneManager.GetActiveScene().name;

            if (currentScene == "Level1")
            {
                Invoke("LoadLevel2", loadDelay);
            }
            else if (currentScene == "Level2")
            {
                Invoke("LoadScoreScreen", loadDelay + 0.5f);  // Level2 delay lâu hơn
            }
        }
    }

    void LoadLevel2()
    {
        SceneManager.LoadScene("Level2");
    }

    void LoadScoreScreen()
    {
        SceneManager.LoadScene("ScoreScreen");
    }
}