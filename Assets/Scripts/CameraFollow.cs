using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 摄像机跟随
/// </summary>
public class CameraFollow_ : MonoBehaviour
{
    //旋转变换阻尼
    public float rotateDamping;
    //高度变换阻尼
    public float heightDamping;
    //跟随的目标
    public Transform followTarget;
    //当前相机旋转值
    private float currentRotate;
    //目标旋转值
    private float targetRotate;
    //目标高度
    private float targetHeight;
    //当前高度
    private float currentHeight;
    //高度差
    public float height;
    //相机偏移位置
    public float targeBackDistance;

    

    private void LateUpdate()
    {

        if (followTarget == null)
        {
            return;
        }

        //获取旋转值
        targetRotate = followTarget.eulerAngles.y;
        currentRotate = transform.eulerAngles.y;
        //获取高度
        targetHeight = followTarget.position.y + height;
        currentHeight = transform.position.y;

        //平滑旋转
        currentRotate = Mathf.LerpAngle(currentRotate, targetRotate, rotateDamping * Time.deltaTime);
        //平滑高度
        currentHeight = Mathf.Lerp(currentHeight,targetHeight, heightDamping * Time.deltaTime);


        //设置旋转
        Quaternion rotation = Quaternion.Euler(0, currentRotate, 0);

        //设置位置和高度
        transform.position = followTarget.position;
        //设置向后偏移的大小和方向
        transform.position -=  rotation * Vector3.forward  * targeBackDistance ;
        //设置高度
        transform.position = new Vector3(transform.position.x,currentHeight,transform.position.z);

        //摄像机看向目标
        transform.LookAt(followTarget);

    }

}
