using UnityEngine;

public class WallMovement : MonoBehaviour
{
	[SerializeField] private Vector2 velocity;

	private void FixedUpdate()
	{
		transform.position += (Vector3)velocity * Time.deltaTime;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("Stop"))
		{
			velocity = -velocity;
		}
	}
}