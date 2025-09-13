using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tween
{
    public Transform Target { get; private set; }
    public Vector3 StartPos { get; private set; }
    public Vector3 EndPos { get; private set; }
    public float StartTime { get; private set; }
    public float Duration { get; private set; }

    public Tween(Transform target, Vector3 startPos, Vector3 endPos, float startTime, float duration)
    {
        Target = target;
        StartPos = startPos;
        EndPos = endPos;
        StartTime = startTime;
        Duration = duration;
    }

    public bool Equals(Tween other)
    {
        if (other == null) return false;

        return Target == other.Target &&
               StartPos == other.StartPos &&
               EndPos == other.EndPos &&
               Mathf.Approximately(StartTime, other.StartTime) &&
               Mathf.Approximately(Duration, other.Duration);
    }

}
