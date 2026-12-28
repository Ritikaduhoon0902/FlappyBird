using UnityEngine;

public class obstaclemoment : MonoBehaviour
{

    void Update()
    {
      transform.position += Vector3.left * 5f * Time.deltaTime;
      if (transform.position.x < -10f)
      {
          Destroy(gameObject);
      }  
    }
}
