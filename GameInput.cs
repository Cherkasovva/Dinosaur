using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput instance { get; private set; }
    
    private PlayerInputActions _playerInputActions;
    public event EventHandler OnPlayerAttackAction;
    public event EventHandler OnPlayerDash;

    private void Awake()
    {
        instance = this;

        _playerInputActions = new PlayerInputActions();
        _playerInputActions.Enable();

        _playerInputActions.Fight.Attack.started += Player_Attack_started; // обработчик события нажатия кнопки атаки (SwingDown)
        _playerInputActions.Player.Dash.performed += Player_Dash_performed;
    }

    public Vector2 GetMoveVector()
    {
        Vector2 inputVector = _playerInputActions.Player.Move.ReadValue<Vector2>();
        return inputVector;
    }
    
    public Vector3 GetMousePosition()
    { 
        Vector3 mousePos = Mouse.current.position.ReadValue();
        return mousePos;
    }

    /// <summary>
    /// Отключаем возможность движения игрока, например, при его смерти, чтобы он не мог двигаться после смерти
    /// </summary>
    public void TurnOffMove()
    {
        _playerInputActions.Disable();
    }

    private void Player_Attack_started(InputAction.CallbackContext obj)
    {
        OnPlayerAttackAction?.Invoke(this, EventArgs.Empty);
    }

    private void Player_Dash_performed(InputAction.CallbackContext obj)
    {
        OnPlayerDash?.Invoke(this, EventArgs.Empty);
    }
}
