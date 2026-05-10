using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MoveAction : MonoBehaviour
{
    [SerializeField] private Animator unitAnimator;
    [SerializeField] private int maxMoveDistance = 4;

    private UnityEngine.Vector3 targetPosition;
    private Unit unit;

    void Awake()
    {
        unit = GetComponent<Unit>();
        targetPosition = transform.position;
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
    }
    public void Move(UnityEngine.Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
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
                Debug.Log("testGridPostion: " + testGridPostion);
            }
        }
        return validGridPositionList;
    }
}
