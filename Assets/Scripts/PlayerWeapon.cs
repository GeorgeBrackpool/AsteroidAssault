using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] GameObject[] lasers;
    [SerializeField] RectTransform crosshair;
    [SerializeField] Transform targetPoint;
    AudioSource laserAudio;
    [SerializeField] AudioClip laserSound;
    [SerializeField] float targetDistance = 50f;


    bool isFiring = false;
    private void Start()
    {
        Cursor.visible = false;
        laserAudio = GetComponent<AudioSource>();
    }

    private void Update()
    {
        ProcessFiring();
        MoveCrosshair();
        MoveTargetPoint();
        AimLaserCannons();
    }


    public void OnFire(InputValue value)
    {
        isFiring = value.isPressed;
        if (laserSound != null && !laserAudio.isPlaying)
        {
            laserAudio.loop = true;
            laserAudio.clip = laserSound;
            laserAudio.Play();
        }
        else
        {
            laserAudio.Stop();
        }
    }

    void ProcessFiring()
    {
      

        foreach (GameObject laser in lasers)
        {
            var emmissionModule = laser.GetComponent<ParticleSystem>().emission;
            emmissionModule.enabled = isFiring;
        }
        
    }

    void MoveCrosshair()
    {
        crosshair.position = Mouse.current.position.ReadValue();
    }


    void MoveTargetPoint()
    {
        
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 targetPointPosition = new Vector3(mousePos.x, mousePos.y, targetDistance);
        targetPoint.position = Camera.main.ScreenToWorldPoint(targetPointPosition);
    }

    void AimLaserCannons()
    {
        foreach (GameObject laser in lasers)
        {
            Vector3 fireDirection = targetPoint.position - transform.position;
            Quaternion rotationToTarget = Quaternion.LookRotation(fireDirection);
            laser.transform.rotation = rotationToTarget;
        }
    }
}
