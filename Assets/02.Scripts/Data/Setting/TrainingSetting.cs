using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "TrainingSetting", menuName = "VinetreeSoft/TrainingSetting", order = 1)]
public class TrainingSetting : SettingData<TrainingSetting>
{
    [SerializeField]
    private List<TrainingData> _trainingDataList = new List<TrainingData>();

    public IReadOnlyList<TrainingData> TrainingDataList => _trainingDataList;

    public TrainingData FindData(ETrainingType type)
    {
        return _trainingDataList.Find(item => item.TrainingType == type);
    }

    public List<string> GetTrainingNameList()
    {
        List<string> nameList = new List<string>();

        foreach (var data in _trainingDataList)
        {
            nameList.Add(data.TrainingName);
        }

        return nameList;
    }
}