using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public InputActionAsset playerControls;

    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private InputAction crouchAction;

    public Vector2 MoveInput {  get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool JumpInput { get; private set; }
    public float SprintInput { get; private set; }
    public bool CrouchInput { get; private set; }

    public static InputManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) 
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        moveAction = playerControls.FindActionMap("Player").FindAction("Move");
        lookAction = playerControls.FindActionMap("Player").FindAction("Look");
        jumpAction = playerControls.FindActionMap("Player").FindAction("Jump");
        sprintAction = playerControls.FindActionMap("Player").FindAction("Sprint");
        crouchAction = playerControls.FindActionMap("Player").FindAction("Crouch");

        moveAction.Enable();
        lookAction.Enable();
        jumpAction.Enable();
        sprintAction.Enable();
        crouchAction.Enable();

        RegisterPlayerInputAction();
    }
    private void OnDestroy()
    {
        moveAction.Disable();
        lookAction.Disable();
        jumpAction.Disable();
        sprintAction.Disable();
        crouchAction.Disable();
    }
    private void Update()
    {
        UpdatePlayerInput();
    }
    private void UpdatePlayerInput() 
    {
        JumpInput = jumpAction.triggered;
        CrouchInput = crouchAction.triggered;
    }
    private void RegisterPlayerInputAction() 
    {
        moveAction.performed += context => MoveInput = context.ReadValue<Vector2>();
        moveAction.canceled += context => MoveInput = Vector2.zero;

        lookAction.performed += context => LookInput = context.ReadValue<Vector2>();
        lookAction.canceled += context => LookInput = Vector2.zero;

        sprintAction.performed += context => SprintInput = context.ReadValue<float>();
        sprintAction.canceled += context => SprintInput = 0f;
    }
    public void ChangeActionMap(string actionMap)
    {
        foreach (var playerActionMap in playerControls.actionMaps)
        {
            if (playerActionMap.name == "UI") { return; }

            if (playerActionMap.name == actionMap)
            {
                playerControls.FindActionMap(playerActionMap.name).Enable();
            }
            else
            {
                playerControls.FindActionMap(playerActionMap.name).Disable();
            }
        }
    }
}
