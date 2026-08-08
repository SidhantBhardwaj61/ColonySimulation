using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI currentDayText;
    [SerializeField] private TextMeshProUGUI currentFoodText;
    [SerializeField] private TextMeshProUGUI currentWaterText;
    [SerializeField] private TextMeshProUGUI foodDaysRemainingText;
    [SerializeField] private TextMeshProUGUI waterDaysRemainingText;
    [SerializeField] private TextMeshProUGUI starvingText;

    private void Start()
    {
        UpdateUI();

        GameManager.instance.OnDayAdvanced += UpdateUI;
    }

    private void UpdateUI()
    {
        currentDayText.text = "Current Day: " + GameManager.instance.GetCurrentDay();
        currentFoodText.text = "Current Food: " + GameManager.instance.GetCurrentFood();
        currentWaterText.text = "Current Water: " + GameManager.instance.GetCurrentWater();
        foodDaysRemainingText.text = "Food days remaining: " + GameManager.instance.GetFoodDaysRemaining();
        waterDaysRemainingText.text = "Water days remaining: " + GameManager.instance.GetWaterDaysRemaining();

        starvingText.gameObject.SetActive(GameManager.instance.IsColonyStarving());
    }

    private void OnDestroy()
    {
        if(GameManager.instance != null)
        {
            GameManager.instance.OnDayAdvanced -= UpdateUI;
        }
    }
}
