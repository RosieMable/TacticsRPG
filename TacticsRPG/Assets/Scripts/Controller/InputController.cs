using System;
using System.Collections;
using System.Collections.Generic;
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

    /*
     * Whenever our Repeaters report input, 
     * I will want to share this as an event. 
     * I will make it static so that other scripts
     * merely need to know about this class and not its instances. 
     * We will implement this EventHandler using generics 
     * so that we can specify the type of EventArgs –
     * we will use our InfoEventArgs and specify its type as a Point. 
     * */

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
        // Find input actions - you'll need to create an InputActionAsset
        if (inputActions != null)
        {
            Debug.Log($"InputController: Input Actions asset found: {inputActions.name}");
            var gameplayMap = inputActions.FindActionMap("Gameplay");
            if (gameplayMap != null)
            {
                Debug.Log("InputController: Gameplay action map found");
                moveAction = gameplayMap.FindAction("Move");
                fire1Action = gameplayMap.FindAction("Fire1");
                fire2Action = gameplayMap.FindAction("Fire2");
                fire3Action = gameplayMap.FindAction("Fire3");
                
                Debug.Log($"InputController: Actions found - Move: {moveAction != null}, Fire1: {fire1Action != null}, Fire2: {fire2Action != null}, Fire3: {fire3Action != null}");
            }
            else
            {
                Debug.LogError("InputController: Gameplay action map not found in input actions asset!");
            }
        }
        else
        {
            Debug.LogWarning("InputController: No Input Actions asset assigned, using programmatic fallback");
        }
        
        // If no InputActionAsset is assigned, create actions programmatically
        if (moveAction == null)
        {
            CreateInputActionsManually();
        }
    }
    
    void CreateInputActionsManually()
    {
        // Create input actions programmatically as fallback
        moveAction = new InputAction("Move", InputActionType.Value, binding: "<Keyboard>/wasd");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
            
        fire1Action = new InputAction("Fire1", InputActionType.Button, binding: "<Keyboard>/space");
        fire2Action = new InputAction("Fire2", InputActionType.Button, binding: "<Keyboard>/escape");
        fire3Action = new InputAction("Fire3", InputActionType.Button, binding: "<Keyboard>/tab");
    }

    void OnEnable()
    {
        // Enable actions and subscribe to events
        moveAction?.Enable();
        fire1Action?.Enable();
        fire2Action?.Enable();
        fire3Action?.Enable();
        
        // Subscribe to button events
        if (fire1Action != null)
            fire1Action.performed += OnFire1;
        if (fire2Action != null)
            fire2Action.performed += OnFire2;
        if (fire3Action != null)
            fire3Action.performed += OnFire3;
    }
    
    void OnDisable()
    {
        // Unsubscribe from events and disable actions
        if (fire1Action != null)
            fire1Action.performed -= OnFire1;
        if (fire2Action != null)
            fire2Action.performed -= OnFire2;
        if (fire3Action != null)
            fire3Action.performed -= OnFire3;
            
        moveAction?.Disable();
        fire1Action?.Disable();
        fire2Action?.Disable();
        fire3Action?.Disable();
    }
    
    void Update()
    {
        // Handle movement with repeater
        if (moveAction != null)
        {
            Vector2 moveInput = moveAction.ReadValue<Vector2>();
            Point movement = _moveRepeater.Update(moveInput);
            
            if (movement.x != 0 || movement.y != 0)
            {
                moveEvent?.Invoke(this, new InfoEventArgs<Point>(movement));
            }
        }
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
