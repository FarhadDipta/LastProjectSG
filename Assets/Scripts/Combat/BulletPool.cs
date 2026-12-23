using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [SerializeField] private Projectile bulletPrefab;
    [SerializeField] private int initialSize = 30;

    private readonly Queue<GameObject> pool = new Queue<GameObject>();

    private void Awake()
    {
        for (int i = 0; i < initialSize; i++)
        {
            CreateNewBullet();
        }
    }

    private GameObject CreateNewBullet()
    {
        GameObject obj = Instantiate(bulletPrefab.gameObject, transform);
        obj.SetActive(false);
        pool.Enqueue(obj);
        return obj;
    }

    public Projectile GetBullet(Vector3 position, Quaternion rotation)
    {
        // Otomatis menambah kapasitas jika seluruh peluru di pool sedang terpakai
        if (pool.Count == 0)
        {
            CreateNewBullet();
        }

        GameObject obj = pool.Dequeue();
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        return obj.GetComponent<Projectile>();
    }

    public void ReturnBullet(GameObject obj)
    {
        if (obj == null) return;
        obj.SetActive(false);
        pool.Enqueue(obj);
    }
}