using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed;

    private float bounds = 4.5f; // Cuanto se puede mover el jugador
    void Update()
    {
        Move();
    }

    private void Move()
    {
        float moveInput = Input.GetAxisRaw("Horizontal"); // Depende si apretamos flechas derecha o izquierda

        // Unity no nos deja modificar la x con transform
        // Nos creamos una variable Vector 2
        Vector2 playerPosition = transform.position;

        // A la componente x de esa variable si podemos modificarla
        playerPosition.x = Mathf.Clamp(playerPosition.x + moveInput * moveSpeed * Time.deltaTime, -bounds, bounds);

        // Debido a que es kinematic podemos utilizar transform directamente
        transform.position = playerPosition;
    }


}
