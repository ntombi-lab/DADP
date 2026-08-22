using UnityEngine;

public class Warrior : Character
{
    public string Weapon;
    public string Name;
    
    public Warrior(string name, string weapon): base (name)
    {    
        Weapon = weapon;
        
    }

    
}
