using UnityEngine;

public class scrollobject : MonoBehaviour
{
[SerializeField] private float scrollSpeed = 2f;
[SerializeField] private float resetPositionX = -20f;
[SerializeField] private float startPositionX = 20f;
    void Update()
    {
        transform.position += Vector3.left * scrollSpeed * Time.deltaTime;
        if (transform.position.x <= resetPositionX)
        {
            transform.position = new Vector3(startPositionX, transform.position.y, transform.position.z);
        }
    }
}
