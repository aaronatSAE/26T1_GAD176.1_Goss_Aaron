using UnityEngine;

public class GlobalSettings : MonoBehaviour
{
    public static bool isDebugModeOn = false;

    private void Start()
    {
        isDebugModeOn = true;
    }
}
