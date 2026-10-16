using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tunnelController : MonoBehaviour
{
  
    public float speed;
    public float topspeed;
    public string type;
    private TrainControl tc;
    private rockingController rocker;
    private cameraControl cam;
    private bool rocked = false;
    private Transform leftSide;
    private Vector3 backEnd;
    private float edgeZ;
    public float tunnellength;

    // Start is called before the first frame update
    void Start()
    {

        tc = GameObject.Find("trainController").GetComponent<TrainControl>();
        rocker = GameObject.Find("Rocker").GetComponent<rockingController>();
        cam = GameObject.Find("Main Camera").GetComponent<cameraControl>();
        leftSide = transform.Find("trainmass/leftSide"); 
    }

    // Update is called once per frame
    void Update()
    {
        if (type == "tunnel")
        {
            //Set the speed as a percentage of the train's current speed.
            speed = (topspeed / tc.trainTopSpeed) * tc.trainCurrentSpeed;
            speed = Mathf.Clamp(speed, 0, topspeed);
             
        } else
        {
             
            speed = topspeed;
            if (leftSide.position.z >= 840.0f && rocked == false) {
                Debug.Log("just reached 840!");
                rocker.SuddenJolt(rocker.suddenJoltStrength * 2.9f);
                //cam.PushBackIntoCabin(); 
                rocked = true;            
            }
        }

        //Move text to the left at speed (slightly different from the main text controller as the object orientation is different).

        transform.position += new Vector3(0, 0, 1) * speed * Time.deltaTime;

        //If beyond a certain z value, destroy.
        if (transform.position.z > 80000)
        {
            Destroy(gameObject);
        }
    }
}
