using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bullet;
    public float fireRate = 1.0f;
    public float nextFireTime = 0f;
    public float bulletOffset = 2f;
    void Start()
    {
        
    }

    void Update()
    {
        Shoot();
    }
    void Shoot()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && Time.time > nextFireTime)
        {
            Vector3 spawnPosition = transform.position + transform.forward * bulletOffset;

            // создать пулю
            GameObject newBullet = Instantiate(bullet, spawnPosition, transform.rotation);

            // обновить время стрельбы
            nextFireTime = Time.time + fireRate;
        }
    }
}
