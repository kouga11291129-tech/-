using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;


public class Boss5LessHpAttackPrefab : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        SoundSEManager.Instance.PlayBallSound();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            PhotonNetwork.Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Trap"))
        {
            PhotonNetwork.Destroy(gameObject);
        }
    }
}
