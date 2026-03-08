using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class GenerateAsteroidField : MonoBehaviour
{
    [Header ("Spawner Settings")]
    public GameObject asteroidPrefab;
    public int asteroidDensity;
    public int seed;
    public float innerRadius;
    public float outerRadius;
    public float height;
    public bool isrotatingClockwise;

    [Header("Asteroid Settings")]
    public float minOrbitSpeed;
    public float maxOrbitSpeed;
    public float minRotationSpeed;
    public float maxRotationSpeed;

    private UnityEngine.Vector3 localPosition;
    private UnityEngine.Vector3 worldOffset;
    private UnityEngine.Vector3 worldPosition;
    private float randomRadius;
    private float randomRadian;
    private float x;
    private float y;
    private float z;

    private void Start()
    {
        Random.InitState(seed);

        for (int i = 0; i <asteroidDensity; i++) 
        {
            do
            {
                randomRadius = Random.Range(innerRadius, outerRadius);
                randomRadian = Random.Range(0, (2 * Mathf.PI));

                y = Random.Range(-(height / 2), (height / 2));
                x = randomRadius * Mathf.Cos(randomRadian);
                z = randomRadius * Mathf.Sin(randomRadian);
            }
            while (float.IsNaN(z) && float.IsNaN(x));

            localPosition = new UnityEngine.Vector3(x, y, z);
            worldOffset = transform.rotation*localPosition;
            worldPosition = transform.position + worldOffset;

            GameObject asteroid = Instantiate(asteroidPrefab, worldPosition, UnityEngine.Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
            asteroid.AddComponent<BeltObject>().SetupBeltObject(Random.Range(minOrbitSpeed,maxOrbitSpeed), Random.Range(minRotationSpeed,maxRotationSpeed), gameObject, isrotatingClockwise);
            asteroid.transform.SetParent(transform);
        }
    }

}
