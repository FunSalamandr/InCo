using UnityEngine;
using UnityEngine.InputSystem;

public class TouchRotate : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 0.3f;
    public bool rotateYOnly = false;
    public bool clampXRotation = true;
    public float minXAngle = -80f;
    public float maxXAngle = 80f;
    public bool debugMode = true;

    private Camera cam;
    private Collider col;
    private bool isRotating = false;
    private float currentX = 0f;
    private float currentY = 0f;

    private PlayerInput playerInput;
    private InputAction pressAction;
    private InputAction positionAction;
    private InputAction deltaAction;

    void Awake()
    {
        cam = Camera.main;
        if (cam == null) cam = FindObjectOfType<Camera>();
        col = GetComponent<Collider>();

        Vector3 startRot = transform.eulerAngles;
        currentX = startRot.x;
        currentY = startRot.y;

        // Set up Input Actions for New Input System
        playerInput = GetComponent<PlayerInput>();
        if (playerInput == null)
            playerInput = gameObject.AddComponent<PlayerInput>();

        // Create actions at runtime so you don't need to set up an .inputactions file
        var map = new InputActionMap("TouchRotate");

        pressAction = map.AddAction("Press", InputActionType.Button);
        pressAction.AddBinding("<Mouse>/leftButton");
        pressAction.AddBinding("<Touchscreen>/primaryTouch/press");
        pressAction.AddBinding("<Pen>/tip");

        positionAction = map.AddAction("Position", InputActionType.Value);
        positionAction.AddBinding("<Mouse>/position");
        positionAction.AddBinding("<Touchscreen>/primaryTouch/position");
        positionAction.AddBinding("<Pen>/position");

        deltaAction = map.AddAction("Delta", InputActionType.Value);
        deltaAction.AddBinding("<Mouse>/delta");
        deltaAction.AddBinding("<Touchscreen>/primaryTouch/delta");
        deltaAction.AddBinding("<Pen>/delta");

        pressAction.performed += OnPress;
        pressAction.canceled += OnRelease;

        map.Enable();
    }

    void OnDestroy()
    {
        pressAction.performed -= OnPress;
        pressAction.canceled -= OnRelease;
    }

    void Start()
    {
        if (cam == null)
            Debug.LogError($"[{gameObject.name}] TouchRotate: No Camera found. Tag your camera as MainCamera.");

        if (col == null)
            Debug.LogError($"[{gameObject.name}] TouchRotate: No Collider found. Add a Box/Sphere/Capsule Collider.");
        else if (col.isTrigger)
            Debug.LogWarning($"[{gameObject.name}] TouchRotate: Collider is 'Is Trigger'. Raycast might fail.");

        if (debugMode) Debug.Log($"[{gameObject.name}] TouchRotate ready using New Input System");
    }

    private void OnPress(InputAction.CallbackContext ctx)
    {
        Vector2 pos = positionAction.ReadValue<Vector2>();
        Ray ray = cam.ScreenPointToRay(pos);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            if (debugMode) Debug.Log($"TouchRotate: Hit {hit.transform.name}");
            if (hit.transform == transform)
            {
                isRotating = true;
                if (debugMode) Debug.Log($"TouchRotate: Started rotating {gameObject.name}");
            }
        }
        else if (debugMode) Debug.Log("TouchRotate: Raycast hit nothing");
    }

    private void OnRelease(InputAction.CallbackContext ctx)
    {
        if (isRotating && debugMode) Debug.Log($"TouchRotate: Stopped rotating {gameObject.name}");
        isRotating = false;
    }

    void Update()
    {
        if (!isRotating) return;

        Vector2 delta = deltaAction.ReadValue<Vector2>();

        // Mouse delta is huge compared to touch, so we scale it down
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            delta *= 0.05f;

        float rotX = -delta.y * rotationSpeed;
        float rotY = -delta.x * rotationSpeed;
        if (rotateYOnly)
        {
            transform.Rotate(Vector3.up, rotY, Space.World);
            currentY += rotY;
        }
        else
        {
            currentX += rotX;
            currentY += rotY;

            if (clampXRotation)
                currentX = Mathf.Clamp(currentX, minXAngle, maxXAngle);

            transform.rotation = Quaternion.Euler(currentX, currentY, 0f);
        }
    }
}