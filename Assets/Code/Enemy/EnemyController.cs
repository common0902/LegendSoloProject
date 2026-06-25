using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Player;

public class EnemyController : MonoBehaviour
{
    [Header("Death Effect")]
    [SerializeField] private GameObject deathParticlePrefab;

    [SerializeField] private float _modelYawOffset = 180f;

    [Header("State")]
    [SerializeField] private DirectionEnum _facingDir = DirectionEnum.North;
    [SerializeField] private EnemyVisual _visual;

    [Header("Attack Pattern")]
    [SerializeField]
    private Vector2Int[] _attackPattern =
    {
        new Vector2Int(0, 1),
        new Vector2Int(0, 2),
        new Vector2Int(0, 3),
    };

    [Header("Range Marker")]
    [SerializeField] private GameObject _rangeMarkerPrefab;
    [SerializeField] private float _tileSize = 2f;
    [SerializeField] private float _markerYOffset = 0.05f;            // ← 추가: 바닥 위로 띄우는 높이
    [SerializeField, Range(0.1f, 1.5f)] private float _markerFill = 0.9f; // ← 추가: 타일 대비 채움 비율
    [SerializeField] private Color _idleColor = new Color(1f, 0.2f, 0.2f, 0.15f);
    [SerializeField] private Color _readyColor = new Color(1f, 0.2f, 0.2f, 0.6f);

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // URP 기준
    private readonly List<Renderer> _markerRenderers = new();
    private MaterialPropertyBlock _mpb;

    public Vector2Int GridPos { get; private set; }
    public bool IsAlive { get; private set; } = true;
    public bool IsReadyToAttack { get; private set; } = false;

    public void Initialize(Vector2Int gridPos, DirectionEnum facingDir)
    {
        GridPos = gridPos;
        _facingDir = facingDir;
        transform.rotation = FacingToRotation(facingDir) * Quaternion.Euler(0, _modelYawOffset, 0); // 모델이 공격 방향을 바라보게
        EnemyManager.Instance?.RegisterEnemy(this);
        SpawnRangeMarkers();                              // 방향 적용 후 마커 생성
    }
    private static Quaternion FacingToRotation(DirectionEnum dir) => dir switch
    {
        DirectionEnum.North => Quaternion.Euler(0, 0, 0),
        DirectionEnum.East => Quaternion.Euler(0, 90, 0),
        DirectionEnum.South => Quaternion.Euler(0, 180, 0),
        DirectionEnum.West => Quaternion.Euler(0, 270, 0),
        _ => Quaternion.identity
    };

    private void OnDestroy()
    {
        ClearRangeMarkers();
        EnemyManager.Instance?.UnregisterEnemy(this);
    }   

    public bool IsPlayerInRange(Vector2Int playerPos)
    {
        if (!IsAlive) return false;
        foreach (var offset in _attackPattern)
            if (GridPos + RotateOffset(offset, _facingDir) == playerPos)
                return true;
        return false;
    }

    public void SetReady(bool ready)
    {
        if (!IsAlive) return;
        IsReadyToAttack = ready;
        if (ready) _visual?.PlayReady();
        else _visual?.PlayIdle();
        ApplyMarkerColor(ready ? _readyColor : _idleColor);
    }

    public void Attack(Action onComplete = null) => _visual?.PlayAttack(onComplete);

    public bool ExecuteAttack(Vector2Int playerPos)
    {
        if (!IsAlive || !IsReadyToAttack) return false;

        bool hit = IsPlayerInRange(playerPos);
        IsReadyToAttack = false;

        if (hit)
        {
            // 명중: 공격 자세 유지 (이후 플레이어 사망/되감기 흐름으로 이어짐)
            _visual?.PlayAttack();
        }
        else
        {
            // 헛스윙: 스윙 후 idle 복귀, 마커도 약하게
            _visual?.PlayAttack(() =>
            {
                if (!IsAlive) return;
                _visual.PlayIdle();
                ApplyMarkerColor(_idleColor);
            });
            ApplyMarkerColor(_idleColor);
        }
        return hit;
    }

    public void Die()
    {
        if (!IsAlive) return;
        IsAlive = false;
        IsReadyToAttack = false;
        ClearRangeMarkers();

        if (deathParticlePrefab != null)
            Instantiate(deathParticlePrefab, transform.position, Quaternion.identity);

        _visual?.PlayDie(() => Destroy(gameObject)); // 기존 죽는 애니는 그대로
    }

    // ---- Range markers ----

    private void SpawnRangeMarkers()
    {
        ClearRangeMarkers();
        if (_rangeMarkerPrefab == null) return;

        foreach (var offset in _attackPattern)
        {
            var cell = GridPos + RotateOffset(offset, _facingDir);
            var pos = new Vector3(cell.x * _tileSize, _markerYOffset, cell.y * _tileSize);

            // 부모를 지정하지 않음 → 적 스케일 영향 안 받음
            var marker = Instantiate(_rangeMarkerPrefab, pos, Quaternion.Euler(-90f, 0f, 0f));
            marker.transform.localScale = new Vector3(_tileSize * _markerFill, _tileSize * _markerFill, 1f);

            if (marker.TryGetComponent(out Renderer r))
                _markerRenderers.Add(r);
        }
        ApplyMarkerColor(_idleColor);
    }

    private void ApplyMarkerColor(Color color)
    {
        _mpb ??= new MaterialPropertyBlock();
        foreach (var r in _markerRenderers)
        {
            if (r == null) continue;
            r.GetPropertyBlock(_mpb);
            _mpb.SetColor(BaseColorId, color);
            r.SetPropertyBlock(_mpb);
        }
    }

    private void ClearRangeMarkers()
    {
        foreach (var r in _markerRenderers)
            if (r != null) Destroy(r.gameObject);
        _markerRenderers.Clear();
    }

    private static Vector2Int RotateOffset(Vector2Int offset, DirectionEnum dir) => dir switch
    {
        DirectionEnum.North => offset,
        DirectionEnum.East => new Vector2Int(offset.y, -offset.x),
        DirectionEnum.South => new Vector2Int(-offset.x, -offset.y),
        DirectionEnum.West => new Vector2Int(-offset.y, offset.x),
        _ => offset
    };

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.35f);
        var origin = Application.isPlaying
            ? GridPos
            : new Vector2Int(
                Mathf.RoundToInt(transform.position.x / _tileSize),
                Mathf.RoundToInt(transform.position.z / _tileSize));
        foreach (var offset in _attackPattern)
        {
            var r = RotateOffset(offset, _facingDir);
            var center = new Vector3((origin.x + r.x) * _tileSize, 0.05f, (origin.y + r.y) * _tileSize);
            Gizmos.DrawCube(center, new Vector3(_tileSize * 0.9f, 0.05f, _tileSize * 0.9f));
        }
    }
}