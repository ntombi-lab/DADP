using UnityEngine;

public class Weapon : MonoBehaviour
{
    public string Name;
    public int Damage;
    public virtual void Attack() //virtual allows for potential overrides/modificiations
    {
        Debug.Log("the weapon is attacking"); 
        
    }



      
  
}
