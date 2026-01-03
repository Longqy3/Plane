using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPlane : BasePlane
{
    //  飞机速度
    public float speed = 10f;
    //  子弹资源
    private GameObject mBulletRes;
    //  攻击间隔
    public float attckTime = 0.5f;
    //  记录现在的时间
    private float mNowTime;

    // Start is called before the first frame update
    void Start()
    {
        hp = 10;
        attack = 2;
        myType = Attack_Enum.Player_Type_one;
        mBulletRes = Resources.Load<GameObject>("Bullet1");
        mNowTime = Time.time;
        //  初始化UI面板血量
        UIManager.Instance.InitHP(hp);
    }

    // Update is called once per frame
    void Update()
    {
        if(mNowTime + attckTime < Time.time)
        {
            mNowTime = Time.time;
            Attack();
        }
        Move();
    }

    public override void Attack()
    {
        switch (myType)
        {
            case Attack_Enum.Player_Type_one:
                Instantiate(mBulletRes, transform.position + new Vector3(0, 0.9f, 0), Quaternion.identity);
                break;
            default:
                break;
        }
    }

    public override void Move()
    {
        // 1. 先执行原本的移动代码（例如根据 WASD 移动）
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(h, v, 0) * speed * Time.deltaTime, Space.World);

        // 2. 获取当前摄像机的尺寸信息
        // OrthographicSize 是摄像机高度的一半
        float screenHeight = Camera.main.orthographicSize;
        // 根据屏幕宽高比计算出宽度的一半
        float screenWidth = screenHeight * Screen.width / Screen.height;

        // 3. 限制飞机的坐标范围
        // 假设你的飞机大小约 0.5 个单位，设置一个偏移量 offset 避免飞机一半身体飞出去
        float offset = 0.7f;

        Vector3 pos = transform.position;

        // 限制 X 轴（左右边缘）
        pos.x = Mathf.Clamp(pos.x, -screenWidth + offset, screenWidth - offset);

        // 限制 Y 轴（上下边缘）
        pos.y = Mathf.Clamp(pos.y, -screenHeight + offset, screenHeight - offset);

        // 4. 重新赋值回 position
        transform.position = pos;
    }

    public override void Wound()
    {
        
    }

}
