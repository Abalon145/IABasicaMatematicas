using UnityEngine;

public class JugadorMovimiento : MonoBehaviour
{

    // speed: velocidade de desprazamento.
    public float speed = 10.0f;

    // Update es llamado una vez por cada fotograma.
    // Recoge la entrada del usuario (teclas de dirección) para mover al jugador.
    // Aplica la velocidade y el tiempo para un movimiento suave.
    // Mueve el jugador según la entrada recibida.
    void Update()
    {
        float translationY = Input.GetAxis("Vertical") * speed;
        float translationX = Input.GetAxis("Horizontal") * speed;

        translationY *= Time.deltaTime;
        translationX *= Time.deltaTime;

        transform.Translate(translationX, 0, translationY);
        
    }

}
