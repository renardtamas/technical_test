using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Goes next to the Button and its Animator (Button_Generic root).
/// Drives the animator with three triggers:
///   Pressed  - finger/mouse goes down on the button (the Pressed state holds while it stays down)
///   Released - finger/mouse goes up outside the button: the press is cancelled, back to Idle
///   Hide     - sent from code with Hide(): the button disappears
/// Released on the button = click: it stays in Pressed and takes no more presses until Hide() (sent by the popup).
/// The Button component keeps handling onClick; set its Transition to None
/// so it doesn't send its own animator triggers.
/// </summary>
[RequireComponent(typeof(Button), typeof(Animator))]
public class ButtonPressAnimator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    static readonly int PressedHash = Animator.StringToHash("Pressed");
    static readonly int ReleasedHash = Animator.StringToHash("Released");
    static readonly int HideHash = Animator.StringToHash("Hide");

    Button _button;
    Animator _animator;
    int _pointerId;
    bool _isPressed;
    bool _isHidden;
    bool _wasClicked;

    void Awake()
    {
        _button = GetComponent<Button>();
        _animator = GetComponent<Animator>();

        if (_button.transition != Selectable.Transition.None)
            Debug.LogWarning($"{name}: set the Button's Transition to None, ButtonPressAnimator drives the animations.", this);
    }

    void Reset()
    {
        // When the script is added in the editor, turn off the Button's own transitions.
        GetComponent<Button>().transition = Selectable.Transition.None;
    }

    void OnEnable()
    {
        // The popup can be shown again: start from a clean state.
        _isPressed = false;
        _isHidden = false;
        _wasClicked = false;
        _button.interactable = true; // Hide() turns it off
        ResetTriggers();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_isPressed || _isHidden || _wasClicked || !_button.IsInteractable()) return;
        if (eventData.button != PointerEventData.InputButton.Left) return;

        _isPressed = true;
        _pointerId = eventData.pointerId; // ignore other fingers until this one is lifted

        ResetTriggers();
        _animator.SetTrigger(PressedHash);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!_isPressed || eventData.pointerId != _pointerId) return;
        _isPressed = false;

        if (WillClick(eventData))
        {
            // Released on the button: Button.onClick runs right after this.
            // Stay in Pressed until the popup calls Hide(), then go straight to Disappear.
            _wasClicked = true;
        }
        else
        {
            // Released outside the button: the press is cancelled, back to Idle.
            _animator.SetTrigger(ReleasedHash);
        }
    }

    /// <summary>Plays the disappear animation. Called by the popup for both buttons.</summary>
    public void Hide()
    {
        if (_isHidden) return;
        _isHidden = true;
        _isPressed = false;
        _button.interactable = false; // no click during its disappear animation
        ResetTriggers();
        _animator.SetTrigger(HideHash);
    }

    /// <summary>
    /// Same check the EventSystem does before sending the click to the Button:
    /// the pointer is still over this button and hasn't turned into a drag.
    /// </summary>
    bool WillClick(PointerEventData eventData)
    {
        GameObject over = eventData.pointerCurrentRaycast.gameObject;
        if (over == null || !eventData.eligibleForClick) return false;

        return ExecuteEvents.GetEventHandler<IPointerClickHandler>(over) == gameObject;
    }

    void ResetTriggers()
    {
        _animator.ResetTrigger(PressedHash);
        _animator.ResetTrigger(ReleasedHash);
        _animator.ResetTrigger(HideHash);
    }
}
