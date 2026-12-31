using UnityEngine;

public class ItemCollectableBase : MonoBehaviour
{
    public string compareTag = "Player";
    public float timeToHide = .1f;
    public ParticleSystem particleSystem;
    public GameObject graphicItem;
    public AudioSource audioSource;

    private void Awake()
    {
        gameObject.SetActive(true);
        //if(particleSystem != null) particleSystem.transform.SetParent(null);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.transform.CompareTag(compareTag))
        {
            Collect();
        }
    }
    private void HideObject()
    {   
        gameObject.SetActive(false);
    }

    protected virtual void Collect()
    {
        if(graphicItem != null) graphicItem.SetActive(false);
        Invoke(nameof(HideObject), timeToHide);
        OnCollect();
        
    }

    protected virtual void OnCollect()
    {
        if(particleSystem != null)
        {
            particleSystem.Play();
        }

        if(audioSource != null)
        {
            audioSource.Play();
        }
    }
}
