using UnityEngine;

public class Problem2 : MonoBehaviour
{
    [SerializeField] public float speed = 30f; // Speed of the object
    [SerializeField] public float acceleration = -6f; // Acceleration (negative for deceleration)
    public float Timepassed = 0;
    public bool Stoped = false;

    void Update()
    {
        if (speed > 0)
        {
            Timepassed += Time.deltaTime;
            speed += acceleration * Time.deltaTime;

            if (speed < 0)
            {
                speed = 0; // Ensure speed does not go negative
            }

            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
        else if (!Stoped)
        {
            Stoped = true;
            Debug.Log("Objeto detenido despues de " + Timepassed + " segundos, en la posicion " + transform.position.z);
        }
    }
}
