using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BookHolsterSpawner : MonoBehaviour
{
    public XRSocketInteractor holster;
    public XRGrabInteractable book;

    private void Start()
    {
        if (holster != null && book != null)
        {
            holster.StartManualInteraction((IXRSelectInteractable)book);
        }
    }
}