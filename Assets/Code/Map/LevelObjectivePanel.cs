using TMPro;
using UnityEngine;

public class LevelObjectivePanel : MonoBehaviour
{
    [SerializeField] private GameObject[] rows;     // 행 루트 3개 (★1/★2/★3)
    [SerializeField] private TMP_Text[] labels;     // 각 행 텍스트 3개

    private void OnEnable() => GameEvents.OnLevelLoaded += HandleLevelLoaded;
    private void OnDisable() => GameEvents.OnLevelLoaded -= HandleLevelLoaded;

    private void HandleLevelLoaded(LevelDataSO level)
    {
        var conds = level.StarConditions;
        for (int i = 0; i < rows.Length; i++)
        {
            bool has = conds != null && i < conds.Length;
            if (rows[i] != null) rows[i].SetActive(has);
            if (has && labels[i] != null) labels[i].text = conds[i].Describe();
        }
    }
}