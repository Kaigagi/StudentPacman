using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tweener : MonoBehaviour
{
    // private Tween activeTween;
    private List<Tween> activeTweens = new List<Tween>();
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        for (int i = activeTweens.Count - 1; i >= 0; i--)
        {
            if (activeTweens[i] == null)
            {
                return;
            }
            if (Vector3.Distance(activeTweens[i].Target.position, activeTweens[i].EndPos) > 0.1f)
            {
                activeTweens[i].Target.position = Vector3.Lerp(activeTweens[i].StartPos, activeTweens[i].EndPos, EaseInCubic(activeTweens[i].StartTime, activeTweens[i].Duration));
            }
            else
            {
                activeTweens[i].Target.position = activeTweens[i].EndPos;
                activeTweens.Remove(activeTweens[i]);
            }
        }
    }

    public bool TweenExist(Transform target)
    {
        foreach (var tween in activeTweens)
        {
            if (tween.Target == target)
            {
                return true;
            }
        }

        return false;
    }

    private float EaseInCubic(float start, float duration)
    {
        float x = (Time.time - start) / duration;
        return x * x * x;
    }
    
    public bool AddTween(Transform targetObject,
        Vector3 startPos, Vector3 endPos, float duration)
    {
        if (!TweenExist(targetObject))
        {
            activeTweens.Add(new Tween(targetObject, startPos, endPos, Time.time, duration));
            return true;
        }

        return false;
    }
}
