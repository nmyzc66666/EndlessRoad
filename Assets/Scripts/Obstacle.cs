using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// µÿ¥Ã¿‡
/// </summary>
public class Obstacle : MonoBehaviour
{
    private GameManager gameManager;

    private void Start()
    {
        gameManager = GameObject.FindAnyObjectByType<GameManager>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        gameManager.GameOver();
    }




}
