using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float sprintSpeed = 8f;
    public float gravity = 9.81f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    [Header("Jetpack Settings")]
    public float jetpackForce = 10f;
    public float jetpackFallSpeed = 5f;
    public bool isJetpacking = false;
    public AudioSource JetPackSound;
    public float JetpackSoundChangeSpeed, MaxJetPackSoundVolume;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Проверка, на земле ли игрок
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Получаем ввод
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            controller.Move(move * speed * Time.deltaTime);
        }

        // Прыжок
        if (Input.GetButton("Jump"))
        {
            isJetpacking = true;
        }
        if (Input.GetButtonUp("Jump"))
        {
            isJetpacking = false;
        }

        //логика джетпака
        if (isJetpacking)
        {
            velocity.y = jetpackForce;
        }

        if(isJetpacking)
        {
            JetPackSound.volume = Mathf.Lerp(JetPackSound.volume, MaxJetPackSoundVolume, JetpackSoundChangeSpeed);
        }
        else if(!isJetpacking)
        {
            JetPackSound.volume = Mathf.Lerp(JetPackSound.volume, 0, JetpackSoundChangeSpeed);
        }        

        // Применяем гравитацию
        velocity.y -= gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
