using UnityEngine;
using UnityEngine.SceneManagement;

public class TrainingManager : SimpleSingleton<TrainingManager>
{
    public EDifficulty Difficulty { get; set; }

    public void PrepareTrainingScene(TrainingData data, EDifficulty difficulty)
    {
        if (data == null)
            return;

        Difficulty = difficulty;
        SceneManager.LoadScene(data.scene.Name);
    }

    public void StartTraining(TrainingData data, EDifficulty difficulty)
    {
        Debug.Log("StartTraining");
        PrepareTrainingScene(data, difficulty);
    }
}
