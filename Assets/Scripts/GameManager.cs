using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Utilizamos el gamemanager como lugar centralizado para ciertas cuestiones globales de un juego
    // Aqui lo utilizamos para hacer un seguimiento de la cantidad de bloques que hay en un nivel y lo que es el paso de niveles

    private int blocksLeft;
    public static GameManager Instance { get; private set; } // Nos asegura que solo hay 1

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }
    void Start()
    {
        blocksLeft = GameObject.FindGameObjectsWithTag("Block").Length; // Para saber cuantos bloques tengo
    }

    public void BlockDestroyed()
    {
        blocksLeft--;

        // Chequeamos si la cantidad de bloques es 0
        if (blocksLeft <= 0)
        {
            // Pasamos al siguiente nivel
            LoadNextLevel();
        }
    }

    private void LoadNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // Por si el jugador pierde
    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
