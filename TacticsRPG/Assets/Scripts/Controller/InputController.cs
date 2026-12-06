using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] InputActionAsset inputActions;
    
    // Input Action references
    InputAction moveAction;
    InputAction fire1Action;
    InputAction fire2Action;
    InputAction fire3Action;
    
    // Repeater for movement
    Repeater _moveRepeater = new Repeater();

    // Static so other scripts only need to know the class, not an instance.
    public static event EventHandler<InfoEventArgs<Point>> moveEvent;

    //Event to check which "fire button" is being pressed
    public static event EventHandler<InfoEventArgs<int>> fireEvent;

    // Domain reload is disabled: drop subscribers left over from the last play session.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        moveEvent = null;
        fireEvent = null;
    }


    void Awake()
    {
        Debug.Assert(inputActions != null, "InputController: Input Actions asset not assigned", this);
        var gameplayMap = inputActions.FindActionMap("Gameplay", true);
        moveAction = gameplayMap.FindAction("Move", true);
        fire1Action = gameplayMap.FindAction("Fire1", true);
        fire2Action = gameplayMap.FindAction("Fire2", true);
        fire3Action = gameplayMap.FindAction("Fire3", true);
    }

    void OnEnable()
    {
        moveAction.Enable();
        fire1Action.Enable();
        fire2Action.Enable();
        fire3Action.Enable();
        fire1Action.performed += OnFire1;
        fire2Action.performed += OnFire2;
        fire3Action.performed += OnFire3;
    }

    void OnDisable()
    {
        fire1Action.performed -= OnFire1;
        fire2Action.performed -= OnFire2;
        fire3Action.performed -= OnFire3;
        moveAction.Disable();
        fire1Action.Disable();
        fire2Action.Disable();
        fire3Action.Disable();
    }

    void Update()
    {
        Point movement = _moveRepeater.Update(moveAction.ReadValue<Vector2>());
        if (movement.x != 0 || movement.y != 0)
            moveEvent?.Invoke(this, new InfoEventArgs<Point>(movement));
    }

    // Fire button event handlers
    void OnFire1(InputAction.CallbackContext context)
    {
        fireEvent?.Invoke(this, new InfoEventArgs<int>(0));
    }
    
    void OnFire2(InputAction.CallbackContext context)
    {
        fireEvent?.Invoke(this, new InfoEventArgs<int>(1));
    }
    
    void OnFire3(InputAction.CallbackContext context)
    {
        fireEvent?.Invoke(this, new InfoEventArgs<int>(2));
    }
}

//Private class to implement a "repeat" functionality
//Keep holding the same button, moves through the tiles semi-quickly
class Repeater
{
    //Pause to wait between initial press of the button and the point at which it will starts repeating
    const float threshold = .5f;
    //Determines the speed at which the input will repeat
    const float rate = .25f;
    //target point in time which must be passed before new events will be registered 
    float _next;
    //Are we holding the button?
    bool _hold;
    Vector2 _lastInput;

    public Repeater()
    {
    }

    //Methods return Point with -1, 0 or 1 values
    // (0,0) - User is not pressing input or they are waiting for the repeat event
    public Point Update(Vector2 inputValue)
    {
        Point retValue = new Point(0, 0);
        
        // Convert Vector2 to discrete directions
        int x = 0, y = 0;
        
        if (inputValue.x > 0.5f) x = 1;
        else if (inputValue.x < -0.5f) x = -1;
        
        if (inputValue.y > 0.5f) y = 1;
        else if (inputValue.y < -0.5f) y = -1;

        Vector2 currentInput = new Vector2(x, y);
        
        // Check if input changed (reset repeat timer if direction changed)
        if (currentInput != _lastInput)
        {
            _hold = false;
            _next = 0;
            _lastInput = currentInput;
        }

        if (x != 0 || y != 0)
        {
            if (Time.time > _next)
            {
                retValue = new Point(x, y);
                _next = Time.time + (_hold ? rate : threshold);
                _hold = true;
            }
        }
        else
        {
            _hold = false;
            _next = 0;
        }

        return retValue;
    }
}
