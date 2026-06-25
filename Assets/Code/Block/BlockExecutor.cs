using Code.Block.Blocks;
using Code.Manager;
using Code.Player;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Code.Block
{
    public class BlockExecutor : MonoBehaviour
    {
        [SerializeField] private StartBlock startBlock;
        [SerializeField] private PlayerController _player;
        [SerializeField] private PlayerTileChecker _tileChecker;
        [SerializeField] private RewindSystem _rewindSystem;
        [SerializeField] private EnemyManager _enemyManager;

        private bool _isReplaying = false;

        [Header("배속")]
        [SerializeField] private TMP_Dropdown speedDropdown;
        private static readonly float[] SpeedValues = { 1f, 1.5f, 2f };
        private float _selectedSpeed = 1f;

        private int _executedBlockCount = 0;
        private bool _isRunning = false;
        public int ExecutedBlockCount => _executedBlockCount;

        private void OnEnable()
        {
            GameEvents.OnGameFail += StopExecution;
            GameEvents.OnGameSuccess += OnGameSuccess;
            GameEvents.OnRewindComplete += OnRewindComplete;
        }

        private void OnDisable()
        {
            GameEvents.OnGameFail -= StopExecution;
            GameEvents.OnGameSuccess -= OnGameSuccess;
            GameEvents.OnRewindComplete -= OnRewindComplete;
        }

        private void Start()
        {
            if (speedDropdown != null)
            {
                speedDropdown.ClearOptions();
                speedDropdown.AddOptions(new List<string> { "1배", "1.5배", "2배" });
                speedDropdown.value = 0;
                speedDropdown.onValueChanged.AddListener(OnSpeedChanged);
            }
        }

        private void OnSpeedChanged(int index)
        {
            _selectedSpeed = SpeedValues[Mathf.Clamp(index, 0, SpeedValues.Length - 1)];
            if (_isRunning) Time.timeScale = _selectedSpeed; // 실행 중에도 즉시 반영
        }

        private void StopExecution(FailReason reason)
        {
            _isReplaying = true;
            ExecutionState.Stop();
            BlockHighlighter.MarkFailed();
            _isRunning = false;
        }

        private void OnRewindComplete()
        {
            _isReplaying = false;
            BlockHighlighter.ClearFailed();
            Time.timeScale = 1f;
        }


        private void OnGameSuccess(int _)
        {
            ExecutionState.Stop();
            BlockHighlighter.Stop();
            if (_isRunning) { _isRunning = false; Time.timeScale = 1f; }
        }

        public void Run()
        {
            BlockSelection.Deselect();
            if (_isRunning || _isReplaying) return;
            if (startBlock == null) return;
            ExecutionState.Begin();
            _executedBlockCount = 0;
            _rewindSystem.Clear();
            _isRunning = true;
            BlockHighlighter.Begin();
            Time.timeScale = _selectedSpeed;
            StartCoroutine(ExecuteAll());
        }

        private IEnumerator ExecuteAll()
        {
            yield return StartCoroutine(Execute(startBlock));
            EndRun();
            GameEvents.ExecutionFinished(_executedBlockCount);
        }

        private void EndRun()
        {
            _isRunning = false;
            ExecutionState.Stop();
            Time.timeScale = 1f;
            BlockHighlighter.Clear();
        }

        public IEnumerator Execute(AbstractBlock block)
        {
            AbstractBlock current = block;
            while (current != null && !ExecutionState.IsStopped)
            {
                if (current is not StartBlock)
                {
                    _executedBlockCount++;
                    BlockHighlighter.SetActive(current);
                }
                yield return StartCoroutine(current.Execute(_player, _tileChecker));
                if (ExecutionState.IsStopped) yield break;

                Vector2Int playerPos = _player.GetCurrentPos();
                if (_enemyManager != null && _enemyManager.CheckAndAttack(playerPos))
                {
                    GameEvents.MoveResult(MoveResult.HitEnemy);
                    yield break;
                }
                _enemyManager?.UpdateReadyStates(playerPos);
                yield return new WaitForSeconds(0.2f);
                current = current.nextBlock; 
            }
        }
    }
}