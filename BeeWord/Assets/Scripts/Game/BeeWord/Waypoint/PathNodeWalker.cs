
using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;


using System.Linq;



public class PathNodeWalker : MonoBehaviour
{
    // /// <summary>
    // /// Path component to use for movement.
    // /// <summary>
    // public PathManager pathContainer;
    private List<PathNode> pathContainer = new List<PathNode>();

    /// <summary>
    /// Whether this object should start its movement at game launch.
    /// <summary>
    public bool onStart = false;

    /// <summary>
    /// Whether this object should walk to the first waypoint or spawn there.
    /// <summary>
    public bool moveToPath = false;

    /// <summary>
    /// reverse the movement direction on the path, typically used for "pingPong" behavior.
    /// <summary>
    public bool reverse = false;

    /// <summary>
    /// Waypoint index where this object should start its path.
    /// <summary>
    public int startPoint = 0;

    /// <summary>
    /// Current waypoint indicator on the path.
    /// <summary>
    [HideInInspector]
    public int currentPoint = 0;

    /// <summary>
    /// Option for closing the path on the "loop" looptype.
    /// <summary>
    public bool closeLoop = false;

    /// <summary>
    /// Whether local positioning should be used when tweening this object.
    /// <summary>
    public bool local = false;

    /// <summary>
    /// Value to look ahead on the path when orientToPath is enabled (0-1).
    /// <summary>
    public float lookAhead = 0;

    /// <summary>
    /// Additional units to add on the y-axis.
    /// <summary>
    public float sizeToAdd = 0;

    /// <summary>
    /// Selection for speed-based movement or time in seconds per segment.
    /// <summary>
    public TimeValue timeValue = TimeValue.speed;
    public enum TimeValue
    {
        time,
        speed
    }

    /// <summary>
    /// Speed or time value depending on the selected TimeValue type.
    /// <summary>
    public float speed = 5;

    /// <summary>
    /// Custom curve when AnimationCurve has been selected as easeType.
    /// <summary>
    public AnimationCurve animEaseType;

    /// <summary>
    /// Supported movement looptypes when moving on the path.
    /// <summary>
    public LoopType loopType = LoopType.none;
    public enum LoopType
    {
        none,
        loop,
        pingPong,
        random,
        yoyo,
        randomAstar,
    }

    /// <summary>
    /// Waypoint array references of the requested path.
    /// <summary>
    [HideInInspector]
    public Vector3[] waypoints;

    /// <summary>
    /// List of Unity Events invoked when reaching waypoints.
    /// <summary>
    [HideInInspector]
    public List<UnityEvent> events = new List<UnityEvent>();

    /// <summary>
    /// Animation path type, linear or curved.
    /// <summary>
    public DG.Tweening.PathType pathType = DG.Tweening.PathType.CatmullRom;

    /// <summary>
    /// Whether this object should orient itself to a different Unity axis.
    /// <summary>
    public DG.Tweening.PathMode pathMode = DG.Tweening.PathMode.Full3D;

    /// <summary>
    /// Animation easetype on TimeValue type time.
    /// <summary>
    public DG.Tweening.Ease easeType = DG.Tweening.Ease.Linear;

    /// <summary>
    /// Option for locking a position axis.
    /// <summary>
    public DG.Tweening.AxisConstraint lockPosition = DG.Tweening.AxisConstraint.None;

    /// <summary>
    /// Option for locking a rotation axis with orientToPath enabled.
    /// <summary>
    public DG.Tweening.AxisConstraint lockRotation = DG.Tweening.AxisConstraint.None;

    /// <summary>
    /// Whether to lerp this target from one waypoint rotation to the next,
    /// effectively overwriting the pathMode setting for all or one axis only.
    /// </summary>
	public RotationType waypointRotation = RotationType.none;
    public enum RotationType
    {
        none,
        all
		/*
        x,
        y,
        z
        */
    }

    /// <summary>
    /// The target transform to rotate using waypoint rotation, if selected.
    /// This should be a child object with (0,0,0) rotation that gets overridden.
    /// </summary>
    public Transform rotationTarget;

