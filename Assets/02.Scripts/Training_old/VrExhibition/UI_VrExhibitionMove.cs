using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

/// <summary>
/// VrExhibition에 사용되는 UI
/// </summary>
public class UI_VrExhibitionMove : MonoBehaviour
{
    public VRButton button_forward;
    public VRButton button_backward;
    public VRButton button_left;
    public VRButton button_right;
    public VRButton button_restart;
    public Text text_remainTime;

    private List<WayPoint> _waypointList = new List<WayPoint>();
    private WayPoint _curWayPoint;

    private void Awake()
    {
        button_forward.onDown.AddListener(() =>
        {
            MoveToWayPoint(MoveDirection.Forward);
        });
        button_backward.onDown.AddListener(() =>
        {
            MoveToWayPoint(MoveDirection.Backward);
        });
        button_left.onDown.AddListener(() =>
        {
            MoveToWayPoint(MoveDirection.Left);
        });
        button_right.onDown.AddListener(() =>
        {
            MoveToWayPoint(MoveDirection.Right);
        });

        button_restart.onDown.AddListener(() =>
        {
            TrainingManager_old.Instance.RestartScene();
        });
    }

    private void Start()
    {
        WayPoint[] wayPoints = FindObjectsOfType<WayPoint>();
        _waypointList.AddRange(wayPoints);

        SetEnableButton(MoveDirection.Forward, true);
        SetEnableButton(MoveDirection.Backward, false);
        SetEnableButton(MoveDirection.Left, false);
        SetEnableButton(MoveDirection.Right, false);
    }

    private void Update()
    {
        int min = (int)(VrExhibition_Training.GetInstance().RemainTime / 60f);
        int second = (int)(VrExhibition_Training.GetInstance().RemainTime - (min * 60f));
        text_remainTime.text = string.Format("남은시간 {0}:{1}", min, second);
    }

    /// <summary>
    /// 해당 웨이포인트로 이동
    /// </summary>
    /// <param name="direction"></param>
    private void MoveToWayPoint(MoveDirection direction)
    {
        if (_curWayPoint == null)
        {
            if (direction != MoveDirection.Forward)
                return;

            WayPoint wayPoint = _waypointList.Find(item => item.start);
            if (wayPoint == null)
            {
                Debug.LogError("시작 웨이포인트가 지정되지 않았습니다.");
                return;
            }
            else
            {
                SetCurWayPoint(wayPoint);
                return;
            }
        }

        WayPoint target = null;
        if (direction == MoveDirection.Forward)
        {
            target = _curWayPoint.forward;
        }
        else if (direction == MoveDirection.Backward)
        {
            target = _curWayPoint.backward;
        }
        else if (direction == MoveDirection.Left)
        {
            target = _curWayPoint.left;
        }
        else if (direction == MoveDirection.Right)
        {
            target = _curWayPoint.right;
        }

        if (target == null)
            return;

        SetCurWayPoint(target);
    }

    /// <summary>
    /// 현재 웨이포인트 지정
    /// </summary>
    /// <param name="waypoint"></param>
    private void SetCurWayPoint(WayPoint waypoint)
    {
        if (waypoint == null)
            return;

        _curWayPoint = waypoint;
        // 이동시킨다
        VrExhibition_Training.Instance.MovePosition(_curWayPoint.transform.position, _curWayPoint.transform.rotation, false);

        SetEnableButton(MoveDirection.Forward, _curWayPoint.forward);
        SetEnableButton(MoveDirection.Backward, _curWayPoint.backward);
        SetEnableButton(MoveDirection.Left, _curWayPoint.left);
        SetEnableButton(MoveDirection.Right, _curWayPoint.right);

        VrExhibition_Training.GetInstance().UpdateObjectPosition(_curWayPoint.transform);
    }

    private void SetEnableButton(MoveDirection direction, bool enable)
    {
        switch (direction)
        {
            case MoveDirection.Forward:
                button_forward.enabled = enable;
                button_forward.GetComponent<Button>().interactable = enable;
                break;
            case MoveDirection.Backward:
                button_backward.enabled = enable;
                button_backward.GetComponent<Button>().interactable = enable;
                break;
            case MoveDirection.Left:
                button_left.enabled = enable;
                button_left.GetComponent<Button>().interactable = enable;
                break;
            case MoveDirection.Right:
                button_right.enabled = enable;
                button_right.GetComponent<Button>().interactable = enable;
                break;
        }
    }
}
