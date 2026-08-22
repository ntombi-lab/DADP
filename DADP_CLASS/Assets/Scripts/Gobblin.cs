using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gobblin : Enemy
{
   public void goblinDamage()
    {
        damage += 4;
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        TakeDamage();
        Debug.Log(health);
    }
}
