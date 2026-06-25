using Code.Block.Blocks;
namespace Code.Manager
{
    public static class BlockHighlighter
    {
        private static AbstractBlock _current;
        private static AbstractBlock _failed;
        private static bool _suppressed;

        public static void Begin()
        {
            _suppressed = false;
            if (_failed != null) { _failed.SetFailHighlight(false); _failed = null; } // ← 톤 OFF
            Clear();
        }

        public static void SetActive(AbstractBlock block)
        {
            if (_suppressed) return;
            if (block == _current) return;
            if (_current != null) _current.SetHighlight(false);
            _current = block;
            if (_current != null) _current.SetHighlight(true);
        }

        public static void Clear()
        {
            if (_current != null) _current.SetHighlight(false);
            _current = null;
        }

        public static void Stop()
        {
            _suppressed = true;
            Clear();
        }

        public static void MarkFailed()
        {
            _suppressed = true;
            if (_current == null) return;
            _current.SetHighlight(false);
            _current.SetFailHighlight(true);   // 톤 ON
            _failed = _current;
            _current = null;
        }

        // 리셋 버튼 등 Run을 안 거치는 경로에서 호출용
        public static void ClearFailed()
        {
            if (_failed != null) { _failed.SetFailHighlight(false); _failed = null; }
        }
    }
}