using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// Goes on a UIParticle. UIParticle and SoftMask draw the particles with copies of the material,
/// and the copies don't see changes made to the material afterwards.
/// This copies the material's colors and numbers onto the copies, in Edit Mode and in Play Mode,
/// so changes made in the material Inspector show up right away.
/// </summary>
[ExecuteAlways]
public class UIParticleMaterialSync : MonoBehaviour
{
    [Tooltip("The material used by the Particle System Renderers (e.g. MAT_Rays).")]
    [SerializeField] Material _material;

    void LateUpdate()
    {
        Sync();
    }

#if UNITY_EDITOR
    // In Edit Mode, LateUpdate only runs when something in the scene changes, not when a material changes.
    void OnEnable()
    {
        UnityEditor.EditorApplication.update += EditorTick;
    }

    void OnDisable()
    {
        UnityEditor.EditorApplication.update -= EditorTick;
    }

    void EditorTick()
    {
        if (Application.isPlaying || this == null) return;
        if (Sync())
        {
            UnityEditor.SceneView.RepaintAll();
            UnityEditor.EditorApplication.QueuePlayerLoopUpdate(); // redraws the Game view
        }
    }
#endif

    /// <summary>Returns true if a value on screen was changed.</summary>
    bool Sync()
    {
        if (_material == null) return false;

        bool changed = false;
        Shader shader = _material.shader;

        // The generated particle renderers are hidden children of the UIParticle.
        foreach (Graphic graphic in GetComponentsInChildren<Graphic>(true))
        {
            if (graphic.gameObject == gameObject) continue; // the UIParticle itself

            CanvasRenderer canvasRenderer = graphic.canvasRenderer;
            for (int i = 0; i < canvasRenderer.materialCount; i++)
            {
                Material onScreen = canvasRenderer.GetMaterial(i);
                if (onScreen == null || onScreen == _material) continue;

                // Go through the properties of the material's shader (the ones shown in its Inspector).
                for (int p = 0; p < shader.GetPropertyCount(); p++)
                {
                    string property = shader.GetPropertyName(p);
                    if (!onScreen.HasProperty(property)) continue;

                    // Stencil values are set by the mask, not by the material: leave them alone.
                    if (property.Contains("Stencil") || property == "_ColorMask") continue;

                    switch (shader.GetPropertyType(p))
                    {
                        case ShaderPropertyType.Float:
                        case ShaderPropertyType.Range:
                            float number = _material.GetFloat(property);
                            if (onScreen.GetFloat(property) == number) break;
                            onScreen.SetFloat(property, number);
                            changed = true;
                            break;

                        case ShaderPropertyType.Color:
                        case ShaderPropertyType.Vector:
                            Vector4 vector = _material.GetVector(property);
                            if (onScreen.GetVector(property) == vector) break;
                            onScreen.SetVector(property, vector);
                            changed = true;
                            break;
                    }
                }
            }
        }
        return changed;
    }
}
