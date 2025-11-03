using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VariableSwap : MonoBehaviour
{
    void Start()
    {
        int a = 10;
        int b = 5;

        Debug.Log($"Prima dello scambio: A = {a} e B = {b}");
        int c = a;
        a = b;
        b = c;
        Debug.Log($"Dopo lo scambio: A = {a} e B = {b}");
    }
}