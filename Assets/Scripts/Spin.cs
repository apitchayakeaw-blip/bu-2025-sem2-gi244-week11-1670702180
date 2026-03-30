using UnityEngine;

public class Spin : MonoBehaviour
{
   public Transform target;

    Rigidbody rb;
   
    void Start()
    {
        
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = target.position;
    }

   

   
}
