public enum ETrainingType
{
    None,
    CupsAndBalls,
    PicturePuzzle,
    CleanWindow,
    HwatuMemorize,
    PoppingBalloon,
}

public enum EDifficulty
{
    Easy,
    Normal,
    Hard
}

public enum ETrainingState
{
    Wait,
    Progress,
    Complete,
    Paused
}

public enum EGender
{
    Male,
    Female
}

public enum ERoomEnterResult
{
    Fail,
    Fail_TrainingProgress,
    Success
}

public static class Define
{
    public const int TOTAL_SCORE = 10;

    public static string GetTrainingNameText(ETrainingType trainingType)
    {
        switch (trainingType)
        {
            case ETrainingType.None:
                return "없음";
            case ETrainingType.CupsAndBalls:
                return "야바위";
            case ETrainingType.PicturePuzzle:
                return "그림퍼즐";
            case ETrainingType.CleanWindow:
                return "창문닦기";
            case ETrainingType.HwatuMemorize:
                return "화투 기억하기";
            case ETrainingType.PoppingBalloon:
                return "풍선 터뜨리기";
        }

        return string.Empty;
    }

    public static string GetDifficultyText(EDifficulty difficulty)
    {
        switch (difficulty)
        {
            case EDifficulty.Easy:
                return "쉬움";
            case EDifficulty.Normal:
                return "보통";
            case EDifficulty.Hard:
                return "어려움";
        }

        return string.Empty;
    }

    public static string GetTrainingStateText(ETrainingState state)
    {
        switch (state)
        {
            case ETrainingState.Wait:
                return "대기중";
            case ETrainingState.Progress:
                return "진행중";
            case ETrainingState.Complete:
                return "완료";
            case ETrainingState.Paused:
                return "일시정지";
        }

        return string.Empty;
    }

    public static string GetGenderText(EGender gender)
    {
        switch (gender)
        {
            case EGender.Male:
                return "남성";
            case EGender.Female:
                return "여성";
        }

        return string.Empty;
    }
}
