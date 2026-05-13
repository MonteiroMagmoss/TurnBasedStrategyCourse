using System;
using UnityEngine;

public class SpinAction : BaseAction
{
    [SerializeField] private string actionName = "Spin";
    private float totalSpinAmount;

    void Update()
    {
        if (!isActive) 
        {
            return;
        }

        float spinAddAmount = 360f * Time.deltaTime; // Adjust the spin speed as needed
        transform.eulerAngles += new Vector3(0, spinAddAmount, 0);

        totalSpinAmount += spinAddAmount;
        if (totalSpinAmount >= 360f) 
        {
            isActive = false;
            onActionComplete();
        }
    }
    public void Spin(Action onActionComplete) 
    {
        this.onActionComplete = onActionComplete;
        isActive = true;
        totalSpinAmount = 0f;
    }
    public override string GetActionName()
    {
        return actionName;
    }
}
