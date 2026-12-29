using UnityEngine;

public class SawBlade : MonoBehaviour
{
    public float rotateSpeed = 280f;

    void Update()
    {
        transform.Rotate(0f, 0f, -rotateSpeed * Time.deltaTime);
    }
}