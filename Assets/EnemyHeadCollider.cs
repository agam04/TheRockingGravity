using UnityEngine;

public class EnemyHeadCollider : MonoBehaviour
{
    private EnemyController enemyController;
    
    void Start()
    {
        // 부모의 EnemyController 참조
        enemyController = GetComponentInParent<EnemyController>();

        if (enemyController) return;
        Debug.LogError("EnemyHeadCollider: Parent doesn't have EnemyController!");
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("여기냥렁니ㅓㄹㅇ니ㅏㅓㄹㅇ나ㅣㄹㅇ");
        Debug.Log(collision.collider.name);
        // Rock이 머리에 닿았을 때만 데미지 처리
        if (collision.gameObject.CompareTag("Rock"))
        {
            float rockVelocity = collision.relativeVelocity.magnitude;
            enemyController?.TakeRockDamage(rockVelocity);
            
            Debug.Log("Rock hit enemy HEAD!");
        }
    }
}