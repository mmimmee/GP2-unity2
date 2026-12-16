using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("카메라 이동 속도")]
    [SerializeField] private float moveSpeed = 10f;

    [Header("Target Follow (Optional)")]
    [Tooltip("따라갈 대상(플레이어 등). 비워두면 키보드 입력으로 이동합니다.")]
    [SerializeField] private Transform target;

    [Tooltip("타겟 추적 부드러움 정도 (값이 클수록 빠르게 따라감)")]
    [SerializeField] private float smoothSpeed = 5f;

    [SerializeField] private Vector2 offset = Vector2.zero;

    [Header("Boundary Settings")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 minBounds = new Vector2(-10f, -10f);
    [SerializeField] private Vector2 maxBounds = new Vector2(10f, 10f);

    private void LateUpdate()
    {
        Vector3 nextPos = transform.position;

        if (target != null)
        {
            // 타겟이 지정된 경우 타겟의 X, Y 좌표를 부드럽게 추적 (Z축 유지)
            float targetX = target.position.x + offset.x;
            float targetY = target.position.y + offset.y;

            nextPos.x = Mathf.Lerp(transform.position.x, targetX, smoothSpeed * Time.deltaTime);
            nextPos.y = Mathf.Lerp(transform.position.y, targetY, smoothSpeed * Time.deltaTime);
        }
        else
        {
            // 타겟이 없는 경우 방향키 / WASD 입력으로 X, Y 좌표 이동 (Z축 유지)
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveY = Input.GetAxisRaw("Vertical");

            Vector2 moveDir = new Vector2(moveX, moveY).normalized;
            nextPos.x += moveDir.x * moveSpeed * Time.deltaTime;
            nextPos.y += moveDir.y * moveSpeed * Time.deltaTime;
        }

        if (useBounds)
        {
            nextPos.x = Mathf.Clamp(nextPos.x, minBounds.x, maxBounds.x);
            nextPos.y = Mathf.Clamp(nextPos.y, minBounds.y, maxBounds.y);
        }

        transform.position = nextPos;
    }
}
