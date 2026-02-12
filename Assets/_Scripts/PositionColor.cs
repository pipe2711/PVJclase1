using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionColor : MonoBehaviour
{
    public GameObject capsule;
    private SpriteRenderer _renderer;

    // Start is called before the first frame update
    void Start()
    {
        _renderer = GetComponent<SpriteRenderer>();
        ChangeColor();
        ChangePosition();
        Position();
    }

    public void ChangeColor()
    {
        _renderer.color = Color.yellow;
    }

    public void ChangePosition()
    {
        transform.position = capsule.transform.position;
    }

    public void Position()
    {
        Debug.Log("La posicion del circulo es (" + capsule.transform.position + ") y su color es Amarillo");
    }

}
