using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TrainingManager_old : SimpleSingleton<TrainingManager_old>
{
    private int _settingParam;

    public TrainingDifficulty TrainingDifficulty => (TrainingDifficulty)_settingParam;
    public int SettingParam => _settingParam;

    //public void LoadScene(SceneType scene, TrainingDifficulty difficulty)
    //{
    //    _curSceneType = scene;
    //    _curDifficulty = difficulty;
    //    SceneManager.LoadScene(TrainingDefine.GetSceneName(scene));
    //}

    public void LoadScene(SceneType scene, int settingParam)
    {
        _settingParam = settingParam;
        SceneManager.LoadScene(TrainingDefine.GetSceneName(scene));
    }

    public void LoadMainScene()
    {
        SceneManager.LoadScene(TrainingDefine.GetSceneName(SceneType.Main));
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
