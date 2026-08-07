using UnityEngine;

public class GameManager : MonoBehaviour
{
    private ColonySimulation colonySimulation;
    private PopulationData populationData;
    private ConsumptionData consumptionData;
    
    void Start()
    {
        populationData = JsonLoader.LoadPopulationData();
        consumptionData = JsonLoader.LoadConsumptionData();

        colonySimulation = new ColonySimulation(populationData , consumptionData);

        Debug.Log("Current day: " + colonySimulation.CurrentDay);
        Debug.Log("Current food: " + colonySimulation.CurrentFood);
        Debug.Log("Current water: " + colonySimulation.CurrentWater);

    }

}
