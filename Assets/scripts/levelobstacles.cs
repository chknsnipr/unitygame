using Mythmatic.TurretSystem;
using UnityEngine;

public class levelobstacles : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    // Update is called once per frame
    void Update()
    {
        if(TurretController.toshoot == true)
        {
            Destroy(gameObject);
        }
        
    }
}
