using UnityEngine;

public enum UpgradeType
{
    Damage,
    FireRate,
    MoveSpeed,
    MaxHealthAndHeal
}

[CreateAssetMenu(fileName = "NewUpgradeData", menuName = "CoreSurvival/Upgrade Data")]
public class UpgradeDataSO : ScriptableObject
{
    public string upgradeName = "+Damage";
    [TextArea] public string description = "Menambah damage tembakan +10";
    public UpgradeType upgradeType = UpgradeType.Damage;
    public float value = 10f;
    public Color cardColor = new Color(0.15f, 0.25f, 0.4f, 1f);
}