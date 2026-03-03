using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoldUnfoldKidney : MonoBehaviour
{
    public GameObject[] kidneyParts; // Array of kidney parts to unfold/fold
    public float unfoldSpeed = 1.0f; // Speed of unfolding animation

    private Vector3[] originalPositions; // Array to store original positions of kidney parts

    private void Start()
    {
        // Store original positions of kidney parts
        originalPositions = new Vector3[kidneyParts.Length];
        for (int i = 0; i < kidneyParts.Length; i++)
        {
            originalPositions[i] = kidneyParts[i].transform.localPosition;
        }
    }

    public void UnfoldKidney()
    {
        StartCoroutine(UnfoldCoroutine());
    }

    IEnumerator UnfoldCoroutine()
    {
        // Calculate the target positions for all parts
        Vector3[] targetPositions = new Vector3[kidneyParts.Length];
        for (int i = 0; i < kidneyParts.Length; i++)
        {
            targetPositions[i] = originalPositions[i] + GetSeparatePosition(i);
        }

        float elapsedTime = 0f;
        while (elapsedTime < unfoldSpeed)
        {
            // Calculate the progress based on the elapsed time and unfold speed
            float progress = elapsedTime / unfoldSpeed;

            // Move all parts towards their target positions
            for (int i = 0; i < kidneyParts.Length; i++)
            {
                kidneyParts[i].transform.localPosition = Vector3.Lerp(originalPositions[i], targetPositions[i], progress);
            }

            // Increment the elapsed time
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure all parts reach their final positions
        for (int i = 0; i < kidneyParts.Length; i++)
        {
            kidneyParts[i].transform.localPosition = targetPositions[i];
        }
    }

    public void FoldKidney()
    {
        // Fold each part back to its original position
        for (int i = 0; i < kidneyParts.Length; i++)
        {
            StartCoroutine(FoldCoroutine(kidneyParts[i], originalPositions[i], unfoldSpeed));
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
                separatePosition = new Vector3(-0.38f, -0.18f, 1.19f); // Position for BezierCurve
                break;
            case 1:
                separatePosition = new Vector3(-0.1f, 0.0f, 0.0f); // Position for BezierCurve.001
                break;
            case 2:
                separatePosition = new Vector3(-2.4f, -0.33f, 0.1f); // Position for BezierCurve.002
                break;
            case 3:
                separatePosition = new Vector3(-0.56f, 0.57f, -1.47f); // Position for Icosphere
                break;
            case 4:
                separatePosition = new Vector3(1.795f, 0.106f, 0.83f); // Position for KidneyOutside
                break;
            default:
                separatePosition = Vector3.zero; // Default position
                break;
        }

        return separatePosition;
    }
}