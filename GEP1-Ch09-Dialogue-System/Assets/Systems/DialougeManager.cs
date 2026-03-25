using UnityEngine;
using System.Collections.Generic;
public class DialougeManager : MonoBehaviour
{
    private Queue<string> text = new Queue<string>();
    private UIManager uiManager;
    private PlayerMovementController playerMovement;
    private PlayerInteractionController playerInteraction;

    private void Awake()
    {
        uiManager = ServiceHub.Instance.UIManager;
        playerMovement = ServiceHub.Instance.Player.GetComponent<PlayerMovementController>();
        playerInteraction = ServiceHub.Instance.Player.GetComponentInParent<PlayerInteractionController>();
    }
    private void DisplayNextString()
    {
        uiManager.SetDialougeText(text.Dequeue());
    }
    private bool queDest = false;
    public void StartDialouge(string[] sentences)
    {
        if(queDest)
        {
            queDest = false;
            playerMovement.moveEnabled = true;
            uiManager.HideDialoguePanel();
            return;
        }

        playerMovement.moveEnabled = false;
        uiManager.ShowDialoguePanel();

        if (text.Count == 0) foreach (string sentence in sentences) text.Enqueue(sentence);

        DisplayNextString();

        if (text.Count == 0) queDest = true;
    }
}
