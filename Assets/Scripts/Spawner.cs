using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{

    public GameObject enemy0Prefab;
    public float enemy0SpawnInterval = 1;

    public GameObject enemy1Prefab;
    public float enemy1SpawnInterval = 5;

    public GameObject enemy2Prefab;
    public float enemy2SpawnInterval = 10;

    public GameObject award1Prefab;
    public float award1SpawnInterval = 4;

    public GameObject award2Prefab;
    public float award2SpawnInterval = 7;

    public GameObject award3Prefab;
    public float award3SpawnInterval = 11;

    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("SpawnEnemy0", 1, enemy0SpawnInterval);
        InvokeRepeating("SpawnEnemy1", 2, enemy1SpawnInterval);
        InvokeRepeating("SpawnEnemy2", 3, enemy2SpawnInterval);
        InvokeRepeating("SpawnAward1", 4, award1SpawnInterval);
        InvokeRepeating("SpawnAward2", 5, award2SpawnInterval);
        InvokeRepeating("SpawnAward3", 6, award3SpawnInterval);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnEnemy0()
    {
        // SpawnEnemy(enemy0Prefab, -1.98f, 1.98f);
        SpawnEnemy(enemy0Prefab);
    }

    void SpawnEnemy1()
    {
        // SpawnEnemy(enemy1Prefab, -1.95f, 1.95f);
        SpawnEnemy(enemy1Prefab);
    }

    void SpawnEnemy2()
    {
        // SpawnEnemy(enemy2Prefab, -1.46f, 1.46f);
        SpawnEnemy(enemy2Prefab);
    }

    // void SpawnEnemy(GameObject enemyPrefab, float minX, float maxX)
    // {
    //     if(BulletPool.Instance == null)
    //     {
    //         Debug.LogError("场景中没有找到 BulletPool! ");
    //         return;
    //     }
    //     float x = Random.Range(minX, maxX);
    //     Vector3 position = new Vector3(x, transform.position.y, transform.position.z);
    //     BulletPool.Instance.SpawnBullet(enemyPrefab, position, transform.rotation);
    // }

    void SpawnEnemy(GameObject enemyPrefab)
    {
        if(enemyPrefab == null)
        {
            Debug.LogError("敌人预制体为空！");
            return;
        }
        if(BulletPool.Instance == null)
        {
            Debug.LogError("场景中没有找到 BulletPool! ");
            return;
        }

        Camera mainCamera = Camera.main;
        if(mainCamera == null)
        {
            Debug.LogError("没有找到主摄像机，请确认摄像机的 Tag 是 MainCamera。");
            return;
        }
        float cameraDistance = Vector3.Dot(transform.position - mainCamera.transform.position, mainCamera.transform.forward);
        Vector3 leftEdge = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0.5f, cameraDistance));
        Vector3 rightEdge = mainCamera.ViewportToWorldPoint(new Vector3(1f, 0.5f, cameraDistance));
        Vector3 topEdge = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 1f, cameraDistance));
        SpriteRenderer spriteRenderer = enemyPrefab.GetComponentInChildren<SpriteRenderer>();
        if(spriteRenderer == null || spriteRenderer.sprite == null)
        {
            Debug.LogError("敌人预制体上没有可用的 SpriteRenderer。", enemyPrefab);
            return;
        }
        Vector3 spriteSize = spriteRenderer.sprite.bounds.extents;
        Vector3 spriteScale = spriteRenderer.transform.lossyScale;
        float halfWidth = spriteSize.x * Mathf.Abs(spriteScale.x);
        float halfHeight = spriteSize.y * Mathf.Abs(spriteScale.y);
        float minX = leftEdge.x + halfWidth;
        float maxX = rightEdge.x - halfWidth;
        if(minX > maxX)
        {
            Debug.LogError("敌人宽度大于摄像机可见区域。", enemyPrefab);
            return;
        }
        float x = Random.Range(minX, maxX);
        float y = topEdge.y + halfHeight;
        Vector3 spawnPosition = new Vector3(x, y, topEdge.z);
        BulletPool.Instance.SpawnBullet(enemyPrefab, spawnPosition, transform.rotation);
    }

    void SpawnAward1()
    {
        float x = Random.Range(-1.96f, 1.96f);
        Instantiate(award1Prefab, new Vector3(x, transform.position.y, transform.position.z), transform.rotation);
    }

    void SpawnAward2()
    {
        float x = Random.Range(-1.96f, 1.96f);
        Instantiate(award2Prefab, new Vector3(x, transform.position.y, transform.position.z), transform.rotation);
    }

    void SpawnAward3()
    {
        float x = Random.Range(-1.96f, 1.96f);
        Instantiate(award3Prefab, new Vector3(x, transform.position.y, transform.position.z), transform.rotation);
    }

}
