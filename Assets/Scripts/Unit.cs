using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Numerics;

public class Unit : MonoBehaviour
{
    private UnityEngine.Vector3 targetPosition;

    PlayerInput playerInput;
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        InputSystem.actions.Disable();
        playerInput.currentActionMap?.Enable();
    }
    void Update()
    {
        float stoppingDistance = 0.1f;
        if (UnityEngine.Vector3.Distance(transform.position, targetPosition) > stoppingDistance)
        {
            UnityEngine.Vector3 moveDirection = (targetPosition - transform.position).normalized;
            float moveSpeed = 4f;
            transform.position += moveDirection * moveSpeed * Time.deltaTime;
        }

        UnityEngine.Vector2 mousePosition = playerInput.actions["MousePosition"].ReadValue<UnityEngine.Vector2>();

        if(playerInput.actions["RightClick"].triggered)
        {
            Move(MouseWorld.GetPosition(mousePosition));
        }
    }
    private void Move(UnityEngine.Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
    }

}
