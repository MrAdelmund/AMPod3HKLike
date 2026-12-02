using UnityEngine;
using UnityEngine.SceneManagement;

public class killfloor : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            SceneManager.LoadScene("level1");
        }
    }
}
