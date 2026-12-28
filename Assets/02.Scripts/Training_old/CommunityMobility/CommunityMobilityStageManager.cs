using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CommunityMobilityStageManager : MonoBehaviour
{
    private const float BLOCK_LENGTH = 36f;
    private const int MAX_STAGE_COUNT = 20;

    public GameObject[] stagePrefabs;

    private readonly Vector3 _defaultPosition = new Vector3(-10.43183f, -9.387075f, 12f);
    private List<GameObject> _stageList = new List<GameObject>();
    private float _checkDistance;

    private void Start()
    {
        Vector3 startPos = _defaultPosition;
        startPos -= new Vector3(0f, 0f, (MAX_STAGE_COUNT / 2 + -2) * BLOCK_LENGTH);
        for (int i = 0; i < MAX_STAGE_COUNT; i++)
        {
            CreateRandomBlock(startPos + new Vector3(0f, 0f, i * BLOCK_LENGTH));
        }

        _checkDistance = Vector3.Distance(CommunityMobility_Training.GetInstance().BusStopPos.position, _stageList[_stageList.Count - 1].transform.position);
        _checkDistance -= BLOCK_LENGTH;
    }

    private void Update()
    {
        if (CommunityMobility_Training.GetInstance().CurBus == null)
            return;

        float dist = Vector3.Distance(CommunityMobility_Training.GetInstance().CurBus.transform.position, _stageList[_stageList.Count - 1].transform.position); 
        if (dist < _checkDistance)
        {
            CreateRandomBlock(_stageList[_stageList.Count - 1].transform.position + new Vector3(0f, 0f, BLOCK_LENGTH));
            Destroy(_stageList[0]);
            _stageList.RemoveAt(0);
        }
    }

    private void CreateRandomBlock(Vector3 position)
    {
        GameObject obj = Instantiate(stagePrefabs[Random.Range(0, stagePrefabs.Length)], position, Quaternion.identity);
        _stageList.Add(obj);
    }
}
