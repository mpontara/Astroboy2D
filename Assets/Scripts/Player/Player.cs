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

    

    [Header("Animation Setup")]
    public float jumpScaleY = 1.5f;
    public float jumpScaleX = .7f;
    public float landScaleY = .7f;
    public float landScaleX = 1.5f;
    public float animationDuration = .3f;
    public Ease ease = Ease.OutBack;

    private float _currentSpeed;
    private bool _isAirborne = true;

    private void Update()
    {
      HandleMovement();
      HandleJump();
    }

    private void HandleMovement()
    {
        if(Input.GetKey(KeyCode.LeftControl))
            _currentSpeed = speedRun;
        else
            _currentSpeed = speed;

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            //myRigidbody2D.MovePosition(myRigidbody2D.position - velocity * Time.deltaTime);
            myRigidbody2D.linearVelocity = new Vector2(-_currentSpeed, myRigidbody2D.position.y);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            //myRigidbody2D.MovePosition(myRigidbody2D.position + velocity * Time.deltaTime);
            myRigidbody2D.linearVelocity = new Vector2(_currentSpeed, myRigidbody2D.position.y);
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
            // restear o tamanho do jogador
            myRigidbody2D.transform.localScale = Vector2.one;

            // mata a animação existente em caso do jogador apertar varias vezes o botao
            DOTween.Kill(myRigidbody2D.transform);

            HandleScaleJump();
        }

    }

    private void HandleScaleJump()
    {
        myRigidbody2D.transform.DOScaleY(jumpScaleY, animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(ease);
        myRigidbody2D.transform.DOScaleX(jumpScaleX, animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(ease);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_isAirborne) return;

        _isAirborne = false;
        myRigidbody2D.transform.localScale = Vector2.one;
        DOTween.Kill(myRigidbody2D.transform);
        HandleScaleLand();
    }

    private void HandleScaleLand()
    {
        myRigidbody2D.transform.DOScaleY(landScaleY, animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(ease);
        myRigidbody2D.transform.DOScaleX(landScaleX, animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(ease);
    }

}
