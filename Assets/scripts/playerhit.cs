using UnityEngine;

public class playerhit : MonoBehaviour
{

    private void OnCollisionEnter2D(Collision2D collision)
    {
       GameManager.Instance.GameOver();
    }
}
