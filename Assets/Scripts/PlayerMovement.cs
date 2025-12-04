using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public GameObject levelCompletedGameObject;
    private CharacterController2D characterController;

    public float moveSpeed = 20f;

    private float horizontalMove = 0f;
    private bool jump = false;
    private bool levelEnded = false;

    private void Awake() {
        characterController = GetComponent<CharacterController2D>();
    }

    private void Update()
    {
        horizontalMove = Input.GetAxisRaw("Horizontal") * moveSpeed;

        if (Input.GetKeyDown(KeyCode.Space)) {
            jump = true;
        }
    }

    private void FixedUpdate()
    {
        if (!levelEnded) {
            characterController.Move(horizontalMove * Time.fixedDeltaTime, jump);
            jump = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Finish")) {
            levelCompletedGameObject.SetActive(true);
            levelEnded = true;
        }
    }
}
