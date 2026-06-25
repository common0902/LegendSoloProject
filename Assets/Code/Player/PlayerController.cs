using System.Collections;
using UnityEngine;
using Player;

namespace Code.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("낙사 연출")]
        [SerializeField] private float _fallDepth = 6f;
        [SerializeField] private float _stepDuration = 0.25f;
        [SerializeField] private float _fallDuration = 0.5f;
        [SerializeField] private float _riseDuration = 0.4f;


        [SerializeField] private float _moveSpeed = 0.5f;
        [SerializeField] private float tileSize = 2f;

        private DirectionEnum _currentDir = DirectionEnum.North;
        public DirectionEnum CurrentDir => _currentDir;
        public float TileSize => tileSize;

        private PlayerVisual _visual;
        private float _groundY;


        private void Awake()
        {
            _visual = GetComponentInChildren<PlayerVisual>();
        }

        public IEnumerator StepForward()
        {
            _visual?.PlayMove();
            Vector3 start = transform.position;
            Vector3 end = start + GetDirectionVector() * tileSize;
            yield return LerpUnscaled(start, end, _stepDuration);
            _visual?.PlayIdle();
        }

        public IEnumerator FallDown()
        {
            Vector3 start = transform.position;
            _groundY = start.y;                       
            Vector3 end = start + Vector3.down * _fallDepth;
            float t = 0f;
            while (t < _fallDuration)
            {
                t += Time.unscaledDeltaTime;
                float n = t / _fallDuration;
                transform.position = Vector3.Lerp(start, end, n * n);
                yield return null;
            }
            transform.position = end;
        }

        public IEnumerator RiseUp()
        {
            Vector3 start = transform.position;
            Vector3 end = new Vector3(start.x, _groundY, start.z); 
            yield return LerpUnscaled(start, end, _riseDuration);
        }

        private IEnumerator LerpUnscaled(Vector3 start, Vector3 end, float dur)
        {
            float t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                transform.position = Vector3.Lerp(start, end, t / dur);
                yield return null;
            }
            transform.position = end;
        }

        #region 이동
        public IEnumerator MoveForward()
        {
            _visual?.PlayMove();

            Vector2Int fromPos = GetCurrentPos();
            DirectionEnum facingDir = _currentDir;

            Vector3 start = transform.position;
            Vector3 end = start + GetDirectionVector() * tileSize;
            yield return StartCoroutine(LerpPosition(start, end));

            _visual?.PlayIdle();

            GameEvents.PlayerMoved(new MoveInfo
            {
                From = fromPos,
                To = GetCurrentPos(),
                FacingBefore = facingDir,
                FacingAfter = facingDir
            });
        }

        public IEnumerator MoveBack(Vector2Int targetPos)
        {
            Vector3 start = transform.position;


            Vector3 end = new Vector3(
                targetPos.x * tileSize,
                start.y,         
                targetPos.y * tileSize
            );
            yield return StartCoroutine(LerpPosition(start, end));
        }

        public IEnumerator PlayAttackAnim()
        {
            GameEvents.PlayerAttacked();
            if (_visual == null) yield break;
            yield return StartCoroutine(_visual.PlayAttack());
        }

        public IEnumerator PlayPickAnim()
        {
            if (_visual == null) yield break;
            yield return StartCoroutine(_visual.PlayPick());
        }


        private IEnumerator LerpPosition(Vector3 start, Vector3 end)
        {
            float elapsed = 0f;
            while (elapsed < _moveSpeed)
            {
                elapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(start, end, elapsed / _moveSpeed);
                yield return null;
            }
            transform.position = end;
        }
        #endregion

        #region 회전
        public IEnumerator TurnLeft()
        {
            _currentDir = _currentDir switch
            {
                DirectionEnum.North => DirectionEnum.West,
                DirectionEnum.West => DirectionEnum.South,
                DirectionEnum.South => DirectionEnum.East,
                DirectionEnum.East => DirectionEnum.North,
                _ => DirectionEnum.North
            };
            yield return StartCoroutine(RotateTo(-90f));
            GameEvents.PlayerTurned(wasLeft: true); 
        }

        public IEnumerator TurnRight()
        {
            _currentDir = _currentDir switch
            {
                DirectionEnum.North => DirectionEnum.East,
                DirectionEnum.East => DirectionEnum.South,
                DirectionEnum.South => DirectionEnum.West,
                DirectionEnum.West => DirectionEnum.North,
                _ => DirectionEnum.North
            };
            yield return StartCoroutine(RotateTo(90f));
            GameEvents.PlayerTurned(wasLeft: false);
        }

        private IEnumerator RotateTo(float angle)
        {
            Quaternion startRot = transform.rotation;
            Quaternion endRot = startRot * Quaternion.Euler(0, angle, 0);
            float elapsed = 0f;
            while (elapsed < _moveSpeed)
            {
                elapsed += Time.deltaTime;
                transform.rotation = Quaternion.Lerp(startRot, endRot, elapsed / _moveSpeed);
                yield return null;
            }
            transform.rotation = endRot;
        }
        #endregion

        #region 위치/방향
        public Vector2Int GetCurrentPos()
        {
            return new Vector2Int(
                Mathf.RoundToInt(transform.position.x / tileSize),
                Mathf.RoundToInt(transform.position.z / tileSize)
            );
        }

        public void SetDirection(DirectionEnum dir)
        {
            _currentDir = dir;
            transform.rotation = DirectionToRotation(dir);
        }

        public void ResetPlayer(Vector2Int startPos, DirectionEnum startDir)
        {
            transform.position = new Vector3(startPos.x * tileSize, 0, startPos.y * tileSize);
            SetDirection(startDir);
            _visual?.PlayIdle();
        }

        private Vector3 GetDirectionVector()
        {
            return _currentDir switch
            {
                DirectionEnum.North => Vector3.forward,
                DirectionEnum.East => Vector3.right,
                DirectionEnum.South => Vector3.back,
                DirectionEnum.West => Vector3.left,
                _ => Vector3.forward
            };
        }

        private Quaternion DirectionToRotation(DirectionEnum dir) => dir switch
        {
            DirectionEnum.North => Quaternion.Euler(0, 0, 0),
            DirectionEnum.East => Quaternion.Euler(0, 90, 0),
            DirectionEnum.South => Quaternion.Euler(0, 180, 0),
            DirectionEnum.West => Quaternion.Euler(0, 270, 0),
            _ => Quaternion.identity
        };
        #endregion
    }
}