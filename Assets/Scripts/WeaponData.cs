using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    public string weaponName = "Unnamed";

    public int damage;
    [SerializeField] private int attackSpeed;
}
