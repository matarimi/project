using UnityEngine;

public class SpaenSystem : MonoBehaviour
    
{
    public Transform[] SpaenPoints;
    public GameObject  Ennemy;
    int randomSpawnPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpaenEnnemy", 0, 1.5f);
    }

    // Update is called once per frame
    void SpaenEnnemy()
    {
        randomSpawnPoint = Random.Range(0, SpaenPoints.Length);
        Instantiate(Ennemy, SpaenPoints[randomSpawnPoint].position,Quaternion.identity);
    }
}
