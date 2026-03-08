using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject destroyedVFX;
    [SerializeField] AudioClip explosionSFX;
    private AudioSource cameraAudioSource;
    [SerializeField] int hitPoints = 3;
    [SerializeField] int score = 10;

    ScoreManager scoreManager;
    private void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
        cameraAudioSource = Camera.main.GetComponent<AudioSource>();
    }
    private void OnParticleCollision(GameObject other)
    {
        ProcessHit();
    }

    private void ProcessHit()
    {
        hitPoints--;

        if (hitPoints <= 0)
        {
            cameraAudioSource.PlayOneShot(explosionSFX, 1.5f);
            scoreManager.IncreaseScore(score);
            Instantiate(destroyedVFX, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }
}
