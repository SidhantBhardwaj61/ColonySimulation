using UnityEngine;

public class TestLoader : MonoBehaviour
{
    private void Start()
    {
        PopulationData population = JsonLoader.LoadPopulationData();

        Debug.Log("No. of villagers: " + population.villagerCount);
        Debug.Log("Initial Food: " + population.initialFood);
        Debug.Log("Initial Water: " + population.initialWater);
    }
}