using UnityEngine;

public enum StarConditionType
{
    ReachGoal,        // 골인하기
    CollectAllStars,  // 별 전부 줍기
    BlockCountUnder,  // 블록 N개 이하
}

[System.Serializable]
public struct StarCondition
{
    public StarConditionType Type;
    public int Value;   // BlockCountUnder일 때 N

    public string Describe() => Type switch
    {
        StarConditionType.ReachGoal => "골인하기",
        StarConditionType.CollectAllStars => "별 모두 줍기",
        StarConditionType.BlockCountUnder => $"블록 {Value}개 이하",
        _ => ""
    };
}