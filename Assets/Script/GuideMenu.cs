using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GuideMenu : MonoBehaviour
{
    [SerializeField] Button backButton;

    void Start()
    {
        // NÚT BACK → VỀ MAINMENU
        if (backButton != null)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));
        }
    }
}