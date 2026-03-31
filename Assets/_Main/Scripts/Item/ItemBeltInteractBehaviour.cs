using UnityEngine;
using GridObjects;

namespace _Main.Scripts.Item
{
    public class ItemBeltInteractBehaviour : MonoBehaviour
    {
        [SerializeField] private float rayCastDistance;
        [SerializeField] private GameObject TankPrefab;
        
        void Start()
        {
        }

        private void FixedUpdate()
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, rayCastDistance);
            if (!hit.collider) return;

            GridObject gridObject = hit.collider.gameObject.GetComponent<GridObject>();
            if (!gridObject) return;
            
            switch (gridObject)
            {
                case Belt beltInfo:
                    transform.position = Vector2.MoveTowards(transform.position,
                        (Vector2)transform.position + beltInfo.VectorDirection,
                        beltInfo.itemMovementSpeed * Time.fixedDeltaTime);
                    break;
                
                case SplitterBelt splitterBeltInfo:
                    SplitBeltItem(splitterBeltInfo);
                    break;

                case Oxygenator oxygenator:
                    ConvertToTank();
                    break;
                
                default:
                    break;
            }
        }

        void SplitBeltItem(SplitterBelt splitterBelt)
        {
            transform.position = splitterBelt.GetNextTransform().position;
        }

        void ConvertToTank()
        {
            OxygenMeter.Instance.AddOxygen(0.1f);
            Destroy(this.gameObject);
        }
    }
}
