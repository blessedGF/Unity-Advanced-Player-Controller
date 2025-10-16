using UnityEngine;

public class PlayerCameraRotation : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform bodyTransform;

    private Vector2 cameraRotation;
    private InputState inputState;

    private void Awake()
    {
        inputState = GetComponent<InputState>();
    }
    private void Update()
    {
        CameraRotation();
    }
    private void CameraRotation()
    {
        float sensitivityValue = PlayerPrefs.GetFloat("Sensitivity", 0.1f);

        Cursor.lockState = inputState.CursorIsLocked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !inputState.CursorIsLocked;

        if (!inputState.CameraIsLocked)
        {
            cameraRotation.x += InputManager.Instance.LookInput.x * sensitivityValue;
            cameraRotation.y += InputManager.Instance.LookInput.y * sensitivityValue;

            cameraRotation.y = Mathf.Clamp(cameraRotation.y, -90f, 90f);
        }

        bodyTransform.rotation = Quaternion.Euler(0f, cameraRotation.x, 0f);
        cameraTransform.localRotation = Quaternion.Euler(-cameraRotation.y, 0f, 0f);
    }
}
