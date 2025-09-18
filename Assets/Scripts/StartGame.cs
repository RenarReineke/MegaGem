using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public void StartScene()
    {
        Debug.Log("Начать играть ептать!");
        SceneManager.LoadScene("Game");
    }
}
