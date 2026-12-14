using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private InputAction _PlayerMoveInput;
    private InputAction _PlayerFireInput;
    private InputAction _PlayerJumpInput;
    private Vector3 _direction;
    private Rigidbody _rigidbody;
    private float _verticalVelocity;
    
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private float _gravity = -9.81f;
    [SerializeField] private GameObject bulletPrefab;

    private void Awake()
    {
        _PlayerMoveInput = InputSystem.actions.FindAction("Move");
        _PlayerFireInput = InputSystem.actions.FindAction("Attack");
        _PlayerJumpInput = InputSystem.actions.FindAction("Jump");
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _PlayerMoveInput.Enable();
        _PlayerFireInput.Enable();
        _PlayerJumpInput.Enable();
    }

    private void OnDisable()
    {
        _PlayerMoveInput.Disable();
        _PlayerFireInput.Disable();
        _PlayerJumpInput.Disable();
    }

    private void GetInputs()
    {
        if (_PlayerFireInput.WasPressedThisFrame())
        {
            Debug.Log("Player attack");
            OpenFire();
        }

        if (_PlayerJumpInput.WasPressedThisFrame())
        {
            Debug.Log("Player jump");
            Jump();
        }
        
        Vector2 input =_PlayerMoveInput.ReadValue<Vector2>();
        _direction = new Vector3(input.x,0,input.y);
    }

    private void UpdatePhysics()
    {
        
       // transform.Translate(_direction * _speed * Time.deltaTime);
        
       
       _rigidbody.linearVelocity = new Vector3(
           _direction.x * _speed,
           _rigidbody.linearVelocity.y,   // ← Y lo controla la gravedad + salto
           _direction.z * _speed
       );
       
       //_rigidbody.MovePosition(transform.position + _direction * _speed * Time.deltaTime);
    }

    void Start()
    {
        if (_PlayerMoveInput == null && _PlayerFireInput == null && _PlayerJumpInput == null)
        {
            Debug.Log("Tienes que asociar las acciones esenciales a PlayerMoveInput PlayerFireInput PlayerJumpInput");
        }
    }

    // Update is called once per frame
    void Update()
    {
        GetInputs();
        UpdatePhysics();
    }

    private void Jump()
    {
       // transform.position +=  Vector3.up * _jumpForce * Time.deltaTime;
       // _rigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
       _verticalVelocity = _jumpForce;
        
    }

    private void OpenFire()
    {
        Instantiate(bulletPrefab,transform.position,Quaternion.identity);
    }
}
