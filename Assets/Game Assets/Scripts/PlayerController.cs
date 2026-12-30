using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    float vertical;
    float horizontal;
    float speed = 6;
    float x_range = 2;
    float z_range = 100;

    //===================================================================================    
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        PlayerControl();
        MapRange();
    }
    //======================================================================================
    void PlayerControl()
    {
        horizontal = Input.GetAxis("Horizontal") * Time.deltaTime;
        transform.Translate(Vector3.forward * horizontal * speed);

        vertical = Input.GetAxis("Vertical") * Time.deltaTime;
        transform.Translate(Vector3.left * vertical * speed);

    }
    void MapRange()
    {
        if (transform.position.x > x_range)
        {
            transform.position = new Vector3(x_range, transform.position.y, transform.position.z);
        }
        if (transform.position.x < -x_range)
        {
            transform.position = new Vector3(-x_range, transform.position.y, transform.position.z);
        }
        if (transform.position.z > z_range)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, z_range);
        }
        if (transform.position.z < -z_range)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, -z_range);
        }
    }
}
