using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColorAndPos : MonoBehaviour
{
    public GameObject triangle;
    private SpriteRenderer _renderer;

    // Start is called before the first frame update
    void Start()
    {
        _renderer = GetComponent<SpriteRenderer>();
        ChangeColor();
        ChangePos();
    }

    public void ChangeColor()
    {
        _renderer.color = Color.green;
    }

    public void ChangePos()
    {
        transform.position = triangle.transform.position;
    }

}
