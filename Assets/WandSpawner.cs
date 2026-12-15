
using UnityEngine;

public class WandSpawner : MonoBehaviour
{
    public Transform holster;

    void Start()
    {
        if (WandSelection.SelectedWandPrefab != null)
        {
            Instantiate(
                WandSelection.SelectedWandPrefab,
                holster,
                false
            );
        }
    }
}