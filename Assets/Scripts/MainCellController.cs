using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class MainCellController : MonoBehaviour
{
    // движение персонажа
    public int speed = 5;
    private float offset;
    private float rotateAngle = 1.0f;

    private GameObject playerHealthBarScale;

    // характеристики персонажа
    private int maxHealth = 5;
    public int health;

    void Awake()
    {
        health = maxHealth;
    }

    void Start()
    {
        playerHealthBarScale = GameObject.Find("PlayerHealthBarScale");
    }

    void Update()
    {}

    private void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        offset = speed * Time.deltaTime;

        if (GetComponent<Rigidbody>() != null)
        {
            float axeX = Input.GetAxis("Horizontal");
            float axeZ = Input.GetAxis("Vertical");

            Vector3 movement = new Vector3(axeX, 0, axeZ);

            transform.Translate(movement * offset);
            
            if (Input.GetKey(KeyCode.Q))
            {
                transform.Rotate(Vector3.down, rotateAngle);
            }

            if (Input.GetKey(KeyCode.E))
            {
                transform.Rotate(Vector3.up, rotateAngle);
            }

            if (Input.GetKey(KeyCode.Escape))
            {
                Debug.Log("Уже сваливаешь? Пффф!");
                SceneManager.LoadScene("MainMenu");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
       if (other.CompareTag("Food")) {
            GameObject food = other.gameObject;

            int healing = food.GetComponent<Food>().healing;

            TakeHealing(healing);
            food.SetActive(false);
            ScalePlayerHealthBar((float)health / maxHealth);
        }

        if (other.CompareTag("Enemy"))
        {
            GameObject enemy = other.gameObject;

            int damage = enemy.GetComponent<EnemyController>().Attack();
            Debug.Log(damage);

            TakeDamage(damage);
            enemy.SetActive(false);

            ScalePlayerHealthBar((float)health / maxHealth);
        }
    }

    void ScalePlayerHealthBar(float value)
    {
        playerHealthBarScale.GetComponent<PlayerHealthBarScale>().Scale(value);
    }

    void TakeDamage(int damage)
    {
        health -= damage;

        Debug.Log("Damage: " + damage);
        Debug.Log("Health: " + health);

        if (health <= 0)
        {
            Debug.Log("Ты проиграл, слабак!");
            SceneManager.LoadScene("GameOver");
        }
    }

    void TakeHealing(int healing)
    {
        if (health >= maxHealth) return;

        if (health + healing > maxHealth)
        {
            health = maxHealth;
            return;
        }
        
        health += healing;
    }
}
