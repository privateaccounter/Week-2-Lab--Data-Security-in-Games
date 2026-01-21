using UnityEngine;

public class AccessController : MonoBehaviour
{
    public string adminPassword = "dev";

    public bool TryLogin(string input)
    {
        if (input == adminPassword)
        {
            Debug.Log("Login successful.");
            return true;
        }
        else
        {
            Debug.Log("Incorrect password.");
            return false;
        }
    }
}
