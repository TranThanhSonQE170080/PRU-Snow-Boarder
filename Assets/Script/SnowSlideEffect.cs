using UnityEngine;

public class SnowSlideEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem slideEffect;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            UnityEngine.Debug.LogError("Board cần Rigidbody2D!");
    }

    private void Start()
    {
        if (slideEffect == null)
        {
            UnityEngine.Debug.LogError("SlideEffect chưa được gắn!");
            return;
        }
        slideEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        UnityEngine.Debug.Log("Hiệu ứng sẵn sàng");
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        UnityEngine.Debug.Log($"CHẠM: {col.gameObject.name} | Tag: {col.gameObject.tag}");

        if (col.gameObject.CompareTag("Ground"))
        {
            UnityEngine.Debug.Log("BẬT TUYẾT!");
            if (!slideEffect.isPlaying)
                slideEffect.Play();
        }
    }

    private void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
        {
            UnityEngine.Debug.Log("TẮT TUYẾT!");
            if (slideEffect.isPlaying)
                slideEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}