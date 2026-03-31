using Scripts.Inventory;
using Scripts.Items;
using UnityEngine;
using GridObjects;
using Movement;
using UnityEngine.UIElements;
using System;

public class ObjectPickup : ScriptLibrary.Inputs.KeyPressInput
{
    [Header("Item Settings")]
    [SerializeField] private InventoryItem item;
    [Header("PickupSettings")]
    [SerializeField] private GameObject HighlightObject;
    [Header("Ray Settings")]
    [SerializeField] private float rayCastDistance;
    [SerializeField] private LayerMask ObjectLayer;

    private int _objectOriginalSortingLayer;
    private Vector3 position;
    protected override void OnKeyUp()
    {
        
        RaycastHit2D hit = Physics2D.Raycast(transform.position, PlayerMovement._lastInput, rayCastDistance, ObjectLayer);

        if (hit.collider != null) // pickup object
        {
            var inventoryItem = Instantiate(item);
            inventoryItem.itemCount = 1;
            inventoryItem.itemData = hit.collider.gameObject.GetComponent<GridObject>().ItemData;
            InventoryManager.Instance.AddItem(inventoryItem, inventoryItem.itemData); 
            Destroy(hit.collider.gameObject);
        }

        else if (HighlightInventory.InventorySlotObject.transform.childCount > 0)// drop object from inventory slot
        {
            if (HighlightInventory.InventorySlotObject.GetComponentInChildren<InventoryItem>().itemData is not MachineItem) return;
            Instantiate((HighlightInventory.InventorySlotObject.GetComponentInChildren<InventoryItem>().itemData as MachineItem)?.MachinePrefab, new Vector3(Mathf.RoundToInt(position.x),Mathf.RoundToInt(position.y), position.z), Quaternion.identity);
            
            HighlightInventory.InventorySlotObject.GetComponentInChildren<InventoryItem>().itemCount--;
        }

    }

    private void Start()
    {
        HighlightObject.SetActive(true);
    }
    private void Update()
    {
        position = transform.position + new Vector3(PlayerMovement._lastInput.x,(PlayerMovement._lastInput.y>0) ? PlayerMovement._lastInput.y : PlayerMovement._lastInput.y - 1,0);
        HighlightObject.transform.position = new Vector3(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.y) + 0.5f, position.z);
    }
}
