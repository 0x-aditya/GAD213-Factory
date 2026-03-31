using UnityEngine;
using UnityEngine.UI;

public class OxygenMeter : ScriptLibrary.Singletons.Singleton<OxygenMeter>
{
    [SerializeField] private float oxygenreducedovertime = 0.01f;
    [SerializeField] private float reduceafter = 1f;
    private Image image;
    [SerializeField] private GameObject diepanel;

    void Start()
    {
        image = GetComponent<Image>();
    }

    float timer = 0f;
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= reduceafter)
        {
            timer = 0f;
            image.fillAmount -= oxygenreducedovertime;
        }
        if (image.fillAmount <= 0.01)
        {
            diepanel.SetActive(true);
        }
    }

    public void AddOxygen(float amount)
    {
        image.fillAmount += amount;
    }
}
