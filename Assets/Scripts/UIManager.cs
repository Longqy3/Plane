using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    private static UIManager instance;
    public static UIManager Instance => instance;
    private List<GameObject> HPList = new List<GameObject>();
    //  单个血量对象
    public GameObject hpObj;
    //  全部血量的父类
    private GameObject mHP;
    //  Canvas
    private GameObject mCan;
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        mCan = Instantiate(Resources.Load<GameObject>("Canvas"));
        mHP = Instantiate(Resources.Load<GameObject>("HP"), mCan.transform);
    }

    /// <summary>
    /// 初始化UI面板的血量
    /// </summary>
    /// <param name="hp"></param>
    public void InitHP(int hp)
    {
        for(int i = 1; i <= hp; i++)
        {
            HPList.Add(Instantiate(hpObj, mHP.transform));
        }
    }

    /// <summary>
    /// 减少UI上显示的血量
    /// </summary>
    public void DeleteHP()
    {
        GameObject mObj = HPList[HPList.Count - 1];
        Destroy(mObj);
        HPList.Remove(mObj);
    }
}
