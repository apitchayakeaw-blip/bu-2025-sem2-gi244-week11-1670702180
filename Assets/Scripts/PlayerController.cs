using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody rb;

    private InputAction moveAction;
    private InputAction smashAction;
    private InputAction breakAction;



    public Transform FocalPoint;
    public bool hasPowerUp = false;
    public bool hasStunPowerUp = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        moveAction = InputSystem.actions.FindAction("Move");
        smashAction = InputSystem.actions.FindAction("Smash");
        breakAction = InputSystem.actions.FindAction("Break");
    }

    // Update is called once per frame
    void Update()
    {
        var move = moveAction.ReadValue<Vector2>();
        rb.AddForce(move.y * speed * FocalPoint.forward);
        

        if (breakAction.IsPressed())
        {
            rb.linearVelocity = Vector3.zero;
        }


    }

    private void OnCollisionEnter(Collision collision)
    {
        if ( collision.gameObject.CompareTag("Enemy"))       
        {
            if (hasPowerUp == true)
            {
                var rb = collision.gameObject.GetComponent<Rigidbody>();
                var dir = collision.transform.position - transform.position;
                rb.AddForce(5 * dir.normalized , ForceMode.Impulse);
            }
        }

        if (hasStunPowerUp == true)
        {
            var rb = collision.gameObject.GetComponent<Rigidbody>();          
            rb.isKinematic = true;
        }
        
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PowerUp"))
        {
            hasPowerUp = true;
            Destroy(other.gameObject);
            

            if (countdownRotine != null )
            {
                StopCoroutine(countdownRotine);
            }

            countdownRotine = StartCoroutine(PowerUpCountDown());

            
        }

        if (other.CompareTag("StunPowerUp"))
        {
            hasStunPowerUp = true;
            Destroy(other.gameObject);

            if (countdownRotine != null)
            {
                StopCoroutine(countdownRotine);
            }

            countdownRotine = StartCoroutine(StunPowerUpCountDown());

        }


    }


    private Coroutine countdownRotine;

    IEnumerator PowerUpCountDown()
    {
        yield return new WaitForSeconds(10f);
        hasPowerUp = false;
    }

    IEnumerator StunPowerUpCountDown()
    {
        yield return new WaitForSeconds(10f);
        
        hasPowerUp = false;
    }


}
