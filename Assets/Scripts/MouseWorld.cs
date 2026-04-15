using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

public class MouseWorld : MonoBehaviour
{
    [SerializeField] private LayerMask mousePlaneLayerMask;
    private static MouseWorld instance;

    private void Awake()
    {
        instance = this;
    }
    
    public static Vector3 GetPosition(Vector2 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue,  instance.mousePlaneLayerMask);
        return raycastHit.point;
    }
}
