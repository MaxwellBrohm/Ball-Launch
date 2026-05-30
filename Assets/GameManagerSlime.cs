using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManagerSlime : MonoBehaviour
{
    int slimePlatformCount;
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
            spawnPosition.y += Random.Range(2f, 8f);
            spawnPosition.x = Random.Range(-9f, 9f);
            Instantiate(PlatformPrefab, spawnPosition, Quaternion.identity);
        }
        slimePlatformCount += platformCount;
    }
    public void DeductPlatform()
    {
        slimePlatformCount--;
        if (slimePlatformCount <= 15)
        {
            generatePlatforms();
        }
    }

    
}
