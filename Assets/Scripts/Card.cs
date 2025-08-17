using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Card 
{
    public string cardName;
    public int power;

    public Card(string name, int power)
    {
        this.cardName = name;
        this.power = power;
    }

    public override string ToString()
    {
        return cardName + "(Power:" + power + ")";
    }
}

