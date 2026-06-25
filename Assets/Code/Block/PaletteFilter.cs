using UnityEngine;

public class PaletteFilter : MonoBehaviour
{
    [SerializeField] private Transform paletteRoot; // 팔레트 칸들의 부모 (비우면 this)

    private PaletteItem[] _items;

    private void Awake()
    {
        Transform root = paletteRoot != null ? paletteRoot : transform;
        _items = root.GetComponentsInChildren<PaletteItem>(true);
    }

    public void ApplyFilter(LevelDataSO level)
    {
        foreach (var item in _items)
        {
            bool allowed = level.IsBlockAllowed(item.BlockType);
            item.gameObject.SetActive(allowed);
        }
    }
}