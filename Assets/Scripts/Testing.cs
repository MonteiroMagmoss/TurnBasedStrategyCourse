using UnityEngine;
using UnityEngine.InputSystem;

public class Testing : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;
    private GridSystem gridSystem;

    void Start()
    {
        gridSystem = new GridSystem(10, 10, 2f);

        Debug.Log(new GridPosition(5, 7));
    }
    void Update() 
    {
        UnityEngine.Vector2 mousePosition = playerInput.actions["MousePosition"].ReadValue<UnityEngine.Vector2>();
        Debug.Log(gridSystem.GetGridPosition(MouseWorld.GetPosition(mousePosition)));
    }
}
