using JetBrains.Annotations;
using UnityEngine;

public class Sword : Weapon
{
    int damage;
    public override void Attack()
    {
        Debug.Log("the weapon is slashing"); 
    }

    public Sword(string Name, int Damage)//refer to bow for explanation - this is a possible solution
    {
        damage = Damage;
        name = Name;
    }

    void Update()
    {
        
    }
}
