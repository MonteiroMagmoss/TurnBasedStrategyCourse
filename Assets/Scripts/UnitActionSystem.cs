using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class UnitActionSystem : MonoBehaviour
{
    [SerializeField] private Unit selectedUnit;
    [SerializeField] private LayerMask unitPlayerMask;

    PlayerInput playerInput;
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        InputSystem.actions.Disable();
        playerInput.currentActionMap?.Enable();
    }
    void Update()
    {
        UnityEngine.Vector2 mousePosition = playerInput.actions["MousePosition"].ReadValue<UnityEngine.Vector2>();

        if(TryHandleUnitSelection(mousePosition)) return;
        
        if(playerInput.actions["RightClick"].triggered)
        {
            selectedUnit.Move(MouseWorld.GetPosition(mousePosition));
        }
    }
    private bool TryHandleUnitSelection(Vector2 mousePosition)
    {
        if (playerInput.actions["Click"].triggered)
        {
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            if(Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, unitPlayerMask))
            {
                if(raycastHit.transform.TryGetComponent<Unit>(out Unit unit))
                {
                    selectedUnit = unit;
                    return true;
                }

                //Mesma coisa de escrever o código acima, mas usando GetComponent e fazendo a verificação de null
                //Unit unit = raycastHit.transform.GetComponent<Unit>();
                //if(unit != null)
            }
        }
        return false;
    }
}