    //---DOTween animation helper variables---
    [HideInInspector]
    public Tweener tween;
    //array of modified waypoint positions for the tween
    private Vector3[] wpPos;
    protected Vector3[] waitWpPos; //二次移动使用
    //original speed when changing the tween's speed
    protected float originSpeed;
    //original rotation when rotating to first waypoint on moveToPath
    private Quaternion originRot;
    //looptype random generator
    private System.Random rand = new System.Random();
    //looptype random waypoint index array
    private int[] rndArray;
    [HideInInspector]
    public int curPathGroupId = 1;


    // protected void OnEnable()
    // {
    //     // Hook into the events we need
    //     LeanTouch.OnFingerDown  += HandleFingerDown;
    //     LeanTouch.OnFingerSet   += HandleFingerSet;
    //     LeanTouch.OnFingerUp    += HandleFingerUp;

    // }

    // protected void OnDisable()
    // {
    //     // Unhook the events
    //     LeanTouch.OnFingerDown  -= HandleFingerDown;
    //     LeanTouch.OnFingerSet   -= HandleFingerSet;
    //     LeanTouch.OnFingerUp    -= HandleFingerUp;
    // }

    // public void HandleFingerDown(LeanFinger finger)
    // {
    //     Debug.Log("Finger 1111" + finger.Index + " began touching the screen");
    // }

    // public void HandleFingerSet(LeanFinger finger)
    // {
    //     Debug.Log("Finger 1111" + finger.Index + " is still touching the screen");
    // }

    // public void HandleFingerUp(LeanFinger finger)
    // {
    //     Vector3 vec = finger.GetWorldPosition(0);
    //     vec.y = 0;
    //     Debug.Log("Finger " + finger.Index + " finished touching the screen : " + vec.x + "/" + vec.y + "/" + vec.z);
    //     List<PathNode> path = PathNodeManager.instance.FindPath(1, transform.position,vec);
    //     StartMove(path, vec);
    // }


    public void SetPathGroupId(int groupId)
    {
        curPathGroupId = groupId;
    }

    public virtual Vector3[] GetPathPoints(bool _local, float offSetX, float offSetY)
    {
        Vector3[] vec = new Vector3[pathContainer.Count];
        for(int i = 0 ; i<pathContainer.Count ; i++)
        {
            float scale = pathContainer[i].transform.localScale.x / 2 - 0.1f;
            scale = scale < 0.2f ? 0.2f : scale;
            vec[i] = _local ? transform.parent.InverseTransformPoint(pathContainer[i].mPosition) : pathContainer[i].mPosition;
            vec[i].x += offSetX * scale;
            vec[i].y += offSetY * scale;
        }

        return vec;
    }

    // public virtual Quaternion GetPointsRotation(int _index)
    // {
    //     return pathContainer[_index].mRotation;
    // }

    // public virtual Vector3 GetPointsPosition(int _index)
    // {
    //     return pathContainer[_index].mPosition;
    // }

    public virtual int GetPointsCount()
    {
        return pathContainer.Count;
    }

    public virtual bool IsPointsNull()
    {
        if(pathContainer == null || pathContainer.Count == 0) return true;
        return false;
    }


    //check for automatic initialization
    void Start()
    {
        if (onStart && waypoints != null && waypoints.Length > 0)
            StartMove(Vector3.zero);
    }

    /// <summary>
    /// Starts movement. Can be called from other scripts to allow start delay.
    /// <summary>
    public void StartMove(Vector3 endPoint)
    {
        //don't continue without path container
        if (IsPointsNull())
        {
            Debug.LogWarning(gameObject.name + " has no path! Please set Path Container.");
            return;
        }

        //get array with waypoint positions
        double angle = UnityEngine.Random.Range(0, (float)Math.PI * 2f);
        double offSetX = Math.Cos (angle);
        double offSetY = Math.Sin(angle);
        waypoints = GetPathPoints(local, (float)offSetX, (float)offSetY);
        //cache original speed for future speed changes
        originSpeed = speed;
        //cache original rotation if waypoint rotation is enabled
        originRot = transform.rotation;

        //initialize waypoint positions
        startPoint = Mathf.Clamp(startPoint, 0, waypoints.Length - 1);
        int index = startPoint;
        if (reverse)
        {
            Array.Reverse(waypoints);
            index = waypoints.Length - 1 - index;
        }
        Initialize(local ? transform.parent.InverseTransformPoint(endPoint) : endPoint);

        Stop();
        CreateTween();
    }

