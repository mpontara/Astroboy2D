using UnityEngine;
using DG.Tweening;

[CreateAssetMenu]
public class SOPlayerSetup : ScriptableObject
{
    public Animator player;
    public SOString soStringName;

    [Header("Speed Setup")]
    public Vector2 friction = new Vector2(0.1f, 0f);
    public float speed = 5f;
    public float speedRun = 9f;
    public float forceJump = 30f;

    [Header("Animation Setup")]
    public float JumpScaleY = 1.5f;
    public float JumpScaleX = 0.7f;
    public float LandScaleY = 0.7f;
    public float LandScaleX = 1.5f;
    public float AnimationDuration = 0.1f;
    public Ease ease = Ease.OutBack;

    [Header("Animation Player")]
    public string boolRun = "Run";
    public string boolJump = "Jump";
    public string boolFall = "Fall";
    public string boolLand = "Land";
    public string triggerDeath = "Death";
  
}
