using Code.Block.Blocks;

namespace Code.Manager
{
    // 클릭 선택 상태 보관 (BlockHighlighter와 같은 static 패턴, 단 실행이 아니라 '편집 선택'용)
    public static class BlockSelection
    {
        public static AbstractBlock Current { get; private set; }

        public static void Select(AbstractBlock block)
        {
            if (block == Current) return;
            if (Current != null) Current.SetHighlight(false);
            Current = block;
            if (Current != null) Current.SetHighlight(true);
        }

        public static void Deselect()
        {
            if (Current != null) Current.SetHighlight(false);
            Current = null;
        }
    }
}