    /// <summary>
    /// Changes the current path of this object and starts movement.
    /// <summary>
    public void StartMove(List<PathNode> newPath, Vector3 endPoint)
    {
        //disable any running movement methods
        Stop();
        //set new path container
        startPoint = 0;
        pathContainer = newPath;
        //restart movement
        StartMove(endPoint);
    }

    public void StartMove(Vector3[] vector3s, PathType pathType)
    {
        startPoint = 0;
        originSpeed = speed;
        //cache original rotation if waypoint rotation is enabled
        originRot = transform.rotation;
        Initialize(vector3s);
        Stop();
        CreateTween(pathType);
    }

    public void SetWaitMove(Vector3[] vector3s)
    {
        if (waitWpPos == null)
            waitWpPos = vector3s;
        else
           waitWpPos = waitWpPos.Concat(vector3s).ToArray();
    }


    //initialize or update modified waypoint positions
    //fills array with original positions and adds custom height
    //check for message count and reinitialize if necessary
    private void Initialize(Vector3 endPoint, int startAt = 0)
    {
        int endAdd = 0;
        int startAdd = 0;
        Vector3 origin = local ? transform.localPosition : transform.position;
        float bDis = Vector3.Distance(origin, waypoints[0+startAt]);
        if (bDis > 0.5)
            startAdd++;
        if (!moveToPath)
            startAt = 0;
        bDis = Vector3.Distance(endPoint, waypoints[waypoints.Length-1]);
        if (bDis > 0.8 || waypoints.Length == 1)
            endAdd++;
        wpPos = new Vector3[waypoints.Length - startAt + startAdd + endAdd];
        for (int i = 0; i < waypoints.Length; i++)
            wpPos[i+startAdd] = waypoints[i + startAt] + new Vector3(0, sizeToAdd, 0);
        wpPos[0] = origin;
        wpPos[wpPos.Length - 1]  = endPoint;
        //todo 做随机偏移

        //message count is smaller than waypoint count,
        //add empty message per waypoint
        for (int i = events.Count; i <= GetPointsCount() - 1; i++)
            events.Add(new UnityEvent());
    }

    public void Initialize(Vector3[] pos)
    {
        wpPos = pos;
    }


    //creates a new tween with given arguments that moves along the path
    private void CreateTween(DG.Tweening.PathType newPathType = PathType.CatmullRom)
    {
        //prepare DOTween's parameters, you can look them up here
        //http://dotween.demigiant.com/documentation.php
        if (newPathType == PathType.CatmullRom)
            newPathType = pathType;
        TweenParams parms = new TweenParams();
        //differ between speed or time based tweening
        if (timeValue == TimeValue.speed)
            parms.SetSpeedBased();
        if (loopType == LoopType.yoyo)
            parms.SetLoops(-1, DG.Tweening.LoopType.Yoyo);

        //apply ease type or animation curve
        if (easeType == DG.Tweening.Ease.Unset)
            parms.SetEase(animEaseType);
        else
            parms.SetEase(easeType);

        if (moveToPath)
        {
            // parms.OnWaypointChange(OnWaypointReached);
            parms.OnComplete(ReachedEnd);
        }
        else
        {
            //on looptype random initialize random order of waypoints
            if (loopType == LoopType.random)
                RandomizeWaypoints();
            else if (loopType == LoopType.yoyo)
                parms.OnStepComplete(ReachedEnd);

            Vector3 startPos = wpPos[0];
            // if (local) startPos = pathContainer.transform.TransformPoint(startPos);
            if (local) transform.localPosition = startPos;
            else transform.position = startPos;

            // parms.OnWaypointChange(OnWaypointChange);
            parms.OnComplete(ReachedEnd);
        }

        if (pathMode == DG.Tweening.PathMode.Ignore &&
			waypointRotation != RotationType.none)
        {
            if (rotationTarget == null)
                rotationTarget = transform;
            // parms.OnUpdate(OnWaypointRotation);
        }

        if (local)
        {
            tween = transform.DOLocalPath(wpPos, originSpeed, newPathType, pathMode)
                .SetAs(parms);
            // .SetOptions(closeLoop, lockPosition, lockRotation)
            // .SetLookAt(lookAhead);
        }
        else
        {
            tween = transform.DOPath(wpPos, originSpeed, newPathType, pathMode)
                .SetAs(parms);
            // .SetOptions(closeLoop, lockPosition, lockRotation)
            // .SetLookAt(lookAhead);
        }

        if (!moveToPath && startPoint > 0)
        {
            GoToWaypoint(startPoint);
            startPoint = 0;
        }

        //continue new tween with adjusted speed if it was changed before
        if (originSpeed != speed)
            ChangeSpeed(speed);
    }


