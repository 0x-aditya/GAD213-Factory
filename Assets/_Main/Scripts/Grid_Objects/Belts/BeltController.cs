using UnityEngine;


namespace GridObjects
{
public class BeltController : MonoBehaviour
{
    [SerializeField] private GameObject[] belts;

    private int _currentActive;
    
    void Start()
    {
        if (belts.Length == 0){
            Debug.LogError("No belts have been assigned.");
        }
        _currentActive = 0;

    }

    public void SwitchBelt(GameObject currentBelt)
    {
        _currentActive++;
        foreach (GameObject belt in belts)
        {
            belt.SetActive(false);
        }
        belts[_currentActive%4].SetActive(true);
    }
}
}
