using UnityEngine;
using UnityEngine.InputSystem;
using Cinemachine;

public class CameraController : MonoBehaviour
{
    private const float MIN_FOLLOW_OFFSET_Y = 2f;
    private const float MAX_FOLLOW_OFFSET_Y = 12f;

    [SerializeField] private CinemachineVirtualCamera cinemachineVirtualCamera;

    private CinemachineTransposer cinemachineTransposer;
    private Vector3 targetFollowOffset;

    private PlayerInput playerInput;

    void Start()
    {
        cinemachineTransposer = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineTransposer>();
        targetFollowOffset = cinemachineTransposer.m_FollowOffset;

        playerInput = GetComponent<PlayerInput>();
        InputSystem.actions.Disable();
        playerInput.currentActionMap?.Enable();
    }

    void Update()
    {
        UnityEngine.Vector2 moveDirection = playerInput.actions["Move"].ReadValue<UnityEngine.Vector2>();
        MoveCamera(moveDirection);
        HandleRotateCamera();
        HandleZoomCamera();
    }
    private void MoveCamera(Vector2 inputDirection) 
    {
        Vector3 moveDirection = new Vector3(inputDirection.x, 0f, inputDirection.y);

        float moveSpeed = 10f;

        Vector3 moveVector = transform.forward * moveDirection.z + transform.right * moveDirection.x;
        transform.position += moveVector * moveSpeed * Time.deltaTime;
    }
    private void HandleRotateCamera()
    {
        Vector3 rotationVector = new Vector3(0, 0, 0);

        if(playerInput.actions["RotateLeft"].IsPressed())
        {
            rotationVector.y = -1f;
        }
        if(playerInput.actions["RotateRight"].IsPressed())
        {
            rotationVector.y = 1f;
        }

        float rotationSpeed = 100f;
        transform.eulerAngles += rotationVector * rotationSpeed * Time.deltaTime;
    }
    private void HandleZoomCamera()
    {
        float zoomAmount = 1f;

        if (playerInput.actions["Zoom"].ReadValue<Vector2>().y > 0)
        {
            targetFollowOffset.y -= zoomAmount;
        }
        if (playerInput.actions["Zoom"].ReadValue<Vector2>().y < 0)
        {
            targetFollowOffset.y += zoomAmount;
        }
        targetFollowOffset.y = Mathf.Clamp(targetFollowOffset.y, MIN_FOLLOW_OFFSET_Y, MAX_FOLLOW_OFFSET_Y);

        float zoomSpeed = 5f;
        cinemachineTransposer.m_FollowOffset = Vector3.Lerp(cinemachineTransposer.m_FollowOffset, targetFollowOffset, Time.deltaTime * zoomSpeed);
    }
}
