using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Vector3 direction;
    public GameObject bullet;
    public Transform shootPoint;
    public BulletPoolManager poolManager;

    
    void Update()
    {

        if(Keyboard.current.leftArrowKey.isPressed)
        {
            transform.Translate(direction * Time.deltaTime);   
        } else if (Keyboard.current.rightArrowKey.isPressed)
        {
            transform.Translate(-direction * Time.deltaTime); 
        } 

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            var bullet = poolManager.GetBulletsFromPool();
            bullet.SetActive(true);
            bullet.GetComponent<Bullet>().StartBullet();
            bullet.transform.position = shootPoint.position;

        }
    }
}
