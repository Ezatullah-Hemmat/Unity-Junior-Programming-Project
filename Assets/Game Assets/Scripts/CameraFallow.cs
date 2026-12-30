using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraFallow : MonoBehaviour
{
    public GameObject targat;
   Vector3 offset=new Vector3(3,1,1);


    // Update is called once per frame
    void LateUpdate()
    {
        transform.position=targat.transform.position+offset;
        
    }
}
