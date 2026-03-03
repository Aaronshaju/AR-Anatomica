using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleLabelVisibility : MonoBehaviour
{
    public GameObject[] labels; // Array of label GameObjects to toggle visibility

    private bool labelsVisible = true; // Flag to track if labels are currently visible

    public void ToggleVisibility()
    {
        // Toggle visibility of labels
        foreach (GameObject label in labels)
        {
            label.SetActive(!label.activeSelf);
        }

        // Update flag
        labelsVisible = !labelsVisible;
    }
}
