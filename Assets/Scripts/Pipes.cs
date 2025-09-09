using UnityEngine;

public class Pipes : MonoBehaviour
{
    public float moveSpeed = 5f;
    private float leftBound;
    
    private void Start()
    {
        leftBound = Camera.main.ScreenToWorldPoint(Vector3.zero).x - 1f;
    }
    private void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        if (transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }
        
    }
}
