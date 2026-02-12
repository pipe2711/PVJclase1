using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise : MonoBehaviour
{
    // Creacion de Variables
    [Header("Numbers")]
    public int a;
    public int b;
    private int _result;

    // Start is called before the first frame update
    void Start()
    {
       AddNumber(); 
    }

    //Metodo Suma
    public void AddNumber()
    {
        _result = a + b;
        Debug.Log("El resultado es: " + _result);
        Debug.Log(string.Format("El resultado es: {0} ", _result));
    }


}
