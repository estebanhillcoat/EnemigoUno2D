using UnityEngine;

public class Enemigo : MonoBehaviour
{
    public float velocidad = 2f;
    private int direccion = 1; // 1 = derecha, -1 = izquierda

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(velocidad * direccion, rb.velocity.y);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Cambia de dirección al chocar
        direccion *= -1;
    }
}