    //called when moveToPath completes
    private void OnWaypointReached(int index)
    {
        // if (index <= 0) return;
        //
        // Stop();
        // moveToPath = false;
        // Initialize(Vector3.zero);
        // CreateTween();
    }


    //called at every waypoint to invoke events
    private void OnWaypointChange(int index)
    {
        // index = pathContainer.GetWaypointIndex(index);
        // if (index == -1) return;
        // if (loopType != LoopType.yoyo && reverse)
        //     index = waypoints.Length - 1 - index;
        // if (loopType == LoopType.random)
        //     index = rndArray[index];
        //
        // currentPoint = index;
        //
        // if (events == null || events.Count - 1 < index || events[index] == null
        //     || loopType == LoopType.random && index == rndArray[rndArray.Length - 1])
        //     return;
        //
        // events[index].Invoke();
    }


    //EXPERIMENTAL
    //called on every tween update for lerping rotation between waypoints
    private void OnWaypointRotation()
    {
        // int lookPoint = currentPoint;
        // lookPoint = Mathf.Clamp(currentPoint, 0, GetPointsCount());
        //
        // if (!tween.IsInitialized() || tween.IsComplete())
        // {
        //     ApplyWaypointRotation(GetPointsRotation(lookPoint));
        //     return;
        // }
        //
        // TweenerCore<Vector3, Path, PathOptions> tweenPath = tween as TweenerCore<Vector3, Path, PathOptions>;
        // float currentDist = tweenPath.PathLength() * tweenPath.ElapsedPercentage();
        // float pathLength = 0f;
        // float currentPerc = 0f;
        // int targetPoint = currentPoint;
        //
        // if (moveToPath)
        // {
        //     pathLength = tweenPath.changeValue.wpLengths[1];
        //     currentPerc = currentDist / pathLength;
        //     ApplyWaypointRotation(Quaternion.Lerp(originRot, GetPointsRotation(currentPoint), currentPerc));
        //     return;
        // }

        // if (pathContainer is BezierPathManager)
        // {
        //     BezierPathManager bPath = pathContainer as BezierPathManager;
        //     int curPoint = currentPoint;

        //     if (reverse)
        //     {
        //         targetPoint = bPath.GetWaypointCount() - 2 - (waypoints.Length - currentPoint - 1);
        //         curPoint = (bPath.bPoints.Count - 2) - targetPoint;
        //     }

        //     int prevPoints = (int)(curPoint * bPath.pathDetail * 10);

        //     if (bPath.customDetail)
        //     {
        //         prevPoints = 0;
        //         for (int i = 0; i < targetPoint; i++)
        //             prevPoints += (int)(bPath.segmentDetail[i] * 10);
        //     }

        //     if (reverse)
        //     {
        //         for (int i = 0; i <= curPoint * 10; i++)
        //             currentDist -= tweenPath.changeValue.wpLengths[i];
        //     }
        //     else
        //     {
        //         for (int i = 0; i <= prevPoints; i++)
        //             currentDist -= tweenPath.changeValue.wpLengths[i];
        //     }

        //     if (bPath.customDetail)
        //     {
        //         for (int i = prevPoints + 1; i <= prevPoints + bPath.segmentDetail[currentPoint] * 10; i++)
        //             pathLength += tweenPath.changeValue.wpLengths[i];
        //     }
        //     else
        //     {
        //         for (int i = prevPoints + 1; i <= prevPoints + 10; i++)
        //             pathLength += tweenPath.changeValue.wpLengths[i];
        //     }
        // }
        // else
        // {
        //     if(reverse) targetPoint = waypoints.Length - currentPoint - 1;
        //
        //     for (int i = 0; i <= targetPoint; i++)
        //         currentDist -= tweenPath.changeValue.wpLengths[i];
			     //
        //     pathLength = tweenPath.changeValue.wpLengths[targetPoint + 1];
        // }
        //
        // currentPerc = currentDist / pathLength;
        // // if (pathContainer is BezierPathManager)
        // // {
        // //     lookPoint = targetPoint;
        // //     if (reverse) lookPoint++;
        // // }
        //
        // currentPerc = Mathf.Clamp01(currentPerc);
        // ApplyWaypointRotation(Quaternion.Lerp(GetPointsRotation(lookPoint), GetPointsRotation(reverse ? lookPoint - 1 : lookPoint + 1), currentPerc));
    }


