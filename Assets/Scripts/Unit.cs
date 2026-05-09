using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Numerics;
using System;

public class Unit : MonoBehaviour
{
    [SerializeField] private Animator unitAnimator;

    private UnityEngine.Vector3 targetPosition;
    private GridPosition gridPosition;

    void Awake()
    {
        targetPosition = transform.position;
    }
    private void Start()
    {
        gridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        LevelGrid.Instance.AddUnitAtGridPosition(gridPosition, this);
    }
    void Update()
    {
        float stoppingDistance = 0.1f;
        if (UnityEngine.Vector3.Distance(transform.position, targetPosition) > stoppingDistance)
        {
            UnityEngine.Vector3 moveDirection = (targetPosition - transform.position).normalized;
            float moveSpeed = 4f;
            transform.position += moveDirection * moveSpeed * Time.deltaTime;

            float speedRotation = 10f;

            transform.forward = UnityEngine.Vector3.Lerp(transform.forward, moveDirection, Time.deltaTime * speedRotation);

            unitAnimator.SetBool("IsWalking", true);
        }
        else
        {
            unitAnimator.SetBool("IsWalking", false);
        }

        GridPosition newGridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        if(newGridPosition != gridPosition) 
        {
            // Unit has moved to a new grid position
            LevelGrid.Instance.UnitMovedGridPosition(this, gridPosition, newGridPosition);
            gridPosition = newGridPosition;
        }
    }
    public void Move(UnityEngine.Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
    }
    
}
