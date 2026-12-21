using UnityEngine;
using System.Collections; // Para usar corrutinas

public class PlayerShoot : MonoBehaviour
{

    [SerializeField] public float bulletSpeed = 3f;// la velocidad a la que se mueve la bala
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
     Shoot();
     StartCoroutine(BulletDestroy());//Establezco una corrutina  que destruye el prefab, cuando
     //haya pasado un tiempo
    }

    private void Shoot()
    {
        
        transform.position += transform.forward * bulletSpeed * Time.deltaTime;
        //Tomo la posicion actual de la bala
        
        //-Transform.forward es un Vector que apunta a la direccion z del objeto (x:0,y:0,z:1)
        
        //-Multiplico ese vector (que esta definiendo en que direccion se mueve la bala) por bulletSpeed
        
        //-De esta manera, consigo disparar la bala en la direccion que apunta el jugador a una velocidad uniforme
        
        //Time delta time, para que la velocidad a la que se ejecuta esta accion, sea la misma en cualquier pc
    }

    private IEnumerator BulletDestroy()
    {
        yield return new WaitForSeconds(5f);//Cuando pasan 5 segundos, destruyo la bala actual
        Destroy(gameObject);
    }
}
