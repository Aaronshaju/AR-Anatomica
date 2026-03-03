using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConnectWithLabel : MonoBehaviour
{
    public LineRenderer Line;
    public Transform pos1;
    public Transform pos2;

    // Start is called before the first frame update
    void Start()
    {
        Line.positionCount = 2;
    }

    // Update is called once per frame
    void Update()
    {
        Line.SetPosition(0, pos1.position); // Corrected method name to SetPosition
        Line.SetPosition(1, pos2.position); // Corrected method name to SetPosition
    }
}
