using UnityEngine;
using UnityEngine.InputSystem;
    

    public class Player2 : MonoBehaviour
    {
        private InputAction _moveAction;
        private InputAction _fireAction;
        private InputAction _jumpAction;
        private CharacterController _cc;
        private Vector3 _direction;
        private float _verticalVelocity;
    
        [SerializeField] private float _speed = 5f;
        [SerializeField] private float _jumpForce = 8f;
        [SerializeField] private float _gravity = -20f;
        [SerializeField] private GameObject bulletPrefab;
    
        private void Awake()
        {
            _moveAction = InputSystem.actions.FindAction("Move");
            _fireAction = InputSystem.actions.FindAction("Attack");
            _jumpAction = InputSystem.actions.FindAction("Jump");
            _cc = GetComponent<CharacterController>();
        }
    
        private void OnEnable()
        {
            _moveAction.Enable();
            _fireAction.Enable();
            _jumpAction.Enable();
        }
    
        private void OnDisable()
        {
            _moveAction.Disable();
            _fireAction.Disable();
            _jumpAction.Disable();
        }
    
        private void Update()
        {
            // --- Input ---
            Vector2 input = _moveAction.ReadValue<Vector2>();
            _direction = new Vector3(input.x, 0, input.y);
    
            if (_fireAction.WasPressedThisFrame())
                OpenFire();
    
            if (_jumpAction.WasPressedThisFrame() && _cc.isGrounded)
                _verticalVelocity = _jumpForce;
    
            // --- Gravedad ---
            _verticalVelocity += _gravity * Time.deltaTime;
    
            // --- Movimiento ---
            Vector3 move = _direction * _speed + Vector3.up * _verticalVelocity;
            _cc.Move(move * Time.deltaTime);
    
            // Opcional: girar hacia la dirección del movimiento
            if (_direction != Vector3.zero)
            {
                Quaternion target = Quaternion.LookRotation(_direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, 10f * Time.deltaTime);
            }
        }
    
        private void OpenFire()
        {
            Instantiate(bulletPrefab, transform.position + transform.forward * 0.5f, transform.rotation);
        }
    }   
    

