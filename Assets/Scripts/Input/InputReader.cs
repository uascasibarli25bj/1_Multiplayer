using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static Kontrolak;

[CreateAssetMenu(fileName = "New Input Reader", menuName = "Input/Input Reader")]

public class InputReader : ScriptableObject, IPlayerActions

{
    public event Action<Vector2> MoveEvent;
    public event Action<bool> PrimaryFireEvent;

    private Kontrolak kontrolak;
    private void OnEnable()
    {
        if (kontrolak == null)
        {
            kontrolak = new Kontrolak();
            kontrolak.Player.SetCallbacks(this);
        }

        kontrolak.Player.Enable();
    }

    private void OnDisable()
    {
        if (kontrolak != null)
        {
            kontrolak.Player.Disable();
        }
    }

    public void OnMugitu(InputAction.CallbackContext context)
    {
        MoveEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnPrimaryFire(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            PrimaryFireEvent?.Invoke(true);
        }
        else if (context.canceled)
        {
            PrimaryFireEvent.Invoke(false);
        }
    }

    public void OnAim()
    {
        
    }
}
