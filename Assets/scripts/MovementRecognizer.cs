using NUnit.Framework;
using PDollarGestureRecognizer;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.XR.Hands;

public class MovementRecognizer : MonoBehaviour
{


    List<Gesture> gestureList = new List<Gesture>();
    public bool isCreationMode = false;
    public string gestureName = "New Gesture";
    public XRHandSubsystem handSubsystem;
    public bool isMoving = false;
    List<Point> positionList = new List<Point>();
    const float minDistance = 0.005f;
    Vector3 lastPos;
    bool hasLastPos = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //loadGesteures();
        StartCoroutine(LoadGestures_2());

        var subsystems = new List<XRHandSubsystem>();
        SubsystemManager.GetSubsystems(subsystems);

        if (subsystems.Count > 0) { 
             handSubsystem = subsystems[0];
        }
        else
            Debug.LogError("No XRHandSubsystem found.");
    }

    IEnumerator LoadGestures_2()
    {
        // You need to know the filenames in advance, or maintain a manifest
        string[] gestureNames = { "circle", "wave", "punch" };

        foreach (string name in gestureNames)
        {
            string path = Path.Combine(Application.streamingAssetsPath, "Gestures", name + ".xml");

            using (var req = UnityEngine.Networking.UnityWebRequest.Get(path))
            {
                yield return req.SendWebRequest();

                if (req.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
                {
                    Gesture gesture = GestureIO.ReadGestureFromXML(req.downloadHandler.text);
                    gestureList.Add(gesture);
                }
                else
                {
                    Debug.LogError($"Failed to load gesture: {name} — {req.error}");
                }
            }
        }

        Debug.Log("Loaded " + gestureList.Count + " gestures");
    }

    void loadGesteures()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "Gestures");
        string[] gestureFiles = Directory.GetFiles(path, "*.xml");
        for (int i = 0; i < gestureFiles.Length; i++)
        {
            Gesture gesture = GestureIO.ReadGestureFromXML(File.ReadAllText(gestureFiles[i]));
            gestureList.Add(gesture);
        }
        Debug.Log("Loaded " + gestureList.Count + " gestures");
    }

    // Update is called once per frame
    void Update()
    {
        // TODO choose when to start and end movement  // add a yield instruction to make it more efficient
        if (isMoving)
            updateMovement();

    }


    public void StartMovment(float whenToStop, System.Action<Result?> onFinished)
    {
        if (isMoving)
        {
            Debug.LogWarning("Already moving, cannot start movement");
            onFinished.Invoke(null);
            return;
        }
        positionList.Clear();
        isMoving = true;

        
        StartCoroutine(stopMovementAfterDelay(whenToStop, onFinished));
    }
    IEnumerator stopMovementAfterDelay(float whenToStop, System.Action<Result?> onFinished)
    {
        yield return new WaitForSeconds(whenToStop);
        Result result = EndMovement();
        Debug.Log("stopMovementAfterDelay Recognized Gesture: " + result.GestureClass);
        onFinished.Invoke(result);
    }


    void updateMovement()
    {
        XRHand hand = handSubsystem.rightHand;
        if (!hand.isTracked) return;

        XRHandJoint index = hand.GetJoint(XRHandJointID.IndexTip);
        XRHandJoint palm = hand.GetJoint(XRHandJointID.Palm);

        if (!palm.TryGetPose(out Pose palmPose)) return;

        Vector3 pos = Camera.main.transform.InverseTransformDirection(palmPose.position);

        if (hasLastPos && Vector3.Distance(pos, lastPos) < minDistance)
            return;

        lastPos = pos;
        hasLastPos = true;

        positionList.Add(new Point(pos.x * 100f, pos.y * 100f, 0));
    }

    public Result EndMovement()
    {
        isMoving = false;
        if(positionList.Count <= 3)
        {
            Debug.LogWarning("No movement recorded, cannot recognize gesture");
            return new Result() { GestureClass = "No Gesture", Score = 0f };
        }

        Gesture gesture = new Gesture(positionList.ToArray());
        if (isCreationMode)
        {
            gesture.Name = gestureName;
            gestureList.Add(gesture);
            string filename = Application.persistentDataPath + "/" + gestureName + ".xml";
            GestureIO.WriteGesture(positionList.ToArray(), gestureName, filename);
        }
        Result result = PointCloudRecognizer.Classify(gesture, gestureList.ToArray());
        return result;
    }
}
