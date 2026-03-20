using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UIElements;
/// <summary>
/// 世界地形编辑器
/// </summary>
public class WorldGenerator : MonoBehaviour
{
   
    //网格材质
    public Material material;
    //每个正方形的边长
    public float scale;
    //用来设置柏林噪声坐标的变化
    public float perlinScale;
    public float offset;
    //地形面积 构成三角形的数量
    public Vector2 dimensions;
    //地形变化的高度
    public float waveHeight;
    //地形速度
    public float moveSpeed;
    //地形存储数组
    GameObject[] pieces = new GameObject[2];
    //柏林噪声变化偏移值
    public float randomess;
    //圆柱体地形对象
    private GameObject currentCyclinder;
    //确保连接2个圆柱体用的，看起来衔接的平滑，值越小就越不精细,相当于前行个正方形的顶点优化
    public float Starttransitionlength = 20f;
    private Vector3[] beginPoints;
    //地刺生成随机最大值
    public int startObstacleChance;
    //地刺
    public GameObject[] obstacles;
    //门
    public GameObject gate;
    public int gateChance;
    void Start()
    {

        beginPoints =  new Vector3[(int)dimensions.x+1];

        //地形创建 地形不断循环创建销毁 一开始先设置两个地形
        for (int i = 0; i < 2; i++)
        {
            GenerateWorldPiece(i);
        }


    }
    
    private void LateUpdate()
    {
        //创建并且删除地形 第2块的坐标原点小于z 说明第一块已经过去了 要生成新的一块了
        if(pieces[1] != null && pieces[1].transform.position.z <= 5) //小车默认不动在原点，地形z<5说明该地形已经到小车之后
        {
            //创建并且删除地形
            StartCoroutine(UpdateWorldPieces());
        }

    }
    //动态创建和删除地形的协程
    IEnumerator UpdateWorldPieces()
    {
        //进来说明第一块地形已经走过了 删除第一块地形
        Destroy(pieces[0]);
        //把第二块地形放到第一块   
        pieces[0] = pieces[1];
        //第二块重新生成一个新的
        pieces[1] = CreateCylinder();
        //设置新地形位置在第一块之后 第一块位置加上地形长度
        pieces[1].transform.position = pieces[1].transform.position + Vector3.forward * (dimensions.y * scale * Mathf.PI);
        //设置旋转
        pieces[1].transform.rotation = pieces[0].transform.rotation;
        //设置地形结束的点 并且给地形添加速度
        UpdateSingpiece(pieces[1]);

        yield return null;
    }

    //游戏开始时先创建两个地形
    void GenerateWorldPiece(int i)
    {
        //地形创建 并且保存到数组中
      pieces[i] =  CreateCylinder();

       //放置地形 根据索引放置不同位置 地形长度 长度就是z的正方形数量再*每个正方形边长 并且旋转180°，*i代表该地形是第几块 
      pieces[i].transform.Translate(Vector3.forward * (dimensions.y * scale * Mathf.PI) * i);
        //地形创建结束点 标记地形尾部位置 将来移动用
        UpdateSingpiece(pieces[i]);
    }

    //地形创建结束点 标记地形尾部位置 将来移动用
    void UpdateSingpiece(GameObject piece)
    {
        //让地形动起来
        BasicMovement basicMovement = piece.AddComponent<BasicMovement>();
        basicMovement.moveSpeed = moveSpeed;

        //创建结束点 = 地形当前开始位置 + 地形的长度 的点就是结束点
        GameObject endPoint = new GameObject();
        endPoint.transform.position = piece.transform.position + Vector3.forward * (dimensions.y * scale * Mathf.PI);

        //设置结束点的父节点
        endPoint.transform.parent = piece.transform;
        endPoint.name = "endPoint";

        //每一次加偏移，增加变化设置柏林噪声的随机值
        offset += randomess;

    }



    //地形创建
    GameObject CreateCylinder()
    {
        //地形对象创建
        GameObject newCylinder = new GameObject();
        newCylinder.name = "world piece";


        currentCyclinder = newCylinder;

        //给地形对象添加网格相关组件 网格需要MeshFilter设置 和MeshRendered负责渲染
        MeshFilter meshFilter = newCylinder.AddComponent<MeshFilter>(); 
        MeshRenderer meshRenderer = newCylinder.AddComponent<MeshRenderer>();

        //设置网格
        meshFilter.mesh = Generate();//获取网格

        //添加网格碰撞器
        newCylinder.AddComponent<MeshCollider>();


        //设置网格材质 要先设置网格再设置网格碰撞器
        meshRenderer.material = material;


        return newCylinder;

    }

    //创建网格
    Mesh Generate()
    {
        //创建一个网格对象
        Mesh mesh = new Mesh();
        mesh.name = "MESH";

        //设置网格相关属性如UV 顶点 三角形数量等等 用来设置网格的具体形状等
        Vector3[] vertices = null; //顶点
        Vector2[] uvs = null; //UV 
        int[] triangles = null; //三角面片数量

        //设置网格形状
        CreateShape(ref vertices, ref uvs, ref triangles);

        //赋值
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;

        mesh.RecalculateNormals();

        return mesh;
    }

