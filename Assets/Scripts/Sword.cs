using UnityEngine;

public class Sword : MonoBehaviour
{
    [SerializeField] private WeaponData weaponData;

    private void Update()
    {
        Debug.Log(weaponData.weaponName + " damage is " + weaponData.damage);
    }
}
