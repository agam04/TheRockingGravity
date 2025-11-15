using UnityEngine;

public class CleanPlayers : MonoBehaviour
{
    void Awake()
    {
        // 列出所有可能殘留的物件
        string[] targets =
        {
            
            "GravityManager",
            "Analytics",
            "DebugUpdater",
            "End Point",
            "EndPoint",
            "LevelRoot",
            "HUD",
            "EnemySpawner"
        };

        foreach (string name in targets)
        {
            GameObject obj = GameObject.Find(name);
            if (obj != null)
            {
                Debug.Log("Deleting persistent object: " + obj.name);
                Destroy(obj);
            }
        }
    }
}
