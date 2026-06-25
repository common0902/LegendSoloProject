using System;
using UnityEngine;

namespace Code.Map
{
    public class MapState
    {
        private readonly LevelDataSO _origin;
        private TileTypeEnum[] _runtimeTiles;

        public int Width => _origin.Width;
        public int Height => _origin.Height;

        public MapState(LevelDataSO origin)
        {
            _origin = origin;
            Reset();
        }

        public DirectionEnum GetEnemyDir(Vector2Int pos)
        {
            if (IsOutOfBounds(pos.x, pos.y)) return DirectionEnum.North;
            var arr = _origin.EnemyDirs;
            if (arr == null || arr.Length != _origin.Tiles.Length) return DirectionEnum.North;
            return arr[pos.y * Width + pos.x];
        }

        public TileTypeEnum GetTile(int x, int y)
        {
            if (IsOutOfBounds(x, y)) return TileTypeEnum.Empty;
            return _runtimeTiles[y * Width + x];
        }

        public void SetTile(int x, int y, TileTypeEnum type)
        {
            if (IsOutOfBounds(x, y)) return;
            _runtimeTiles[y * Width + x] = type;
        }

        public void Reset()
        {
            _runtimeTiles = new TileTypeEnum[_origin.Tiles.Length];
            Array.Copy(_origin.Tiles, _runtimeTiles, _origin.Tiles.Length);
        }

        private bool IsOutOfBounds(int x, int y)
        {
            return x < 0 || x >= Width || y < 0 || y >= Height;
        }

        public EnemyTypeSO GetEnemyType(Vector2Int pos)
        {
            if (IsOutOfBounds(pos.x, pos.y)) return null;
            var arr = _origin.EnemyTypes;
            if (arr == null || arr.Length != _origin.Tiles.Length) return null;
            return arr[pos.y * Width + pos.x];
        }

        // 런타임에 안 주운 별이 남아있는지
        public bool HasRemainingStars()
        {
            for (int i = 0; i < _runtimeTiles.Length; i++)
                if (_runtimeTiles[i] == TileTypeEnum.Star) return true;
            return false;
        }
    }
}