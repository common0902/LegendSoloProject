using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Level", menuName = "SO/LevelData")]
public class LevelDataSO : ScriptableObject
{
    [field: SerializeField] public DirectionEnum[] EnemyDirs { get; private set; }

    [field: SerializeField] public int Width { get; private set; }
    [field: SerializeField] public int Height { get; private set; }

    // 2차원 배열은 직열화가 안되어서 그냥 1차원 배열로 싹싹띠
    [field: SerializeField] public TileTypeEnum[] Tiles { get; private set; }

    // Playr 초기 위치와 방향
    [field: SerializeField] public Vector2Int StartPos { get; private set; }
    [field: SerializeField] public DirectionEnum StartDir { get; private set; }


    [field: SerializeField] public List<BlockTypeEnum> AllowedBlocks { get; private set; }

    [field: SerializeField]
    public StarCondition[] StarConditions { get; private set; }
        = new StarCondition[3];

    [field: SerializeField]
    public EnemyTypeSO[] EnemyTypes { get; private set; }
        = new EnemyTypeSO[0];

    public bool IsBlockAllowed(BlockTypeEnum type) => AllowedBlocks.Contains(type);

    // 1차원 배열에서 xy 값 받았을 때 그 위치 타일 리턴 해주는
    public TileTypeEnum GetTile(int x, int y)
    {
        return Tiles[y * Width + x];
    }

    // 그 타일 바꿔주는 
    public void SetTile(int x, int y, TileTypeEnum type)
    {
        Tiles[y * Width + x] = type;
    }

}
