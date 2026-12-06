using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class NPCMovimiento : MonoBehaviour
{

    //Objetivo que debe seguir el NPC (el jugador)
    public GameObject goal;
    //Vector al que se debe dirigir el NPC (posicion del jugador)
    Vector3 direction;
    //Boolean que indica al NPC si debe seguir al jugador
    Boolean follow = false;
    //Velocidad a la que el NPC se moverá hacia el jugador
    public float speed = 5f;
    
    private void LateUpdate()
    {
        //Si el jugador pulsa la tecla f se activara o desactivará el modo seguir
        //del NPC
        if (Input.GetKeyDown("f"))
        {
            follow = !follow;
        }

        //Mientras el modo seguir esté activado, el NPC seguirá la posición del jugador
        if (follow == true)
        {
            direction = goal.transform.position - this.transform.position;
        
            if (direction.magnitude > 2)
            {
                Vector3 velocity = direction.normalized * speed * Time.deltaTime;
                this.transform.position = this.transform.position + velocity;
            }

        }

    }
   
    
}