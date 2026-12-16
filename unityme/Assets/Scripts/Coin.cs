using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("초당 회전 속도 (도/초)")]
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 180f, 0f);

    [Header("Pulse Scale Settings")]
    [Tooltip("크기 변화 속도")]
    [SerializeField] private float scaleSpeed = 3f;

    [Tooltip("초기 크기 대비 최소 배율")]
    [SerializeField] private float minScaleMultiplier = 0.85f;

    [Tooltip("초기 크기 대비 최대 배율")]
    [SerializeField] private float maxScaleMultiplier = 1.15f;

    private Vector3 initialScale;

    private void Start()
    {
        initialScale = transform.localScale;
    }

    private void Update()
    {
        // 1. 지속적인 회전
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.Self);

        // 2. 크기가 줄었다가 늘어나는 반복 효과 (사인파 보간)
        float t = (Mathf.Sin(Time.time * scaleSpeed) + 1f) * 0.5f;
        float currentMultiplier = Mathf.Lerp(minScaleMultiplier, maxScaleMultiplier, t);
        transform.localScale = initialScale * currentMultiplier;
    }
}
