
using TMPro;
using UnityEngine;

public enum EnemyState { Patrol, Attack };

public class EnemyController : MonoBehaviour
{
    [SerializeField]
    private int maxHealth = 2;
    [SerializeField]
    private int health;
    [SerializeField]
    private int damage = 1;
    [SerializeField] private GameObject _healthBarScale;
    [SerializeField] private TextMeshPro _name;

    //move
    [SerializeField]
    private float attackRange = 10f;
    [SerializeField]
    private float attackSpeed = 1.2f;
    [SerializeField]
    private float patrolSpeed = 1f;
    [SerializeField]
    private float patrolRadius = 100f;

    private Transform player;
    private Vector3 patrolDestination;
    private EnemyState enemyState = EnemyState.Patrol;

    private AudioSource[] audioSources;
    private MainEnemyScore mainScore;

    // опыт за убийство этого врага
    [SerializeField] private int expaForKilling = 1;


    private void Awake()
    {
        health = maxHealth;
        damage = 1;
        player = GameObject.FindWithTag("Player").transform;
        audioSources = GetComponents<AudioSource>();
        mainScore = GameObject.Find("HitPoints").GetComponent<MainEnemyScore>();

        SetName();

    }

    void Start()
    {
        SetRandomPatrolDestination();
    }

    void Update()
    {
        Move();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        ScaleHealthBar((float)health / maxHealth);

        audioSources[3].Play();

        if (health <= 0)
        {
            Die();
        }
    }

    public void TakeHealing(int healing)
    {
        if (health >= maxHealth) return;

        if (health + healing > maxHealth)
        {
            health = maxHealth;
            return;
        }
    }

    public int Attack()
    {
        return damage;
    }

    void MoveToPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * attackSpeed * Time.deltaTime;

        transform.LookAt(player.position);

        audioSources[2].Play();

        if (GetDistanceToPlayer() < 10f)
        {
            transform.localScale = new Vector3(3f, 1f, 1f);
            gameObject.GetComponent<Renderer>().material.color = Color.red;
            Debug.Log("ўас укушу!!!");
        }
    }

    void MoveToPatrolDestination()
    {
        Vector3 direction = (patrolDestination - transform.position).normalized;
        transform.position += direction * patrolSpeed * Time.deltaTime;

        transform.LookAt(patrolDestination);

        audioSources[1].Play();

        if (GetDistanceToPatrolDestination() < 1f)
        {
            SetRandomPatrolDestination();
        }

        if (GetDistanceToPlayer() < attackRange)
        {
            enemyState = EnemyState.Attack;
        }
    }

    float GetDistanceToPlayer()
    {
        return Vector3.Distance(transform.position, player.position);
    }

    float GetDistanceToPatrolDestination()
    {
        return Vector3.Distance(transform.position, patrolDestination);
    }

    void SetRandomPatrolDestination()
    {
        patrolDestination = transform.position + new Vector3(Random.Range(-patrolRadius, patrolRadius), 0f, Random.Range(-patrolRadius, patrolRadius));
    }

    void Move()
    {
        switch (enemyState)
        {
            case EnemyState.Patrol:
                MoveToPatrolDestination();
                break;

            case EnemyState.Attack:
                MoveToPlayer();
                break;
        }
    }

    void ScaleHealthBar(float value)
    {
        _healthBarScale.transform.localScale = new Vector2(value, 1f);
    }

    public void SetName()
    {
        _name.text = "Ѕармалей" + Random.Range(1, 1000);
    }

    void Die()
    {
        Destroy(gameObject);
        audioSources[3].Play();

        mainScore.AddScore(expaForKilling);
    }
}
