using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private CharacterController controlador;
    public Animator animador;

    // REFERENCIA NECESARIA PARA LA ORIENTACIÓN
    // Asegúrate de arrastrar el objeto de la cámara a este campo en el Inspector.
    public Transform camaraPrincipal; 

    public float velocidadMovimiento = 5f;
    public float velocidadRotacion = 500f;
    public float gravedad = 9.81f;
    public float fuerzaSalto = 5f;

    private Vector3 velocidadCaida;
    private Vector3 direccionMovimiento;

    // Animator Parameters
    private const string PARAM_CAMINANDO = "estaCaminando";
    private const string PARAM_EN_PISO = "estaEnElPiso";
    private const string PARAM_GOLPEAR = "Golpear";

    // Grounded stabilizer
    private bool groundedAnimStable = true;
    private float groundedTimer = 0f;

    public HandHitbox leftHandHitbox; 

    void Start()
    {
        controlador = GetComponent<CharacterController>();
        if (animador == null)
            animador = GetComponent<Animator>();
        
        if (camaraPrincipal == null)
        {
            Debug.LogWarning("ADVERTENCIA: Falta asignar la 'Camara Principal'. El movimiento no estará orientado a la cámara.");
        }
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        ManejarGravedad();
        ManejarMovimiento();
        ManejarInputs();
        ManejarAnimaciones();
    }

    private void ManejarGravedad()
    {
        if (controlador.isGrounded)
        {
            if (velocidadCaida.y < 0)
                velocidadCaida.y = -2f;
        }
        else
        {
            velocidadCaida.y -= gravedad * Time.deltaTime;
        }
    }

    private void ManejarMovimiento()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 inputDir = new Vector3(h, 0, v).normalized;

        if (inputDir.magnitude >= 0.1f)
        {
            if (camaraPrincipal != null)
            {
                // 1. Obtener el ángulo de rotación de la cámara en el eje Y (Yaw)
                float targetAngle = camaraPrincipal.eulerAngles.y;
                
                // 2. Crear un Cuaternión de rotación a partir del ángulo de la cámara
                Quaternion rotation = Quaternion.Euler(0f, targetAngle, 0f);
                
                // 3. Aplicar la rotación del input de WASD usando la rotación de la cámara.
                // Esto transforma el input local (hacia adelante/atrás/lado) en un vector del mundo.
                Vector3 moveDir = rotation * inputDir;
                
                // 4. Calcular la rotación deseada para el personaje: Mirar a la dirección del movimiento
                Quaternion rotDeseada = Quaternion.LookRotation(moveDir);

                // 5. Aplicar la rotación suavemente
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    rotDeseada,
                    velocidadRotacion * Time.deltaTime
                );

                // 6. Establecer la dirección de movimiento
                direccionMovimiento = moveDir;
            }
            else
            {
                // Fallback si la cámara no está asignada
                Quaternion rotDeseada = Quaternion.LookRotation(new Vector3(inputDir.x, 0, inputDir.z));
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    rotDeseada,
                    velocidadRotacion * Time.deltaTime
                );
                direccionMovimiento = inputDir;
            }
        }
        else
        {
            direccionMovimiento = Vector3.zero;
        }

        Vector3 movFinal = direccionMovimiento * velocidadMovimiento;
        controlador.Move((movFinal + velocidadCaida) * Time.deltaTime);
    }

    private void ManejarInputs()
    {
        if (Input.GetKeyDown(KeyCode.Space) && controlador.isGrounded)
        {
            velocidadCaida.y = fuerzaSalto;
        }

        if (Input.GetMouseButtonDown(0)) // GOLPE
        {
            animador.SetTrigger(PARAM_GOLPEAR);
        }
    }

    private void ManejarAnimaciones()
    {
        float vel = direccionMovimiento.magnitude;
        animador.SetFloat(PARAM_CAMINANDO, vel);

        if (controlador.isGrounded)
            groundedTimer = 0.15f;
        else
            groundedTimer -= Time.deltaTime;

        groundedAnimStable = groundedTimer > 0f;
        animador.SetBool(PARAM_EN_PISO, groundedAnimStable);
    }

    public void ActivarGolpe()
    {
        if (leftHandHitbox != null)
            leftHandHitbox.active = true;
    }

    public void DesactivarGolpe()
    {
        if (leftHandHitbox != null)
            leftHandHitbox.active = false;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // vacío
    }
}