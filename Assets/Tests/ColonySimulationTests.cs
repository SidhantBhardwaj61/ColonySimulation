using NUnit.Framework;

public class ColonySimulationTests
{
    [Test]
    public void AdvanceDay_ConsumesCorrectAmountOfFood()
    {
        PopulationData populationData = new PopulationData
        {
            villagerCount = 10,
            initialFood = 100,
            initialWater = 100
        };

        ConsumptionData consumptionData = new ConsumptionData
        {
            foodPerVillagerPerDay = 2,
            waterPerVillagerPerDay = 2
        };

        ColonySimulation simulation =
            new ColonySimulation(populationData, consumptionData);

        simulation.AdvanceDay();

        Assert.AreEqual(80, simulation.CurrentFood);
    }

    [Test]
    public void AdvanceDay_ConsumesCorrectAmountOfWater()
    {
        PopulationData populationData = new PopulationData
        {
            villagerCount = 10,
            initialFood = 100,
            initialWater = 100
        };

        ConsumptionData consumptionData = new ConsumptionData
        {
            foodPerVillagerPerDay = 2,
            waterPerVillagerPerDay = 3
        };

        ColonySimulation simulation =
            new ColonySimulation(populationData, consumptionData);

        simulation.AdvanceDay();

        Assert.AreEqual(70, simulation.CurrentWater);
    }

    [Test]
    public void IsStarving_ReturnsTrueWhenResourceReachesZero()
    {
        PopulationData populationData = new PopulationData
        {
            villagerCount = 10,
            initialFood = 20,
            initialWater = 100
        };

        ConsumptionData consumptionData = new ConsumptionData
        {
            foodPerVillagerPerDay = 2,
            waterPerVillagerPerDay = 3
        };

        ColonySimulation simulation =
            new ColonySimulation(populationData, consumptionData);

        simulation.AdvanceDay();

        Assert.IsTrue(simulation.IsStarving());
    }
}