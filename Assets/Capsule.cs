using UnityEngine;

public class Capsule : MonoBehaviour
{
    int life = 3;
    public GameObject bulletPrefab; // 弾のプレハブをインスペクターで入れる
    public Transform firePoint;     // 弾が出る位置（銃口など）
   // public Transform target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ///transform.LookAt(target);

        if (Input.GetKey(KeyCode.W))
        {
            //キーボードの「W」が押されている時の処理
            this.transform.Translate(0.0f, 0.0f, 0.05f);
        }
        if (Input.GetKey(KeyCode.S))
        {
            //キーボードの「S」が押されている時の処理
            this.transform.Translate(0.0f, 0.0f, -0.05f);
        }
        if (Input.GetKey(KeyCode.A))
        {
            //キーボードの「A」が押されている時の処理
            this.transform.Translate(-0.05f, 0.0f, 0.0f);
        }
        if (Input.GetKey(KeyCode.D))
        {
            //キーボードの「D」が押されている時の処理
            this.transform.Translate(0.05f, 0.0f, 0.0f);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }

        if (life <= 0)
        {
            // プレイヤーを消す
            Destroy(gameObject);
        }


    }

    void Shoot()
    {
        // 1. 弾を生成（位置と向きをコピー）
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // 2. 弾のRigidbodyを取得して飛ばす
      
        // 3. 5秒後に自動で消す（メモリ節約）
        Destroy(bullet, 1.0f);
    }

    float lastDamageTime; // 最後にダメージを受けた時間
    float damageInterval = 1.0f;
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.name == "Sphere")
        {
            if (Time.time > lastDamageTime + damageInterval)
            {
                // 相手の名前をログに表示
                Debug.Log(collision.gameObject.name + "に当たった！");
                lastDamageTime = Time.time;
                life -=1;
            }
        }
       

    }
}

