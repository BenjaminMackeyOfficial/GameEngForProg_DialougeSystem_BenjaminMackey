using UnityEngine;

public class Interactable_Dialouge : MonoBehaviour, IInteractable
{

    private DialougeManager manager;

    [Header("Dialouge Text")]
    [TextArea]public string[] sentances; 
    void Awake()
    {
        manager = ServiceHub.Instance.DialogueManager;    
    }
    public void Interact()
    {
        manager.StartDialouge(sentances);
    }


}
