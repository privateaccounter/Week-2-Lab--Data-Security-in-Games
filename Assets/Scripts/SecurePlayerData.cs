using UnityEngine;
using System;

[CreateAssetMenu(fileName = "SecurePlayerData", menuName = "Secure/SecurePlayerData")]
public class SecurePlayerData : ScriptableObject
{
    [TextArea(3, 10)]
    public string encryptedJson;

    [Serializable]
    public class PlayerData
    {
        public string playerName;
        public int level;
        public int gold;
    }

    public void SetPlayerData(PlayerData data, string password)
    {
        string json = JsonUtility.ToJson(data);
        encryptedJson = SimpleAes.Encrypt(json, password);
    }

    public PlayerData GetPlayerData(string password)
    {
        if (string.IsNullOrEmpty(encryptedJson))
            return null;

        try
        {
            string json = SimpleAes.Decrypt(encryptedJson, password);
            return JsonUtility.FromJson<PlayerData>(json);
        }
        catch
        {
            return null;
        }
    }
}
