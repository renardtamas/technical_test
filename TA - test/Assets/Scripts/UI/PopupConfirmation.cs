using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Goes on the Popup_Confirmation root, next to its Animator. Keep the object inactive in the scene:
/// Open() turns it on, the Animator starts from Appear, and it turns itself off again in Hidden.
///   Cancel        -> Close trigger
///   I'll take it  -> Activate trigger
///   tap anywhere after the reward (Activate_Idle) -> Hide trigger
/// The buttons have their own Animators. Like the reference: the other button disappears first,
/// the clicked one a few frames later.
/// </summary>
[RequireComponent(typeof(Animator))]
public class PopupConfirmation : MonoBehaviour, IPointerClickHandler
{
    static readonly int CloseHash = Animator.StringToHash("Close");
    static readonly int ActivateHash = Animator.StringToHash("Activate");
    static readonly int HideHash = Animator.StringToHash("Hide");

    [SerializeField] Button _cancelButton;
    [SerializeField] Button _takeItButton;
    [Tooltip("TicketView on Root/Ticket: shows the selected sticker's name and crowns.")]
    [SerializeField] TicketView _ticket;
    [SerializeField] TMP_Text _itemNameText;
    [Tooltip("How long the clicked button waits after the other one before it disappears. 5 frames at 60 fps.")]
    [SerializeField] float _clickedButtonDelay = 5f / 60f;

    Animator _animator;
    bool _answered;

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _cancelButton.onClick.AddListener(() => Answer(CloseHash, _cancelButton, _takeItButton));
        _takeItButton.onClick.AddListener(() => Answer(ActivateHash, _takeItButton, _cancelButton));
    }

    public void Open(StickerData sticker)
    {
        _ticket.Setup(sticker);
        _itemNameText.text = sticker.Name;
        _answered = false;
        gameObject.SetActive(true); // the Animator restarts from its default state, Appear
    }

    void Update()
    {
        // Turning the object off resets this Animator and the buttons' Animators for the next Open().
        if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Hidden"))
            gameObject.SetActive(false);
    }

    void Answer(int trigger, Button clickedButton, Button otherButton)
    {
        if (_answered) return; // only the first click counts
        _answered = true;

        _animator.SetTrigger(trigger);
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
