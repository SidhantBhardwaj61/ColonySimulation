using UnityEngine;

public class JsonLoader 
{
    public static PopulationData LoadPopulationData()
    {
        //store the json as a string
        TextAsset jsonFile = Resources.Load<TextAsset>("population");

        //assign json values into population data
        PopulationData data = JsonUtility.FromJson<PopulationData>(jsonFile.text);

        return data;

    }

    public static ConsumptionData LoadConsumptionData()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("consumption");

        ConsumptionData data = JsonUtility.FromJson<ConsumptionData>(jsonFile.text);

        return data;
    }
}
