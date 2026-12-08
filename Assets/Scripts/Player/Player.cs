using DG.Tweening;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Speed Setup")]
    public Rigidbody2D myRigidbody2D;
    public float friction = 10f;
    public float speed = 5f;
    public float speedRun = 9f;
    public float forceJump = 8f;

    [Header("Animation Player")]
    public string boolRun = "Run";
    public string boolJump = "Jump";
    public string boolFall = "Fall";
    public string boolLand = "Land";
    public string triggerDeath = "Death";
    public Animator animator;
    public HealthBase _healthBase;
    public float playerSwipeDuration = 0.25f;

    [Header("Animation Setup")]
    public float jumpScaleY = 1.5f;
    public float jumpScaleX = 0.7f;
    public float landScaleY = 0.7f;
    public float landScaleX = 1.5f;
    public float animationDuration = 0.3f;
    public Ease ease = Ease.OutBack;

    private float _currentSpeed;
    private bool _isAirborne = true;
    private bool _isFalling = false;

    private void Awake()
    {
        if (myRigidbody2D == null)
        {
            myRigidbody2D = GetComponent<Rigidbody2D>();
        }

        if (_healthBase != null)
        {
            _healthBase.OnKill += OnPlayerKill;
        }
    }

    private void OnPlayerKill()
    {
        if (_healthBase != null)
        {
            _healthBase.OnKill -= OnPlayerKill;
        }

        if (animator != null)
        {
            animator.SetTrigger(triggerDeath);
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleJump();
        CheckJumpApexAndFall();
    }

    private void HandleMovement()
    {
        if (myRigidbody2D == null)
            return;

        if (Input.GetKey(KeyCode.LeftControl))
        {
            _currentSpeed = speedRun;
            if (animator != null) animator.speed = 2f;
        }
        else
        {
            _currentSpeed = speed;
            if (animator != null) animator.speed = 1f;
        }

        float nextX = myRigidbody2D.linearVelocity.x;
        bool isMoving = false;

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            nextX = -_currentSpeed;
            isMoving = true;

            if (!Mathf.Approximately(myRigidbody2D.transform.localScale.x, -1f))
            {
                myRigidbody2D.transform.DOScaleX(-1f, playerSwipeDuration);
            }
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            nextX = _currentSpeed;
            isMoving = true;

            if (!Mathf.Approximately(myRigidbody2D.transform.localScale.x, 1f))
            {
                myRigidbody2D.transform.DOScaleX(1f, playerSwipeDuration);
            }
        }
        else
        {
            nextX = Mathf.MoveTowards(nextX, 0f, friction * Time.deltaTime);
        }

        myRigidbody2D.linearVelocity = new Vector2(nextX, myRigidbody2D.linearVelocity.y);

        if (animator != null)
        {
            animator.SetBool(boolRun, isMoving);
        }
    }

    private void HandleJump()
    {
        if (myRigidbody2D == null)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            myRigidbody2D.linearVelocity = new Vector2(myRigidbody2D.linearVelocity.x, forceJump);
            _isAirborne = true;
            _isFalling = false;

            myRigidbody2D.transform.localScale = Vector2.one;

            if (animator != null)
            {
                animator.SetBool(boolFall, false);
                animator.SetBool(boolLand, false);
                animator.SetBool(boolJump, true);
            }
        }
        else if (animator != null)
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

        if (animator != null)
        {
            animator.SetBool(boolFall, false);
            animator.SetBool(boolLand, true);
        }

        DOTween.Kill(myRigidbody2D.transform);
        myRigidbody2D.transform.localScale = Vector2.one;
    }

    private void HandleScaleLand()
    {
        if (animator != null)
        {
            animator.SetBool(boolLand, true);
        }

        myRigidbody2D.transform.DOScaleY(landScaleY, animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(ease);
        myRigidbody2D.transform.DOScaleX(landScaleX, animationDuration).SetLoops(2, LoopType.Yoyo).SetEase(ease);
    }

    private void CheckJumpApexAndFall()
    {
        if (myRigidbody2D == null || !_isAirborne || _isFalling)
            return;

        if (myRigidbody2D.linearVelocity.y < 0f)
        {
            _isFalling = true;
            if (animator != null)
            {
                animator.SetBool(boolFall, true);
            }
        }
    }

    public void DestroyMe()
    {
        Destroy(gameObject);
    }
}