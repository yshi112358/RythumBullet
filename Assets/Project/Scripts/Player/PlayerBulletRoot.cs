using UnityEngine;
using System;

namespace Project.Player.Bullet
{

    [RequireComponent(typeof(BoxCollider2D))]
    public class PlayerBulletRoot : MonoBehaviour
    {
        public Rigidbody2D RB;
        [HideInInspector] public float bulletSpeed;
        float deleteTime, count = 0f;

        public void DeleteIn(float t)
        {
            deleteTime = t;
        }
        public void Del()
        {
            count = 0f;
            PlayerBulletManager.PBMInstance.DelShot(gameObject);
        }
        public void Start()
        {
            //RB.linearVelocity = new Vector2(0f,25f);
        }
        void FixedUpdate()
        {
            count += Time.deltaTime;
            if (count >= deleteTime) Del();
            transform.Translate(bulletSpeed * Time.deltaTime, 0f, 0f);//90°正方向に回転すると前(画面上)に動く
        }

        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.gameObject.CompareTag("Enemy")) Del();
        }
    }
}
