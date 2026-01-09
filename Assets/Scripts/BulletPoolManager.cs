using UnityEngine;
using System.Collections.Generic;

public class BulletPoolManager : MonoBehaviour
{
    public GameObject bulletPrefab;
    public List<GameObject> bulletPoolList;
    public int amount = 20;

    private void Awake()
    {
        StartPool();
    }

    private void StartPool()
    {
        bulletPoolList = new List<GameObject>();
        for(int i =0; i < amount; i++)
        {
            var bullet = Instantiate(bulletPrefab, transform);
            bullet.SetActive(false);
            bulletPoolList.Add(bullet);
        }
        
    }
    public GameObject GetBulletsFromPool()
    {
        for(int i =0; i < amount; i++)
        {
            if (!bulletPoolList[i].activeInHierarchy)
            {
                return bulletPoolList[i];
            }
        }

        return null;
        
    }
}