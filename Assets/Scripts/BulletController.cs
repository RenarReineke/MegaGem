using UnityEngine;

public class BulletController : MonoBehaviour
{
    public int bulletSpeed = 10;
    public float bulletLifeTime = 2.0f;
    public int bulletDamage = 1;

    void Start()
    {
        // переместить пулю
        GetComponent<Rigidbody>().linearVelocity = transform.forward * bulletSpeed;

        // уничтожить пулю
        Destroy(gameObject, bulletLifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            // уничтожить врага при попадании
            Debug.Log("Враг уничтожен: " + other.gameObject);
            other.gameObject.GetComponent<EnemyController>().TakeDamage(bulletDamage);

            // уничтожить пулю при попадании
            Destroy(gameObject);
        }

        if (other.gameObject.CompareTag("Food"))
        {
            // уничтожить врага при попадании
            Debug.Log("Добыча уничтожена: " + other.gameObject);
            Debug.Log("Добыча уничтожена: " + other.gameObject.GetComponent<Food>());
    
            other.gameObject.GetComponent<Food>().TakeDamage(bulletDamage);

            // уничтожить пулю при попадании
            Destroy(gameObject);
        }
    }
}
