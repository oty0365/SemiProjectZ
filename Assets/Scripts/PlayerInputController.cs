using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField] private OtyBody2D otyBody2D;
    public void OnPlayerMove(InputAction.CallbackContext context)
    {
        otyBody2D.Velocity = context.ReadValue<Vector2>();
    }
}
