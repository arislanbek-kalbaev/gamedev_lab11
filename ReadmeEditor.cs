using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Readme))]
[InitializeOnLoad]
public class ReadmeEditor : Editor
{
    const string SessionKey  = "ReadmeEditor.shown";
    const float  LineSpacing = 16f;

    // ── Auto-open on first load ───────────────────────────────────────────

    static ReadmeEditor() => EditorApplication.delayCall += ShowOnce;

    static void ShowOnce()
    {
        if (SessionState.GetBool(SessionKey, false)) return;

        Readme readme = OpenReadme();
        SessionState.SetBool(SessionKey, true);

        if (readme != null && !readme.loadedLayout)
        {
            RestoreLayout();
            readme.loadedLayout = true;
        }
    }

    static void RestoreLayout()
    {
        var assembly   = typeof(EditorApplication).Assembly;
        var layoutType = assembly.GetType("UnityEditor.WindowLayout", true);
        var method     = layoutType.GetMethod("LoadWindowLayout",
                             BindingFlags.Public | BindingFlags.Static);
        method.Invoke(null, new object[]
        {
            Path.Combine(Application.dataPath, "TutorialInfo/Layout.wlt"), false
        });
    }

    [MenuItem("Tutorial/Show Tutorial Instructions")]
    static Readme OpenReadme()
    {
        string[] ids = AssetDatabase.FindAssets("Readme t:Readme");
        if (ids.Length != 1)
        {
            Debug.Log("Could not locate a Readme asset.");
            return null;
        }

        var asset = AssetDatabase.LoadMainAssetAtPath(
                        AssetDatabase.GUIDToAssetPath(ids[0]));
        Selection.objects = new Object[] { asset };
        return (Readme)asset;
    }

    // ── GUI Styles ────────────────────────────────────────────────────────

    bool _ready;
    [SerializeField] GUIStyle _body, _title, _heading, _link;

    void EnsureStyles()
    {
        if (_ready) return;

        _body    = new GUIStyle(EditorStyles.label) { wordWrap = true, fontSize = 14 };
        _title   = new GUIStyle(_body)   { fontSize = 26 };
        _heading = new GUIStyle(_body)   { fontSize = 18 };
        _link    = new GUIStyle(_body)
        {
            wordWrap    = false,
            stretchWidth = false,
        };
        _link.normal.textColor = new Color(0f, 0x78 / 255f, 0xDA / 255f);

        _ready = true;
    }

    // ── Inspector rendering ───────────────────────────────────────────────

    protected override void OnHeaderGUI()
    {
        EnsureStyles();
        var readme = (Readme)target;

        float iconW = Mathf.Min(EditorGUIUtility.currentViewWidth / 3f - 20f, 128f);

        GUILayout.BeginHorizontal("In BigTitle");
        GUILayout.Label(readme.icon,  GUILayout.Width(iconW), GUILayout.Height(iconW));
        GUILayout.Label(readme.title, _title);
        GUILayout.EndHorizontal();
    }

    public override void OnInspectorGUI()
    {
        EnsureStyles();
        var readme = (Readme)target;

        foreach (var s in readme.sections)
        {
            if (!string.IsNullOrEmpty(s.heading))   GUILayout.Label(s.heading, _heading);
            if (!string.IsNullOrEmpty(s.body))      GUILayout.Label(s.body,    _body);
            if (!string.IsNullOrEmpty(s.linkLabel) && DrawLink(new GUIContent(s.linkLabel)))
                Application.OpenURL(s.linkUrl);

            GUILayout.Space(LineSpacing);
        }
    }

    bool DrawLink(GUIContent label, params GUILayoutOption[] opts)
    {
        Rect r = GUILayoutUtility.GetRect(label, _link, opts);

        Handles.BeginGUI();
        Handles.color = _link.normal.textColor;
        Handles.DrawLine(new Vector3(r.xMin, r.yMax), new Vector3(r.xMax, r.yMax));
        Handles.color = Color.white;
        Handles.EndGUI();

        EditorGUIUtility.AddCursorRect(r, MouseCursor.Link);
        return GUI.Button(r, label, _link);
    }
}
