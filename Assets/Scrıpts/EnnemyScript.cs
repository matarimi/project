using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnnemyScript : MonoBehaviour
{
    public GameObject Target;
    public float speed;
    public GameObject Explosion;

    private PlayerMoverment playerScript; // ✔️ Player scriptine erişim

    void Start()
    {
        // ✔️ PlayerMovement scriptini bul
        playerScript = FindObjectOfType<PlayerMoverment>();
    }

    void Update()
    {
        // ✔️ Oyun başlamadıysa düşman hareket etmesin
        if (!playerScript.gameStarted)
            return;

        // ✔️ Oyun başladıysa player’a doğru hareket et
        transform.position = Vector2.MoveTowards(
            transform.position,
            Target.transform.position,
            speed * Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Instantiate(Explosion,transform.position, Quaternion.identity );
            Destroy(gameObject);
            Destroy(collision.gameObject);

        }
    }
}