    //EXPERIMENTAL
    //filters the rotation passed in depending on the RotationType we selected
    private void ApplyWaypointRotation(Quaternion rotation)
    {
		rotationTarget.rotation = rotation;

		//limit rotation to specific axis
		//IN DEVELOPMENT
		/*
        switch (waypointRotation)
        {
			case RotationType.all:
				rotationTarget.rotation = rotation;
                break;
			case RotationType.x:
				rotationTarget.localEulerAngles = rotation.eulerAngles.x * transform.right * -1;
                break;
            case RotationType.y:
                rotationTarget.localEulerAngles = rotation.eulerAngles.y * transform.up;
                break;
            case RotationType.z:
                rotationTarget.localEulerAngles = rotation.eulerAngles.z * transform.forward * -1;
                break;
        }
        */
    }


    protected virtual void ReachedEnd()
    {
        //each looptype has specific properties
        switch (loopType)
        {
            //none means the tween ends here
            case LoopType.none:
                return;

            //in a loop we start from the beginning
            case LoopType.loop:
                currentPoint = 0;
                CreateTween();
                break;

            //reversing waypoints then moving again
            case LoopType.pingPong:
                reverse = !reverse;
                Array.Reverse(waypoints);
                Initialize(Vector3.zero);

                CreateTween();
                break;

            //indicate backwards direction
            case LoopType.yoyo:
                reverse = !reverse;
                break;

            //randomize waypoints to new order
            case LoopType.random:
                RandomizeWaypoints();
                CreateTween();
                break;
            case LoopType.randomAstar:
                RandomAstar(curPathGroupId);
                break;
        }
    }

    public virtual void RandomAstar(int groupId)
    {
        Vector3 curPoint = transform.localPosition;

        List<PathNode> allPoints = PathNodeManager.Instance.GetPathByGroupID(groupId);
        if (allPoints == null || allPoints.Count == 0) return;
        int maxCount = allPoints.Count;
        int beginIndex = UnityEngine.Random.Range(0, maxCount);
        Vector3 vec = allPoints[beginIndex].mPosition;
        float dis = Vector3.Distance(curPoint, vec);
        for (int i = 0; i < 3; i++)
        {
            int newIndex = beginIndex + i * 3;
            newIndex = newIndex >= maxCount ? newIndex % maxCount : newIndex;
            Vector3 newVec = allPoints[newIndex].mPosition;
            var distance = Vector3.Distance(curPoint, newVec);
            if (distance > dis)
            {
                vec = newVec;
                dis = distance;
            }
        }
        List<PathNode> path = PathNodeManager.Instance.FindPath(groupId, transform.position,vec);
        StartMove(path, vec);
    }

    public virtual void FindPath(int groupId, Vector3 vec)
    {
        List<PathNode> allPoints = PathNodeManager.Instance.GetPathByGroupID(groupId);
        List<PathNode> path = PathNodeManager.Instance.FindPath(groupId, transform.position,vec);
        StartMove(path, vec);
    }


