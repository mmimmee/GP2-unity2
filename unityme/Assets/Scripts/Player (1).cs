using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("플레이어 이동 속도")]
    [SerializeField] private float moveSpeed = 5f;

    [Tooltip("체크 시 2D(X, Y축) 이동, 해제 시 3D(X, Z축) 바닥 이동")]
    [SerializeField] private bool is2DMovement = false;

    [Tooltip("이동 방향으로 회전 여부")]
    [SerializeField] private bool rotateTowardsMoveDirection = true;

    [Tooltip("회전 부드러움 정도")]
    [SerializeField] private float rotationSpeed = 15f;

    [Header("Input Action")]
    [Tooltip("Input Actions 에셋의 Move 액션을 연결하거나 비워두면 기본 WASD/화살표/게임패드 스틱을 사용합니다.")]
    [SerializeField] private InputAction moveAction;

    private Vector2 moveInput;
    private Rigidbody rb3D;
    private Rigidbody2D rb2D;

    private void Awake()
    {
        rb3D = GetComponent<Rigidbody>();
        rb2D = GetComponent<Rigidbody2D>();

        // 인스펙터에서 별도 InputAction을 할당하지 않은 경우 기본 바인딩 자동 생성
        if (moveAction == null || moveAction.bindings.Count == 0)
        {
            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/s")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/a")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/d")
                .With("Right", "<Keyboard>/rightArrow");
            moveAction.AddBinding("<Gamepad>/leftStick");
        }
    }

    private void OnEnable()
    {
        moveAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
    }

    private void Update()
    {
        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>();
        }

        // Rigidbody가 없는 경우 Transform으로 직접 이동
        if (rb3D == null && rb2D == null)
        {
            MoveByTransform();
        }
    }

    private void FixedUpdate()
    {
        // 물리 컴포넌트가 붙어 있는 경우 FixedUpdate에서 이동 처리
        if (rb2D != null)
        {
            rb2D.linearVelocity = moveInput * moveSpeed;
        }
        else if (rb3D != null)
        {
            Vector3 moveDir = new Vector3(moveInput.x, 0f, moveInput.y);
            Vector3 targetVelocity = moveDir * moveSpeed;
            targetVelocity.y = rb3D.linearVelocity.y;
            rb3D.linearVelocity = targetVelocity;

            if (rotateTowardsMoveDirection && moveDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDir);
                rb3D.MoveRotation(Quaternion.Slerp(rb3D.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
            }
        }
    }

    private void MoveByTransform()
    {
        if (is2DMovement)
        {
            Vector3 moveDir = new Vector3(moveInput.x, moveInput.y, 0f);
            transform.Translate(moveDir * moveSpeed * Time.deltaTime, Space.World);
        }
        else
        {
            Vector3 moveDir = new Vector3(moveInput.x, 0f, moveInput.y);
            transform.Translate(moveDir * moveSpeed * Time.deltaTime, Space.World);

            if (rotateTowardsMoveDirection && moveDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
    }
}
