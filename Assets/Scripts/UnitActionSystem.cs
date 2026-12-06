using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Numerics;

public class UnitActionSystem : MonoBehaviour
{
    public static UnitActionSystem Instance { get; private set; }
    public event EventHandler OnSelectedUnitChanged;
    public event EventHandler OnSelectedActionChanged;
    public event EventHandler<bool> OnBusyChanged;

    [SerializeField] private Unit selectedUnit;
    [SerializeField] private LayerMask unitPlayerMask;

    PlayerInput playerInput;
    BaseAction selectedAction;
    private bool isBusy;
    
    void Awake()
    {
        if(Instance != null)
        {
            Debug.LogError("There is more than one UnitActionSystem! " + transform + " - " + Instance);
            Destroy(gameObject);
            return;
        }
        Instance = this;
    } 
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        InputSystem.actions.Disable();
        playerInput.currentActionMap?.Enable();

        SetSelectedUnit(selectedUnit);
    }
    void Update()
    {
        if(isBusy)
        {
            return;
        }
        if(UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        UnityEngine.Vector2 mousePosition = playerInput.actions["MousePosition"].ReadValue<UnityEngine.Vector2>();

        if (TryHandleUnitSelection(mousePosition)) return;

        if(selectedUnit != null)
        {
            GridSystemVisual.Instance.HideAllGridPosition();
            GridSystemVisual.Instance.ShowGridPositionList(
                selectedUnit.GetMoveAction().GetValidActionGridPositionList());
        }

        if (TryHandleUnitSelection(mousePosition)) 
        {
            return;
        }

        HandleSelectedAction(mousePosition);
    }
    private void HandleSelectedAction(UnityEngine.Vector2 mousePosition)
    {
        if (playerInput.actions["RightClick"].triggered) 
        {
            GridPosition mouseGridPosition = LevelGrid.Instance.GetGridPosition(MouseWorld.GetPosition(mousePosition));

            if (selectedAction.IsValidActionGridPosition(mouseGridPosition)) 
            {
                SetBusy();
                selectedAction.TakeAction(mouseGridPosition, ClearBusy);
            }
            /*
             mesmo codigo usando o switch, mas como só tem 2 ações, não tem necessidade de usar o switch
            switch (selectedAction) 
            {
                case MoveAction moveAction:
                    if (moveAction.IsValidActionGridPosition(mouseGridPosition))
                    {
                        SetBusy();
                        moveAction.Move(mouseGridPosition, ClearBusy);
                    }
                    break;
                case SpinAction spinAction:
                    SetBusy();
                    spinAction.Spin(ClearBusy);
                    break;
            }
            */
        }
    }
    private void SetBusy() 
    {
        isBusy = true;

        OnBusyChanged?.Invoke(this, isBusy);
    }
    private void ClearBusy() 
    {
        isBusy = false;
        
        OnBusyChanged?.Invoke(this, isBusy);
    }
    private bool TryHandleUnitSelection(UnityEngine.Vector2 mousePosition)
    {
        if (playerInput.actions["Click"].triggered)
        {
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            if(Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, unitPlayerMask))
            {
                if(raycastHit.transform.TryGetComponent<Unit>(out Unit unit))
                {
                    if(unit == selectedUnit)
                    {
                        //Unit is already selected  
                        return false;
                    }
                    SetSelectedUnit(unit);
                    return true;
                }

                //Mesma coisa de escrever o código acima, mas usando GetComponent e fazendo a verificação de null
                //Unit unit = raycastHit.transform.GetComponent<Unit>();
                //if(unit != null)
            }
        }
        return false;
    }
    private void SetSelectedUnit(Unit unit)
    {
        selectedUnit = unit;

        SetSelectedAction(unit.GetMoveAction());

        OnSelectedUnitChanged?.Invoke(this, EventArgs.Empty);
    }
    public void SetSelectedAction(BaseAction baseAction)
    {
        selectedAction = baseAction;

        OnSelectedActionChanged?.Invoke(this, EventArgs.Empty);
    }
    public Unit GetSelectedUnit()
    {
        return selectedUnit;
    }
    public BaseAction GetSelectedAction()
    {
        return selectedAction;
    }
}
