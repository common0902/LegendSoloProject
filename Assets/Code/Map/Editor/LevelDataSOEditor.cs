using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(LevelDataSO))]
public class LevelDataSOEditor : Editor
{
    private int _pendingWidth = -1;
    private int _pendingHeight = -1;

    private DirectionEnum _paintDir = DirectionEnum.North;
    private TileTypeEnum _paintType = TileTypeEnum.Floor;
    private EnemyTypeSO _paintEnemyType;          // ← 추가: 적 칠할 때 쓸 종류
    private Vector2 _scroll;
    private const float Cell = 36f;

    private static readonly Color[] TileColors =
    {
        new Color(0.12f, 0.12f, 0.12f), // Empty
        new Color(0.60f, 0.60f, 0.60f), // Floor
        new Color(0.95f, 0.80f, 0.10f), // Goal
        new Color(0.10f, 0.75f, 0.95f), // Star
        new Color(0.35f, 0.20f, 0.10f), // Wall
        new Color(0.88f, 0.18f, 0.18f), // Enemy
    };

    private static readonly string[] TileLabels = { "Empty", "Floor", "Goal", "Star", "Wall", "Enemy" };
    private static readonly string[] DirArrows = { "↑N", "→E", "↓S", "←W" };
    private static readonly string[] StarSlotLabels = { "★1", "★2", "★3" };

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        var wP = serializedObject.FindProperty("<Width>k__BackingField");
        var hP = serializedObject.FindProperty("<Height>k__BackingField");
        var tP = serializedObject.FindProperty("<Tiles>k__BackingField");
        var spP = serializedObject.FindProperty("<StartPos>k__BackingField");
        var sdP = serializedObject.FindProperty("<StartDir>k__BackingField");
        var scP = serializedObject.FindProperty("<StarConditions>k__BackingField"); // ← 교체
        var abP = serializedObject.FindProperty("<AllowedBlocks>k__BackingField");
        var edP = serializedObject.FindProperty("<EnemyDirs>k__BackingField");
        var etP = serializedObject.FindProperty("<EnemyTypes>k__BackingField");       // ← 추가

        if (wP == null || hP == null || tP == null)
        {
            DrawDefaultInspector();
            return;
        }

        Header("맵 크기");

        if (_pendingWidth < 0) _pendingWidth = wP.intValue;
        if (_pendingHeight < 0) _pendingHeight = hP.intValue;

        _pendingWidth = EditorGUILayout.IntField("Width", _pendingWidth);
        _pendingHeight = EditorGUILayout.IntField("Height", _pendingHeight);

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField($"현재: {wP.intValue} x {hP.intValue}", EditorStyles.miniLabel);
        if (GUILayout.Button("Resize"))
        {
            DoResize(wP, hP, tP, edP, etP, _pendingWidth, _pendingHeight);
            _pendingWidth = wP.intValue;
            _pendingHeight = hP.intValue;
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space(4);

        Header("플레이어");
        EditorGUILayout.PropertyField(spP, new GUIContent("시작 위치"));
        EditorGUILayout.PropertyField(sdP, new GUIContent("시작 방향"));
        EditorGUILayout.Space(4);

        Header("별점 조건 (충족 슬롯 수 = 별 개수)");
        DrawStarConditions(scP);
        EditorGUILayout.Space(8);

        Header("사용 가능한 블록 (선택된 것만 팔레트에 보임)");
        if (abP != null) DrawAllowedBlocks(abP);
        EditorGUILayout.Space(8);

        Header("타일 팔레트");
        DrawPalette();
        if (_paintType == TileTypeEnum.Enemy)
        {
            DrawDirPalette();
            DrawEnemyTypePalette();          // ← 추가
        }
        EditorGUILayout.Space(4);

        int w = wP.intValue, h = hP.intValue;
        if (w > 0 && h > 0)
        {
            if (tP.arraySize != w * h)
            {
                EditorGUILayout.HelpBox($"배열 크기 불일치 ({tP.arraySize} ≠ {w * h}). Resize를 눌러 수정하세요.", MessageType.Warning);
                if (GUILayout.Button("자동 수정")) DoResize(wP, hP, tP, edP, etP, w, h);
            }
            else
            {
                EnsureDirSize(edP, w * h);
                EnsureRefSize(etP, w * h);    // ← 추가
                DrawGrid(tP, w, h, spP, sdP, edP, etP);
            }
        }

        serializedObject.ApplyModifiedProperties();
        if (GUI.changed) EditorUtility.SetDirty(target);
    }

