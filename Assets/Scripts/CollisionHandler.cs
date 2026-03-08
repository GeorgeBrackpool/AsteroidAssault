using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] GameObject destroyVFX;

    GameSceneManager gameSceneManager;

    private void Start()
    {
        gameSceneManager = FindFirstObjectByType<GameSceneManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "EndLevel")
        {
            FindAnyObjectByType<SceneFader>().FadeToScene("GameOver");
        }
        else
        {
            gameSceneManager.ReloadLevel();
            Instantiate(destroyVFX, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
   
    }
}
