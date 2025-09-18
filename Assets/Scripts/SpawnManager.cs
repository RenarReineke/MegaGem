using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private GameObject enemy;

    private AudioSource audio;

    [SerializeField]
    private float timeSpawn = 10f;
    [SerializeField]
    private float timer;
    [SerializeField]
    private float radius = 20f;

    void Start()
    {
        timer = timeSpawn;
        audio = GetComponent<AudioSource>();
    }

    
    void Update()
    {
        timer -= Time.deltaTime;

        //Debug.Log("Timer: " + timer);

        if (timer < 0)
        {
            timer = timeSpawn;
            GameObject newEnemy = Instantiate(enemy, transform.position, Quaternion.identity);
            audio.Play();
        }
    }
}
