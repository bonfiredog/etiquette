using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;



public class generateTrainTunnel : MonoBehaviour
{
    public float timerMin;
    public float timerMax;
    public traceGrammarControl textgen;
    public float assignedSpeed;
    public int assignedSize;
    public GameObject genObjectTunnel;
    public GameObject genObjectTrain;
    public float fontSizeLowerBound;
    public float fontSizeUpperBound;
    public float timer;
    public float timerMulti;
    public float overallChance;

    private Vector3 mypos;
    private TrainControl tc;
    private StationScheduler ss;
    private string toGen;
    public GameObject thisTT;
    public textGenerationControl genscript;
   

    // Start is called before the first frame update
    void Start()
    {       //Initial Values
        mypos = transform.position;
        textgen = GameObject.Find("grammarController").GetComponent<traceGrammarControl>();
        tc = GameObject.Find("trainController").GetComponent<TrainControl>();
        ss = GameObject.Find("stationScheduleController").GetComponent<StationScheduler>();
        
        //Start the timer with a random total (limits set manually for the generator).
        timer = Random.Range(timerMin, timerMax);

      
    }


    // Update is called once per frame
void Update()
{
    if (timer > 0f)
    {
        float speedRatio = tc.trainTopSpeed > 0f
            ? tc.trainCurrentSpeed / tc.trainTopSpeed
            : 0f;

        timer -= speedRatio * timerMulti * Time.deltaTime;
        return;
    } else {

    // timer expired — fire ONCE
    var chance = Random.Range(0, 100);
    if (chance <= overallChance && ss.milesToNextStation > 3)
    {
        if (tc.docking == false && tc.docked == false && tc.delaying == false && ss.milesToNextStation > 5) {

        var which = Random.Range(0, 100);
        if (which <= 30) {
            generateTT("train", 1);
        } else {
            generateTT("tunnel", Random.Range(1,8));
        }
        
    } 

    }
     timer = Random.Range(timerMin, timerMax);
}
    // reset and EXIT
   
}



    public void generateTT(string type, int length)
    {
        TextMeshPro thistextmesh = null; 
        textGenOneShot thisTextGenerator = null; 
        textGenerationControl thisTextGeneratorName = null;

        Debug.Log("Generating a " + type + "! ================================|");
        if (type == "train") {
         thisTT = Instantiate(genObjectTrain);
        var correctGrammar = type + "grammar";
        //Generate the text randomly based on a Tracery grammar.
        thistextmesh = thisTT.transform.Find("text").GetComponent<TextMeshPro>();
        thisTextGenerator = thisTT.transform.Find("text").GetComponent<textGenOneShot>();
        //Make sure the grammars are correct for each one, and generate some text. 
        thisTextGenerator.SetGrammarForObject(correctGrammar);
        thisTextGenerator.GenerateTextFromGrammar(thistextmesh);

              //Assign a speed and fontSize, based on the generator, to the text object.
        var thistextscript = thisTT.gameObject.GetComponent<tunnelController>();
        thistextscript.speed = assignedSpeed * 1.7f;
        thistextscript.topspeed = assignedSpeed * 1.7f;
        thistextscript.type = type;
        thistextmesh.fontSize = Random.Range(fontSizeLowerBound, fontSizeUpperBound);

        } else {
  
        
        thisTT = Instantiate(genObjectTunnel);
        var thistunnelcontrolscript = thisTT.GetComponent<tunnelController>();
        thistunnelcontrolscript.tunnellength = length;
        
        genscript = thisTT.transform.Find("tunnel name").GetComponent<textGenerationControl>();
        var correctGrammar = type + "grammar";
        var correctGrammarTunnelName = "tunnelnamegrammar";
                
        thistextmesh = thisTT.transform.Find("text").GetComponent<TextMeshPro>();
        thisTextGenerator = thisTT.transform.Find("text").GetComponent<textGenOneShot>();

        var thistextmeshname = thisTT.transform.Find("tunnel name").GetComponent<TextMeshPro>();
        thisTextGeneratorName = thisTT.transform.Find("tunnel name").GetComponent<textGenerationControl>();
        
              //Set the width of the tunnel randomly.
        
        var tunnel = thisTT.transform.Find("tunnel");
        var tunnelflip = thisTT.transform.Find("tunnelflip");
        tunnel.transform.localScale = new Vector3(5000,5000, (5000 * length));
        tunnelflip.transform.localScale = tunnel.transform.localScale;
        thisTT.transform.Find("text").GetComponent<RectTransform>().sizeDelta = new Vector2((100 * length), 5);
        Vector3 currenttnpos = thisTT.transform.Find("tunnel name").GetComponent<RectTransform>().localPosition;
        thisTT.transform.Find("tunnel name").GetComponent<RectTransform>().localPosition = new Vector3(currenttnpos.x,currenttnpos.y,currenttnpos.z - (9 * length));
        thisTT.transform.position = new Vector3(0f, -5.91f, -9955f);

      //Assign a speed and fontSize, based on the generator, to the text object.
        var thistextscript = thisTT.gameObject.GetComponent<tunnelController>();
        thistextscript.speed = assignedSpeed;
        thistextscript.topspeed = assignedSpeed;
        thistextscript.type = type;
      
        thisTextGenerator.SetGrammarForObject(correctGrammar);
        thisTextGeneratorName.setGrammarForObject(correctGrammarTunnelName);
        thisTextGenerator.GenerateTextFromGrammar(thistextmesh);
        thisTextGeneratorName.generateTextFromGrammar(thistextmeshname);

        }                  

  

      

if (type == "train") {
    var thistextrect = thisTT.transform.Find("text").GetComponent<RectTransform>();
    setWidthOfBox(thistextrect, thistextmesh.preferredWidth, thistextmesh.preferredHeight);




    var thisCube = thisTT.transform.Find("trainmass");
    float tmpWidth = thistextrect.sizeDelta.x;
    Vector3 cubeScale = thisCube.localScale;
    float padding = 0.5f;
    cubeScale.z = (tmpWidth * 1.8f) + padding;// + (tmpWidth / 3);
    thisCube.localScale = cubeScale;





    // Offset cube so its left face stays at the parent's origin
    Vector3 cubePos = thisCube.localPosition;
    cubePos.z = cubeScale.z * 0.5f;
    thisCube.localPosition = cubePos;

var textTransform = thisTT.transform.Find("text");
Vector3 textPos = textTransform.localPosition;
textPos.z = cubeScale.z * 0.5f;
textTransform.localPosition = textPos;


    thisTT.transform.position = new Vector3(989f, -5.91f, -9955f);
}

        
    }

    private void setWidthOfBox(RectTransform myRect, float textWidth, float textHeight)
    {
        myRect.sizeDelta = new Vector2(textWidth, textHeight);
    }

}
