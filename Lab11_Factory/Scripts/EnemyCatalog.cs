using UnityEngine;

[CreateAssetMenu(menuName = "Lab11/Enemy Catalog")]
public class EnemyCatalog : ScriptableObject
{
    [System.Serializable]
    public class Entry
    {
        public string type;
        public GameObject prefab;
    }
    public Entry[] enemies;
}
