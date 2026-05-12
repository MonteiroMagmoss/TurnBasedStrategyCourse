using UnityEngine;

public class SpinAction : MonoBehaviour
{
    private float totalSpinAmount;
    private bool isActive;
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
        }
    }
    public void Spin() 
    {
        isActive = true;
    }
}
