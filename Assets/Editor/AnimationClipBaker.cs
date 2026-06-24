using UnityEngine;
using UnityEditor;

public class AnimationClipBaker : EditorWindow
{
    public Animator animator;
    public AnimationClip sourceClip;
    public string outputPath = "Assets/BakedClip.anim";

    [MenuItem("Tools/Animation Clip Baker")]
    public static void ShowWindow()
    {
        GetWindow<AnimationClipBaker>("Clip Baker");
    }

    void OnGUI()
    {
        animator = (Animator)EditorGUILayout.ObjectField("Animator", animator, typeof(Animator), true);
        sourceClip = (AnimationClip)EditorGUILayout.ObjectField("Source Clip", sourceClip, typeof(AnimationClip), false);
        outputPath = EditorGUILayout.TextField("Output Path", outputPath);

        if (GUILayout.Button("Bake Clip"))
        {
            Bake();
        }
    }

    void Bake()
    {
        if (animator == null || sourceClip == null)
        {
            Debug.LogError("Missing animator or source clip");
            return;
        }

        AnimationClip newClip = new AnimationClip();
        EditorCurveBinding[] bindings = AnimationUtility.GetCurveBindings(sourceClip);

        foreach (var binding in bindings)
        {
            AnimationCurve curve = AnimationUtility.GetEditorCurve(sourceClip, binding);
            newClip.SetCurve(binding.path, binding.type, binding.propertyName, curve);
        }

        AssetDatabase.CreateAsset(newClip, outputPath);
        AssetDatabase.SaveAssets();

        Debug.Log("Baked clip created at: " + outputPath);
    }
}