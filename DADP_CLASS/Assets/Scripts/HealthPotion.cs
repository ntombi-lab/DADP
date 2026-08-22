using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPotion : Potion
{

   public void RestoreHealth(int health)
    {
        health += 4;
    }
}
