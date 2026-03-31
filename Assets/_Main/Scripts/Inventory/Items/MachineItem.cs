using System.Collections.Generic;
using UnityEngine;

namespace Scripts.Items
{
    [CreateAssetMenu(fileName = "New Machine", menuName = "ScriptableObjects/Machine", order = 0)]
    public class MachineItem : BaseItem
    {
        // Machine Prefab
        [Header("Texture")] [Tooltip("Machine Prefab")]
        public GameObject MachinePrefab;
    }
}
