
using UnityEngine;

public class WandSpawner : MonoBehaviour
{
    public Transform holster;
    public GameObject spawnedWand;

    void Start()
    {
        if (WandSelection.SelectedWandPrefab != null)
        {
            spawnedWand = Instantiate(
                WandSelection.SelectedWandPrefab,
                holster,
                false
            );

            Debug.Log("Wand spawned: " + spawnedWand.name);
        }
        else
        {
            Debug.LogError("No Wand prefab selected!");
        }
    }
}
