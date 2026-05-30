using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManagerIce1 : MonoBehaviour
{
    int ice1PlatformCount;
    public GameObject PlatformPrefab;
    public Vector3 spawnPosition = new Vector3();

    public int platformCount = 300; //platformCount = Mathf.infinity for infinity

    // Start is called before the first frame update
    void Start()
    {
        generatePlatforms();
    }
    public void generatePlatforms()
    {

        for (int i = 0; i < platformCount; i++)
        {
            float RandomRotation = Random.Range(15f, 45f);
            spawnPosition.y += Random.Range(4f, 16f);
            spawnPosition.x = Random.Range(-9f, 9f);
            GameObject platformIce = Instantiate(PlatformPrefab, spawnPosition, Quaternion.identity);
            platformIce.transform.rotation = Quaternion.Euler(new Vector3(0,0,RandomRotation));
        }
        ice1PlatformCount += platformCount;
    }
    public void DeductPlatform()
    {
        ice1PlatformCount--;
        if (ice1PlatformCount <= 15)
        {
            generatePlatforms();
        }
    }
    
}
