using UnityEngine;
using System;
using System.Reflection;
using System.Collections.Generic;

/// <summary>
/// FMS에서 사용하는 STATE의 기본클래스 T : FSM을 이용하는 객체
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class FsmState<T>
{
    private T _owner;

    public T Owner => _owner;

    public void SetOwner(T owner)
    {
        _owner = owner;
    }

    public virtual void Enter() { }
    public virtual void Update() { }
    public virtual void Exit() { }
    public virtual void FixedUpdate() { }
    public virtual void LateUpdate() { }
    public virtual void OnDrawGizmos() { }
}

/// <summary>
/// 상태머신(FSM) 클래스
/// </summary>
public class FSM<T>
{
    private class StateInfo
    {
        private FsmState<T> _state;
        private bool _selfTransition;

        public StateInfo(FsmState<T> state, bool selfTransition)
        {
            _state = state;
            _selfTransition = selfTransition;
        }

        public FsmState<T> State => _state;
        public bool IsSelfTransition => _selfTransition;
    }

    private T _owner;
    private Dictionary<Enum, StateInfo> _stateList = new Dictionary<Enum, StateInfo>();
    private FsmState<T> _curState;
    private Enum _cusStateID;
    private Enum _prevStateID;

    public Enum CusStateID
    {
        get { return _cusStateID; }
    }

    public Enum PrevStateID
    {
        get { return _prevStateID; }
    }

    public FSM(T owner)
    {
        _owner = owner;
    }

    public void Update()
    {
        if (_curState == null)
            return;

        _curState.Update();
    }

    public void FixedUpdate()
    {
        if (_curState == null)
            return;

        _curState.FixedUpdate();
    }

    public void LateUpdate()
    {
        if (_curState == null)
            return;

        _curState.LateUpdate();
    }

    public void OnDrawGizmos()
    {
        if (_curState == null)
            return;

        _curState.OnDrawGizmos();
    }

    public void AddState(Enum stateID, FsmState<T> state, bool selfTransition = false)
    {
        _stateList.Add(stateID, new StateInfo(state, selfTransition));
        state.SetOwner(_owner);
    }

    public void RemoveAll()
    {
        _stateList.Clear();
    }

    public FsmState<T> GetState(Enum stateID)
    {
        if (!_stateList.ContainsKey(stateID))
            return null;

        return _stateList[stateID].State;
    }

    public bool ChangeState(Enum state)
    {
        if (!_stateList.ContainsKey(state))
        {
            Debug.LogError("존재 하지 않는 상태 입니다. : " + state.ToString());
            return false;
        }

        FsmState<T> newState = _stateList[state].State;

        if (_curState == newState && !_stateList[state].IsSelfTransition)
            return false;

        if (_curState != null)
        {
            _curState.Exit();
        }
        _prevStateID = _cusStateID;
        _cusStateID = state;

        _curState = newState;

        _curState.Enter();

        return true;
    }

    public void SetStateNone()
    {
        if (_curState != null)
        {
            _curState.Exit();
        }

        _curState = null;
    }
}