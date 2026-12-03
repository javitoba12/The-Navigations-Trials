using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class MoveToPosition : MonoBehaviour
{
    NavMeshAgent m_Agent;
    [SerializeField] LayerMask groundLayer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Agent = GetComponent<NavMeshAgent>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
        // 1. Solo disparamos el Raycast cuando se HACE clic (no mientras se mantiene)
        // Si prefieres mantener presionado, mant�n 'isPressed' pero usa un temporizador.
        if (Mouse.current.leftButton.wasPressedThisFrame && !Keyboard.current.leftShiftKey.isPressed)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, groundLayer))
            {
                m_Agent.SetDestination(hit.point);
            }
        }
        
    }
}
