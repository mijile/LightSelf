using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityGameFramework.Runtime;

public class Load : MonoBehaviour
{
    public List<TestText1> textDataList = new List<TestText1>();
    public List<DiaryPage> DiaryPageList = new List<DiaryPage>();
    public List<PlayerState> PlayerStateList = new List<PlayerState>();
    public List<TakeOutOrder> TakeOutOrderList = new List<TakeOutOrder>();
    void Start()
    {
            TextAsset textAsset = Resources.Load<TextAsset>("Text");
            if (textAsset != null)
            {
                string[] lines1 = textAsset.text.Split('\n');


                foreach (string line in lines1)
                {
                    if (line.StartsWith("#") || string.IsNullOrEmpty(line.Trim()))
                    {
                        continue;
                    }

                    string[] elements = line.Split('\t'); // 使用制表符 '\t' 分割字段
                    string symbol = elements[1];
                    int number = int.Parse(elements[2]);
                    string leftPerson = elements[3];
                    string text = elements[4];
                    int toNextNum = int.Parse(elements[5]);
                    int time = int.Parse(elements[6]);

                    TestText1 textData1 = new TestText1(symbol, number, leftPerson, text, toNextNum, time);
                    textDataList.Add(textData1);
                }
            }

        TextAsset diarys = Resources.Load<TextAsset>("OldDiary");
        if (diarys != null)
        {
            string[] lines2 = diarys.text.Split('\n');


            foreach (string line in lines2)
            {
                if (line.StartsWith("#") || string.IsNullOrEmpty(line.Trim()))
                {
                    continue;
                }

                string[] elements = line.Split('\t'); // 使用制表符 '\t' 分割字段

                int number = int.Parse(elements[1]);
                string date = elements[2];
                string text = elements[3];

                DiaryPage textData2 = new DiaryPage(number, date, text);
                DiaryPageList.Add(textData2);
            }
        }

        TextAsset states = Resources.Load<TextAsset>("State");
        if (states != null)
        {
            string[] lines3 = states.text.Split('\n');


            foreach (string line in lines3)
            {
                if (line.StartsWith("#") || string.IsNullOrEmpty(line.Trim()))
                {
                    continue;
                }

                string[] elements = line.Split('\t'); // 使用制表符 '\t' 分割字段

                int number = int.Parse(elements[1]);
                int hp = int.Parse(elements[2]);
                int money= int.Parse(elements[3]);
                int time = int.Parse(elements[4]);

                PlayerState textData3 = new PlayerState(hp, money, time);
                PlayerStateList.Add(textData3);
            }
        }

        TextAsset orders = Resources.Load<TextAsset>("OrderAttribute");
        if (orders != null)
        {
            string[] lines4 = orders.text.Split('\n');


            foreach (string line in lines4)
            {
                if (line.StartsWith("#") || string.IsNullOrEmpty(line.Trim()))
                {
                    continue;
                }

                string[] elements = line.Split('\t'); // 使用制表符 '\t' 分割字段
                
                int number = int.Parse(elements[1]);
                int profit = int.Parse(elements[2]);
                int hp = int.Parse(elements[3]);
                int time = int.Parse(elements[4]);
                int loc = int.Parse(elements[5]);
                int ploc = int.Parse(elements[6]);
                int isspecial = int.Parse(elements[7]);
                int specnum = int.Parse(elements[8]);
                string d = elements[9];
                int kind = int.Parse(elements[10]);
                

                TakeOutOrder textData4 = new TakeOutOrder(number,profit,hp,time,loc,ploc,isspecial,specnum,d,kind);
                TakeOutOrderList.Add(textData4);
            }
        }
    }
}