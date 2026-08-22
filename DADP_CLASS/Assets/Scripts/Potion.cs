using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Potion : MonoBehaviour
{
    public string potionName;
    public int potency;
    public int volume;

    
    public void Drink()
    {
        Debug.Log("You drank " + potionName + "/br" +  potency + "/br" + volume);
    }
}
