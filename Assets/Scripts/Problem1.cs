using UnityEngine;

public class Problem1 : MonoBehaviour
{
    public float speed = 8f; // Speed of the object
    public float PointoStop = 40f;
    private float timePassed = 0f;
    public bool Stoped = false;

    void Update()
    {
        if (Stoped)
        {
            return;
        }

        if (transform.position.x < PointoStop)
        {
            timePassed += Time.deltaTime;
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
        else
        {
            transform.position = new Vector3(PointoStop, transform.position.y, transform.position.z);
            Stoped = true;

            Debug.Log("El objeto se ha detenido en el punto: " + PointoStop + " despues de " + timePassed + " segundos.");
        }
    }
}
