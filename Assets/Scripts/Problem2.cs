using UnityEngine;

public class Problem2 : MonoBehaviour
{
    [SerializeField] public float speed = 30f; // Speed of the object
    [SerializeField] public float acceleration = -6f; // Acceleration (negative for deceleration)
    public float Timepassed = 0;

    public bool Stoped = false;

    private void Start()
    {
        Debug.Log("Object started moving at speed: " + speed);

        
    }

    void Update()
    {
        Timepassed += Time.deltaTime;
        speed += acceleration * Time.deltaTime;

        if (speed > 0)
        {

            if (speed < 0)
            {
                speed = 0; // Ensure speed does not go negative
            }
            transform.Translate(Vector3.forward * speed * Time.deltaTime);

            Debug.Log("Current speed: " + speed + " after " + Timepassed + " seconds.");
        }
        else if(Stoped == false)
        {
            Stoped = true;
            Debug.Log("Object stopped after " + Timepassed + " seconds.");
        }
    }
}
