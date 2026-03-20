using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 地形速度旋转类
/// </summary>
public class BasicMovement : MonoBehaviour
{
    //速度
     public float moveSpeed;
     public float rotateSpeed = 50;

    private Car car;
    private WorldGenerator worldGenerator;
    private Transform carTansform;

    private bool lamp=false;

    // Start is called before the first frame update
    void Start()
    {
        worldGenerator = GameObject.FindAnyObjectByType<WorldGenerator>();
        car = GameObject.FindAnyObjectByType<Car>();
        if (car != null)
        {
            carTansform = car.transform;
        }
      
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(transform.forward * Time.deltaTime * moveSpeed);

        if(car != null)
        {
            CheckRotation();
        }

    }

    private void CheckRotation()
    {

        //确定旋转方向
        Vector3 direction = (lamp)?Vector3.right:Vector3.forward;

        //获取小车旋转
        float carRotation = carTansform.eulerAngles.y;

        //判断当前小车旋转看是否大于我们定义好的 最大旋转角度的两倍 即看小车现在往哪边转 地形反方向转
        if (carRotation > car.rotateAngle * 2f)
        {
            //反方向转时 避免都是负方向时 旋转过快 所以减去360
            carRotation = (360 - carRotation) * -1f;
        }

        //设置地形旋转
        transform.Rotate(direction * -rotateSpeed * (carRotation / (float)car.rotateAngle) * (36f / worldGenerator.dimensions.x) * Time.deltaTime);

    }



}
