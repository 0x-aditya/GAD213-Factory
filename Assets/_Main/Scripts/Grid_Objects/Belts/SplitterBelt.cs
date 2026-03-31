using Scripts.Items;
using UnityEngine;

namespace GridObjects
{
    public class SplitterBelt : GridObject
    {
        public override BaseItem ItemData { get; protected set; } = null;
        
        [SerializeField] private Transform outputDirection1;
        [SerializeField] private Transform outputDirection2;

        private Transform nextTransform;

        private void Start()
        {
            nextTransform = outputDirection2;
        }
        public Transform GetNextTransform()
        {
            if (nextTransform == outputDirection1)
            {
                nextTransform = outputDirection2;
            }
            else 
            {
                nextTransform = outputDirection1;
            }
            return nextTransform;
        }
        private void OnDestroy()
        {
            if (transform.parent == null) return;
            Destroy(transform.parent.gameObject);
        }
    }
}
