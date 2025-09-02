using System.Collections;
using UnityEngine;

public class level2spawner : MonoBehaviour
{
    public float spawntime = 10f;
    public float initialspawn = 0f;
    public GameObject enemyprefab;
    public bool waveup=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {
        if (wavemanager.level2 == true && !waveup)
        {
            if (wavemanager.wavestart == true)
            {
                StartCoroutine(spawnenemy1());
                waveup = true; 
            }


            
        }
        

    }

    IEnumerator spawnenemy1()
    {
        while (true)
        {
              Instantiate(enemyprefab, transform.position, Quaternion.identity);
              yield return new WaitForSeconds(spawn.spawntime);

        }

    }


    // void Start()
    // {

    //     StartCoroutine(spawnEnemy());
    // }
    // void Update()
    // {
    //     if (TurretController.toshoot == true && !levelup1)
    //     {
    //         spawntime -= 29f;
    //         StopAllCoroutines();
    //         StartCoroutine(spawnEnemy());
    //         levelup1 = true;
    //     }

    // }
    //  IEnumerator spawnEnemy()
    // {
    //     while (true)
    //     {
    //         Instantiate(enemyprefab, transform.position, Quaternion.identity);
    //         yield return new WaitForSeconds(spawntime);
    //     }
    // }

}
