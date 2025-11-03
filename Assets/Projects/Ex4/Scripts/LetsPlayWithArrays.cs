using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LetsPlayWithArrays : MonoBehaviour
{
    [SerializeField] private int value;
    [SerializeField] private int index;
    [SerializeField] private int times;
    [SerializeField] private int[] newArray = new int[5];

    void Start()
    {
        //Find(newArray, value);
        //PutToTheBack(newArray, index);
        //ShiftOnce(newArray);
        Shift(newArray, times);
        PrintArray(newArray);
    }

    void PrintArray(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Debug.Log(array[i]);
        }
    }

    int Find(int[] array, int value)
    {
        int indexFinded = value;
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = i + 1;

            if (array[i] == value)
            {
                indexFinded = i;
            }
        }
        Debug.Log($"Il numero {value} corrisponde all'index {indexFinded}");
        return indexFinded;
    }
    void PutToTheBack(int[] array, int index)
    {
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = i + 1;
        }

        int numberFinded = array[index];
        for (int i = index; i < array.Length - 1; i++)
        {            
            array[i] = array[i + 1];
        }

       array[array.Length - 1] = numberFinded;
        Debug.Log($"All'index {index} corrisponde il numero {numberFinded}");
    }

    void ShiftOnce(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = i + 1;
        }

        int lastNumber = array[array.Length - 1];
        for (int i = array.Length - 1; i > 0; i--)
        {
            array[i] = array[i - 1];
        }
        array[0] = lastNumber;
        Debug.Log($"L'array dopo aver shiftato verso destra per 1 volta:");
    }

    /*void Shift(int[] array, int times)                               <--- Versione con 2 cicli
    {
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = i + 1;
        }

        while (times > 0)
        {
            int lastNumber = array[array.Length - 1];
            for (int i = array.Length - 1; i > 0; i--)
            {
                array[i] = array[i - 1];
            }
            array[0] = lastNumber;
            times--;
        }
    }*/

    void Shift(int[] array, int times)                                 //<--- Versione con 1 ciclo
    {
        int[] arrayTemp = new int[array.Length];

        for (int i = 0; i < array.Length; i++)
        {
            array[i] = i + 1;
            int newIndex = (i + times) % array.Length;
            arrayTemp[newIndex] = array[i];
        }

        for (int i = 0; i < array.Length; i++)
        {
            array[i] = arrayTemp[i];
        }
        Debug.Log($"L'array dopo aver shiftato verso destra per {times} volte:");
    }

}
