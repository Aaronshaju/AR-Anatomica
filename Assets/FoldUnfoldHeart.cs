 using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoldUnfoldHeart : MonoBehaviour
{
    public GameObject[] heartParts; // Array of heart parts to unfold/fold
    public float unfoldSpeed = 1.0f; // Speed of unfolding animation
    
    private Vector3[] originalPositions; // Array to store original positions of heart parts

    private void Start()
    {
        // Store original positions of heart parts
        originalPositions = new Vector3[heartParts.Length];
        for (int i = 0; i < heartParts.Length; i++)
        {
            originalPositions[i] = heartParts[i].transform.localPosition;
        }
    }

    public void UnfoldHeart()
    {
        StartCoroutine(UnfoldCoroutine());
    }

    IEnumerator UnfoldCoroutine()
    {
        // Calculate the target positions for all parts
        Vector3[] targetPositions = new Vector3[heartParts.Length];
        for (int i = 0; i < heartParts.Length; i++)
        {
            targetPositions[i] = originalPositions[i] + GetSeparatePosition(i);
        }

        float elapsedTime = 0f;
        while (elapsedTime < unfoldSpeed)
        {
            // Calculate the progress based on the elapsed time and unfold speed
            float progress = elapsedTime / unfoldSpeed;

            // Move all parts towards their target positions
            for (int i = 0; i < heartParts.Length; i++)
            {
                heartParts[i].transform.localPosition = Vector3.Lerp(originalPositions[i], targetPositions[i], progress);
            }

            // Increment the elapsed time
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure all parts reach their final positions
        for (int i = 0; i < heartParts.Length; i++)
        {
            heartParts[i].transform.localPosition = targetPositions[i];
        }
    }

    public void FoldHeart()
    {
        // Fold each part back to its original position
        for (int i = 0; i < heartParts.Length; i++)
        {
            StartCoroutine(FoldCoroutine(heartParts[i], originalPositions[i], unfoldSpeed));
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
            separatePosition = new Vector3(0.03f, 0.0f, 0.0f); // Position for Aortice_Semilunar_Valve_GEO
            break;
        case 1:
            separatePosition = new Vector3(-0.06f, 0.01f, 0.0f); // Position for Heart_Exteror_Vains_1_GEO
            break;
        case 2:
            separatePosition = new Vector3(0.0f, 0.07f, 0.01f); // Position for Heart_Exteror_Vains_2_GEO
            break;
        case 3:
            separatePosition = new Vector3(-0.01f, 0.02f, 0.0f); // Position for Mitral_Valve_GEO
            break;
        case 4:
            separatePosition = new Vector3(0.0f, -0.01f, 0.08f); // Position for polySurface3
            break;
        case 5:
            separatePosition = new Vector3(0.0f, 0.0f, -0.07f); // Position for polySurface4
            break;
        case 6:
            separatePosition = new Vector3(0.02f, 0.0f, 0.02f); // Position for Pulmonary_Semilunar_Valve_GEO
            break;
        case 7:
            separatePosition = new Vector3(0.0f, 0.02f, 0.02f); // Position for Tricuspid_Valve_GEO
            break;
        default:
            separatePosition = Vector3.zero; // Default position
            break;
    }

    return separatePosition;
}

}
