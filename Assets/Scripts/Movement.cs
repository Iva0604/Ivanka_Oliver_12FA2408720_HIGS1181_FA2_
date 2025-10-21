using UnityEngine;

public class P : MonoBehaviour
{
    public float moveSpeed = 10f;

    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(moveX, y: 0, moveZ);
        transform.Translate(move * moveSpeed * Time.deltaTime, Space.World);
    }
}