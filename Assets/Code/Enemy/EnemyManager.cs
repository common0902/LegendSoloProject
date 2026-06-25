using System.Collections.Generic;
using Reflex.Core;
using UnityEngine;
using Code.Player;

public class EnemyManager : MonoBehaviour, IInstaller
{
    public static EnemyManager Instance { get; private set; }

    private readonly List<EnemyController> _enemies = new();

    private void Awake() => Instance = this;

    private void OnEnable() => GameEvents.OnRewindComplete += OnRewindComplete;
    private void OnDisable() => GameEvents.OnRewindComplete -= OnRewindComplete;

    public void InstallBindings(ContainerBuilder builder)
        => builder.RegisterValue(this);

    public void RegisterEnemy(EnemyController enemy)
    {
        if (!_enemies.Contains(enemy)) _enemies.Add(enemy);
    }

    public void UnregisterEnemy(EnemyController enemy)
        => _enemies.Remove(enemy);

    public bool CheckAndAttack(Vector2Int playerPos)
    {
        bool hit = false;
        foreach (var enemy in _enemies)
        {
            if (enemy.ExecuteAttack(playerPos))
                hit = true;
        }
        return hit;
    }

    public void UpdateReadyStates(Vector2Int playerPos)
    {
        foreach (var enemy in _enemies)
        {
            if (!enemy.IsAlive) continue;
            bool inRange = enemy.IsPlayerInRange(playerPos);
            if (inRange != enemy.IsReadyToAttack)
                enemy.SetReady(inRange);
        }
    }

    private void OnRewindComplete()
    {
        foreach (var enemy in _enemies)
            enemy.SetReady(false);
    }
}