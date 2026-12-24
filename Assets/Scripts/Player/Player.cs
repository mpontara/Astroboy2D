using DG.Tweening;
using UnityEngine;

public class Player : MonoBehaviour
{
    //public Animator animator;
    public Rigidbody2D myRigidbody2D;
    public HealthBase _healthBase;

    [Header("SO Player Setup")]
    public SOPlayerSetup SOPlayerSetup;

    private Animator _currentPlayer;
    private float _currentSpeed;
    private bool _isAirborne = true;
    private bool _isFalling = false;

    public ParticleSystem jumpVFX;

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

        _currentPlayer = Instantiate(SOPlayerSetup.player, transform);
    }

    private void OnDestroy()
    {
        if (_healthBase != null)
        {
            _healthBase.OnKill -= OnPlayerKill;
        }
    }

    private void OnPlayerKill()
    {
        if (_healthBase != null)
        {
            _healthBase.OnKill -= OnPlayerKill;
        }

        if (_currentPlayer != null && SOPlayerSetup != null)
        {
            _currentPlayer.SetTrigger(SOPlayerSetup.triggerDeath);
        }
    }

    private void Update()
    {
        if (SOPlayerSetup == null)
            return;

        HandleMovement();
        HandleJump();
        CheckJumpApexAndFall();
    }

    private void HandleMovement()
    {
        if (myRigidbody2D == null)
            return;

        bool isRunning = Input.GetKey(KeyCode.LeftControl);
        _currentSpeed = isRunning ? SOPlayerSetup.speedRun : SOPlayerSetup.speed;

        if (_currentPlayer != null)
        {
            _currentPlayer.speed = isRunning ? 2f : 1f;
        }

        float nextX = myRigidbody2D.linearVelocity.x;
        bool isMoving = false;

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            nextX = -_currentSpeed;
            isMoving = true;

            if (!Mathf.Approximately(transform.localScale.x, -1f))
            {
                transform.DOScaleX(-1f, SOPlayerSetup.AnimationDuration);
            }
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            nextX = _currentSpeed;
            isMoving = true;

            if (!Mathf.Approximately(transform.localScale.x, 1f))
            {
                transform.DOScaleX(1f, SOPlayerSetup.AnimationDuration);
            }
        }
        else
        {
            nextX = Mathf.MoveTowards(nextX, 0f, SOPlayerSetup.friction.x * Time.deltaTime);
        }

        myRigidbody2D.linearVelocity = new Vector2(nextX, myRigidbody2D.linearVelocity.y);

        if (_currentPlayer != null)
        {
            _currentPlayer.SetBool(SOPlayerSetup.boolRun, isMoving);
        }
    }

    private void HandleJump()
    {
        if (myRigidbody2D == null)
            return;

        if (Input.GetKeyDown(KeyCode.Space) && !_isAirborne)
        {
            myRigidbody2D.linearVelocity = new Vector2(myRigidbody2D.linearVelocity.x, SOPlayerSetup.forceJump);
            _isAirborne = true;
            _isFalling = false;

            DOTween.Kill(transform);
            transform.localScale = Vector3.one;
            HandleScaleJump();
            PlayeJumpVFX();
            

            if (_currentPlayer != null)
            {
                _currentPlayer.SetBool(SOPlayerSetup.boolFall, false);
                _currentPlayer.SetBool(SOPlayerSetup.boolLand, false);
                _currentPlayer.SetBool(SOPlayerSetup.boolJump, true);
            }
        }
        else if (_currentPlayer != null)
        {
            _currentPlayer.SetBool(SOPlayerSetup.boolJump, false);
        }
    }

    private void PlayeJumpVFX()
    {
        //if(jumpVFX != null) jumpVFX.Play();
        VFXmanager.Instance.PlayVFXbyType(VFXmanager.VFXtype.JUMP, transform.position);
    }

    private void HandleScaleJump()
    {
        transform
            .DOScaleY(SOPlayerSetup.JumpScaleY, SOPlayerSetup.AnimationDuration)
            .SetLoops(2, LoopType.Yoyo)
            .SetEase(SOPlayerSetup.ease);

        transform
            .DOScaleX(SOPlayerSetup.JumpScaleX, SOPlayerSetup.AnimationDuration)
            .SetLoops(2, LoopType.Yoyo)
            .SetEase(SOPlayerSetup.ease);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_isAirborne)
            return;

        _isAirborne = false;
        _isFalling = false;

        DOTween.Kill(transform);
        transform.localScale = Vector3.one;

        if (SOPlayerSetup != null)
        {
            HandleScaleLand();
        }

        if (_currentPlayer != null && SOPlayerSetup != null)
        {
            _currentPlayer.SetBool(SOPlayerSetup.boolFall, false);
        }
    }

    private void HandleScaleLand()
    {
        if (_currentPlayer != null)
        {
            _currentPlayer.SetBool(SOPlayerSetup.boolLand, true);
        }

        transform
            .DOScaleY(SOPlayerSetup.LandScaleY, SOPlayerSetup.AnimationDuration)
            .SetLoops(2, LoopType.Yoyo)
            .SetEase(SOPlayerSetup.ease);

        transform
            .DOScaleX(SOPlayerSetup.LandScaleX, SOPlayerSetup.AnimationDuration)
            .SetLoops(2, LoopType.Yoyo)
            .SetEase(SOPlayerSetup.ease);
    }

    private void CheckJumpApexAndFall()
    {
        if (myRigidbody2D == null || !_isAirborne || _isFalling)
            return;

        if (myRigidbody2D.linearVelocity.y < 0f)
        {
            _isFalling = true;
            if (_currentPlayer != null)
            {
                _currentPlayer.SetBool(SOPlayerSetup.boolFall, true);
            }
        }
    }

    public void DestroyMe()
    {
        Destroy(gameObject);
    }
}