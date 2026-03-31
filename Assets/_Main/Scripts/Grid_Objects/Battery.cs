using UnityEngine;

public class Battery : MonoBehaviour
{
    public void Update()
    {
        SnapToGrid();
    }

    void SnapToGrid()
    {
        Vector3 position = transform.position;
        position.x = Mathf.Round(position.x);
        position.y = Mathf.Round(position.y);
        transform.position = position;
    }
}
