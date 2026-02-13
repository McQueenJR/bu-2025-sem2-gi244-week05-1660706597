using UnityEngine;

public class HealthV2 : MonoBehaviour
{

    public int maxhp = 100;
    private int accumDamge = 0;
    public void TakeDamage(int damage)
    {
        accumDamge += damage;
        if (accumDamge >= maxhp)
        {
            Destroy(gameObject);
        }
    }
}
