using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PrintingRotation : MonoBehaviour
{

    [Header("DroneParts")]

    public GameObject Core;
    public GameObject ClockFrontBlade;
    public GameObject ClockBackBlade;
    public GameObject AntiFrontBlade;
    public GameObject AntiBackBlade;

    public GameObject ClockFrontHinge;
    public GameObject ClockBackHinge;
    public GameObject AntiFrontHinge;
    public GameObject AntiBackHinge;
    // Start is called before the first frame update

    ConstantForce ClockFrontForce;
    ConstantForce ClockBackForce;
    ConstantForce AntiFrontForce;
    ConstantForce AntiBackForce;

    HingeJoint ClockFrontMotor;
    HingeJoint ClockBackMotor;
    HingeJoint AntiFrontMotor;
    HingeJoint AntiBackMotor;

    [Header("Relevant Mathematics")]

    private float HoverThrust = 22.0725f;
    public float CurrentHoverThrust;
    private double Gravity = 9.81;
    private double DroneDiameter = 4;

    [Header("ResulantForces")]

    public float Differential = 0;
    public float LastAngle = 0;


    public float LastX = 0;
    public float XDifference = 0;

    public float LastY = 0;
    public float YDifference= 0;

    public float LastZ = 0;
    public float ZDifference = 0;

    [Header("DronePosition")]

    public float CoreX = 0;
    public float CoreY = 0;
    public float CoreZ = 0;

    [Header("Destination")]

    public float MoveToX;
    public float MoveToY;
    public float MoveToZ;
    public float IdealAngle;


    void Start()
    {
        ClockFrontForce = ClockFrontBlade.GetComponent<ConstantForce>();
        ClockBackForce = ClockBackBlade.GetComponent<ConstantForce>();
        AntiFrontForce = AntiFrontBlade.GetComponent<ConstantForce>();
        AntiBackForce = AntiBackBlade.GetComponent<ConstantForce>();

        ClockFrontMotor = ClockFrontHinge.GetComponent<HingeJoint>();
        ClockBackMotor = ClockBackHinge.GetComponent<HingeJoint>();
        AntiFrontMotor = AntiFrontHinge.GetComponent<HingeJoint>();
        AntiBackMotor = AntiBackHinge.GetComponent<HingeJoint>();
        NewOrient();
      
    }

    // Update is called once per frame
    void Update()
    {

        CoreX = Core.transform.position.x;
        CoreY = Core.transform.position.y;
        CoreZ = Core.transform.position.z;

        XDifference = CoreX - LastX;
        YDifference = CoreY - LastY;
        ZDifference = CoreZ - LastZ;

        CurrentHoverThrust = HoverThrust + ((MoveToY - CoreY) / ((float)Gravity) / 4 );
 ///  E = mgh / Distance / 4 = Force?  Hoverthrust

        //Angle X
        float Angle = Core.transform.eulerAngles.x;
        if (Angle > 180f) Angle -= 360f;

        double Force = Mathf.Sin(Angle * Mathf.Deg2Rad) * Gravity * DroneDiameter;
        Force = -Force;

        if (true)
        {
            ClockFrontForce.relativeForce = new Vector3(0, (float)(CurrentHoverThrust + Force), 0);
            AntiFrontForce.relativeForce = new Vector3(0, (float)(CurrentHoverThrust + Force), 0);

            ClockBackForce.relativeForce = new Vector3(0, (float)(CurrentHoverThrust - Force), 0);
            AntiBackForce.relativeForce = new Vector3(0, (float)(CurrentHoverThrust - Force), 0);
        }

        //AngleZ

        float AngleZ = Core.transform.eulerAngles.z;
        if (AngleZ > 180f) AngleZ -= 360f;

        Force = Mathf.Sin(AngleZ * Mathf.Deg2Rad) * Gravity * DroneDiameter;
        //Force = -Force;

        if (true)
        {
            ClockBackForce.relativeForce = new Vector3(0, (float)(ClockBackForce.relativeForce.y + Force), 0);
            AntiFrontForce.relativeForce = new Vector3(0, (float)(AntiFrontForce.relativeForce.y + Force), 0);

            AntiBackForce.relativeForce = new Vector3(0, (float)(AntiBackForce.relativeForce.y - Force), 0);
            ClockFrontForce.relativeForce = new Vector3(0, (float)(ClockFrontForce.relativeForce.y - Force), 0);
        }






        //Rotate Y

        float AngleY = Core.transform.eulerAngles.y;
        if (AngleY > 180f) AngleY -= 360f;
        Differential = AngleY - LastAngle;
        float AngleDifference = IdealAngle - AngleY;
     
        float RpmDifferenceRequired = Differential + AngleY + IdealAngle;
        RpmDifferenceRequired = RpmDifferenceRequired * Mathf.Sqrt(Mathf.PI) * (float)DroneDiameter / 2;
       


        HingeJoint[] ClockWise = { ClockFrontMotor, ClockBackMotor };
        for (int i = 0; i < ClockWise.Length; i++)
        {
            var CWM = ClockWise[i].motor;
            CWM.targetVelocity = -650 - RpmDifferenceRequired;
            ClockWise[i].motor = CWM;
        }
        HingeJoint[] AntiClockWise = { AntiFrontMotor, AntiBackMotor };
        for (int i = 0; i < AntiClockWise.Length; i++)
        {
            var CWM = AntiClockWise[i].motor;
            CWM.targetVelocity = 650 - RpmDifferenceRequired;
            AntiClockWise[i].motor = CWM;
        }

        LastAngle = AngleY;
        LastX = Core.transform.position.x;
        LastY = Core.transform.position.y;
        LastZ = Core.transform.position.z;

        Debug.Log(Angle + " " + AngleY + " " +  AngleZ);








}



    void NewOrient()
    {
      //  double Force = Mathf.Sin(Core.transform.rotation.x) * DroneDiameter * Gravity;
      //  ClockFrontForce.relativeForce = new Vector3(0, (float)(HoverThrust + Force), 0);
      //  AntiBackForce.relativeForce = new Vector3(0, 19, 0);
        //  Balls = Random.Range(-90f, 90f);

    }
}
