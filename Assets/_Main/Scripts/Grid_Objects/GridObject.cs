using Scripts.Items;
using UnityEngine;

namespace GridObjects
{
public abstract class GridObject : MonoBehaviour
{
    public abstract BaseItem ItemData { get; protected set; }
    
}
}
