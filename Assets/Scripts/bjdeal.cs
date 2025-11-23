using System;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class bjdeal : MonoBehaviour
{
    public GameObject modelCard;
    public GameObject dealToPoint;
    List<string> vals = new List<string>();
    List<string> suits = new List<string>();
    List<string> cardFace = new List<string>();
    List<GameObject> cards = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        createcards();
        deal(2);
    }

    void createcards()
    {
        suits.Add("diamond");
        suits.Add("heart");
        suits.Add("clubs");
        suits.Add("spade");
        for (int i = 1; i < 14; i++)
        {
            vals.Add(i.ToString());
        }

        foreach (string s in suits)
        {
            foreach (string v in vals)
            {
                cardFace.Add("card_" + s + "_" + v);
            }
        }
    }

    public void deal(int count)
    {
        if (cards.Count != 0)
        {
            foreach (GameObject card in cards)
            {
                Destroy(card);
            }
        }
        cards = new List<GameObject> ();
        int dealcount = count;
        float cardSpacing = 69f;

        // calculate the total width of all cards
        float totalWidth = (dealcount - 1) * cardSpacing;
        int zpos = 0;
        // starting X so cards are centered around dealToPoint
        float startX = dealToPoint.transform.position.x - (totalWidth / 2);
        int runtot = 0;
        for (int i = 0; i < dealcount; i++)
        {
            Vector3 spawnPos = new Vector3(startX + (i * cardSpacing), dealToPoint.transform.position.y, zpos);
            GameObject obj = Instantiate(modelCard, spawnPos, Quaternion.identity);
            zpos -= 1;
            int randitem = UnityEngine.Random.Range(0, cardFace.Count);
            obj.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Cards/" + cardFace[randitem]);
            int cardval = int.Parse(cardFace[randitem].Split('_')[2]);
            if (cardval > 10)
            {
                cardval = 10;
            }
            else if (cardval == 1) 
            {
                cardval = 11;
            }
            runtot += cardval;
            cardFace.RemoveAt(randitem);
            cards.Add(obj);
            Debug.Log(runtot);
        }
    }
}
