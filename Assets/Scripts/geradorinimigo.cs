using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class geradorinimigo : MonoBehaviour
{
    public Inimigo[] InimigoPrefab;
    [Min(0.1f)] public float Intervalos = 1;

    private void Start()
    {
        StartCoroutine(GerarInimigos()); 
    }
    
    public IEnumerator GerarInimigos()
    {
        while (true) 
        {
            Instantiate(InimigoPrefab[0], transform.position, Quaternion.identity);  
            yield return new WaitForSeconds(Intervalos);

        }

    }
}
