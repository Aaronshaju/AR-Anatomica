using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowController : MonoBehaviour
{
    public GameObject arrowModel;
    public GameObject heartModel;
    public GameObject unfoldButton; // Reference to the unfold button GameObject
    public GameObject foldButton; // Reference to the fold button GameObject

    private Vector3 arrowPosition; // Record arrow's position

    private void OnMouseDown()
    {
        // Record arrow's position
        arrowPosition = arrowModel.transform.position;

        // Deactivate the arrow model
        arrowModel.SetActive(false);

        // Activate the heart model
        heartModel.SetActive(true);

        // Set heart model's position to arrow's position
        heartModel.transform.position = arrowPosition;

        // Check if the unfold button is not null
        if (unfoldButton != null)
        {
            // Activate or make the unfold button visible
            unfoldButton.SetActive(true);
        }
        else
        {
            Debug.LogError("Unfold button reference is not set!");
        }

        // Check if the fold button is not null
        if (foldButton != null)
        {
            // Activate or make the fold button visible
            foldButton.SetActive(true);
        }
        else
        {
            Debug.LogError("Fold button reference is not set!");
        }
    }

    void Start()
    {
        // Deactivate the unfold and fold buttons when the scene starts
        if (unfoldButton != null)
        {
            unfoldButton.SetActive(false);
        }

        if (foldButton != null)
        {
            foldButton.SetActive(false);
        }
    }
}