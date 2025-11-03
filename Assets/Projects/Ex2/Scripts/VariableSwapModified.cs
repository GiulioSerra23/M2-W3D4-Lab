using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VariableSwapModified : MonoBehaviour
{

    void Start()
    {
        int a = 10;
        int b = 5;

        /*Debug.Log($"Prima dello scambio: A = {a} e B = {b}");
        int c = a;
        a = b;
        b = c;
        Debug.Log($"Dopo lo scambio: A = {a} e B = {b}");*/

        Debug.Log($"Swap normale in start prima: A = {a} e B = {b}");
        Swap(a,b);                                                       // <---- I valori sono stati scambiati solo all'interno della funzione ma non in start perchè non essendo ref va a fare una copia dei valori e li scambia al suo interno,
        Debug.Log($"Swap normale in start dopo: A = {a} e B = {b}");     //       invece la funzione ref fa riferimento direttamente ai valori scritti in start e va a modificare quelli non ne fa una copia.

        Debug.Log($"Swap ref in start prima: A = {a} e B = {b}");
        Swap(ref a,ref b);
        Debug.Log($"Swap ref in start dopo: A = {a} e B = {b}");
    }

    void Swap( int n, int m )
    {
        int o = n;
        n = m;
        m = o;
        Debug.Log($"Swap normale: A = {n} e B = {m}");
    }

    void Swap(ref int n, ref int m)
    {
        int o = n;
        n = m;
        m = o;
        Debug.Log($"Swap ref: A = {n} e B = {m}");
    }
}