using System.Collections;
using UnityEngine;

//Purpose: Maintain a reference to the current state and handle switching from one state to another
public class StateMachine : MonoBehaviour
{
    public virtual State CurrentState
    {
        get { return _currentState; }
        set { Transition (value);  }
    }

    protected State _currentState;
    protected bool _inTransition;
    State _pending;
    bool _hasPending;

    public virtual T GetState<T> () where T : State
    {
        T target = GetComponent<T>();
        if (target == null)
            target = gameObject.AddComponent<T>();
        return target;
    }

    public virtual void ChangeState<T>() where T : State
    {
        CurrentState = GetState<T>();
    }

    protected virtual void Transition (State value)
    {
        // A request made during Exit/Enter is kept (latest wins) and applied right after.
        if (_inTransition)
        {
            _pending = value;
            _hasPending = true;
            return;
        }

        _inTransition = true;
        try
        {
            State next = value;
            while (true)
            {
                if (next != _currentState)
                {
                    if (_currentState != null)
                        _currentState.Exit(); //Exits from the old state

                    _currentState = next; // changes to the new state

                    if (_currentState != null)
                        _currentState.Enter(); //Enters new state
                }

                if (!_hasPending)
                    break;
                next = _pending;
                _pending = null;
                _hasPending = false;
            }
        }
        finally
        {
            _inTransition = false;
            _pending = null;
            _hasPending = false;
        }
    }
}
