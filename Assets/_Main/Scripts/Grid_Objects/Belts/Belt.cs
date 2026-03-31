using System;
using Scripts.Items;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace GridObjects
{
public class Belt : GridObject
{

    [SerializeField] private BaseItem itemData;
    [SerializeField] public float itemMovementSpeed;
    [SerializeField] private CurvedBeltDirections curvedBeltDirection;
    [SerializeField] private Directions directionOfBelt;

    public override BaseItem ItemData
    {
        get => itemData;
        protected set => itemData = value;
    }
    public Vector2 VectorDirection
    {
        get
        {
            switch (directionOfBelt)
            {
                case Directions.Up:
                    return Vector2.up;
                case Directions.Down:
                    return Vector2.down;
                case Directions.Left:
                    return Vector2.left;
                case Directions.Right:
                    return Vector2.right;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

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

    public void RotateBelt()
    {
        transform.parent.GetComponent<BeltController>().SwitchBelt(gameObject);
    }

    private void OnDestroy()
    {
        if (transform.parent == null) return;
        Destroy(transform.parent.gameObject);
    }
    private enum CurvedBeltDirections
    {
        NotCurved,
        UpToRight,
        UpToLeft,
        DownToRight,
        DownToLeft,
        RightToUp,
        RightToDown,
        LeftToUp,
        LeftToDown
    }
    private enum Directions
    {
        Right,
        Left,
        Up,
        Down
    }    
}}
