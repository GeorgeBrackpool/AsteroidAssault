using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicPlayer : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
        SetUpSingleton();
    }
    private void SetUpSingleton()
    {
        if (FindObjectsByType(GetType(), FindObjectsSortMode.None).Length > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }
    // Update is called once per frame
    void Update()
    {
        Scene m_scene;//This code destroys the music player object to play the new music for those scenes.

        m_scene = SceneManager.GetActiveScene();

        if (m_scene.name == "MainMenu")
        {

            Destroy(gameObject);

        }
        if (m_scene.name == "GameOver")
        {
            Destroy(gameObject);
        }
    }
}
