using System.Collections;
using Mythmatic.TurretSystem;
using UnityEngine;



public class spawn : MonoBehaviour
{
    public static float spawntime = 45f;

    public static int tcount = 0;
    public GameObject enemyprefab;

    public static bool levelup1=false;
    public static bool levelup2;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        StartCoroutine(spawnEnemy());
    }
    void Update()
    {
        if (TurretController.toshoot == true && !levelup1)
        {
            spawntime -= 29f;
            StopAllCoroutines();
            StartCoroutine(spawnEnemy());
            levelup1 = true;
        }

    }
 
    // {
    //     if (tcount == 1 && !levelup1)
    //     {
    //         spawntime = 12f;

    //         levelup1 = true;

    //         StopAllCoroutines();
    //         StartCoroutine(spawnEnemy());
    //     }

    //     if (tcount == 2 && !levelup2)
    //     {
    //         spawntime = 5f;

    //         levelup2 = true;

    //         StopAllCoroutines();
    //         StartCoroutine(spawnEnemy());
    //     }
    


    // Update is called once per frame
    IEnumerator spawnEnemy()
    {
        while (true)
        {
            Instantiate(enemyprefab, transform.position, Quaternion.identity);
            yield return new WaitForSeconds(spawntime);
        }
    }
}
