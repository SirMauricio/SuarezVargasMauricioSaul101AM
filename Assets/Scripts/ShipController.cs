using UnityEngine;
using UnityEngine.InputSystem;
using System.Threading;
using System.Threading.Tasks;

public class ShipController : MonoBehaviour
{

    public float propulsionForce = 12000f;
    public float lateralForce = 7500f;

    public Rigidbody2D rb;
    public SpriteRenderer CambioPropulsion;
    public Color defaultColor = Color.darkSeaGreen;
    public Color propulsionColor = Color.yellow; 
    public bool Activo = false; 
    private Vector2 moveInput = Vector2.zero;
    private float propulsionInput = 0f;
    private float initialGravityScale;
    private bool hasStarted = false;
    private const float InitialGravity = 0f;

    void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        initialGravityScale = rb.gravityScale == 0 ? 1f : rb.gravityScale;
        rb.gravityScale = InitialGravity;
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnPropulsion(InputAction.CallbackContext context)
    {
        propulsionInput = context.ReadValue<float>();

        if (!hasStarted && context.performed)
        {
            StartGame();
        }

        if (Activo)
        {
            if (context.performed)
            {
                if (CambioPropulsion != null) CambioPropulsion.color = propulsionColor;
            }
            else if (context.canceled)
            {
                if (CambioPropulsion != null) CambioPropulsion.color = defaultColor;
            }
        }
    }

    void StartGame()
    {
        hasStarted = true;
        Activo = true;
        rb.gravityScale = initialGravityScale;
    }

    void FixedUpdate()
    {

        if (!Activo) return; 

        if (propulsionInput > 0)
        {
            rb.AddForce(Vector2.up * propulsionForce * Time.fixedDeltaTime, ForceMode2D.Force);
        }
        rb.AddForce(Vector2.right * moveInput.x * lateralForce * Time.fixedDeltaTime, ForceMode2D.Force);
    }
}