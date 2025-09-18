using TMPro;
using UnityEngine;

public class MainEnemyScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private int _score = 0;

    void Awake()
    {
        //_scoreText = GetComponent<TextMeshPro>();
        _scoreText.text = _score.ToString();
    }

    public void AddScore(int point)
    {
        Debug.Log("Point" + point);
        _score += point;
        _scoreText.text = _score.ToString();
    }
}
