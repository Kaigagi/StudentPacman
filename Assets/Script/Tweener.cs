using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Tweener : MonoBehaviour
{
    [SerializeField] private GameObject pacMan;
    [SerializeField] private Pacman pacScript;
    [SerializeField] private Tilemap level;
    [SerializeField] private Grid grid; 
    [SerializeField] private float duration = 2f;
    // private Tween activeTween;
    private List<Tween> activeTweens = new List<Tween>();

    public int currentPosIndex = 0;
    // Start is called before the first frame update
    void Start()
    {
        Vector3 pacStartPos = pacScript.startPosition;
        Vector3Int startCell = grid.WorldToCell(pacStartPos);
        Vector3Int pos2Cell = startCell + Vector3Int.up * 4;
        Vector3Int pos3Cell = pos2Cell  + Vector3Int.left * 5;
        Vector3Int pos4Cell = pos3Cell  + Vector3Int.down * 4;
        
        Vector3 startWorld = grid.GetCellCenterWorld(startCell);
        Vector3 pos2World  = grid.GetCellCenterWorld(pos2Cell);
        Vector3 pos3World  = grid.GetCellCenterWorld(pos3Cell);
        Vector3 pos4World  = grid.GetCellCenterWorld(pos4Cell);
        
        AddTween(pacMan.transform, startWorld, pos2World, duration);
        AddTween(pacMan.transform, pos2World, pos3World, duration);
        AddTween(pacMan.transform, pos3World, pos4World, duration);
        AddTween(pacMan.transform, pos4World, startWorld, duration);
    }

    // Update is called once per frame
    void Update()
    {
        if (activeTweens[currentPosIndex] == null)
        {
            return;
        }
        if (Vector3.Distance(activeTweens[currentPosIndex].Target.position, activeTweens[currentPosIndex].EndPos) > 0.1f)
        {
            activeTweens[currentPosIndex].Target.position = Vector3.Lerp(activeTweens[currentPosIndex].StartPos,
                activeTweens[currentPosIndex].EndPos, EaseInCubic(activeTweens[currentPosIndex].StartTime,
                    activeTweens[currentPosIndex].Duration));
        }
        else
        {
            activeTweens[currentPosIndex].Target.position = activeTweens[currentPosIndex].EndPos;
            currentPosIndex = (currentPosIndex + 1) % 4;
            activeTweens[currentPosIndex].StartTime = Time.time;
            pacScript.RunAnimation(currentPosIndex);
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
        activeTweens.Add(new Tween(targetObject, startPos, endPos, Time.time, duration));
        return true;
    }
    
    public bool AddTween(Transform targetObject,
        Vector3 startPos, Vector3 endPos, float startTime, float duration)
    {
        activeTweens.Add(new Tween(targetObject, startPos, endPos, Time.time, duration));
        return true;
    }
}
