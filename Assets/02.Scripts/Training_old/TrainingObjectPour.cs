using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

/// <summary>
/// 오브젝트를 부울수 있는 오브젝트
/// </summary>
public class TrainingObjectPour: TrainingObject
{
    public GameObject item;
    public int maxCount;
    [Title("위치"), InfoBox("위치지정트랜스폼은 오브젝트 자식으로 위치해야함")]
    public Transform topTrans;
    public Transform bottomTrans;
    public Transform topLeftTrans;
    public Transform topRightTrans;

    private float _createTime;
    private float _curCreateTime;
    private float _sideDistance;
    private List<GameObject> _itemList = new List<GameObject>();

    protected override void Start()
    {
        base.Start();

        _sideDistance = Vector3.Distance(topLeftTrans.position, topRightTrans.position);
    }

    private void Update()
    {
        //if (_topObject.transform.position.y >= _bottomObject.transform.position.y - 0.1f)
            //return;

        // 기울기 계산
        float dot = Vector3.Dot(Vector3.up, (topTrans.position - bottomTrans.position).normalized);
        if (dot > -0.1f)
            return;

        _createTime = 1.3f + dot;

        if (_curCreateTime <= 0f)
        {
            CreateItem();
        }
        else
        {
            _curCreateTime -= Time.deltaTime;
        }

        // 없어진 오브젝트 리스트에서 제거
        _itemList.RemoveAll(item => item == null);
    }

    private void CreateItem()
    {
        // 생성 제한
        if (maxCount != 0)
        {
            if (_itemList.Count >= maxCount)
                return;
        }

        // 생성위치계산
        Vector3 pos1;
        Vector3 pos2;
        if (topRightTrans.position.y < topLeftTrans.position.y)
        {
            pos1 = topRightTrans.position;
            pos2 = topLeftTrans.position;
        }
        else
        {
            pos1 = topLeftTrans.position;
            pos2 = topRightTrans.position;
        }

        Vector3 dir1 = pos2 - pos1;
        Vector3 dir2 = dir1;
        dir2.y = 0f;
        dir2 = dir2.normalized;
        Vector3 proj = Vector3.Dot(dir1, dir2) * dir2;
        Vector3 spawnPos = pos1 + dir1.normalized * Random.Range(0f, proj.magnitude);

        // 생성
        GameObject inst = Instantiate(item, spawnPos, Random.rotation);
        _itemList.Add(inst);

        _curCreateTime = _createTime;
    }
}
