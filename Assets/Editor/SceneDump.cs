#if UNITY_EDITOR
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Debug helper: writes scene hierarchy (components, button targets, rects) to Logs/SceneDump_<scene>.txt
public static class SceneDump
{
    [MenuItem("Reenkarnasyon/Debug/Dump Scenes")]
    public static void DumpAll()
    {
        foreach (var s in EditorBuildSettings.scenes)
        {
            var scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Single);
            var sb = new StringBuilder();
            foreach (var root in scene.GetRootGameObjects()) Dump(root.transform, 0, sb);
            System.IO.File.WriteAllText("Logs/SceneDump_" + scene.name + ".txt", sb.ToString());
        }
    }

    static void Dump(Transform t, int depth, StringBuilder sb)
    {
        var comps = t.GetComponents<Component>().Where(c => c != null && !(c is Transform) && !(c is CanvasRenderer))
            .Select(c => c.GetType().Name);
        string extra = "";
        var rt = t as RectTransform;
        if (rt != null) extra += $" pos={rt.anchoredPosition} size={rt.sizeDelta} amin={rt.anchorMin} amax={rt.anchorMax}";
        var btn = t.GetComponent<Button>();
        if (btn != null)
            for (int i = 0; i < btn.onClick.GetPersistentEventCount(); i++)
                extra += $" [onClick {btn.onClick.GetPersistentTarget(i)?.name}.{btn.onClick.GetPersistentMethodName(i)}]";
        var tmp = t.GetComponent<TMPro.TMP_Text>();
        if (tmp != null) extra += $" text=\"{tmp.text.Replace("\n", "\\n")}\" font={tmp.font?.name} fs={tmp.fontSize}";
        var img = t.GetComponent<Image>();
        if (img != null && img.sprite != null) extra += $" sprite={img.sprite.name}";
        sb.AppendLine($"{new string(' ', depth * 2)}{(t.gameObject.activeSelf ? "" : "(off) ")}{t.name} <{string.Join(",", comps)}>{extra}");
        foreach (Transform c in t) Dump(c, depth + 1, sb);
    }
}
#endif
