using UnityEngine;

// IMPORTANTE: Requerimos Rigidbody, no CharacterController
[RequireComponent(typeof(Rigidbody))] 
public class CPUController : MonoBehaviour
{
    private Rigidbody rb; // Ahora es un Rigidbody
    public Animator animador;

    public Transform objetivo; // ← El Player
    public float velocidadMovimiento = 3.5f;
    public float velocidadRotacion = 300f;
    // Eliminamos 'gravedad' y 'velocidadCaida' ya que Rigidbody las maneja

    // Parámetros Animator
    private const string PARAM_CAMINANDO = "estaCaminando";
    private const string PARAM_EN_PISO = "estaEnElPiso";
    private const string PARAM_GOLPEAR = "Golpear";
    private const string PARAM_SALTAR = "Saltar";

    // IA
    private float tiempoAccion = 0f;
    private bool estaEnElPiso = false; // Nuevo: Para el control de suelo con Rigidbody

    void Start()
    {
        rb = GetComponent<Rigidbody>(); // Obtenemos el Rigidbody
        if (animador == null) animador = GetComponent<Animator>();

        // Congelamos la rotación en X y Z. Es VITAL para que el CPU no se caiga o ruede
        // al ser empujado o al chocar.
        rb.freezeRotation = true; 
    }

    void Update()
    {
        // La gravedad se maneja por el Rigidbody.
        SeguirJugador();
        AccionesAleatorias();
        ManejarAnimaciones();
    }

    // Eliminamos la función ManejarGravedad()

    private void SeguirJugador()
    {
        if (objetivo == null) return;

        Vector3 dir = (objetivo.position - transform.position);
        dir.y = 0;
        float distancia = dir.magnitude;
        
        // Rotación hacia el player
        if (distancia > 1.2f)
        {
            Quaternion rot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, rot, velocidadRotacion * Time.deltaTime
            );

            // Movimiento: Usamos Rigidbody.velocity
            Vector3 movimientoHorizontal = dir.normalized * velocidadMovimiento;
            // Mantenemos la velocidad vertical (rb.velocity.y) para respetar la gravedad y los empujes
            rb.linearVelocity = new Vector3(movimientoHorizontal.x, rb.linearVelocity.y, movimientoHorizontal.z);

            animador.SetFloat(PARAM_CAMINANDO, 1f);
        }
        else
        {
            // Quieto: Frenamos el movimiento horizontal, pero mantenemos la gravedad
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            animador.SetFloat(PARAM_CAMINANDO, 0f);
        }
    }

    private void AccionesAleatorias()
    {
        tiempoAccion -= Time.deltaTime;

        if (tiempoAccion <= 0)
        {
            int accion = Random.Range(0, 3);

            switch (accion)
            {
                case 0:
                    animador.SetTrigger(PARAM_GOLPEAR);
                    break;
                case 1:
                    if (estaEnElPiso)
                    {
                        // Para saltar, aplicamos una fuerza al Rigidbody
                        rb.AddForce(Vector3.up * 300f); 
                        animador.SetTrigger(PARAM_SALTAR);
                    }
                    break;
                case 2:
                    // No hacer nada (idle)
                    break;
            }

            tiempoAccion = Random.Range(1f, 3f);
        }
    }

    private void ManejarAnimaciones()
    {
        animador.SetBool(PARAM_EN_PISO, estaEnElPiso); 
    }

    // =========================================================================
    // NUEVAS FUNCIONES DE COLISIÓN PARA RIGIDBODY (Chequeo de estar en el piso)
    // =========================================================================
    
    private void OnCollisionStay(Collision collision)
    {
        // Revisa si la superficie de contacto es plana y está debajo
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.7f) // 0.7f es un buen umbral para detectar el suelo
            {
                estaEnElPiso = true;
                return;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        estaEnElPiso = false;
    }
}