using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;  // Dùng cho Button

public class MainMenu : MonoBehaviour
{
    [Header("UI Buttons")]
    [SerializeField] private Button playButton;    // Nút Play
    [SerializeField] private Button guideButton;   // Nút Guide
    [SerializeField] private Button exitButton;    // Nút Exit

    private void Start()
    {
        // === NÚT PLAY: Chuyển sang Level_1 ===
        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners(); // Xóa listener cũ (tránh lỗi)
            playButton.onClick.AddListener(PlayGame);
        }

        // === NÚT GUIDE: Mở màn hình hướng dẫn (chuyển sang scene Guide) ===
        if (guideButton != null)
        {
            guideButton.onClick.RemoveAllListeners();
            guideButton.onClick.AddListener(ShowGuide);
        }

        // === NÚT EXIT: Thoát game ===
        if (exitButton != null)
        {
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(QuitGame);
        }
    }

    // Hàm khi nhấn Play
    private void PlayGame()
    {
        Debug.Log("Bắt đầu trò chơi! Đang chuyển sang Level_1...");
        SceneManager.LoadScene("Level1");  // Tên scene Level_1 của em
    }

    // Hàm khi nhấn Guide (chuyển sang scene Guide)
    private void ShowGuide()
    {
        Debug.Log("Mở màn hình hướng dẫn! Đang chuyển sang Guide...");
        SceneManager.LoadScene("Guide");  // Tên scene Guide (cần tạo sau)
    }

    // Hàm khi nhấn Exit
    private void QuitGame()
    {
        Debug.Log("Thoát game!");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;  // Thoát trong Editor
#else
        Application.Quit();  // Thoát build
#endif
    }
}