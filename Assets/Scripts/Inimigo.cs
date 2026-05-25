using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inimigo : MonoBehaviour
{
    public int vida = 1;


    public void AplicarDano(int dano)
    {
        vida -= dano;
        if(vida == 0)
        {
            Destroy(gameObject);
        }
    }

    Vector3 direcao = Vector2.right;
    private void Update()
    {

        if(transform.position.x > 9)
        {
            direcao = Vector2.left;
         }
        if(transform.position.x < -9)
        {
            direcao = Vector2.right;
        }
        transform.position += direcao*Time.deltaTime;
    }
}
