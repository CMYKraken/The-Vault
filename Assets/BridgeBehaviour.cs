using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class BridgeBehaviour : MonoBehaviour
{
    [Header("Bridge dimensions")]
    public float spacing = 1; 
    //public uint width = 2;
    public List<uint> widthPattern; 
    public uint length = 10;

    [Header("Object references")]
    public Transform blocksParent;
    //private BridgePlatform[,] _bridgePlatforms;
    private BridgePlatform[][] _bridgePlatforms;
    private Stack<BridgeBlockBehaviour> _blocks;
    
    private int segmentsPerPlatform = 4;
    
    void Start()
    {
        _bridgePlatforms = new BridgePlatform[length][];
        
        for (int i = 0; i < length; i++)
        {
            BridgePlatform[] platformLane = new BridgePlatform[widthPattern[i % widthPattern.Count]];
            var width = widthPattern[i % widthPattern.Count];
            for (int j = 0; j < width ; j++)
            {
                //Create new bridge platform 
                var newPlatform = new GameObject("BridgePlatform" + i +" , " + j)
                    .AddComponent<BridgePlatform>();
                newPlatform.transform.position =transform.position + Vector3.left *(spacing *width-1)/2 + (new Vector3(j,0,i) * spacing);
                
                platformLane[j] = newPlatform;
            }
            _bridgePlatforms[i] = platformLane;
        }

        StartCoroutine(FirstFrame());
    }

    private IEnumerator FirstFrame()
    {
        yield return new WaitForEndOfFrame();
        PopluatePlatforms();
        ActivatePlatforms();
    }

    private void PopluatePlatforms()
    {
        _blocks = new Stack<BridgeBlockBehaviour>(FindObjectsByType<BridgeBlockBehaviour>());

        foreach (var platformLane in _bridgePlatforms)
        {
            foreach (var platform in platformLane)
            {
                while (_blocks.Peek().segments.Count == 0) _blocks.Pop();

                var diff = _blocks.Peek().segments.Count - segmentsPerPlatform;
                if (diff < 0)
                {
                    platform.AddSegments(_blocks.Peek().takeSegments(segmentsPerPlatform + diff));
                    _blocks.Pop();
                    platform.AddSegments(_blocks.Peek().takeSegments(-diff));
                }
                else
                {
                    platform.AddSegments(_blocks.Peek().takeSegments(segmentsPerPlatform));
                }
            }
        }
    }

    private void ActivatePlatforms()
    {
        foreach (var platformLane in _bridgePlatforms)
            foreach (var platform in platformLane)
                foreach (var segment in platform.segments)
                    segment.active = true;
    }
}
