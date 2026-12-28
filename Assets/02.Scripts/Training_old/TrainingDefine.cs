using System.Collections;
using UnityEngine;

public enum TrainingDifficulty
{
    Easy,
    Normal,
    Hard
}

public enum TrainingResult
{
    None,
    Success,
    Fail
}

// sceneNames 추가할것
public enum SceneType
{
    Main,
    CommunityMobility,
    Shopping,
    MealPreparation,
    DrivingControl,
    CareOfPet,
    FinancialManagement,
    Snoezelen,
}

public enum MoveDirection
{
    Forward,
    Backward,
    Left,
    Right
}

public class TrainingDefine
{
    public static readonly string[] sceneNames = 
    { 
        "00.MainMenu",
        "01.CommunityMobility",
        "02.Shopping",
        "03.MealPreparation",
        "04.DrivingControl",
        "05.CareOfPet",
        "06.FinancialManagement",
        "07.Snoezelen" 
    };

    public static string GetSceneName(SceneType scene)
    {
        return sceneNames[(int)scene];
    }
}