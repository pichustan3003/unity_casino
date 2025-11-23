using System;
using System.Xml.Serialization;
using Unity.Mathematics.Geometry;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class testsquare : MonoBehaviour
{
    public GameObject originShape;
    float x, y;
    public Transform parentobj;
    int ymarg = -1;
    GameObject obj;
    List<Vector3> cardpos = new List<Vector3>();
    List<GameObject> cards = new List<GameObject>();
    List<string> vals = new List<string>();
    List<string> suits = new List<string>();
    List<string> cardFace = new List<string>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        x = -892f;
        y = 460.5841f;
        suits.Add("diamond");
        suits.Add("heart");
        suits.Add("clubs");
        suits.Add("spade");
        for (int i=1; i<14; i++)
        {
            vals.Add(i.ToString());
        }

        foreach (string s in suits)
        {
            foreach (string v in vals)
            {
                cardFace.Add("card_"+s+"_"+v);
            }
        }

        int xmarg = (int)Mathf.Round((1920-(originShape.transform.localScale.x*10))/10+1);
        ymarg = (int)Mathf.Round((1080 - (originShape.transform.localScale.y * 6)) / 6 + 1);
        for (int i = 0; i < 6; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                if (i == 5 && j > 1)
                {
                    break;
                }
                obj = Instantiate(originShape, new Vector3(x, y), originShape.transform.rotation, parentobj);
                obj.transform.localPosition = new Vector3(x, y, 0);
                obj.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Cards/" + cardFace[(i * 10 + j)]);
                cardpos.Add(obj.transform.position);
                cards.Add(obj);
                x += xmarg + 135;
            }
            y -= ymarg + 158.832f;
            x = -892;

        }
        foreach (GameObject obj in cards)
        {
            int rand = UnityEngine.Random.Range(0, cardpos.Count);
            obj.transform.position = cardpos[rand];
            cardpos.Remove(cardpos[rand]);
        }
    }
}
