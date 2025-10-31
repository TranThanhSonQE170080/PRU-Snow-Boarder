using UnityEngine;

public class Gem : MonoBehaviour
{
    [SerializeField] ParticleSystem collectEffect;  // Tùy chọn

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // THU THẬP GEM + 100 ĐIỂM
            ScoreManager.instance.AddGem();

            // HIỆU ỨNG (nếu có)
            if (collectEffect != null)
            {
                collectEffect.transform.parent = null;  // Giữ effect khi destroy
                collectEffect.Play();
            }

            // BIẾN MẤT
            Destroy(gameObject);
        }
    }
}