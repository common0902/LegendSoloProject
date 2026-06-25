using Code.Map;
using Reflex.Core;
using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour, IInstaller
{
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private GameObject starPrefab;
    [SerializeField] private GameObject goalPrefab;
    [SerializeField] private GameObject enemyPrefab;

    [SerializeField] private float tileSize = 2f;
    
    [SerializeField] private float starYOffset = 0.5f;
    [SerializeField] private float goalYOffset = 0.5f;
    [SerializeField] private float enemyYOffset = 0.5f;

    // 런타임 중에 제거 가능한 오브젝트 like 별
    private readonly Dictionary<Vector2Int, GameObject> _RuntimeCanRemove = new Dictionary<Vector2Int, GameObject>();

    private readonly List<GameObject> _spawnedObjects = new List<GameObject>();

    public float TileSize => tileSize;
    private GameObject _goalObject;

    public void GenerateMap(MapState mapState)
    {
        ClearMap();

        for (int y = 0; y < mapState.Height; y++)
        {
            for (int x = 0; x < mapState.Width; x++)
            {
                Vector3 pos = new Vector3(x * tileSize, 0, y * tileSize);
                Vector2Int coord = new Vector2Int(x, y);

                switch (mapState.GetTile(x, y))
                {
                    case TileTypeEnum.Floor:
                        SpawnTile(floorPrefab, pos);
                        break;

                    case TileTypeEnum.Goal:
                        SpawnTile(floorPrefab, pos);
                        _goalObject = SpawnTile(goalPrefab, pos + new Vector3(0, goalYOffset, 0));
                        break;

                    case TileTypeEnum.Star:
                        SpawnTile(floorPrefab, pos);
                        SpawnRuntimeCanRemove(starPrefab, pos + new Vector3(0, starYOffset, 0), coord);
                        break;

                    case TileTypeEnum.Enemy:
                        SpawnTile(floorPrefab, pos);
                        var enemyTypePrefab = mapState.GetEnemyType(coord)?.Prefab ?? enemyPrefab; // 종류 없으면 기본
                        SpawnRuntimeCanRemove(enemyTypePrefab, pos + new Vector3(0, enemyYOffset, 0), coord,
                            mapState.GetEnemyDir(coord));
                        break;


                }
            }
        }
    }

    public void RuntimeCanRemove(Vector2Int xy)
    {
        if (!_RuntimeCanRemove.TryGetValue(xy, out GameObject go)) return;

        _spawnedObjects.Remove(go);
        _RuntimeCanRemove.Remove(xy);

        var star = go.GetComponentInChildren<StarController>();
        if (star != null) star.Collect();
        else Destroy(go);
    }

    public void ClearMap()
    {
        foreach (var obj in _spawnedObjects)
            if (obj != null) Destroy(obj);

        _spawnedObjects.Clear();
        _RuntimeCanRemove.Clear();
        _goalObject = null;
    }

    public void RemoveGoalFlag()
    {
        if (_goalObject == null) return;
        _spawnedObjects.Remove(_goalObject);     // ClearMap 중복 제거 방지 (별과 동일 패턴)

        var flag = _goalObject.GetComponentInChildren<GoalFlag>();
        if (flag != null) flag.FadeOut();        // 페이드 후 스스로 Destroy
        else Destroy(_goalObject);

        _goalObject = null;
    }

    private GameObject SpawnTile(GameObject prefab, Vector3 pos)
    {
        var obj = Instantiate(prefab, pos, prefab.transform.rotation);
        _spawnedObjects.Add(obj);
        return obj;
    }

    private void SpawnRuntimeCanRemove(GameObject prefab, Vector3 pos, Vector2Int xy,
    DirectionEnum facingDir = DirectionEnum.North)
    {
        var obj = Instantiate(prefab, pos, prefab.transform.rotation);
        _spawnedObjects.Add(obj);
        _RuntimeCanRemove[xy] = obj;

        var enemy = obj.GetComponentInChildren<EnemyController>();
        if (enemy != null) enemy.Initialize(xy, facingDir);
    }

    public void KillEnemy(Vector2Int xy)
    {
        if (!_RuntimeCanRemove.TryGetValue(xy, out GameObject go)) return;
        _spawnedObjects.Remove(go);
        _RuntimeCanRemove.Remove(xy);

        var enemy = go.GetComponentInChildren<EnemyController>();
        if (enemy != null)
            enemy.Die();  // 애니메이션 후 자체 Destroy
        else
            Destroy(go);
    }

    public void RespawnStar(Vector2Int coord)
    {
        Vector3 pos = new Vector3(coord.x * tileSize, starYOffset, coord.y * tileSize);
        SpawnRuntimeCanRemove(starPrefab, pos, coord);
    }

    public void RespawnEnemy(Vector2Int coord, DirectionEnum dir, EnemyTypeSO type = null)
    {
        Vector3 pos = new Vector3(coord.x * tileSize, enemyYOffset, coord.y * tileSize);
        var prefab = type?.Prefab ?? enemyPrefab;
        SpawnRuntimeCanRemove(prefab, pos, coord, dir);
    }

    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        containerBuilder.RegisterValue(this);
    }
    
}
