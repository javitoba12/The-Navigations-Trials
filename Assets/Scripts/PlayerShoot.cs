using UnityEngine;

public class PlayerShoot : MonoBehaviour
{

    [SerializeField] public float bulletSpeed = 3f;
    //[SerializeField] public GameObject bulletPrefab;
   // public Transform bulletSpawnTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
     Shoot();   
    }

    private void Shoot()
    {
        //transform.Translate(Vector3.forward * bulletSpeed * Time.deltaTime);
        transform.position += new Vector3(bulletSpeed * Time.deltaTime,0f, 0f);
    }
}
