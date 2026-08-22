using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Action_Act3 : MonoBehaviour
{
    void Start()
    {
      
        /*create an instance of sword and bow on this game object
         * you can create an instance without a constructor - 
         * but in order to call certain values/parameters, you would have to
         * use a 'dot'(Zana terms) so eg. Sword.name = "Knifer" etc.
         * this is how you would have to set value in the current(?) class.*/

        Sword sword = gameObject.AddComponent<Sword>();
        Bow bow = gameObject.AddComponent<Bow>();

        /*this is a concept for SM1, not sure which week*/

        List<Weapon> weapons /*list name*/ = new List<Weapon> { sword, bow };

        //Call Attack() on each weapon
        foreach(Weapon weapon in weapons)
        {
            weapon.Attack();
        }





}

void Update()
    {
        
    }
}
