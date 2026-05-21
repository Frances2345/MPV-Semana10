using UnityEngine;

public class Problem1 : MonoBehaviour
{
    [SerializeField] public float speed = 30f; // Speed of the object
    [SerializeField] public float PointoStop = 40f;
    public bool Stoped = false;

    private void Start()
    {
        Debug.Log("Object started moving at speed: " + speed);


    }

    void Update()
    {
        if (transform.position.x < PointoStop)
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
        else
        {
            speed = 0; // Stop the object when it reaches the point
            Stoped = true;

            Debug.Log("Object has stopped at the point: " + PointoStop + " after " + Time.time + " seconds.");
        }
    }
}
