
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ButtonTest : MonoBehaviour
{
    private Shoot shootScript;

    public GameObject switch_color;
    public XRGrabInteractable bookGrab;
    public WandSpawner wandSpawner;
    public SpellSequenceManager sequenceManager;

    public string spellName;

    private List<string> sequence = new List<string>();

    public void TestHover()
    {
        Debug.Log("BUTTON HOVERED");
    }

    public void TestPress()
    {
        if (bookGrab == null || !bookGrab.isSelected)
        {
            Debug.Log("Pick up the book first!");
            return;
        }

        if (wandSpawner == null || wandSpawner.spawnedWand == null)
        {
            Debug.LogError("Spawned Wand not found!");
            return;
        }

        shootScript = wandSpawner.spawnedWand
            .GetComponentInChildren<Shoot>(true);

        if (shootScript == null)
        {
            Debug.LogError("Shoot.cs not found on spawned Wand!");
            return;
        }

        if (switch_color == null)
        {
            Debug.LogError("Switch Color prefab is not assigned!");
            return;
        }

        Debug.Log(spellName + " button pressed!");

        sequence.Add(spellName);

        shootScript.SetBulletPrefab(switch_color);

        if (sequenceManager != null)
        {
            sequenceManager.AddSpell(spellName);
        }
        else
        {
            Debug.LogError("SpellSequenceManager is not assigned!");
        }
    }
}
