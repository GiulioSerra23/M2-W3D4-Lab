using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafeDivideExercise : MonoBehaviour
{
    [SerializeField] private int dividendo;
    [SerializeField] private int divisore;

    bool SafeDivide(int dividendo, int divisore, out int risultato)
    {
        if( divisore == 0 )
        {
            risultato = 0;
            return false;
        }
        else
        {
            risultato = dividendo / divisore;
            return true;
        }
    }

    void Start()
    {
        int risultato;
        SafeDivide(dividendo, divisore, out risultato);
        if( divisore != 0 )
        {
            Debug.Log($"{dividendo} / {divisore} = {risultato}");
        }
        else
        {
            Debug.LogWarning("Il divisore non può essere uguale a zero");
        }
    }
}
