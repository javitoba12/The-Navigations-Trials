using UnityEngine;

public class PlayerShooting : MonoBehaviour
{

    [SerializeField] public float bulletSpeed;
    [SerializeField] public GameObject bulletPrefab;
    public Transform bulletSpawnTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Shoot()
    {
        if (Input.GetButton("Fire"))
        {
            
        }
    }
}
