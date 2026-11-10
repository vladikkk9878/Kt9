using System.Collections;
using UnityEngine;

public class BallPhysicsController : MonoBehaviour
{
    [Header("Настройки порога скорости")]
    [SerializeField] private float speedThreshold = 1.0f;
    [SerializeField] private Color lowSpeedColor = Color.red;

    private Rigidbody rb;
    private Renderer ballRenderer;
    private Color originalColor;

    private bool isUnderThreshold = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        ballRenderer = GetComponent<Renderer>();
        originalColor = ballRenderer.material.color;
    }

    void Update()
    {
        float currentSpeed = rb.linearVelocity.magnitude;
        if (currentSpeed < speedThreshold && !isUnderThreshold)
        {
            ballRenderer.material.color = lowSpeedColor;
            StartCoroutine(TrackLowSpeedTime());
        }
    }

    private IEnumerator TrackLowSpeedTime()
    {
        isUnderThreshold = true;
        float timeSpentLow = 0f;
        do
        {
            timeSpentLow += Time.deltaTime;
            yield return null;

        } while (rb.linearVelocity.magnitude < speedThreshold);
        ballRenderer.material.color = originalColor;
        Debug.Log($"Мяч двигался медленнее порога в течение: {timeSpentLow:F2} сек.");

        isUnderThreshold = false;
    }
}
