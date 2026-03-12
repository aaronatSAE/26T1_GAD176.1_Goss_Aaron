using UnityEngine;

[CreateAssetMenu(fileName = "BeamWeaponData", menuName = "Scriptable Objects/BeamWeaponData")]
public class BeamWeaponData : WeaponData
{
    [SerializeField] private float hitsPerSecond;
}
