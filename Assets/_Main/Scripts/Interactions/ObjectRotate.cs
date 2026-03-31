using UnityEngine;
using GridObjects;
using ScriptLibrary.Inputs;
using Movement;

namespace _Main.Scripts.Interactions
{
    public class ObjectRotate : KeyPressInput
    {
        [Header("Ray Settings")] [SerializeField]
        private float rayCastDistance;

        [SerializeField] private LayerMask ObjectLayer;

        protected override void OnKeyUp()
        {

            RaycastHit2D hit = Physics2D.Raycast(transform.position, PlayerMovement._lastInput, rayCastDistance, ObjectLayer);
            if (hit.collider != null) // pickup object
            {
                if (hit.collider.gameObject.GetComponent<GridObject>() is Belt)
                {
                    hit.collider.gameObject.GetComponent<Belt>().RotateBelt();
                }
            }

        }
    }
}
