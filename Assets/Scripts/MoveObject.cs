using UnityEngine;

public class MoveObject : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        transform.Rotate(0, 50 * Time.deltaTime, 0);

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");   
        float moveY = (Input.GetKey(KeyCode.E) ? 1 : 0) + (Input.GetKey(KeyCode.Q) ? -1 : 0);

        transform.Translate(new Vector3(moveX, moveY, moveZ) * Time.deltaTime * 5);
    }
}
