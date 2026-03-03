using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityGameFramework.Runtime;

public class DiaryPage : MonoBehaviour
{
    public int Number
    {
        get;
        private set;
    }
    public string Date {  
        get;
        private set;
    }

    public string Text
    {
        get;
        private set;
    }
    public string PicturePath
    {
        get;
        private set;
    }
    public DiaryPage(int a, string b,string c)
    {
        Number = a;
        Date= b; Text = c;

    }


   /* public override bool ParseDataRow(string dataRowString, object userData)
    {
        string[] colstring = dataRowString.Split('\t');
        int index = 1;
        Number = int.Parse(colstring[index++]);
        m_Id = Number;
        Date = colstring[index++];
        Text = colstring[index++];
        PicturePath = colstring[index++];
        return true;
    }*/

}

