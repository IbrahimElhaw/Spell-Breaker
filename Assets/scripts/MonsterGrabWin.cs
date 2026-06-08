using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class MonsterGrabWin : MonoBehaviour
{
    public Animator animator;

    private XRGrabInteractable grabInteractable;

    void Awake()
    {
        // Automatically find the XR Grab Interactable component on this GameObject
        grabInteractable = GetComponent<XRGrabInteractable>();
        animator.Play("idle");
    }

    void OnEnable()
    {
        // Subscribe to the XRI "Select Entered" event (fired when grabbed)
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnEnemyGrabbed);
        }
    }

    void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnEnemyGrabbed);
        }
    }

    private void OnEnemyGrabbed(SelectEnterEventArgs args)
    {
        Debug.Log("Enemy was grabbed by the player!");

        // TODO: stop recording service to stop and save data smoothly

        if (GameManager.Instance != null)
        {
            animator.SetTrigger("Run");
            GameManager.Instance.WinGame();
        }
    }
}


