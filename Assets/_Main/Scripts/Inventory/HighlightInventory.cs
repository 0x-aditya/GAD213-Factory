using System;
using UnityEngine;

public class HighlightInventory : MonoBehaviour
{
    [SerializeField] private GameObject[] inventorySlots;
    public static GameObject InventorySlotObject;

    private void Start()
    {
        InventorySlotObject = inventorySlots[0];
    }

    private void Update()
    {
        transform.position = InventorySlotObject.transform.position;
//        if (Input.GetKeyDown(KeyCode.Alpha0))
//        {
//            transform.position = inventorySlots[9].transform.position;
//            InventorySlotObject = inventorySlots[9];
//        }
        for (int i = 0; i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                if (i >= inventorySlots.Length) continue;
                transform.position = inventorySlots[i].transform.position;
                InventorySlotObject = inventorySlots[i];
            }
        }
        
        
        // scrolling through inventory slots
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f) // scroll up
        {
            int currentIndex = Array.IndexOf(inventorySlots, InventorySlotObject);
            int nextIndex = (currentIndex - 1 + inventorySlots.Length) % inventorySlots
                .Length; // wrap around to the end
            transform.position = inventorySlots[nextIndex].transform.position;
            InventorySlotObject = inventorySlots[nextIndex];
        }
        else if (scroll < 0f) // scroll down
        {
            int currentIndex = Array.IndexOf(inventorySlots, InventorySlotObject);
            int nextIndex = (currentIndex + 1) % inventorySlots.Length; // wrap around to the start
            transform.position = inventorySlots[nextIndex].transform.position;
            InventorySlotObject = inventorySlots[nextIndex];
        }
    }
}