    // ── 별점 슬롯 3개 ──
    private void DrawStarConditions(SerializedProperty scP)
    {
        if (scP == null) return;
        if (scP.arraySize != 3) scP.arraySize = 3;

        for (int i = 0; i < 3; i++)
        {
            var el = scP.GetArrayElementAtIndex(i);
            var typeP = el.FindPropertyRelative("Type");
            var valP = el.FindPropertyRelative("Value");

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(StarSlotLabels[i], GUILayout.Width(30));
            EditorGUILayout.PropertyField(typeP, GUIContent.none);
            if (typeP.enumValueIndex == (int)StarConditionType.BlockCountUnder)
            {
                EditorGUILayout.LabelField("N≤", GUILayout.Width(24));
                valP.intValue = EditorGUILayout.IntField(valP.intValue, GUILayout.Width(50));
            }
            EditorGUILayout.EndHorizontal();
        }
    }

    private void DrawDirPalette()
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("적 방향", GUILayout.Width(48));
        for (int i = 0; i < DirArrows.Length; i++)
        {
            bool sel = (int)_paintDir == i;
            var prev = GUI.backgroundColor;
            GUI.backgroundColor = sel ? new Color(0.88f, 0.18f, 0.18f)
                                      : new Color(0.45f, 0.30f, 0.30f);
            var style = new GUIStyle(EditorStyles.miniButton)
            { fontStyle = sel ? FontStyle.Bold : FontStyle.Normal };
            if (GUILayout.Button(DirArrows[i], style, GUILayout.Height(22)))
                _paintDir = (DirectionEnum)i;
            GUI.backgroundColor = prev;
        }
        EditorGUILayout.EndHorizontal();
    }

    // ── 적 종류 선택 ──
    private void DrawEnemyTypePalette()
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("적 종류", GUILayout.Width(48));
        _paintEnemyType = (EnemyTypeSO)EditorGUILayout.ObjectField(
            _paintEnemyType, typeof(EnemyTypeSO), false);
        EditorGUILayout.EndHorizontal();
        if (_paintEnemyType == null)
            EditorGUILayout.HelpBox("적 종류(EnemyTypeSO)를 지정해야 그 프리팹으로 스폰됩니다. 비우면 기본 enemyPrefab.", MessageType.None);
    }

    private static readonly string[] BlockLabels =
    { "앞으로", "좌회전", "우회전", "별줍기", "공격", "If", "IfElse", "While" };

    private void DrawAllowedBlocks(SerializedProperty listProp)
    {
        EditorGUILayout.BeginHorizontal();
        for (int i = 0; i < BlockLabels.Length; i++)
        {
            bool on = ListContainsEnum(listProp, i);
            var prev = GUI.backgroundColor;
            GUI.backgroundColor = on
                ? new Color(0.30f, 0.80f, 0.40f)
                : new Color(0.40f, 0.40f, 0.40f);
            var style = new GUIStyle(EditorStyles.miniButton)
            { fontStyle = on ? FontStyle.Bold : FontStyle.Normal };
            if (GUILayout.Button(BlockLabels[i], style, GUILayout.Height(24)))
                ToggleEnumInList(listProp, i);
            GUI.backgroundColor = prev;
        }
        EditorGUILayout.EndHorizontal();
    }

    private bool ListContainsEnum(SerializedProperty listProp, int enumIndex)
    {
        for (int i = 0; i < listProp.arraySize; i++)
            if (listProp.GetArrayElementAtIndex(i).enumValueIndex == enumIndex)
                return true;
        return false;
    }

    private void ToggleEnumInList(SerializedProperty listProp, int enumIndex)
    {
        for (int i = 0; i < listProp.arraySize; i++)
        {
            if (listProp.GetArrayElementAtIndex(i).enumValueIndex == enumIndex)
            {
                listProp.DeleteArrayElementAtIndex(i);
                return;
            }
        }
        int n = listProp.arraySize;
        listProp.InsertArrayElementAtIndex(n);
        listProp.GetArrayElementAtIndex(n).enumValueIndex = enumIndex;
    }

    private void DrawPalette()
    {
        EditorGUILayout.BeginHorizontal();
        for (int i = 0; i < TileLabels.Length; i++)
        {
            bool sel = _paintType == (TileTypeEnum)i;
            var prev = GUI.backgroundColor;
            GUI.backgroundColor = sel
                ? TileColors[i]
                : Color.Lerp(TileColors[i], Color.gray, 0.55f);
            var style = new GUIStyle(EditorStyles.miniButton)
            { fontStyle = sel ? FontStyle.Bold : FontStyle.Normal };
            if (GUILayout.Button(TileLabels[i], style, GUILayout.Height(24)))
                _paintType = (TileTypeEnum)i;
            GUI.backgroundColor = prev;
        }
        EditorGUILayout.EndHorizontal();
    }

    private void DrawGrid(SerializedProperty tP, int w, int h,
                      SerializedProperty spP, SerializedProperty sdP,
                      SerializedProperty edP, SerializedProperty etP)
    {
        int sx = spP.FindPropertyRelative("x").intValue;
        int sy = spP.FindPropertyRelative("y").intValue;
        int sd = Mathf.Clamp(sdP.enumValueIndex, 0, DirArrows.Length - 1);
        var evt = Event.current;

        _scroll = EditorGUILayout.BeginScrollView(
            _scroll, GUILayout.Height(Mathf.Min(h * Cell + 8, 450f)));

        for (int y = h - 1; y >= 0; y--)
        {
            EditorGUILayout.BeginHorizontal(GUILayout.ExpandWidth(false));
            for (int x = 0; x < w; x++)
            {
                int idx = y * w + x;
                var type = (TileTypeEnum)tP.GetArrayElementAtIndex(idx).enumValueIndex;
                bool isStart = (x == sx && y == sy);

                var prev = GUI.backgroundColor;
                GUI.backgroundColor = isStart
                    ? new Color(0.15f, 0.90f, 0.25f)
                    : TileColors[(int)type];

                string lbl;
                if (isStart)
                    lbl = DirArrows[sd];
                else if (type == TileTypeEnum.Enemy && edP != null && idx < edP.arraySize)
                    lbl = DirArrows[Mathf.Clamp(edP.GetArrayElementAtIndex(idx).enumValueIndex, 0, 3)];
                else
                    lbl = TileShort(type);

                if (GUILayout.Button(lbl, GUILayout.Width(Cell), GUILayout.Height(Cell)))
                {
                    Undo.RecordObject(target, "Paint Tile");
                    tP.GetArrayElementAtIndex(idx).enumValueIndex = (int)_paintType;
                    if (_paintType == TileTypeEnum.Enemy)
                    {
                        if (edP != null && idx < edP.arraySize)
                            edP.GetArrayElementAtIndex(idx).enumValueIndex = (int)_paintDir;
                        if (etP != null && idx < etP.arraySize)
                            etP.GetArrayElementAtIndex(idx).objectReferenceValue = _paintEnemyType;
                    }
                    serializedObject.ApplyModifiedProperties();
                    GUI.changed = true;
                }

                var r = GUILayoutUtility.GetLastRect();
                if (evt.type == EventType.MouseDown && evt.button == 1
                    && r.Contains(evt.mousePosition))
                {
                    Undo.RecordObject(target, "Erase Tile");
                    tP.GetArrayElementAtIndex(idx).enumValueIndex = (int)TileTypeEnum.Empty;
                    if (etP != null && idx < etP.arraySize)
                        etP.GetArrayElementAtIndex(idx).objectReferenceValue = null;
                    serializedObject.ApplyModifiedProperties();
                    GUI.changed = true;
                    evt.Use();
                }

                GUI.backgroundColor = prev;
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();
        EditorGUILayout.LabelField(
            "좌클릭: 칠하기  |  우클릭: 지우기  |  초록: 시작 위치 + 방향",
            EditorStyles.centeredGreyMiniLabel);
    }

    private void DoResize(SerializedProperty wP, SerializedProperty hP,
                      SerializedProperty tP, SerializedProperty edP, SerializedProperty etP,
                      int newW, int newH)
    {
        if (newW <= 0 || newH <= 0) return;
        Undo.RecordObject(target, "Resize Map");

        int oldW = wP.intValue;
        int oldH = hP.intValue;

        var savedTiles = new int[tP.arraySize];
        for (int i = 0; i < savedTiles.Length; i++)
            savedTiles[i] = tP.GetArrayElementAtIndex(i).enumValueIndex;

        int[] savedDirs = null;
        if (edP != null)
        {
            savedDirs = new int[edP.arraySize];
            for (int i = 0; i < savedDirs.Length; i++)
                savedDirs[i] = edP.GetArrayElementAtIndex(i).enumValueIndex;
        }

        Object[] savedTypes = null;
        if (etP != null)
        {
            savedTypes = new Object[etP.arraySize];
            for (int i = 0; i < savedTypes.Length; i++)
                savedTypes[i] = etP.GetArrayElementAtIndex(i).objectReferenceValue;
        }

        wP.intValue = newW;
        hP.intValue = newH;
        tP.arraySize = newW * newH;
        if (edP != null) edP.arraySize = newW * newH;
        if (etP != null) etP.arraySize = newW * newH;

        for (int y = 0; y < newH; y++)
            for (int x = 0; x < newW; x++)
            {
                int ni = y * newW + x;
                int oi = y * oldW + x;
                bool valid = x < oldW && y < oldH && oi < savedTiles.Length;

                tP.GetArrayElementAtIndex(ni).enumValueIndex = valid ? savedTiles[oi] : 0;
                if (edP != null)
                    edP.GetArrayElementAtIndex(ni).enumValueIndex =
                        (valid && savedDirs != null && oi < savedDirs.Length) ? savedDirs[oi] : 0;
                if (etP != null)
                    etP.GetArrayElementAtIndex(ni).objectReferenceValue =
                        (valid && savedTypes != null && oi < savedTypes.Length) ? savedTypes[oi] : null;
            }

        serializedObject.ApplyModifiedProperties();
        Repaint();
    }

    private void EnsureDirSize(SerializedProperty edP, int size)
    {
        if (edP == null || edP.arraySize == size) return;
        edP.arraySize = size;
        serializedObject.ApplyModifiedProperties();
    }

    private void EnsureRefSize(SerializedProperty p, int size)
    {
        if (p == null || p.arraySize == size) return;
        p.arraySize = size;        // 새 칸은 null
        serializedObject.ApplyModifiedProperties();
    }

    private static void Header(string title)
        => EditorGUILayout.LabelField(title, EditorStyles.boldLabel);

    private static string TileShort(TileTypeEnum t) => t switch
    {
        TileTypeEnum.Empty => "",
        TileTypeEnum.Floor => "·",
        TileTypeEnum.Goal => "G",
        TileTypeEnum.Star => "★",
        TileTypeEnum.Wall => "■",
        TileTypeEnum.Enemy => "E",
        _ => ""
    };
}