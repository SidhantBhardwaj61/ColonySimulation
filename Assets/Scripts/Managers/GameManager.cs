using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance {get; private set;}

    private ColonySimulation colonySimulation;
    private PopulationData populationData;
    private ConsumptionData consumptionData;

    public Action OnDayAdvanced;

    [SerializeField] private float timer = 1f;
    private float originalTimer;

    private void Awake()
    {
        instance = this;
        
        originalTimer = timer;

        populationData = JsonLoader.LoadPopulationData();
        consumptionData = JsonLoader.LoadConsumptionData();

        colonySimulation = new ColonySimulation(populationData , consumptionData);

    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if(timer <= 0)
        {
            colonySimulation.AdvanceDay();
            OnDayAdvanced?.Invoke();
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
