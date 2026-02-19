using UnityEngine;

public class HealthV1 : MonoBehaviour
{
    public int hp = 100;
    public int shield = 60;

    public void TakeDamage(int damage)
    {
              //ให้โล่รับดาเมจก่อน
        if (shield > 0)
        {
            if (damage <= shield)
            {
                // โล่ยังพอรับดาเมจได้หมด
                shield -= damage;
                damage = 0;
            }
            else
            {
                // โล่ไม่พอรับหมด โล่แตก
                damage -= shield;
                shield = 0;
            }
        }

                // ถ้ายังเหลือดาเมจ ค่อยลดเลือด
        if (damage > 0)
        {
            hp -= damage;

            if (hp <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}