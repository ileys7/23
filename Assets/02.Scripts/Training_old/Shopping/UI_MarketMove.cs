using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class UI_MarketMove: MonoBehaviour
{
    public VRButton button_forward;
    public VRButton button_backward;
    public VRButton button_left;
    public VRButton button_right;
    public VRButton button_checkOut;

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

        button_checkOut.onDown.AddListener(() =>
        {
            Shopping_Training.GetInstance().Fsm.ChangeState(Shopping_Training.TrainingState.CheckOut);
        });

        button_checkOut.gameObject.SetActive(false);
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

    public void SetActiveCheckOutButton(bool active)
    {
        button_checkOut.gameObject.SetActive(active);
    }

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
                // 처음이동시 쇼핑이 시작된다
                Shopping_Training.GetInstance().Fsm.ChangeState(Shopping_Training.TrainingState.Shopping);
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

    private void SetCurWayPoint(WayPoint waypoint)
    {
        if (waypoint == null)
            return;

        _curWayPoint = waypoint;
        Shopping_Training.Instance.MovePosition(_curWayPoint.transform.position, _curWayPoint.transform.rotation, true);

        SetEnableButton(MoveDirection.Forward, _curWayPoint.forward);
        SetEnableButton(MoveDirection.Backward, _curWayPoint.backward);
        SetEnableButton(MoveDirection.Left, _curWayPoint.left);
        SetEnableButton(MoveDirection.Right, _curWayPoint.right);

        Shopping_Training.GetInstance().UpdateObjectPosition(_curWayPoint.transform);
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

    private void OnChckOutButtonDown(bool yes)
    {
        if (yes)
        {
            Shopping_Training.GetInstance().Fsm.ChangeState(Shopping_Training.TrainingState.CheckOut);
            UI_Popup.Instance.Close();
        }
        else
        {
            UI_Popup.Instance.Close();
        }
    }
}
