using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    private List<string> animBools = new()
    {
        "IsWalk",
        //"IsBack",
        //"IsRight",
        //"IsLeft",
        "IsRunning",
        //"IsJumping",
    };
    private Animator anime;
    [SerializeField]
    private float moveSpeed = 5f;
    private CharacterController characterController;
    private Vector3 moveDirection;
    [SerializeField]
    private float jumpPwer = 8f;
    public float sensitivityX = 15f;
    public float sensitivityY = 15f;
    public float minimumX = -360f;
    public float maximumX = 360f;
    public float minimumY = -60f;
    public float maximumY = 60f;
    private float rotationX = 0f;
    private float rotationY = 0f;
    public GameObject mainCam;
    // Start is called before the first frame update
    void Start()
    {
        anime = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            EnableAnimationBool("IsWalk");
            characterController.Move(transform.forward * moveSpeed * Time.deltaTime);
        }
        else
        {
            anime.SetBool("IsWalk", false);
        }

        if (Input.GetKey(KeyCode.A))
        {
            EnableAnimationBool("IsWalk");
            characterController.Move(-transform.right * moveSpeed * Time.deltaTime);
        }
        else
        {
            anime.SetBool("IsWalk", false);
        }
        if (Input.GetKey(KeyCode.S))
        {
            EnableAnimationBool("IsWalk");
            characterController.Move(-transform.forward * moveSpeed * Time.deltaTime);
        }
        else
        {
            anime.SetBool("IsWalk", false);
        }
        if (Input.GetKey(KeyCode.D))
        {
            EnableAnimationBool("IsWalk");
            characterController.Move(transform.right * moveSpeed * Time.deltaTime);
        }
        else
        {
            anime.SetBool("IsWalk", false);
        }
        if (Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.LeftShift))
        {
            EnableAnimationBool("IsRunning");
            characterController.Move(transform.forward * 1.75f * Time.deltaTime);
        }
        else
        {
            anime.SetBool("IsRunning", false);
        }
        if (characterController.isGrounded)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                EnableAnimationBool("IsJumping");
                moveDirection.y = jumpPwer;
            }
            else
            {
                anime.SetBool("IsJumping", false);
            }
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("ResetSavedate");
        }
        moveDirection.y += Physics.gravity.y * Time.deltaTime;
        characterController.Move(moveDirection * Time.deltaTime);
        rotationX = transform.localEulerAngles.y + Input.GetAxis("Mouse X") * sensitivityX;
        rotationY += Input.GetAxis("Mouse Y") * sensitivityY;
        rotationY = Mathf.Clamp(rotationY, minimumY, maximumY);
        mainCam.transform.localEulerAngles = new Vector3(-rotationY, 0, 0);
        transform.localEulerAngles = new Vector3(0, rotationX, 0);
        characterController.Move(moveDirection * Time.deltaTime);
    }
    void EnableAnimationBool(string paramName)
    {
        foreach (var name in animBools)
        {
            anime.SetBool(name, false);
        }

        anime.SetBool(paramName, true);
    }
}
