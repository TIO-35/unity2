using UnityEngine;
using UnityEngine.SceneManagement;

public class Sphere : MonoBehaviour
{
    int hit = 0;
    float lastDamageTime; // 最後にダメージを受けた時間
    float damageInterval = 0.2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public Transform target; // 追いかける対象（Playerなど）をインスペクターで入れる
                             //public float speed = 50.0f;

    public float thresholdY = -10f; // 切り替える高さのしきい値
    public string nextSceneName = "Deathscene"; // 遷移先のシーン名

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;

        // 1. ターゲットの方を向く
        transform.LookAt(target);

        // 2. 前方に移動する
        transform.Translate(0.0f, 0.0f, 0.1f);

        // オブジェクトのY座標がしきい値を下回ったら
        if (transform.position.y < thresholdY)
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time > lastDamageTime + damageInterval)
            {
                // 相手の名前をログに表示
                Debug.Log(collision.gameObject.CompareTag("Player") + "に当たった！");
                lastDamageTime = Time.time;
                transform.Translate(0.0f, 0.0f, -50.0f);
            }
           
               
            
        }


    }

}
