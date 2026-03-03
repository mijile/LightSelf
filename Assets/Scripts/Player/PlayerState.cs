using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityGameFramework.Runtime;

public class PlayerState : MonoBehaviour
{
    public int Health { 
        get;
        set;
    }
    public int Profit
    { 
        get;
        set; 
    }
    public int Time { 
        get;
        set; 
    }

    public int PurposeMoney
    {
        get;
        set;
    }
    public PlayerState(int health, int purposeMoney, int time)
    {
        Health = health;
        Profit = 0;
        Time = time;
        PurposeMoney = purposeMoney;
    }

    /*public override bool ParseDataRow(string dataRowString, object userData)
    {
        string[] colstring = dataRowString.Split('\t');
        int index = 1;
        m_Id = int.Parse(colstring[index++]);
        Health = int.Parse(colstring[index++]);
        PurposeMoney = int.Parse(colstring[index++]);
        Time = int.Parse(colstring[index++]);
        Profit = 0;
        return true;
    }*/

}