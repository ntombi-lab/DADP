using UnityEngine;

public class Action : MonoBehaviour
{
    void Start()
    {
        Warrior warrior = gameObject.AddComponent<Warrior>();
        warrior.Name = "Jo";
        warrior.Weapon = "Knife!";

        Debug.Log(warrior.Name);
        Debug.Log(warrior.Weapon);
    }

    
}
