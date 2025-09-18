using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGame : MonoBehaviour
{
    public void EndScene()
    {
        Debug.Log("Выйти из игры ептать!");
        Application.Quit();
    }
}
