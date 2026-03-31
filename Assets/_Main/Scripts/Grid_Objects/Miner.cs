using UnityEngine;

public class Miner : MonoBehaviour
{
    [SerializeField] private float raycastDistance = 1.25f;
    public GameObject sandPrefab;
    public float mineInterval = 2f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= mineInterval)
        {
            timer = 0f;

            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.up, raycastDistance);

            if (hit.collider != null && hit.collider.CompareTag("Battery"))
            {
                Instantiate(sandPrefab, transform.position + (Vector3.right * 1.5f), Quaternion.identity);
            }
        }
    }
}
