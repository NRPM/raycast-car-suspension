using UnityEngine;
using System.Collections.Generic;

public class RaycastSuspension : MonoBehaviour
{

    [SerializeField] private Rigidbody carRB;

    [SerializeField] private float restHeight = 0.5f;

    [SerializeField] private float raycastLength = 1f;

    [SerializeField] private float springConstant = 5000f;

    [SerializeField] private float dampingConstant = 10000f;

    [SerializeField] private bool isGrounded = true;

    [SerializeField] private float forwardDrivingForce = 1000f;

    [SerializeField] private bool isSteering = false;

    [SerializeField] private bool isDriving = false;

    [SerializeField, Range(0f, 1f)] private float grippiness;

    [SerializeField] float wheelMass = 20f;

    [SerializeField] float steerAngle = 15f;

    [SerializeField] private float linearFriction = 200f;

    [SerializeField] private float wheelRadius = 0.5f;

    [SerializeField] private Transform wheelMesh;

    [SerializeField, Range(0f, 1f)] private float wheelPoseUpdateLerpSpeed = 0.5f;

    [SerializeField, Range(0f ,1f)] private float steerLerpSpeed = 0.5f;

    private Transform centerOfMass;
    private RaycastHit hit;
    private Vector3 lateralFriction = new Vector3(0,0,0);



    private CarInput carinput;

    private float drivefb;
    private float drivelr;


    void Awake(){
        carinput = new CarInput();
    }

    void OnEnable(){
        carinput.Drive.Enable();
    }

    void OnDisable(){
        carinput.Drive.Disable();
    }


    private void Start(){
        carRB = transform.parent.parent.GetComponent<Rigidbody>();
        centerOfMass = carRB.transform.Find("COM");
        carRB.centerOfMass = centerOfMass.localPosition;
        wheelMesh = transform.GetChild(0);




    }

    private void FixedUpdate(){
        SpringForce();
        Drive();
        AddLateralFrictionToWheel();
        AddLinearFrictionToWheel();
        Steer();
        UpdateWheelPose();
    }

    private void Update(){
        drivefb = carinput.Drive.Accelerate.ReadValue<float>();
        drivelr = carinput.Drive.Steer.ReadValue<float>();

        Debug.Log("FB:" + drivefb);
        Debug.Log("LR:" + drivelr);


    }



    private void SpringForce(){
        if(Physics.Raycast(transform.position, -transform.up, out hit, raycastLength)){
            isGrounded = true;

            float springDisplacement = restHeight - hit.distance;
            Vector3 dampingForce = carRB.GetPointVelocity(transform.position) * dampingConstant;


            carRB.AddForceAtPosition((springConstant * springDisplacement - Vector3.Dot(dampingForce, hit.normal)) * hit.normal, transform.position);
        }

        else{
            isGrounded = false;
        }
    }


    private void Drive(){
        if(isDriving && isGrounded){
             carRB.AddForceAtPosition(transform.forward * forwardDrivingForce * drivefb , transform.position);
        }

    }

    private void Steer(){
        if(isSteering && isGrounded){
            transform.localRotation = Quaternion.Lerp(transform.localRotation, Quaternion.Euler(transform.localRotation.x, transform.localRotation.y + steerAngle * drivelr,transform.localRotation.z), steerLerpSpeed);
        }
    }


    private void AddLateralFrictionToWheel(){

            if(isGrounded){
                lateralFriction = -wheelMass * Vector3.Dot(carRB.GetPointVelocity(transform.position), transform.right)/Time.deltaTime * grippiness * transform.right;

                carRB.AddForceAtPosition(lateralFriction , transform.position);
            }


    }

    private void AddLinearFrictionToWheel(){
        if(isGrounded){
            carRB.AddForceAtPosition(-carRB.linearVelocity.normalized * linearFriction, transform.position);
        }

    }

    private void UpdateWheelPose(){
        //update rotation
        Vector3 wheelvelocity = carRB.GetPointVelocity(transform.position);
        wheelMesh.Rotate(wheelMesh.up, Vector3.Dot(wheelvelocity, transform.forward)/wheelRadius, 0);

        //update y position
        if(isGrounded){
            wheelMesh.position = Vector3.Lerp(wheelMesh.position, new Vector3(transform.position.x, hit.point.y + wheelRadius * Vector3.Dot(hit.normal, transform.up), transform.position.z), wheelPoseUpdateLerpSpeed);
        }


    }


}
