using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BulletShooter : MonoBehaviour
{
    public GameObject BulletObj;
    public Transform ShootingPoint; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    // Update is called once per frame
    public float Timer;
        public float resetTimer;
    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && Timer<=0)
        {
            Instantiate(BulletObj, ShootingPoint.position, transform.rotation);
            Timer = resetTimer;
        }
        else
        {
            Timer -= Time.deltaTime;
        }
    }
}
