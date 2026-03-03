using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityGameFramework.Runtime;

public class TestText1 :MonoBehaviour
{


    public string Symbol
    {
        get;
        private set;
    }

    public int Number
    {
        get;
        private set;
    }

    public string LeftPerson
    {
        get;
        private set;
    }
    
    public string Text
    {
        get;
        private set;
    }
    public int ToNextNumber
    {
        get;
        private set;
    }

    public int Time
    {
        get;
        private set;
    }
    public TestText1(string sy,int num,string Left,string T, int toNext,int Ti)
    {
        Symbol = sy;
        Number = num;
        LeftPerson = Left;
        Text = T;
        ToNextNumber = toNext;
        Time= Ti;
    }

   /* public override bool ParseDataRow(string dataRowString, object userData)
    {
        string[] colstring = dataRowString.Split('\t');
        int index = 1;
        Symbol = colstring[index++];
        Number = int.Parse(colstring[index++]);
        m_Id = Number;
        LeftPerson = colstring[index++];
        Text = colstring[index++];
        ToNextNumber = int.Parse(colstring[index++]);
        Time= int.Parse(colstring[index++]);
        return true;
    }*/

}
