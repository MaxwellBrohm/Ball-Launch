using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManagerIce : MonoBehaviour
{
    int icePlatformCount;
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
            float RandomRotation = Random.Range(-45f, -15f);
            spawnPosition.y += Random.Range(4f, 16f);
            spawnPosition.x = Random.Range(-9f, 9f);
            GameObject platformIce = Instantiate(PlatformPrefab, spawnPosition, Quaternion.identity);
            platformIce.transform.rotation = Quaternion.Euler(new Vector3(0,0,RandomRotation));
        }
        icePlatformCount += platformCount;
    }
    public void DeductPlatform()
    {
        icePlatformCount--;
        if (icePlatformCount <= 15)
        {
            generatePlatforms();
        }
    }

    
}
