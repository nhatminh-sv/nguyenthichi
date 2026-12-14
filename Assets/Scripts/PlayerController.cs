
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float forwardSpeed = 10f;
    public float laneWidth = 2.5f;
    public float laneChangeSpeed = 12f;

    [Header("Jump")]
    public float jumpHeight = 2.2f;
    public float gravity = -25f;

    private CharacterController controller;

    private int currentLane = 1;
    private float verticalVelocity;

    private bool dead;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    private void Update()
    {
        if (dead || controller == null)
            return;

        HandleInput();

        // Tính vị trí làn cần di chuyển tới.
        float targetX = (currentLane - 1) * laneWidth;

        float newX = Mathf.MoveTowards(
            transform.position.x,
            targetX,
            laneChangeSpeed * Time.deltaTime
        );

        float horizontalMovement =
            newX - transform.position.x;

        // Kiểm tra chạm đất.
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // Nhảy.
        if (JumpPressed() && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );
        }

        // Trọng lực.
        verticalVelocity += gravity * Time.deltaTime;

        // Tự động chạy về phía trước.
        Vector3 movement = new Vector3(
            horizontalMovement,
            verticalVelocity * Time.deltaTime,
            forwardSpeed * Time.deltaTime
        );

        controller.Move(movement);
    }

    private void HandleInput()
    {
        if (LeftPressed())
        {
            currentLane = Mathf.Max(0, currentLane - 1);
        }

        if (RightPressed())
        {
            currentLane = Mathf.Min(2, currentLane + 1);
        }
    }

    private bool LeftPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;

        return Keyboard.current.aKey.wasPressedThisFrame ||
               Keyboard.current.leftArrowKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.A) ||
               Input.GetKeyDown(KeyCode.LeftArrow);
#endif
    }

    private bool RightPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;

        return Keyboard.current.dKey.wasPressedThisFrame ||
               Keyboard.current.rightArrowKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.D) ||
               Input.GetKeyDown(KeyCode.RightArrow);
#endif
    }

    private bool JumpPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;

        return Keyboard.current.spaceKey.wasPressedThisFrame ||
               Keyboard.current.wKey.wasPressedThisFrame ||
               Keyboard.current.upArrowKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Space) ||
               Input.GetKeyDown(KeyCode.W) ||
               Input.GetKeyDown(KeyCode.UpArrow);
#endif
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (dead) return;

        string obstacleName = hit.collider.gameObject.name;

        if (obstacleName == "Obstacle" ||
            obstacleName == "LowObstacle" ||
            obstacleName == "Barrel" ||
            obstacleName == "TallObstacle")
        {
            Die();
        }
    }

    private void Die()
    {
        if (dead) return;

        dead = true;

        RunnerGameManager.I?.EndRun();
    }

    public void ResetPlayer()
    {
        dead = false;
        currentLane = 1;
        verticalVelocity = 0f;

        controller.enabled = false;

        transform.position = startPosition;
        transform.rotation = startRotation;

        controller.enabled = true;
    }
}
