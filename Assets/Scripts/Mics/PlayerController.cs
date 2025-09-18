using Cannon;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Move")]
    public float moveSpeed = 5f;
    public float gravity = -9.81f;
    public float jumpSpeed = 5f;

    [Header("Look")]
    public Transform cameraPivot; 
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 75f;
    
    [Header("Interaction")]
    public float interactRange = 2f;
    public KeyCode interactKey = KeyCode.E;

    CharacterController _cc;
    Camera _cam;
    float _verticalVelocity;
    float _pitch;
    float _yaw;
    
    bool _isControllingCannon = false;
    CannonSetup _currentCannon;

    void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _cam = Camera.main;
        if (_cam == null) _cam = FindObjectOfType<Camera>();
        if (cameraPivot == null && _cam != null) cameraPivot = _cam.transform;
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (_isControllingCannon)
        {
            if (Input.GetKeyDown(interactKey))
                ExitCannon();
            return;
        }

        HandleLook();
        HandleMove();

        if (Input.GetKeyDown(interactKey))
        {
            TryInteract();
        }
    }

    void HandleLook()
    {
        float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity;

        _yaw += mx;
        transform.rotation = Quaternion.Euler(0f, _yaw, 0f);

        _pitch -= my;
        _pitch = Mathf.Clamp(_pitch, -maxLookAngle, maxLookAngle);
        if (cameraPivot != null)
            cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }

    void HandleMove()
    {
        Vector3 inp = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        Vector3 worldDir = transform.TransformDirection(inp);
        Vector3 move = worldDir * moveSpeed;

        if (_cc.isGrounded)
        {
            _verticalVelocity = -0.1f;
            if (Input.GetButtonDown("Jump"))
                _verticalVelocity = jumpSpeed;
        }
        _verticalVelocity += gravity * Time.deltaTime;
        move.y = _verticalVelocity;

        _cc.Move(move * Time.deltaTime);
    }

    void TryInteract()
    {
        Ray ray = new Ray(_cam.transform.position, _cam.transform.forward);
        
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            Debug.Log("Hit: " + hit.collider.name);
            var cannon = hit.collider.GetComponent<CannonSetup>();
            if (cannon != null)
            {
                Debug.Log("Cannon found via Raycast");
                EnterCannon(cannon);
                return;
            }
        }

        Collider[] nearby = Physics.OverlapSphere(transform.position, interactRange);
        foreach (var c in nearby)
        {
            var cannon = c.GetComponent<CannonSetup>();
            if (cannon != null)
            {
                EnterCannon(cannon);
                return;
            }
        }
        
        Debug.Log("No cannon found nearby");
    }

    void EnterCannon(CannonSetup cannon)
    {
        _isControllingCannon = true;
        _currentCannon = cannon;
        cannon.OnEnterControl(this);
        
        if (_cc != null) _cc.enabled = false;
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void ExitCannon()
    {
        if (_currentCannon != null) 
            _currentCannon.OnExitControl();
        
        _currentCannon = null;
        _isControllingCannon = false;
        
        if (_cc != null) _cc.enabled = true;
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
        
        if (_cam != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(_cam.transform.position, _cam.transform.forward * interactRange);
        }
    }
}