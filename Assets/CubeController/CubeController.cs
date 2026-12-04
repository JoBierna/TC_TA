using UnityEngine;

public class CameraRelativeController : MonoBehaviour
{
    [field: SerializeField, Tooltip( "Camera reference" )]
    private Camera Camera{ get; set; }

    [field: SerializeField, Tooltip( "Animator reference" )]
    private Animator Animator{ get; set; }

    [field: SerializeField, Tooltip( "Move Speed of the cube controller" )]
    private float MoveSpeed{ get; set; } = 4.0f;

    private bool jumpPressedThisFrame;
    private bool tookDamageThisFrame;
    private bool isAppearing;
    private bool isDisappearing;

    private static readonly int MoveX = Animator.StringToHash( "MoveX" );
    private static readonly int MoveY = Animator.StringToHash( "MoveY" );
    private static readonly int IsJumping = Animator.StringToHash( "IsJumping" );
    private static readonly int IsTakingDamage = Animator.StringToHash( "IsTakingDamage" );
    private static readonly int IsAppearing = Animator.StringToHash( "IsAppearing" );
    private static readonly int IsDisappearing = Animator.StringToHash( "IsDisappearing" );

    private void Start()
    {
        if( !Camera ) Camera = Camera.main;
    }

    private void Update()
    {
        float input_horizontal = Input.GetAxisRaw( "Horizontal" ); // Q / D
        float input_vertical = Input.GetAxisRaw( "Vertical" ); // Z / S
        float input_jump = Input.GetAxisRaw( "Jump" );
        float input_take_damage = Input.GetKeyDown( KeyCode.Q ) ? 1 : 0;
        float input_appear = Input.GetKeyDown( KeyCode.R ) ? 1 : 0;
        float input_disappear = Input.GetKeyDown( KeyCode.E ) ? 1 : 0;

        // ground camera directions
        Vector3 camera_forward = Camera.transform.forward;
        camera_forward.y = 0;
        camera_forward.Normalize();

        Vector3 camera_right = Camera.transform.right;
        camera_right.y = 0;
        camera_right.Normalize();

        // final direction
        Vector3 move = ( camera_forward * input_vertical + camera_right * input_horizontal ).normalized;

        // translation
        if( move != Vector3.zero )
        {
            transform.Translate( move * ( MoveSpeed * Time.deltaTime ), Space.World );
        }

        if( input_jump > 0 ) jumpPressedThisFrame = true;

        if( input_take_damage > 0 ) tookDamageThisFrame = true;

        if( input_appear > 0 ) isAppearing = true;

        if( input_disappear > 0 ) isDisappearing = true;

        // animator parameters
        if( Animator )
        {
            // MoveX = East/West relative camera component
            Animator.SetFloat( MoveX, input_horizontal );
            // MoveY = North/South component relative to camera
            Animator.SetFloat( MoveY, input_vertical );

            Animator.SetBool( IsJumping, jumpPressedThisFrame );
            jumpPressedThisFrame = false;

            Animator.SetBool( IsTakingDamage, tookDamageThisFrame );
            tookDamageThisFrame = false;

            Animator.SetBool( IsAppearing, isAppearing );
            isAppearing = false;

            Animator.SetBool( IsDisappearing, isDisappearing );
            isDisappearing = false;
        }
    }
}
