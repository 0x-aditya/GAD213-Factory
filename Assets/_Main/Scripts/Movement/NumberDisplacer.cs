using System.Collections;
using UnityEngine;

namespace movement
{
    public class NumberDisplacer : MonoBehaviour
    {
        [SerializeField] private float speed;
        
        private Rigidbody2D rb;
        // Use Grid Position instead of on trigger stay later on 
        // [SerializeField] GridSomething grid
        
        //also maybe try using one manager to move all the number items so its not performance intensive
        void OnTriggerStay2D(Collider2D other)
        {
            Belt beltInfo = other.GetComponent<Belt>();
            if (beltInfo == null) return;
            
           Move(beltInfo.Direction);

        }
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            StartCoroutine(TempMove(0.5f));
        }

        void Update()
        {

        }

        private void Move(Vector2Int direction)
        {
            rb.MovePosition((Vector2)direction * (Time.deltaTime * speed));
        }
        
        private IEnumerator TempMove(float time)
        {
            for (int i = 0; i < 100; i++)
            {
                this.transform.position = this.transform.position * (Vector2.up * Time.deltaTime);
                yield return new WaitForSeconds(time/100);
            }
        }
    }
}
