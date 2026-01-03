using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Attack_Enum
{
    Player_Type_one,
    Enemy_Type_one,
    Enemy_Type_two
}

public abstract class BasePlane : MonoBehaviour
{
    public int hp;
    public int attack;
    public Attack_Enum myType;

    public abstract void Move();
    public abstract void Attack();
    public abstract void Wound();
}
