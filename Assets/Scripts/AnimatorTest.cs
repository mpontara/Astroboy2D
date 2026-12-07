using UnityEngine;

public class AnimatorTest : MonoBehaviour
{
    public Animator animator;

    public KeyCode KeyToTrigger = KeyCode.A;
    public KeyCode KeyToExit = KeyCode.S;
    public string triggerToPlay = "Fly";

    private void OnValidate()
    {
        if(animator == null) animator = GetComponent<Animator>();
    }

    void Update()
    {
        // logica para trocar usando a mesma tecla
        if(Input.GetKeyDown(KeyToTrigger))
        {
            animator.SetBool(triggerToPlay, !animator.GetBool(triggerToPlay));
        }

        //if(Input.GetKeyDown(KeyToTrigger))
        //{
        //   //animator.SetTrigger(triggerToPlay);
        //    animator.SetBool(triggerToPlay, true);
        //}
        //else if (Input.GetKeyDown(KeyToExit))
        //{
        //    animator.SetBool(triggerToPlay, false);
        //}
    }
}
