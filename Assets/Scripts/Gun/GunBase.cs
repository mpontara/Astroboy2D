using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class GunBase : MonoBehaviour
{
    public ProjectileBase prefabProjectile;
    public AudioRandomPlayAudioClips randomShoot;

    public Transform positionToShoot;
    public float timeBetweenShoot = .3f;

    private Coroutine _currentCoroutine;

    public Transform playerSideReference;

    private void Awake()
    {
        playerSideReference = GetComponentInParent<Player>().gameObject.transform;
    }


    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.S))
        {
            _currentCoroutine = StartCoroutine(StartShoot());
        }
        else if(Input.GetKeyUp(KeyCode.S))
        {
            if(_currentCoroutine != null) 
                StopCoroutine(_currentCoroutine);
        }
        
    }

    IEnumerator StartShoot()
    {
        while(true)
        {
            Shoot();
            yield return new WaitForSeconds(timeBetweenShoot);
        }
    }

    public void Shoot()
    {
        if(randomShoot != null) randomShoot.PlayRandom();

        var projectile = Instantiate(prefabProjectile);
        projectile.transform.position = positionToShoot.position;
        projectile.side = playerSideReference.transform.localScale.x;

    }
}
