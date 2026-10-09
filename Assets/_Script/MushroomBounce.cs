using UnityEngine;

public class MushroomBounce : MonoBehaviour
{
    [SerializeField] private float bounceBoostMultiplayer = 5f;
    
    private float bounceBack;

    private Rigidbody2D playerRB;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Gets the player's Rigidbody
            playerRB = other.GetComponent<Rigidbody2D>();

            // Gets the fall speed of the player
            float fallSpeed = playerRB.linearVelocity.y;

            if (fallSpeed != 0)
            {
                // As long as fall sleep is more than 0 this will play, making it so the bounce back may be more or less, depending on what we want.
                bounceBack = Mathf.Abs(fallSpeed) * bounceBoostMultiplayer;
            }

            // makes it so the player wont bounce more than 30f over the ground.
            if (bounceBack > 30f)
            {
                bounceBack = 30f;
            }

            // Makes the player bounce back using the Rigidbody
            playerRB.linearVelocity = new Vector2(playerRB.linearVelocity.x, bounceBack);

        }
    }

}
