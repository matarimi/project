using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMoverment : MonoBehaviour
{
    public float Speed;
    public float RotSpeed;

    public bool GameOver;
    public bool gameStarted = false; // ✔️ Oyun başlangıçta durur

    public GameObject GameOverObj;
    public GameObject MainMenuPanel;// ✔️ WELCOME paneli
    public GameObject Explosion;

    void Start()
    {
        GameOverObj.SetActive(false);  // ✔️ Game Over ekranı kapalı
        MainMenuPanel.SetActive(true); // ✔️ WELCOME ekranı açık
    }

    void Update()
    {
        // ✔️ Oyun başlamadıysa hareket etmeyi durdur
        if (!gameStarted) return;

        // ✔️ Hareket
        transform.Translate(Vector3.up * Speed * Time.deltaTime);

        // ✔️ Sağ sola dönüş
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate(new Vector3(0, 0, -1) * RotSpeed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Rotate(new Vector3(0, 0, 1) * RotSpeed * Time.deltaTime);
        }

        // ✔️ Game Over olduğunda player sprite kaybolur
        if (GameOver)
        {
            GetComponent<SpriteRenderer>().enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ✔️ Düşmana çarpınca Game Over
        if (collision.gameObject.CompareTag("Ennemy"))
        {
            Instantiate(Explosion, transform.position, Quaternion.identity);
            GameOver = true;
            GameOverObj.SetActive(true);
            gameStarted = false; // ✔️ Oyun durur
        }
    }

    // ✔️ PLAY butonu buna bağlanacak
    public void StartGame()
    {
        MainMenuPanel.SetActive(false); // Menü kapanır
        gameStarted = true;             // Oyun başlar
    }

    // ✔️ Retry butonu
    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
