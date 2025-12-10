using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private Vector2 initialVelocity;
    [SerializeField] private float velocityMultiplier;

    private Rigidbody2D ballRb;
    private bool isBallMoving;

    void Start()
    {
        ballRb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // Para lanzar la pelota vemos si se presiona el espacio
        if (Input.GetKeyDown(KeyCode.Space) && !isBallMoving)
        {
            Launch();
        }


    }

    private void Launch()
    {
        // quitamos a la pelota de ser hijo del jugador
        transform.parent = null;

        // Ponemos la velocidad como la hemos indicado en el inspector
        ballRb.velocity = initialVelocity;

        // cambiamos el booleano a true
        isBallMoving = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Chequeamos si la pelota ha colisionado con un bloque
        if (collision.gameObject.CompareTag("Block"))
        {
            Destroy(collision.gameObject);

            // Añadimos velocidad para mayor dificultad
            ballRb.velocity *= velocityMultiplier;

            GameManager.Instance.BlockDestroyed();
        }

        VelocityFix();
    }

    private void VelocityFix()
    {
        float velocityDelta = 0.5f;
        float minVelocity = 0.2f;

        if (Mathf.Abs(ballRb.velocity.x) < minVelocity)
        {
            velocityDelta = Random.value < 0.5f ? velocityDelta : -velocityDelta;
            ballRb.velocity += new Vector2(velocityDelta, 0f);
        }

        if (Mathf.Abs(ballRb.velocity.y) < minVelocity)
        {
            velocityDelta = Random.value < 0.5f ? velocityDelta : -velocityDelta;
            ballRb.velocity += new Vector2( 0f, velocityDelta);
        }

    }
}
