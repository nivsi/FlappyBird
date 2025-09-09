using UnityEngine;

public class LunchPipes : MonoBehaviour
{
    public GameObject prefab;
    public float lunchRate = 1f;
    public float minHeight = -1f;
    public float maxHeight = 1f;

    private void OnEnable()
    {
        InvokeRepeating(nameof(Lunch),lunchRate, lunchRate);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(Lunch));
    }

    private void Lunch()
    {
        GameObject pipes = Instantiate(prefab, transform.position, Quaternion.identity);
        pipes.transform.position += Vector3.up * Random.Range(minHeight, maxHeight);
    }
}
