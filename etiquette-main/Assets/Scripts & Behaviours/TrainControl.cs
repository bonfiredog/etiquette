using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TrainControl : MonoBehaviour
{

    [HideInInspector]
    public float trainTopSpeedOriginal;
    [HideInInspector]
    public float maxLong;
    [HideInInspector]
    public float minLong;
    [HideInInspector]
    public float decelerationRate;
    [HideInInspector]
    public float decelerationStartTime;
    [HideInInspector]
    private float timeSinceDeceleration;
    [HideInInspector]
    private float decelerationProgress;
    [HideInInspector]
    public float decelerationTime;
    [HideInInspector]
    public float trainSlowDownStartSpeed;

    public float currentLong = 0;
    public float trainTopSpeed;
    public float trainCurrentSpeed;
    public bool docked = true;
    public bool docking = false;
    public float speedIncrease;
    public bool braking = false;
    public bool delaying = false;
    public float secondsToSlowGentle;
    public float secondsToSlowHard;
    public GameObject scheduler;
    private generateTrainTunnel gtt;

    private StationScheduler ss;
    private float delayTime;
    private float brakeSpeed;
    generateTrainTunnel ttg;
    public float currentMiles;
    public string delaytype;
    private rockingController rocker;
    public createText delaytext;
    public GameObject delayobj;
    public GameObject twobj;
    public bool generatedtrain = false;



private static readonly string[] fadeTags = { "frontgen", "middlegen", "backgen", "sidegen" };

 
    

   
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("ETIQUETTE ====================================|");

        //Initial Values
        trainCurrentSpeed = 0;
        maxLong = -5.7f; //Land's End
        minLong = 0f; //Greenwich
        trainTopSpeedOriginal = trainTopSpeed; //For when the train's top speed is affected by weather or gradient, good to know what we originally set it to!
        ss = scheduler.GetComponent<StationScheduler>();
        ttg = GameObject.Find("generator_passingtrain").GetComponent<generateTrainTunnel>();
        currentMiles = 0;
        rocker = GameObject.Find("Rocker").GetComponent<rockingController>();
        gtt = GameObject.Find("generator_passingtrain").GetComponent<generateTrainTunnel>();
        currentLong = -5.53f;
    }

    // Update is called once per frame
    void Update()
    {

        //Updating the current longitude based on the percentage of the distance between the previous and next station, whose longitudes are stored. 
        if (docked == false) {

            currentLong = ss.lastStationLong -
            (((ss.lastStationLong - ss.nextStationLong) / ss.nextStationMilesTotal) * (ss.nextStationMilesTotal - ss.milesToNextStation));
        } else
        {
            currentLong = ss.nextStationLong;
        }


        //TRAIN MOVEMENT
        //Make sure the train does not move when docked at a station. 
        if (docked == true)
        {
            trainCurrentSpeed = 0;
        }
        else
        {
            //If the train isn't docked, and isn't braking to dock, we can assume the train will try and reach its top speed.
            if (docking == false && delaying == false)
            {
                if (trainCurrentSpeed < trainTopSpeed)
                {
                    trainCurrentSpeed += speedIncrease * Time.deltaTime;
                }
            }
            else
            {
                //If Docking, if speed is more than 0, decelerate by the rate calculated.
                if (docking == true)
                {
                    timeSinceDeceleration = Time.time - decelerationStartTime;
                    decelerationProgress = Mathf.Clamp01(timeSinceDeceleration / decelerationTime);

                    if (trainCurrentSpeed > 0)
                    {
                        trainCurrentSpeed = Mathf.Lerp(trainSlowDownStartSpeed, 0f, decelerationProgress);
                    } else
                    {
                        //Set the miles to next station to 0, if the train has finished slowing. Else...
                        trainCurrentSpeed = 0;
                        ss.milesToNextStation = 0;
                    }
                } else
                {
                    //DELAYING LOGIC
                    // The below is only triggered if you're not docking, and 'delaying' has been set in the StationScheduler...
                    if (delaying == true)
                    {
                        //Slow down the train to 0.
                        if (trainCurrentSpeed > 0)
                        {
                            trainCurrentSpeed -= secondsToSlowHard * Time.deltaTime;
                        } else
                        {
                            //If stopped, keep it stopped.
                            trainCurrentSpeed = 0;

                            //Count down the delay timer.
                            if (ss.delayTimer > 0) {
                                ss.delayTimer -= 1 * Time.deltaTime;

                                if (ss.delayTimer <= 20 && generatedtrain == false && ss.delay == "train") {
                                    gtt.generateTT("train", 1);
                                    generatedtrain = true;
                                    ss.delay = "";
                                }


                            } else
                            {

                                //When it's finished, create a delay object some random distance from the camera, with randomly generated text from the special delay grammar.
                                delaying = false;
                                rocker.SuddenJolt();
                                //ss.deleteTexts();
                                generatedtrain = false;
                                if (ss.delay == "accident") {
                                FadeObjectsInZRange(-7000,-3046);
                                GameObject trainwordobject = Instantiate(twobj, new Vector3(2946, Random.Range(-1236, -16), -6000), Quaternion.Euler(0, 90, 0));
                                var twtext = trainwordobject.transform.GetComponent<TextMeshPro>(); 
                                twtext.text = ss.twsentence;
                                ss.twsentence = "";
                                GameObject delayobject = Instantiate(delayobj, new Vector3(1156, 80, -7000), Quaternion.Euler(0, 90, 0));
                         
                                delayobject.transform.localScale = new Vector3(15, 15, 15);
                                }


                                //Reset the delay timer.
                                ss.nextStationDelayTimer = Random.Range(30,60);
                            }

                        }
                    }
                }
            }


        }


        //Lock the train speed.

        if (trainCurrentSpeed < 0)
        {
            trainCurrentSpeed = 0;
        }

        if (trainCurrentSpeed > trainTopSpeed)
        {
            trainCurrentSpeed -= 0.4f;
        }


    }


    public float CalculateDecelerationRate(float trainspeed, float remainingDistance, float stoppingDistance)
    {
        float decelerationRate = (trainspeed * trainspeed) / (2 * remainingDistance - stoppingDistance);
        return decelerationRate;
    }


