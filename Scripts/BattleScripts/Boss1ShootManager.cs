using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class Boss1ShootManager : MonoBehaviour
{

    private Boss1Manager boss1Manager;
    // Start is called before the first frame update
    void Start()
    {
        boss1Manager = FindObjectOfType<Boss1Manager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (boss1Manager != null)
        {
            if (collision.gameObject.CompareTag("Ground"))
            {
                boss1Manager.ReduceBossHp(10);
            }
        }
        PhotonNetwork.Destroy(gameObject);
    }


}
