using UnityEngine;
using UnityEngine.InputSystem;

public class CarController2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Car Parts")]
    [SerializeField] private Transform roof;
    [SerializeField] private Transform mainBody;
    [SerializeField] private Transform window;
    [SerializeField] private Transform backWheel;
    [SerializeField] private Transform frontWheel;

    [Header("Shake Settings")]
    [SerializeField] private float shakeSpeed = 20f;
    [SerializeField] private float shakeAngle = 2.5f;

    [Header("Wheel Settings")]
    [SerializeField] private float wheelRotateSpeed = 360f;

    private InputAction moveAction;
    private float moveInput;
    private float shakeTimer;
    private Quaternion initialBodyRotation;

    private void Awake()
    {
        SetupInputAction();

        if (mainBody == null)
        {
            mainBody = transform.Find("MainBody");
        }
        if (roof == null)
        {
            roof = transform.Find("Roof");
        }
        if (window == null)
        {
            window = transform.Find("Window");
        }
        if (backWheel == null)
        {
            backWheel = transform.Find("BackWheel");
        }
        if (frontWheel == null)
        {
            frontWheel = transform.Find("FrontWheel");
        }

        if (mainBody != null)
        {
            initialBodyRotation = mainBody.localRotation;
        }
    }

    private void SetupInputAction()
    {
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");
    }

    private void OnEnable()
    {
        if (moveAction != null)
        {
            moveAction.Enable();
        }
    }

    private void OnDisable()
    {
        if (moveAction != null)
        {
            moveAction.Disable();
        }
    }

    private void OnDestroy()
    {
        if (moveAction != null)
        {
            moveAction.Dispose();
        }
    }

    private void Update()
    {
        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<float>();
        }

        Move();
        Shake();
        RotateWheels();
    }

    private void Move()
    {
        Vector3 movement = new Vector3(moveInput * moveSpeed * Time.deltaTime, 0f, 0f);
        transform.position += movement;
    }

    private void Shake()
    {
        if (mainBody == null) return;

        if (Mathf.Abs(moveInput) > 0.01f)
        {
            shakeTimer += Time.deltaTime * shakeSpeed;
            float zAngle = Mathf.Sin(shakeTimer) * shakeAngle;
            mainBody.localRotation = initialBodyRotation * Quaternion.Euler(0f, 0f, zAngle);
        }
        else
        {
            shakeTimer = 0f;
            mainBody.localRotation = Quaternion.Lerp(mainBody.localRotation, initialBodyRotation, Time.deltaTime * 10f);
        }
    }

    private void RotateWheels()
    {
        if (Mathf.Abs(moveInput) <= 0.01f) return;

        float rotationAmount = -moveInput * wheelRotateSpeed * Time.deltaTime;

        if (backWheel != null)
        {
            backWheel.Rotate(0f, 0f, rotationAmount);
        }

        if (frontWheel != null)
        {
            frontWheel.Rotate(0f, 0f, rotationAmount);
        }
    }
}
