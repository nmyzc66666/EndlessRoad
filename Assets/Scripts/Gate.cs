using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 门类
/// </summary>
public class Gate : MonoBehaviour
{
    private GameManager gameManager;
    //是否已经加过分
    private bool addScore=false;


    private void Start()
    {
        gameManager = GameObject.FindAnyObjectByType<GameManager>();
    }
    private void OnTriggerEnter(Collider other)
    {
  
        if (!(other.gameObject.transform.root.tag == "Player") || addScore)
        {
            return;
        }
        addScore = true;
        gameManager.UpdateScore(1);
    }



}