public void FadeObjectsInZRange(float zMin, float zMax, float fadeDuration = 1f)
{
    if (zMin > zMax) (zMin, zMax) = (zMax, zMin);

    List<GameObject> toFade = new List<GameObject>();

    // Unity 2023+: FindObjectsByType<Transform>(FindObjectsSortMode.None)
    Transform[] all = FindObjectsOfType<Transform>();

    foreach (Transform t in all)
    {
        if (!NameMatchesFadeTag(t.name)) continue;

        float z = t.position.z;
        if (z >= zMin && z <= zMax)
            toFade.Add(t.gameObject);
    }

    foreach (GameObject go in toFade)
        StartCoroutine(FadeOutRoutine(go, fadeDuration));
}

private bool NameMatchesFadeTag(string objName)
{
    foreach (string tag in fadeTags)
    {
        if (objName.StartsWith(tag, System.StringComparison.OrdinalIgnoreCase))
            return true;
    }
    return false;
}

private IEnumerator FadeOutRoutine(GameObject go, float duration)
{
    SpriteRenderer[] sprites = go.GetComponentsInChildren<SpriteRenderer>();
    Renderer[] renderers = go.GetComponentsInChildren<Renderer>();

    Color[] spriteStart = new Color[sprites.Length];
    for (int i = 0; i < sprites.Length; i++) spriteStart[i] = sprites[i].color;

    List<Material> mats = new List<Material>();
    List<string> props = new List<string>();
    List<bool> isFloat = new List<bool>();
    List<Color> startColor = new List<Color>();
    List<float> startFloat = new List<float>();

    foreach (Renderer r in renderers)
    {
        if (r is SpriteRenderer) continue;
        foreach (Material m in r.materials) // per-object instances
        {
            if (m.HasProperty("_Opacity"))          // your ZWindowTextSide shader
            {
                mats.Add(m); props.Add("_Opacity"); isFloat.Add(true);
                startFloat.Add(m.GetFloat("_Opacity")); startColor.Add(Color.white);
            }
            else if (m.HasProperty("_BaseColor") || m.HasProperty("_Color"))
            {
                string p = m.HasProperty("_BaseColor") ? "_BaseColor" : "_Color";
                mats.Add(m); props.Add(p); isFloat.Add(false);
                startFloat.Add(0f); startColor.Add(m.GetColor(p));
            }
        }
    }

    float t = 0f;
    while (t < duration)
    {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / duration);

        for (int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i] == null) continue;
            Color c = spriteStart[i];
            c.a = Mathf.Lerp(spriteStart[i].a, 0f, k);
            sprites[i].color = c;
        }

        for (int i = 0; i < mats.Count; i++)
        {
            if (mats[i] == null) continue;
            if (isFloat[i])
                mats[i].SetFloat(props[i], Mathf.Lerp(startFloat[i], 0f, k));
            else
            {
                Color c = startColor[i];
                c.a = Mathf.Lerp(startColor[i].a, 0f, k);
                mats[i].SetColor(props[i], c);
            }
        }

        yield return null;
    }

    // Force fully transparent at the end
    for (int i = 0; i < sprites.Length; i++)
        if (sprites[i] != null) { Color c = sprites[i].color; c.a = 0f; sprites[i].color = c; }
    for (int i = 0; i < mats.Count; i++)
    {
        if (mats[i] == null) continue;
        if (isFloat[i]) mats[i].SetFloat(props[i], 0f);
        else { Color c = mats[i].GetColor(props[i]); c.a = 0f; mats[i].SetColor(props[i], c); }
    }

    // Optional: go.SetActive(false);
}
}



