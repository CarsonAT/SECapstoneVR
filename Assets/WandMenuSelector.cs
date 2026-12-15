
using UnityEngine;

public class WandMenuSelector : MonoBehaviour
{
    public GameObject wand01;
    public GameObject wand02;

    public void SelectWand01()
    {
        WandSelection.SelectedWandPrefab = wand01;
    }

    public void SelectWand02()
    {
        WandSelection.SelectedWandPrefab = wand02;
    }
}
