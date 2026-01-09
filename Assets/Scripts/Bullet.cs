using UnityEngine;

public class Bullet : MonoBehaviour
{

    public float timeToDestroy = 5f; //five seconds
    public string enemyTag = "Enemy"; 

 public Vector3 direction;
    
    public void StartBullet()
    {
        Invoke(nameof(FinishUsage), timeToDestroy);
    }
    void Update()
    {
        transform.Translate(direction * Time.deltaTime,Space.World);     
    }
    private void FinishUsage()
    {
        gameObject.SetActive(false);
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.tag == enemyTag)
        {
            Destroy(collision.gameObject);
            FinishUsage();
        }
        
    }
}
