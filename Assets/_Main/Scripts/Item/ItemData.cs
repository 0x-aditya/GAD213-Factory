using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "ScriptableObjects/ItemData", order = 1)]
public class ItemData : ScriptableObject
{
    [SerializeField] private string itemName;
    [SerializeField] private Sprite itemSprite;
    [SerializeField] private GameObject itemPrefab;
    
    public string ItemName => itemName;
    public Sprite ItemSprite => itemSprite;
    public GameObject ItemPrefab => itemPrefab;
}