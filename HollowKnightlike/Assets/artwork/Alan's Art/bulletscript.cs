using UnityEngine;

public class bulletscript : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //This checks if said object is the player.
        if (collision.gameObject.tag != "Enemy")
        {
            Destroy(gameObject);
        }
    }
}
