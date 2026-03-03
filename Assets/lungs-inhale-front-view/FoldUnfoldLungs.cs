using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoldUnfoldLungs : MonoBehaviour
{
    public GameObject[] lungParts; // Array of lung parts to unfold/fold
    public float unfoldSpeed = 1.0f; // Speed of unfolding animation

    private Vector3[] originalPositions; // Array to store original positions of lung parts

    private void Start()
    {
        // Store original positions of lung parts
        originalPositions = new Vector3[lungParts.Length];
        for (int i = 0; i < lungParts.Length; i++)
        {
            originalPositions[i] = lungParts[i].transform.localPosition;
        }
    }

    public void UnfoldLungs()
    {
        StartCoroutine(UnfoldCoroutine());
    }

    IEnumerator UnfoldCoroutine()
    {
        // Calculate the target positions for all parts
        Vector3[] targetPositions = new Vector3[lungParts.Length];
        for (int i = 0; i < lungParts.Length; i++)
        {
            targetPositions[i] = originalPositions[i] + GetSeparatePosition(i);
        }

        float elapsedTime = 0f;
        while (elapsedTime < unfoldSpeed)
        {
            // Calculate the progress based on the elapsed time and unfold speed
            float progress = elapsedTime / unfoldSpeed;

            // Move all parts towards their target positions
            for (int i = 0; i < lungParts.Length; i++)
            {
                lungParts[i].transform.localPosition = Vector3.Lerp(originalPositions[i], targetPositions[i], progress);
            }

            // Increment the elapsed time
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure all parts reach their final positions
        for (int i = 0; i < lungParts.Length; i++)
        {
            lungParts[i].transform.localPosition = targetPositions[i];
        }
    }

    public void FoldLungs()
    {
        // Fold each part back to its original position
        for (int i = 0; i < lungParts.Length; i++)
        {
            StartCoroutine(FoldCoroutine(lungParts[i], originalPositions[i], unfoldSpeed));
        }
    }

    IEnumerator FoldCoroutine(GameObject part, Vector3 originalPosition, float speed)
    {
        while (Vector3.Distance(part.transform.localPosition, originalPosition) > 0.01f)
        {
            part.transform.localPosition = Vector3.Lerp(part.transform.localPosition, originalPosition, speed * Time.deltaTime);
            yield return null;
        }
        part.transform.localPosition = originalPosition;
    }


    private Vector3 GetSeparatePosition(int index)
    {
        // Implement logic to return separate positions for each part
        Vector3 separatePosition = Vector3.zero;

        // Adjust positions based on the index of the part
        switch (index)
        {
            case 0:
                separatePosition = new Vector3(0.03f, 0.0f, 0.0f); // Position for Diaphragm_2
                break;
            case 1:
                separatePosition = new Vector3(-0.06f, 0.01f, 0.0f); // Position for LUNG_02_01
                break;
            case 2:
                separatePosition = new Vector3(0.0f, 0.07f, 0.01f); // Position for LUNG_lobe_02_01
                break;
            default:
                separatePosition = Vector3.zero; // Default position
                break;
        }

        return separatePosition;
    }
}
