using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Goes on the parent of the images that turn white together (e.g. Ticket).
/// The Animator can't animate material properties on UI Images, so animate the
/// Highlight field of this component instead: it is sent to the material every frame.
/// </summary>
public class WhiteHighlightGroup : MonoBehaviour
{
    static readonly int HighlightId = Shader.PropertyToID("_Highlight"); // Reference of the Float in SG_White_Highlight

    [Tooltip("Material with SG_White_Highlight. A copy is made for this object only, so other objects using the same material are not affected.")]
    [SerializeField] Material _material;

    [Tooltip("Images that turn white: SP_Ticket, the divider, the crowns...")]
    [SerializeField] Graphic[] _targets;

    [Tooltip("0 = normal colors, 1 = fully white. Animate this from the Animator.")]
    [Range(0f, 1f)]
    [SerializeField] float _highlight;

    Material _instance;
    float _lastSentValue = -1f;

    void Awake()
    {
        if (_material == null)
        {
            Debug.LogWarning($"{name}: no material assigned to WhiteHighlightGroup.", this);
            enabled = false;
            return;
        }

        _instance = new Material(_material);

        foreach (Graphic target in _targets)
            target.material = _instance;
    }

    void LateUpdate()
    {
        // Only when the value changed, to avoid rebuilding the images every frame for nothing.
        if (Mathf.Approximately(_highlight, _lastSentValue)) return;
        _lastSentValue = _highlight;

        _instance.SetFloat(HighlightId, _highlight);

        // Images under a mask render a copy of the material: this makes them pick up the new value.
        foreach (Graphic target in _targets)
            target.SetMaterialDirty();
    }

    void OnDestroy()
    {
        if (_instance != null)
            Destroy(_instance);
    }
}
