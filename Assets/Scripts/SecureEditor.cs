using UnityEngine;

public class SecureEditor : MonoBehaviour
{
    public SecurePlayerData[] secureObjects;
    public AccessController accessController;

    private SecurePlayerData currentObject;
    private SecurePlayerData.PlayerData currentData;

    private string passwordInput = "";
    private bool enteringPassword = false;
    private bool unlocked = false;


    //Initalize the objects so I don't rip my hair out
    void Start()
    {
        foreach (var obj in secureObjects)
        {
            //if none then create some
            if (string.IsNullOrEmpty(obj.encryptedJson))
            {
                var initialData = new SecurePlayerData.PlayerData
                {
                    playerName = "Default",
                    level = 1,
                    gold = 0
                };

                obj.SetPlayerData(initialData, accessController.adminPassword);
            }
        }
    }

    void Update()
    {
        // Select object with numeric keys 1–3
        if (!enteringPassword && !unlocked)
        {
            for (int i = 0; i < secureObjects.Length && i < 3; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    currentObject = secureObjects[i];
                    Debug.Log("Selected: " + currentObject.name);
                    return;
                }
            }
        }

        //In it goes!
        if (Input.GetKeyDown(KeyCode.P) && currentObject != null && !unlocked)
        {
            Debug.Log("Enter password, then press Enter:");
            passwordInput = "";
            enteringPassword = true;
            return;
        }

        //The Kick is good!
        if (enteringPassword)
        {
            ReadPasswordInput();
            return;
        }

        if (!unlocked)
            return;

        //To change data, press these (WRITE THEM DOWN)
        if (Input.GetKeyDown(KeyCode.N))
        {
            currentData.playerName = "ChangedName";
            Debug.Log(currentObject.name + " -> Name changed to: " + currentData.playerName);
            SaveChanges();
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            currentData.level++;
            Debug.Log(currentObject.name + " -> Level increased to: " + currentData.level);
            SaveChanges();
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            currentData.gold += 100;
            Debug.Log(currentObject.name + " -> Gold increased to: " + currentData.gold);
            SaveChanges();
        }
    }


    //god please work
    void ReadPasswordInput()
    {
        //When finished hit enter
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            enteringPassword = false;
            TryUnlock();
            return;
        }

        //In case you are stupid
        if (Input.GetKeyDown(KeyCode.Backspace) && passwordInput.Length > 0)
        {
            passwordInput = passwordInput.Substring(0, passwordInput.Length - 1);
            return;
        }

        // Letters A–Z (Internationally useless)
        for (KeyCode k = KeyCode.A; k <= KeyCode.Z; k++)
        {
            if (Input.GetKeyDown(k))
            {
                bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                passwordInput += shift ? k.ToString() : k.ToString().ToLower();
                return;
            }
        }

        // Numbers 0–3 (top row + keypad)
        for (int i = 0; i <= 3; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha0 + i) ||
                Input.GetKeyDown(KeyCode.Keypad0 + i))
            {
                passwordInput += i.ToString();
                return;
            }
        }
    }


    //THE ACTUAL POINT OF THE ASSIGNMENT!!!!!!!!! WOOOOOOOOOOOOOOO!
    void TryUnlock()
    {
        bool loginSuccess = accessController.TryLogin(passwordInput);

        if (!loginSuccess)
        {
            Debug.Log("Incorrect password.");
            return;
        }

        currentData = currentObject.GetPlayerData(passwordInput);

        if (currentData == null)
        {
            Debug.Log("Decryption failed.");
            return;
        }

        unlocked = true;

        Debug.Log("Unlocked " + currentObject.name);
        Debug.Log("Name: " + currentData.playerName);
        Debug.Log("Level: " + currentData.level);
        Debug.Log("Gold: " + currentData.gold);
    }


    //SAVE SO I CAN BE DONE.
    void SaveChanges()
    {
        currentObject.SetPlayerData(currentData, passwordInput);
        Debug.Log("Saved and encrypted.");
    }
}
