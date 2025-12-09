using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Pool;

namespace Project.Player.Bullet
{
    public class PlayerBulletManager : MonoBehaviour
    {
        public static PlayerBulletManager PBMInstance { get; private set; }
        [SerializeField] private GameObject normal_bullet;
        public static ObjectPool<GameObject> pool;
        void Awake()
        {
            if (PBMInstance != null && PBMInstance != this)
            {
                Destroy(gameObject);
                return;
            }
            PBMInstance = this;
        }
        void Start()
        {
            pool = new ObjectPool<GameObject>(
                OnCreatePooledObject,
                OnTakeFromPool,
                OnReleaseToPool,
                OnDestroyPooledObject
            );
        }
        GameObject OnCreatePooledObject()
        {
            GameObject bullet = Instantiate(normal_bullet);
            return bullet;
        }
        void OnTakeFromPool(GameObject target)
        {
            target.SetActive(true);
        }
        void OnReleaseToPool(GameObject target)
        {
            target.SetActive(false);
        }
        void OnDestroyPooledObject(GameObject target)
        {
            DestroyImmediate(target);
        }

        public GameObject GetBullet()
        {
            GameObject bul = pool.Get();
            return bul;
        }
        public void DelShot(GameObject target)
        {
            pool.Release(target);
        }
    }
}