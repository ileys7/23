using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StepScore
{
    private Dictionary<int, int> _scoreDic = new Dictionary<int, int>();    // Step, Score;

    public void Clear()
    {
        _scoreDic.Clear();
    }

    public void SetScore(int step, int score)
    {
        // 이미 해당스텝 점수가 입력되었다면 변경안한다
        if (_scoreDic.ContainsKey(step))
        {
            return;
        }

        _scoreDic.Add(step, score);
    }

    public int GetTotalScore()
    {
        int score = 0;
        foreach (var item in _scoreDic)
        {
            score += item.Value;
        }

        return score;
    }
}
