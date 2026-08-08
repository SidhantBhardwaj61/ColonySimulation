public class ColonySimulation
{
    private int currentDay;
    private int villagerCount;
    private int currentFood;
    private int currentWater;
    private int foodPerVillagerPerDay;
    private int waterPerVillagerPerDay;

    public ColonySimulation(PopulationData populationData , ConsumptionData consumptionData)
    {
        currentDay = 0;
        villagerCount = populationData.villagerCount;
        currentFood = populationData.initialFood;
        currentWater = populationData.initialWater;
        foodPerVillagerPerDay = consumptionData.foodPerVillagerPerDay;
        waterPerVillagerPerDay = consumptionData.waterPerVillagerPerDay;
    }

    public void AdvanceDay()
    {
        currentDay++;

        //calculate the amount of resources consumed
        int foodConsumed = villagerCount * foodPerVillagerPerDay;
        int waterConsumed = villagerCount * waterPerVillagerPerDay;

        //Deduct the resources consumed
        currentFood -= foodConsumed;
        currentWater -= waterConsumed;

        if(currentFood < 0) currentFood = 0;
        if(currentWater < 0) currentWater = 0;
    }

    public int GetFoodDaysRemaining()
    {
        return FindDaysRemaining(currentFood , villagerCount * foodPerVillagerPerDay);
    }

    public int GetWaterDaysRemaining()
    {
        return FindDaysRemaining(currentWater , villagerCount * waterPerVillagerPerDay);
    }

    private int FindDaysRemaining(int currentResource , int dailyConsumption)
    {
        if(dailyConsumption <= 0)
        return 0;
        
        //find how much of the resource is left
        return currentResource/dailyConsumption;
    }

    public bool IsStarving()
    {
        return currentFood <= 0 || currentWater <= 0;
    }

    public int CurrentDay => currentDay;
    public int CurrentFood => currentFood;
    public int CurrentWater => currentWater;
}