using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityGameFramework.Runtime;

public class TakeOutOrder : MonoBehaviour
{

    public int Profit
    {
        get;
        private set;
    }

    public int HealthConsume
    {
        get;
        private set;
    }

    public int TimeConsume
    {
        get;
        private set;
    }

    public int IsSpecialEvent
    {
        get;
        private set;
    }
    public int SpecialNum
    {
        get;
        private set;
    }


    public int Location
    {
        get;
        private set;
    }

    public int PurPosition
    {
        get;
        private set;
    }

    public int Number
    {
        get;
        private set;
    }

    public string Description 
    {
        get;
        private set;
    }

    public int Kind
    {
        get;
        private set;
    }

    public TakeOutOrder(int number, int profit, int hp,int time, int loc, int ploc, int isspecial, int specnum,string d, int kind)
    {
        Number=number;
        Profit = profit;
        HealthConsume=hp;
        TimeConsume=time;
        SpecialNum=specnum;
        Location=loc;
        PurPosition=ploc;
        IsSpecialEvent =isspecial;
        SpecialNum =specnum;
        Description=d;
        Kind=kind;
    }
    /*public override bool ParseDataRow(string dataRowString, object userData)
    {
        string[] colstring = dataRowString.Split('\t');
        int index = 1;
        m_Id = int.Parse(colstring[index++]);
        Number = m_Id;1
        Profit = int.Parse(colstring[index++]);2
        HealthConsume = int.Parse(colstring[index++]);3
        TimeConsume = int.Parse(colstring[index++]);4
        Location = int.Parse(colstring[index++]);5
        PurPosition = int.Parse(colstring[index++]);6
        IsSpecialEvent = int.Parse(colstring[index++]);7
        SpecialNum= int.Parse(colstring[index++]);8
        this.Description = colstring[index++];9
        Kind = int.Parse(colstring[index++]);10
        return true;
    }*/
}
