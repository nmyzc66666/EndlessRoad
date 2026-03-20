using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
/// <summary>
/// /游戏管理器
/// </summary>
public class GameManager : MonoBehaviour
{
    //时间
    private float time;
    //UI
    public Text timeLabel;
    public Text scoreLabel;
    public Text gameOverScoreLabel;
    public Text gameOverBestScoreLabel;

    //当前分数
    private int score = 0;
    //游戏是否结束
    private bool gameOver;
    //游戏结束动画播放器
    public Animator gameOverAnimator;

    //车
    private Car car;
    // Start is called before the first frame update
    void Start()
    {
        car = GameObject.FindAnyObjectByType<Car>();
        PlayerPrefs.SetInt("best", -1);
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        int timer = (int)time;
        //秒
        int seconds = timer % 60;
        //分
        int minutes = timer / 60;

        string secondRounded = ((seconds < 10 ? "0" : "")) + seconds;
        string minutesRounded = ((minutes < 10 ? "0" :"")) + minutes;

        timeLabel.text = minutesRounded + ":" +  secondRounded;

        if (gameOver)
        {
            // 检查用户是否按下回车键或者点击屏幕/鼠标左键，且点击不在 UI 元素上
            if (Input.GetKeyDown(KeyCode.Return) ||
                (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject()))
            {
                // 如果是触摸屏设备，且触摸点不在 UI 元素上
                if (!(Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began &&
                      EventSystem.current.IsPointerOverGameObject((Input.GetTouch(0).fingerId))))
                {
                    // 重新开始游戏
                    ReStartGame();
                }
            }
        }


    }

    //更新分数
    public void UpdateScore(int points)
    {
        score += points;
   
        scoreLabel.text = ""+score.ToString();

    }
    //游戏结束
    public void GameOver()
    {
        if(gameOver)
        {
            return;
        }

        gameOver = true;
        //设置结束动画
        gameOverAnimator.SetTrigger("GameOver");
        //设置分数
        SetScore();
        //汽车爆炸
        car.GameOverCar();
        foreach (BasicMovement basicMovement in GameObject.FindObjectsByType<BasicMovement>(FindObjectsSortMode.None) )
        {
            basicMovement.moveSpeed = 0;
            basicMovement.rotateSpeed = 0;

        }





    }

    //设置分数
    private void SetScore()
    {
        if(score > PlayerPrefs.GetInt("best"))
        {
            PlayerPrefs.SetInt("best",score);
        }

        //显示最大分数
        gameOverBestScoreLabel.text = "Best：" + PlayerPrefs.GetInt("best");
        //显示当前分数
        gameOverScoreLabel.text = "Score：" + score;
  }


    // 重新1开始游戏的功能
    public void ReStartGame()
    {
        // 启动加载场景的协程
        StartCoroutine(LoadScene("Menu"));
    }

    // 加载场景的协程
    IEnumerator LoadScene(string scene)
    {
        // 等待 0.6 秒的过渡动画时间
        yield return new WaitForSeconds(0.6f);

        // 加载指定的场景
        SceneManager.LoadScene(scene);
    }

}
