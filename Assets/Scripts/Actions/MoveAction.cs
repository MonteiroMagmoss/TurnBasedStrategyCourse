using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;

public class MoveAction : BaseAction
{
    [SerializeField] private string actionName = "Move";
    [SerializeField] private Animator unitAnimator;
    [SerializeField] private int maxMoveDistance = 4;

    private UnityEngine.Vector3 targetPosition;

    protected override void Awake()
    {
        base.Awake();
        targetPosition = transform.position;
    }
    void Update() 
    {
        if (!isActive)
        {
            return;
        }
        UnityEngine.Vector3 moveDirection = (targetPosition - transform.position).normalized;
        
        float stoppingDistance = 0.1f;
        if (UnityEngine.Vector3.Distance(transform.position, targetPosition) > stoppingDistance)
        {
            float moveSpeed = 4f;
            transform.position += moveDirection * moveSpeed * Time.deltaTime;


            unitAnimator.SetBool("IsWalking", true);
        }
        else
        {
            unitAnimator.SetBool("IsWalking", false);
            isActive = false;
            onActionComplete();
        }
        float speedRotation = 10f;

        transform.forward = UnityEngine.Vector3.Lerp(transform.forward, moveDirection, Time.deltaTime * speedRotation);
    }
    public void Move(GridPosition gridPosition,Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        this.targetPosition = LevelGrid.Instance.GetWorldPosition(gridPosition);
        isActive = true;
    }

    public bool IsValidActionGridPosition(GridPosition gridPosition) 
    {
        //Get valid grid position list
        List<GridPosition> validGridPosition = GetValidActionGridPositionList();
        return validGridPosition.Contains(gridPosition);
    }

    public List<GridPosition> GetValidActionGridPositionList() 
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();

        GridPosition unitGridPosition = unit.GetGridPosition();

        for (int x = -maxMoveDistance; x <= maxMoveDistance; x++) 
        {
            for (int z = -maxMoveDistance; z <= maxMoveDistance; z++) 
            {
                GridPosition offsetGridPosition = new GridPosition(x,z);
                GridPosition testGridPostion = unitGridPosition + offsetGridPosition;

                if (!LevelGrid.Instance.IsValidGridPosition(testGridPostion)) 
                {
                    //Not a valid grid position, skip it
                    continue;
                }
                if (unitGridPosition == testGridPostion)
                {
                    //Same grid position where the unit is currently located, skip it
                    continue;
                }
                if (LevelGrid.Instance.HasAnyUnitOnGridPosition(testGridPostion)) 
                {
                    //There is another unit on this grid position, skip it
                    continue;
                }

                validGridPositionList.Add(testGridPostion);
                //Debug.Log("testGridPostion: " + testGridPostion);
            }
        }
        return validGridPositionList;
    }
    public override string GetActionName()
    {
        return actionName;
    }
}
