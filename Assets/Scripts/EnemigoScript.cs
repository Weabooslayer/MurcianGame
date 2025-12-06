using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemigoScript : MonoBehaviour
{

    public GameObject BulletPrefab;
    public GameObject Jugador; // Referencia a jugador

    private float LastShoot;
    private int Health = 3; // Valor inicial de 3

    private void Update()
    {

        Vector3 direction = Jugador.transform.position - transform.position; // Vector direccion que va de nosotros al jugador
        if (direction.x >= 0.0f) transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        else transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);

        float distance = Mathf.Abs(Jugador.transform.position.x - transform.position.x); // Sacamos el valor absoluto para que no quede negativo el valor

        if (distance < 1.0f && Time.time > LastShoot + 0.25f)
        {
            Shoot();
            LastShoot = Time.time;
        }
    }

    private void Shoot()
    {
        // Debug.log("Shot"); //Función para hacer pruebas en debug y mostrarlas por consola al ejecutar la app

        Vector3 direction;
        if (transform.localScale.x == 1.0f) direction = Vector2.right;
        else direction = Vector2.left;

        GameObject bullet = Instantiate(BulletPrefab, transform.position + direction * 0.1f, Quaternion.identity);
        bullet.GetComponent<BalaScript>().SetDirection(direction);
    }

    public void Hit()
    {
        Health -= 1;
        if (Health == 0) 
            if (Jugador != null)
            {
                Destroy(gameObject);
            }
    }
}
