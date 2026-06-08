using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.XR.Hands;

public class HandRecorder : MonoBehaviour
{
    public float sampleRate = 20f;
    bool IsRecording = false;
    XRHandSubsystem handSubsystem;
    float timer = 0f;
    string currentRecordingName;
    List<string> rows = new List<string>();

    float stopAfter;
    float recordingTimer = 0f; 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var subsystems = new List<XRHandSubsystem>();
        SubsystemManager.GetSubsystems(subsystems);

        if (subsystems.Count > 0)
            handSubsystem = subsystems[0];
        else
            Debug.LogError("No XRHandSubsystem found.");
    }

    // Update is called once per frame
    void Update() 
    {
        if (!IsRecording) return;
        if (handSubsystem == null) return;
        timer += Time.deltaTime;
        recordingTimer += Time.deltaTime;
        if (timer < (1f/sampleRate)) return;
        RecordHand(handSubsystem.rightHand, "Right");
        timer = 0;
        if (recordingTimer > stopAfter)
            StopRecording();
    }

    void RecordHand(XRHand hand, string handName)
    {
        if (!hand.isTracked) return;
        XRHandJoint palm = hand.GetJoint(XRHandJointID.Palm);
        XRHandJoint wrist = hand.GetJoint(XRHandJointID.Wrist);
        XRHandJoint thumbTip = hand.GetJoint(XRHandJointID.ThumbTip);
        XRHandJoint indexTip = hand.GetJoint(XRHandJointID.IndexTip);

        if (!palm.TryGetPose(out Pose palmPose)) return;
        if (!wrist.TryGetPose(out Pose wristPose)) return;
        if (!thumbTip.TryGetPose(out Pose thumbPose)) return;
        if (!indexTip.TryGetPose(out Pose indexPose)) return;

        string row =
            $"{Time.time},{handName}," +
            $"{palmPose.position.x},{palmPose.position.y},{palmPose.position.z}," +
            $"{palmPose.rotation.x},{palmPose.rotation.y},{palmPose.rotation.z},{palmPose.rotation.w}," +
            $"{wristPose.position.x},{wristPose.position.y},{wristPose.position.z}," +
            $"{thumbPose.position.x},{thumbPose.position.y},{thumbPose.position.z}," +
            $"{indexPose.position.x},{indexPose.position.y},{indexPose.position.z},";
        rows.Add(row);

    }

    public void StartRecording(string recordingName, float duration = 2f)
    {
        if (IsRecording) return;
        stopAfter = duration;
        currentRecordingName = recordingName;
        rows.Clear();
        timer = 0f;
        recordingTimer = 0f;
        IsRecording = true;
        Debug.Log("Started recording: " + recordingName);
    }

    public void StopRecording()
    {
        if (!IsRecording) return;
        IsRecording = false;
        SaveRecording();

    }

    private void SaveRecording()
    {

        string header =
            "time,hand,"
            + "palmX,palmY,palmZ,"
            + "palmRotX,palmRotY,palmRotZ,palmRotW,"
            + "wristX,wristY,wristZ,"
            + "thumbX,thumbY,thumbZ,"
            + "indexX,indexY,indexZ";
        rows.Insert(0, header);
        string fileName = currentRecordingName + "_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
        string filePath = Path.Combine(Application.persistentDataPath, fileName);
        File.WriteAllLines(filePath, rows);
        Debug.Log("Saved recording to: " + filePath);
    }
}
