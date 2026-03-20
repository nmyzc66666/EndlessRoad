using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;
/// <summary>
/// 汽车类
/// </summary>
public class Car : MonoBehaviour
{
    //获取轮子
    public Transform[] wheelMeshes;
    //获取轮子碰撞器
    public WheelCollider[] wheelColliders;

    //汽车属性
    public int rotateSpeed; //小汽车旋转速度
    public int wheelRotateSpeed;//轮子旋转速度
    public int rotateAngle;//默认每次小车旋转时的旋转角度
    public int targetRotate; //小汽车的目标旋转(每次更新旋转时实际要更新的旋转)

    //游戏结束时汽车爆炸
    public GameObject gameOverCar;

    //地面粒子特效
    public GameObject[] grassEffect;
    //特效高度
    public float grassEffectHeight;
    //是否添加力
    private bool addForce;

    //刚体
    private Rigidbody rigidbody;
    //给车增加力的点
    public Transform back;
    public float consttantBackForce;


    //轮胎摩擦点
    public GameObject[] skidPoint;
    //轮胎摩擦特效
    public GameObject skidMask;
    //轮胎摩擦大小
    public float skidEffectSize;
    //轮胎摩擦特效生成协程时间
    public float skidMaskDelay;
    //轮胎摩擦特效是否开启
    private bool skidMaskRoutine;
    //上一次旋转角度
    private float lateRotate;
    //旋转判定最小值
    public float minRotationDifference;

    //地形对象
    private WorldGenerator _worldGenertor;

    private void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        _worldGenertor = GameObject.FindAnyObjectByType<WorldGenerator>();
        //开启生成打滑特效协程
        StartCoroutine(SkidMask());
    }
    
    private void FixedUpdate()
    {
        //更新地面粒子特效生成
        UpdateEffect();

    }
    private void LateUpdate()
    {
        //更新轮子位置和小车旋转
        RotateCar();
    }
    //更新轮子位置和小车旋转
    void RotateCar()
    {
        //更新轮子位置和旋转
        for (int i = 0; i < wheelMeshes.Length; i++)
        {
            //通过碰撞器更新获取 每个轮子当前的位置 用来更新 小车轮子网格位置
            Quaternion nowQuat;
            Vector3 nowPos;
            wheelColliders[i].GetWorldPose(out nowPos, out nowQuat);

            //更新小车轮子网格位置
            wheelMeshes[i].position = nowPos;
            //更新小车轮子网格旋转
            wheelMeshes[i].Rotate(Vector3.right * Time.deltaTime * wheelRotateSpeed);

        }

        //更新小车角度 小汽车按下鼠标左键 或者按下左右键就旋转
        if (Input.GetAxis("Horizontal") != 0 || Input.GetMouseButton(0))
        {
            //计算并获取小汽车每次要更新的旋转值(targetRotate) == 更新小车角度
            updateTargetRotate();
        }
        else if (targetRotate != 0)//无操作就不设置旋转
        {
            targetRotate = 0;
        }

        if (targetRotate != 0)
        {
            //更新旋转
            //计算最终要旋转的角度
            Quaternion rotation = Quaternion.Euler(new Vector3(transform.localRotation.x, targetRotate, transform.localRotation.z));
            //平滑过渡到最终角度
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, rotateSpeed * Time.deltaTime);
        }
    }
    //计算并获取小汽车每次要更新的旋转值(targetRotate)的函数 == 更新小车角度
    private void updateTargetRotate()
    {
        //如果不按下左右键 根据鼠标位置在屏幕左右进行旋转
        if(Input.GetAxis("Horizontal") == 0)
        {
            //判断鼠标当前位置是否大于屏幕一半
            if(Input.mousePosition.x > Screen.width * 0.5f)
            {
                //是就右转
                targetRotate = rotateAngle;

            }
            else
            {  //不是就左转
                targetRotate = -rotateAngle;
            }

        }
        else//按下左右按键就根据按下的大小进行计算旋转
        {
            targetRotate = (int)Input.GetAxis("Horizontal") * rotateAngle;
        }
    }

    //轮胎摩擦特效生成协程
    IEnumerator SkidMask()
    {

        while (true)
        {
            yield return new WaitForSeconds(skidMaskDelay);

            //判断是否需要小车轮胎摩擦
            if (skidMaskRoutine)
            {
                //根据轮胎摩擦位置生成特效 
                for (int i = 0; i < skidPoint.Length; i++)
                {
                    GameObject newSkidMask = Instantiate(skidMask, skidPoint[i].transform.position, skidPoint[i].transform.rotation);
                    //获取地形设置父对象
                    newSkidMask.transform.parent = _worldGenertor.GetPiece().transform;
                    newSkidMask.transform.localScale = Vector3.one * skidEffectSize;

                }
            }

        }
        
    }

    //地面粒子特效更新
    void UpdateEffect()
    {
        //默认添加力
        addForce = true;

        //判断小车是不是在旋转 上一帧旋转角度 减去现在当前角度看有没有变化
        bool rotate = Mathf.Abs(lateRotate - transform.eulerAngles.y) > minRotationDifference;

        //判断轮胎后面两个轮胎是否接触地面
        for (int i = 0; i < 2; i++)
        {
            Transform wheelMesh = wheelMeshes[i+2];

            //判断轮胎是否接触地面
            if( Physics.Raycast(wheelMesh.position,Vector3.down, grassEffectHeight * 1.5f))
            {
                //显示粒子特效
                if (grassEffect[i].gameObject.activeSelf == false)//判断对象是否激活
                {
                    grassEffect[i].gameObject.SetActive(true);
                  //  Debug.Log("sss");
                }

                //更新粒子位置
                float effectHeight = wheelMeshes[i].position.y - grassEffectHeight;
                //由于小车不动地形动，所以变换x，y方向就行
                Vector3 targetPosition = new Vector3(grassEffect[i].gameObject.transform.position.x,effectHeight, wheelMeshes[i].position.z);
                //设置粒子位置和轮胎摩擦点位置
                grassEffect[i].transform.position = targetPosition;
                skidPoint[i].gameObject.transform.position = targetPosition;

                //此时接触地面不需要给小车施加力
                addForce = false;
            }else if(grassEffect[i].gameObject.activeSelf)//不接触地面时关闭粒子特效
            {
                grassEffect[i].gameObject.SetActive(false);
            }

        }

        if (addForce)
        {
            rigidbody.AddForceAtPosition(back.position, Vector3.down * consttantBackForce);
            //关闭轮胎摩擦
            skidMaskRoutine = false;
        }
        else //设置小车轮胎与地面摩擦
        {
            //目标旋转不为0
            if(targetRotate != 0)
            {
                //旋转了小车 并且轮胎摩擦没有开启
                if (rotate && skidMaskRoutine == false) 
                {
                    //显示小车摩擦
                    skidMaskRoutine = true;
                }else if(rotate == false && skidMaskRoutine) //小车不旋转 并且轮胎摩擦开启
                {
                    //关闭摩擦
                    skidMaskRoutine = false;
                }
            }
            else //直走不需要摩擦
            {
                skidMaskRoutine = false;
            }


        }

        lateRotate = transform.eulerAngles.y;

    }

    //游戏结束汽车爆炸
    public void GameOverCar()
    {
        Instantiate(gameOverCar, transform.position, Quaternion.identity);
        gameObject.SetActive(false);
    }

}