    //设置网格形状
    void CreateShape(ref Vector3[] vertices,ref Vector2[] uvs,ref int[] triangles)
    {
        //设置x方向和z方向正方形的数量 网格由许多正方形构成 正方形由两个三角形构成 两个三角形一共要6个点构成
        int xcount = (int)dimensions.x;
        int zcount = (int)dimensions.y;

        //设置顶点和UV的数量
        vertices = new Vector3[(xcount+1)*(zcount+1)];
        uvs = new Vector2[(xcount + 1) * (zcount + 1)];

        //计算半径
        float radius = xcount * scale * 0.5f;
        //顶点放置序号
        int index=0;

        //双循环计算设置顶点坐标
        for (int x = 0; x <= xcount; x++)
        {
            //x代表每一列的第一个正方形
            for(int z = 0; z <= zcount; z++)
            {
                //z代表每一行的第一个正方形

                //设置每一个顶点的旋转角度
                float angle = x * Mathf.PI * 2f / xcount;
                //通过角度计算每一个顶点需要放置的位置
                vertices[index] = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, z * scale * Mathf.PI);
                //某个顶点的UV值就设置成 一开始以矩形计算的顶点位置就行
                uvs[index] = new Vector2(x * scale, z * scale);

                //使用柏林噪声

                //柏林噪声坐标值
                // 使用 Perlin 噪声生成 X 和 Z 值
                float pX = (vertices[index].x * perlinScale) + offset;
                float pZ = (vertices[index].z * perlinScale) + offset;
                // 将顶点移动到中心位置（保持 z 坐标）并使用 Perlin 噪声调整位置
                Vector3 center = new Vector3(0, 0, vertices[index].z); //用于设置变化的方向
                vertices[index] += (center - vertices[index]).normalized * Mathf.PerlinNoise(pX, pZ) * waveHeight;


                //地形连接优化算法 优化开头部分的顶点 相当于是前5行的顶点优化 让两个地形可以首尾连接更平滑和无缝连接
                if (z < Starttransitionlength && beginPoints[0] != Vector3.zero)
                {
                    float perlinPercentage = z * (1f / Starttransitionlength);
                    Vector3 beginPoint = new Vector3(beginPoints[x].x, beginPoints[x].y, vertices[index].z);
                    vertices[index] = (perlinPercentage * vertices[index]) + ((1 - perlinPercentage) * beginPoint);
                }
                else if (z == zcount)
                {
                    beginPoints[x] = vertices[index];
                }

                if(UnityEngine.Random.Range(0, startObstacleChance) == 0 &&  !(gate == null && obstacles.Length == 0))
                {
                    //在 z 方向上生成障碍物
                    CreateItem(vertices[index],x);

                }


                index++;
            }
        }

        //初始化三角形序列 一个正方形由两个三角形组成 每个三角形有三个顶点需要连接
        triangles = new int[xcount * zcount * 3 * 2];
        //三角形序列当前索引
        int current = 0;
        int[]  boxBase;

        //双循环设置三角形序列
        for(int x = 0; x < xcount; x++)
        {
            //每次三角形要连接的顶点
            boxBase = new int[]{
         x * (zcount + 1),
         x * (zcount + 1) + 1,
        (x + 1) * (zcount + 1),
         x * (zcount + 1) + 1,
        (x + 1) * (zcount + 1) + 1,
        (x + 1) * (zcount + 1),
    };

            // 遍历 z 轴上的所有位置
            for (int z = 0; z < zcount; z++)
            {
                // 增加顶点索引并创建三角形
                for (int i = 0; i < 6; i++)
                {
                    boxBase[i] = boxBase[i] + 1;
                }

                // 使用六个顶点填充三角形
                for (int j = 0; j < 6; j++)
                {
                    triangles[current + j] = boxBase[j] - 1;
                }

                // 增加当前索引
                current += 6;
            }

        }

    }

    //生成障碍物
    void CreateItem(Vector3 vert,float x)
    {
        //获取要生成障碍物的中点位置
        Vector3 zCenter = new Vector3(0,0,vert.z);

        //随机数判断生成地刺还是门
        GameObject newItem = Instantiate(UnityEngine.Random.Range(0, gateChance) == 0 ? gate : obstacles[UnityEngine.Random.Range(0, obstacles.Length)]);

        //设置位置和旋转
        newItem.transform.position = vert;
        newItem.transform.rotation = Quaternion.LookRotation(zCenter - vert, Vector3.up);
        //设置父对象在地形上
        newItem.transform.SetParent(currentCyclinder.transform, false);


    }

    //获取地形位置
    public GameObject GetPiece()
    {
        return pieces[0];
    }
}
