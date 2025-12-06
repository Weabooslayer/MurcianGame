using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalaScript : MonoBehaviour
{
    public float Speed;
    public AudioClip Sound;

    private Rigidbody2D Rigidbody2D;
    private Vector2 Direction;
    
    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Camera.main.GetComponent<AudioSource>().PlayOneShot(Sound); // Funci�n que ejecuta efectos de sonido
    }

    private void FixedUpdate()
    {
        Rigidbody2D.velocity = Direction * Speed;
    }

    public void SetDirection(Vector2 direction)
    {
        Direction = direction;
    }

    public void DestroyBullet()
    {
        Destroy(gameObject); // Destruye la bala 
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        JugadorScript jugador = collision.GetComponent<JugadorScript>();
        EnemigoScript enemigo = collision.GetComponent<EnemigoScript>();

        if (jugador != null)
        {
            jugador.Hit();
        }
        if (enemigo != null)
        {
            enemigo.Hit();
        }
        DestroyBullet(); // Si colisionamos con algo llamamos a la funci�n para destruir la bala
    }
}
