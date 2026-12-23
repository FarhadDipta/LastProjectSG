using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "CoreSurvival/Enemy Data")]
public class EnemyDataSO : ScriptableObject
{
    public string enemyName = "Chaser";
    public int maxHealth = 50;
    public float moveSpeed = 3f;
    public int contactDamage = 12;
    public int scoreValue = 100;
    public int expValue = 25;
    public float knockbackForce = 4f;
    [Range(0f, 1f)] public float medkitDropChance = 0.12f;
    public Color spriteColor = Color.red;
}