using UnityEngine;


public class ItemCollectableHeart : ItemCollectableBase
{
    public HealthBase healthBase;
    public SOInt healAmount;

    protected override void OnCollect()
    {
         
        
        ItemManager.Instance.AddHeart();
        base.OnCollect();
        HealPlayer();
 
    }

    private void HealPlayer()
    {
        
        GameObject playerObject = GameObject.FindGameObjectWithTag(compareTag);
        if (playerObject == null)
            return;

        HealthBase health = playerObject.GetComponent<HealthBase>();
        if (health != null)
        {
            health.Heal(healAmount.value);
        }
    }

}
