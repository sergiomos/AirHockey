using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{   
    private Rigidbody2D rb2d;
    public float speed = 10;
    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
     Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
     var pos = transform.position;
     pos.x = mousePos.x;
     pos.y = mousePos.y;
     transform.position = pos;   
    }
}
