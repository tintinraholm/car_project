using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using UnityEngine.UIElements;

public class Driving : Agent
{
    public PrometeoCarController carController;

    public GameObject Finishline;
    public Vector3 startPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        carController = GetComponent<PrometeoCarController>();
        Finishline = GameObject.Find("Finishline");
        startPosition = transform.position;

    }

    public override void OnEpisodeBegin()
    {
        Reset();
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        var action = actions.DiscreteActions;

        if (action[0] == 1)
            carController.GoForward();
            AddReward(0.001f);
        if (action[0] == 2)
            carController.GoReverse();
        if (action[0] == 3)
            carController.ThrottleOff();
        if (action[1] == 1)
            carController.TurnLeft();
        if (action[1] == 2)
            carController.TurnRight();
        if (action[2] == 1)
            carController.Brakes();

    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        /** float CurrentDistance = Vector3.Distance(transform.localPosition, trash.transform.localPosition);

        float Delta = PreviousDistance - CurrentDistance;

        if(PreviousDistance != 0)
            AddReward(Delta * 0.01f);

        PreviousDistance = CurrentDistance;

        AddReward(-0.001f); */

        base.Heuristic(actionsOut);


        var action = actionsOut.DiscreteActions;


    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "FinishLine")
        {
            Debug.Log("I mål!");
            AddReward(1.0f);
            Reset();
        }

        if (collision.gameObject.tag == "Cone")
        {
            Debug.Log("Körde in i en kon :()");
            AddReward(-1.0f);
            Reset();

        }
    }

    void Reset()
    {
        transform.position = startPosition;
        transform.rotation = Quaternion.identity;

        var rb = GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        carController.carSpeed = 0f;
        carController.isDrifting = false;
        carController.isTractionLocked = false;
    }
}
