using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance {get; private set;}

    private ColonySimulation colonySimulation;
    private PopulationData populationData;
    private ConsumptionData consumptionData;

    [SerializeField] private float timer = 1f;
    private float originalTimer;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        originalTimer = timer;

        populationData = JsonLoader.LoadPopulationData();
        consumptionData = JsonLoader.LoadConsumptionData();

        colonySimulation = new ColonySimulation(populationData , consumptionData);

        Debug.Log("Current day: " + colonySimulation.CurrentDay);
        Debug.Log("Current food: " + colonySimulation.CurrentFood);
        Debug.Log("Current water: " + colonySimulation.CurrentWater);

    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if(timer <= 0)
        {
            colonySimulation.AdvanceDay();
            timer = originalTimer;
        }
    }

    public string GetCurrentDay()
    {
        return colonySimulation.CurrentDay.ToString();
    }

    public string GetCurrentFood()
    {
        return colonySimulation.CurrentFood.ToString();
    }

    public string GetCurrentWater()
    {
        return colonySimulation.CurrentWater.ToString();
    }

    public string GetFoodDaysRemaining()
    {
        return colonySimulation.GetFoodDaysRemaining().ToString();
    }

    public string GetWaterDaysRemaining()
    {
        return colonySimulation.GetWaterDaysRemaining().ToString();
    }

    public bool IsColonyStarving()
    {
        return colonySimulation.IsStarving();
    }

    

}
