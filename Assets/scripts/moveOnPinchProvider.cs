using UnityEngine;
using UnityEngine.XR.Hands;

public class MoveOnPinchProvider : MonoBehaviour
{
    public Transform XROrigin;  
     
    float moveSpeed = 1f;
    XRHandSubsystem handSubsystem;

    void Start()
    {
        var subsystems = new System.Collections.Generic.List<XRHandSubsystem>();
        SubsystemManager.GetSubsystems(subsystems);

        if (subsystems.Count > 0)
            handSubsystem = subsystems[0];
    }

    void Update()
    {
        moveOnPinch();
    }

    void moveOnPinch()
    {
        if (handSubsystem == null) return;

        XRHand leftHand = handSubsystem.leftHand;
        if (!leftHand.isTracked) return;

        XRHandJoint thumbTip = leftHand.GetJoint(XRHandJointID.ThumbTip);
        XRHandJoint indexTip = leftHand.GetJoint(XRHandJointID.IndexTip);

        if (!thumbTip.TryGetPose(out Pose thumbPose)) return;
        if (!indexTip.TryGetPose(out Pose indexPose)) return;
        float distance = Vector3.Distance(thumbPose.position, indexPose.position);
        bool isPinching = distance < 0.025f;

        if (isPinching)
        {
            XRHandJoint palm = leftHand.GetJoint(XRHandJointID.Palm);
            if (!palm.TryGetPose(out Pose palmPose)) return;
            Vector3 direction = palmPose.forward;
            direction.y = 0;
            direction.Normalize();
            XROrigin.position += direction * moveSpeed * Time.deltaTime;
        }
    }
}