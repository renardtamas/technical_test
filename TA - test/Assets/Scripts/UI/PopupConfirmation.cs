using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

/// <summary>
/// Goes on the Popup_Confirmation root, next to its Animator. Keep the object inactive in the scene:
/// Open() turns it on, the Animator starts from Appear, and it turns itself off again in Hidden.
/// While Appear plays, the ticket flies in from the ticket that was tapped in the list.
///   Cancel        -> Close trigger
///   I'll take it  -> plays the transformation Timeline; when it ends -> straight to Activate_Idle
///   tap anywhere after the reward (Activate_Idle) -> Hide trigger
/// While the Timeline plays the Animator sits in Transforming (empty, Write Defaults off);
/// the particle effects are switched by the Timeline's Activation Tracks only (no Animator clip touches them).
/// Activate_Idle must hold the Timeline's last frame.
/// The buttons have their own Animators. Like the reference: the other button disappears first,
/// the clicked one a few frames later.
/// </summary>
[RequireComponent(typeof(Animator))]
public class PopupConfirmation : MonoBehaviour, IPointerClickHandler
{
    static readonly int CloseHash = Animator.StringToHash("Close");
    static readonly int TransformingHash = Animator.StringToHash("Transforming");
    static readonly int ActivateIdleHash = Animator.StringToHash("Activate_Idle");
    static readonly int HideHash = Animator.StringToHash("Hide");

    [SerializeField] Button _cancelButton;
    [SerializeField] Button _takeItButton;
    [Tooltip("TicketView on Root/Ticket: shows the selected sticker's name and crowns.")]
    [SerializeField] TicketView _ticket;
    [SerializeField] TMP_Text _itemNameText;
    [Tooltip("PlayableDirector with the transformation Timeline. Play On Awake off, Wrap Mode None.")]
    [SerializeField] PlayableDirector _transformation;
    [Tooltip("How long the clicked button waits after the other one before it disappears. 5 frames at 60 fps.")]
    [SerializeField] float _clickedButtonDelay = 5f / 60f;
    [Tooltip("How long the ticket takes to fly in from the list to where the Appear clip puts it.")]
    [SerializeField] float _flyDuration = 0.3f;

    Animator _animator;
    bool _answered;
    RectTransform _flyFrom; // the ticket tapped in the list, while the fly-in runs
    float _flyTime;

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _cancelButton.onClick.AddListener(() => Answer(_cancelButton, _takeItButton, () => _animator.SetTrigger(CloseHash)));
        _takeItButton.onClick.AddListener(() => Answer(_takeItButton, _cancelButton, StartTransformation));

        if (_transformation == null)
            Debug.LogError($"{name}: assign the PlayableDirector in the Transformation field of PopupConfirmation.", this);
        else
            _transformation.stopped += OnTransformationFinished;
    }

    void OnDestroy()
    {
        if (_transformation != null)
            _transformation.stopped -= OnTransformationFinished;
    }

    // Transforming is an empty state with Write Defaults off: the Animator writes nothing,
    // so the Timeline alone drives the popup (no fight over the same properties, e.g. Is Active).
    void StartTransformation()
    {
        _animator.Play(TransformingHash, 0, 0f);
        _transformation.Play();
    }

    // Hand control back to the Animator, in the same pose the Timeline ended on.
    // A trigger would only be read at the Animator's next update, so for one frame Idle would show:
    // jump straight to Activate_Idle and evaluate it now, before this frame is drawn.
    void OnTransformationFinished(PlayableDirector director)
    {
        if (!isActiveAndEnabled) return;

        _animator.Play(ActivateIdleHash, 0, 0f);
        _animator.Update(0f);
    }

    public void Open(TicketView source)
    {
        _ticket.Setup(source.Data);
        _itemNameText.text = source.Data.Name;
        _answered = false;

        _flyFrom = source.Body;
        _flyTime = 0f;

        HideTimelineVFX();
        gameObject.SetActive(true); // the Animator restarts from its default state, Appear
    }

    // The Timeline's Activation Tracks turn the effects on and leave them on after it ends.
    // Turn them off again for the next opening.
    void HideTimelineVFX()
    {
        foreach (TrackAsset track in ((TimelineAsset)_transformation.playableAsset).GetOutputTracks())
            if (track is ActivationTrack && _transformation.GetGenericBinding(track) is GameObject vfx)
                vfx.SetActive(false);
    }

    // Runs after the Animator: the Appear clip gives the motion and the end position,
    // this moves the start to the tapped ticket and blends into the clip.
    void LateUpdate()
    {
        if (_flyFrom == null) return;

        _flyTime += Time.deltaTime;
        float t = Mathf.Clamp01(_flyTime / _flyDuration);
        float blend = 1f - Mathf.Pow(1f - t, 3f); // ease out: fast start, slow arrival

        // The whole Ticket moves and scales; its SP_Ticket (Body) is what gets matched to the list ticket.
        Transform ticket = _ticket.transform;
        Transform parent = ticket.parent;
        RectTransform body = _ticket.Body;

        // Size: start as big as the list ticket.
        float startScale = WorldWidth(_flyFrom) / WorldWidth(body);
        ticket.localScale *= Mathf.Lerp(startScale, 1f, blend);

        // Position: start on top of the list ticket (centers, so the pivots don't matter).
        Vector3 from = parent.InverseTransformPoint(WorldCenter(_flyFrom));
        Vector3 to = parent.InverseTransformPoint(WorldCenter(body));
        Vector3 offset = from - to;
        offset.z = 0f;
        ticket.localPosition += offset * (1f - blend);

        if (t >= 1f)
            _flyFrom = null;
    }

    static Vector3 WorldCenter(RectTransform rect)
    {
        return rect.TransformPoint(rect.rect.center);
    }

    static float WorldWidth(RectTransform rect)
    {
        return rect.rect.width * rect.lossyScale.x;
    }

    void Update()
    {
        // Turning the object off resets this Animator and the buttons' Animators for the next Open().
        if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Hidden"))
            gameObject.SetActive(false);
    }

    void Answer(Button clickedButton, Button otherButton, Action action)
    {
        if (_answered) return; // only the first click counts
        _answered = true;

        action();
        StartCoroutine(HideButtons(clickedButton, otherButton));
    }

    IEnumerator HideButtons(Button clickedButton, Button otherButton)
    {
        otherButton.GetComponent<ButtonPressAnimator>().Hide();
        yield return new WaitForSeconds(_clickedButtonDelay);
        clickedButton.GetComponent<ButtonPressAnimator>().Hide();
    }

    // Clicks on the buttons stay on the buttons; any other click inside the popup ends up here.
    public void OnPointerClick(PointerEventData eventData)
    {
        if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Activate_Idle"))
            _animator.SetTrigger(HideHash);
    }
}
