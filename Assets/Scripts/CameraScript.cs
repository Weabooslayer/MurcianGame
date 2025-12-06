using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public GameObject Jugador;

    void Update()
    {
        if (Jugador != null)
        { 
            Vector3 position = transform.position;
            position.x = Jugador.transform.position.x;
            transform.position = position;
        }
    }
}
