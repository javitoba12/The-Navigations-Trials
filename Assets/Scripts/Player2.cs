using System;
using UnityEngine;
using UnityEngine.InputSystem;
    

    public class Player2 : MonoBehaviour
    {
        private InputAction _moveAction;
        private InputAction _fireAction;
        private InputAction _jumpAction;
        private CharacterController _cc;
        public Vector3 _direction {get; private set; }
        private float _verticalVelocity;
    
        [SerializeField] private float _speed = 5f;
        [SerializeField] private float _jumpForce = 8f;
        [SerializeField] private float _gravity = -20f;
        [SerializeField] private GameObject bulletPrefab;
    
        private void Awake()
        {
            //Recojo los controles que usara el jugador para moverse,atacar o saltar en la partida.
            _moveAction = InputSystem.actions.FindAction("Move");
            _fireAction = InputSystem.actions.FindAction("Attack");
            _jumpAction = InputSystem.actions.FindAction("Jump");
            _cc = GetComponent<CharacterController>();//Recojo de Player, el componente character controller.
            //Usado para el movimiento de Personajes en proyectos 3D.
            //A diferencia de rigidBody, este no usa gravedad por defecto ni masa, tampoco adquiere inercia al chocar
            //con otros objetos. Por lo tanto, no hace uso del motor de fisicas de Unity
            //Esta pensado para que esas propiedades se programen manualmente, a favor de una mayor personalizacion 
            //del movimiento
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
            {
                OpenFire();
            }


            //Nota: character controller ya tiene una variable tipo bool nativa, que comprueba y cambia cuando el
            //jugador esta en el suelo o suspendido
            
            if (_jumpAction.WasPressedThisFrame() && _cc.isGrounded)//Si el jugador pulsa en saltar  y
                                                                    // no se encontraba previamente en el suelo...
            {
                _verticalVelocity = _jumpForce;//Aplico la fuerza de salto a la velocidad vertical del personaje
            }
                
    
            // --- Gravedad ---
            _verticalVelocity += _gravity * Time.deltaTime;
            //Para ejercer una caida tras saltar, sumo la gravedad (que es un numero negativo) * Time.deltaTime
    
            // --- Movimiento ---
            //Multiplico, la direccion en la que se mueve el personaje * la velocidad de su movimiento
            //y lo sumo con un vector.up * vertical velocity, para tener en cuenta al mismo tiempo, el movimiento
            // mientras el jugador se encuentre saltando o cayendo
            
            Vector3 move = (_direction * _speed) + (Vector3.up * _verticalVelocity);
            _cc.Move(move * Time.deltaTime);
    
            //gira hacia la dirección del movimiento
            if (_direction != Vector3.zero)
            {
                Quaternion target = Quaternion.LookRotation(_direction);//con quaternion.LookRotation
                //calculo en que debe rotar el personaje, para mirar a esa direccion,
                //en funcion de como y adonde se mueve
                
                transform.rotation = Quaternion.Slerp(transform.rotation, target, 10f * Time.deltaTime);
                //con Quaternion.Slerp puedo hacer que el personaje gire de manera fija entre punto A (la rotacion
                //actual del propio personaje) y punto B (la direccion a la que debe rotar)
            }
        }
    
        private void OpenFire()
        {
            Instantiate(bulletPrefab, transform.position + transform.forward * 0.5f, transform.rotation);
            //Cuando el jugador dispare, instancio en la escena una bala, indicando con
            //transform position (posicion en la que se encuentra el jugador) + transform forward * 0.5 (direccion
            // en la que el personaje mira, ademas multiplico * 0.5 para asegurame de que la bala aparezca
            // a una distancia de 0.5 metros del jugador) en que posicion y direccion  dispara el jugador su bala
            //
            // Ademas, como rotacion inicial, uso la rotacion del propio jugador (transform.rotation)
            // para que la bala se sincronice con el jugador y asi no se dispare siempre en una direccion fija
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position + transform.forward * 0.5f, transform.forward);
        }
    }   
    

