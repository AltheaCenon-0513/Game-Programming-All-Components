using UnityEngine;

public class PlatformMovement : MonoBehaviour
{
    [SerializeField] private Vector2 velocity;
	private Transform toConnect;
	private Transform toDisconnect;

	private void FixedUpdate()
	{
		transform.position += (Vector3)velocity * Time.deltaTime;
		if (toConnect != null )
		{
			toConnect.SetParent(transform, worldPositionStays: true);
			toConnect = null;
		}
		if (toDisconnect != null)
		{
			toDisconnect.SetParent(null, worldPositionStays: true);
			toDisconnect = null;
		}
		
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.collider.CompareTag("Player"))
		{
			toConnect = collision.gameObject.transform;
		}
	}

	private void OnCollisionExit2D(Collision2D collision)
	{
		if (collision.collider.CompareTag("Player"))
		{  
			toDisconnect = collision.gameObject.transform;
		}
	}

	private void OnTriggerEnter2D (Collider2D other)
	{
		if (other.CompareTag("Stop"))
		{
			velocity = -velocity;
		}
	}
}
