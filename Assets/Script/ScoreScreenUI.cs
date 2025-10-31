using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
// (Giả sử bạn vẫn giữ 'using System.Diagnostics;' ở đây)

public class ScoreScreenUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI gemText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] Button menuButton;

    void Start()
    {
        // === BẢO VỆ NULL CHO TEXT & BUTTON ===
        if (gemText == null || scoreText == null || menuButton == null)
        {
            // SỬA LỖI: Chỉ rõ là dùng Debug của UnityEngine
            UnityEngine.Debug.LogError("ScoreScreenUI: Thiếu UI! Kéo GemText, ScoreText, MenuButton vào Inspector!");
            return;
        }

        // === TỰ ĐỘNG TẠO SCOREMANAGER NẾU THIẾU ===
        if (ScoreManager.instance == null)
        {
            GameObject managerObj = new GameObject("GameManager");
            managerObj.AddComponent<ScoreManager>();
        }

        // HIỂN THỊ ĐIỂM
        gemText.text = "GEMS: " + ScoreManager.instance.GetGems();
        scoreText.text = "SCORE: " + ScoreManager.instance.GetScore();

        // RESET ĐIỂM
        ScoreManager.instance.Reset();

        // NÚT VỀ MENU
        menuButton.onClick.RemoveAllListeners();
        menuButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));
    }
}