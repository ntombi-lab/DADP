using UnityEngine;

public class Bow : Weapon
{
    int damage;
    public override void Attack()
    {
        Debug.Log("the bow is attacking with an arrow shot");
    }
    public Bow(string Name, int Damage) //this is allowed but is used for when you want to place
    {                                   //certain fixed 'values' on certain parameters, eg. string Name = "Bow"
        damage = Damage;                //for the alternative solutions' explanation, look at the Action_Act3 Script
        name = Name;
    }
    
}
