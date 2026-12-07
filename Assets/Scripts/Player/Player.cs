using UnityEngine;
using DG.Tweening;

public class Player : MonoBehaviour
{

    [Header("Speed Setup")]
    public Rigidbody2D myRigidbody2D;
    public Vector2 friction = new Vector2(.1f, 0);
    public float speed;
    public float speedRun;
    public float forceJump = 2f;

    [Header("Animation Player")]
    public string boolRun = "Run";
    public string boolJump = "Jump";
    public string boolFall = "Fall";
    public string boolLand = "Land";
    public Animator animator;
    public float playerSwipeDuration = 1f;
    

    

    [Header("Animation Setup")]
    public float jumpScaleY = 1.5f;
    public float jumpScaleX = .7f;
    public float landScaleY = .7f;
    public float landScaleX = 1.5f;
    public float animationDuration = .3f;
    public Ease ease = Ease.OutBack;



    private float _currentSpeed;
    private bool _isAirborne = true;
    private bool _isFalling = false;

    private void Update()
    {
      HandleMovement();
      HandleJump();
      CheckJumpApexAndFall();
    }

   

    private void HandleMovement()
    {
        if(Input.GetKey(KeyCode.LeftControl))
        {
            _currentSpeed = speedRun;
            animator.speed = 2f;
        }
        else
        {
            _currentSpeed = speed;
            animator.speed = 1f;
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            //myRigidbody2D.MovePosition(myRigidbody2D.position - velocity * Time.deltaTime);
            myRigidbody2D.linearVelocity = new Vector2(-_currentSpeed, myRigidbody2D.position.y);
            //myRigidbody2D.transform.localScale = new Vector3(-1, 1, 1);

            if(myRigidbody2D.transform.localScale.x != -1)
            {
                myRigidbody2D.transform.DOScaleX(-1, playerSwipeDuration);
            }
                
            animator.SetBool(boolRun, true);
        }
        else if(Input.GetKey(KeyCode.RightArrow))
        {
            //myRigidbody2D.MovePosition(myRigidbody2D.position + velocity * Time.deltaTime);
            myRigidbody2D.linearVelocity = new Vector2(_currentSpeed, myRigidbody2D.position.y);
            //myRigidbody2D.transform.localScale = new Vector3(1, 1, 1);
            if(myRigidbody2D.transform.localScale.x != 1)
            {
                myRigidbody2D.transform.DOScaleX(1, playerSwipeDuration);
            }

            animator.SetBool(boolRun, true);
        }
        else
        {
            animator.SetBool(boolRun, false); 
        }

        if(myRigidbody2D.linearVelocity.x > 0)
        {
            myRigidbody2D.linearVelocity += friction; 
        }
        else if(myRigidbody2D.linearVelocity.x < 0)
        {
            myRigidbody2D.linearVelocity -= friction; 
        }

    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //myRigidbody2D.MovePosition(myRigidbody2D.position - velocity * Time.deltaTime);
            myRigidbody2D.linearVelocity = Vector2.up * forceJump;
            _isAirborne = true;
            
            myRigidbody2D.transform.localScale = Vector2.one;

            // mata a animação existente em caso do jogador apertar varias vezes o botao
            //DOTween.Kill(myRigidbody2D.transform);
            animator.SetBool(boolJump, true);
    
        }
        else
        {
           animator.SetBool(boolJump, false); 
        }

    }

    private void HandleScaleJump()
    {
        myRigidbody2D.transform.DOScaleY(jumpScaleY, animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(ease);
        myRigidbody2D.transform.DOScaleX(jumpScaleX, animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(ease);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_isAirborne)
            return;

        _isAirborne = false;
        _isFalling = false;
        animator.SetBool(boolFall, _isFalling);
        animator.SetBool(boolLand, true);
        myRigidbody2D.transform.localScale = Vector2.one;
        DOTween.Kill(myRigidbody2D.transform);
        //HandleScaleLand();
        //ResetAnimator();
    }

    private void HandleScaleLand()
    {
        animator.SetBool(boolLand, true); 
        //myRigidbody2D.transform.DOScaleY(landScaleY, animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(ease);
        //myRigidbody2D.transform.DOScaleX(landScaleX, animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(ease);
    }

    private void CheckJumpApexAndFall()
    {
        if (!_isAirborne || _isFalling)
            return;

        if (myRigidbody2D.linearVelocity.y < 0f)
        {
            _isFalling = true;
            animator.SetBool(boolFall, _isFalling);
            
        }

    }



}