    private void RandomizeWaypoints()
    {
        Initialize(Vector3.zero);
        //create array with ongoing index numbers to keep them in mind,
        //this gets shuffled with all waypoint positions at the next step
        rndArray = new int[wpPos.Length];
        for (int i = 0; i < rndArray.Length; i++)
        {
            rndArray[i] = i;
        }

        //get total array length
        int n = wpPos.Length;
        //shuffle wpPos and rndArray
        while (n > 1)
        {
            int k = rand.Next(n--);
            Vector3 temp = wpPos[n];
            wpPos[n] = wpPos[k];
            wpPos[k] = temp;

            int tmpI = rndArray[n];
            rndArray[n] = rndArray[k];
            rndArray[k] = tmpI;
        }

        //since all waypoints are shuffled the first waypoint does not
        //correspond with the actual current position, so we have to
        //swap the first waypoint with the actual waypoint.
        //start by caching the first waypoint position and number
        Vector3 first = wpPos[0];
        int rndFirst = rndArray[0];
        //loop through wpPos array and find corresponding waypoint
        for (int i = 0; i < wpPos.Length; i++)
        {
            //currentPoint is equal to this waypoint number
            if (rndArray[i] == currentPoint)
            {
                //swap rnd index number and waypoint positions
                rndArray[i] = rndFirst;
                wpPos[0] = wpPos[i];
                wpPos[i] = first;
            }
        }
        //set current rnd index number to the actual current point
        rndArray[0] = currentPoint;
    }


    /// <summary>
    /// Teleports to the defined waypoint index on the path.
    /// </summary>
    public void GoToWaypoint(int index)
    {
        if (tween == null)
            return;

        if (reverse) index = waypoints.Length - 1 - index;

        tween.ForceInit();
        tween.GotoWaypoint(index, true);
    }


    /// <summary>
    /// Pauses the current movement routine for a defined amount of time.
    /// <summary>
    public void Pause(float seconds = 0f)
    {
        StopCoroutine(Wait());
        if (tween != null)
            tween.Pause();

        if (seconds > 0)
            StartCoroutine(Wait(seconds));
    }


    //waiting routine
    private IEnumerator Wait(float secs = 0f)
    {
        yield return new WaitForSeconds(secs);
        Resume();
    }


    /// <summary>
    /// Resumes the currently paused movement routine.
    /// <summary>
    public void Resume()
    {
		StopCoroutine(Wait());
        if (tween != null)
            tween.Play();
    }


    /// <summary>
    /// Reverses movement at any time.
    /// <summary>
    public void Reverse()
    {
        //inverse direction toggle
        reverse = !reverse;
        //calculate opposite remaining path time i.e. if we're at 80% progress in one direction,
        //this then returns 20% time value when starting from the opposite direction and so on
        float timeRemaining = 0f;
        if(tween != null)
            timeRemaining = 1 - tween.ElapsedPercentage(false);

        //invert starting point from current waypoint
        startPoint = waypoints.Length - 1 - currentPoint;
        StartMove(Vector3.zero);
        tween.ForceInit();
        //set moving object to the reversed time progress
        tween.fullPosition = tween.Duration(false) * timeRemaining;
    }


    /// <summary>
    /// Disables any running movement routines.
    /// <summary>
    protected virtual void OnDisable() => Stop();

    public void Stop()
    {
        StopAllCoroutines();
        if (tween != null)
            tween.Kill();
        tween = null;
    }


    /// <summary>
    /// Stops movement and resets to the first waypoint.
    /// <summary>
    // public void ResetToStart()
    // {
    //     Stop();
    //     currentPoint = 0;
    //     if (!IsPointsNull())
    //     {
    //         transform.position =GetPointsPosition(currentPoint) + new Vector3(0, sizeToAdd, 0);
    //     }
    // }


    /// <summary>
    /// Change running tween speed by manipulating its timeScale.
    /// <summary>
    public void ChangeSpeed(float value)
    {
        //calulate new timeScale value based on original speed
        float newValue;
        if (timeValue == TimeValue.speed)
            newValue = value / originSpeed;
        else
            newValue = originSpeed / value;

        //set speed, change timeScale percentually
        speed = value;
        if (tween != null)
            tween.timeScale = newValue;
    }
}
