using UnityEngine;
using System.Collections;
public class PDHitbox : MonoBehaviour
{
   public GameObject player; 
   public float PDTime = 0.5f;
    private PlayerController trigger;
 bool hasCollided = true;
    void OnTriggerEnter2D(Collider2D other)
    {
       
       
        if (other.CompareTag("Enemy"))
        {
            hasCollided = true;
             Debug.Log("Perfect dodge triggered");

        }
        else{
            hasCollided = false;
             
             
        }
    }

   
   private IEnumerator dodgeTimer()
    {
        Transform PDtransform = transform;
        GunSystem gunSystemAmmmo = player.GetComponent<GunSystem>();
        Debug.Log("Perfect dodge time is " + PDTime + " seconds.");
       
        yield return new WaitForSeconds(PDTime);
        if(hasCollided == true )
        {
            
            gunSystemAmmmo.infiniteAmmo();
            PDtransform.position = new Vector2(1000,1000);
        }
        else{
            Debug.Log("Perfect dodge not triggered");
            PDtransform.position = new Vector2(1000,1000);
        }
        // Reactivate the power-up's components instead of the entire GameObject
        
       


        Debug.Log("End of Perfect dodge timer");
    }
    public void Start()
    {
        trigger = player.GetComponent<PlayerController>();
        if(trigger.returnInput() == true ){
        StartCoroutine(dodgeTimer());
         Debug.Log("Space was pushed ");
        }
        else{
             Debug.Log("Space wasnt pushed");
        }
    }
}