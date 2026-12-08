using UnityEngine;

// Каталог об'єктів для екрана вибору: назва, префаб і превʼю.
[CreateAssetMenu(fileName = "PlaceableCatalog", menuName = "AR Tour/Placeable Catalog")]
public class PlaceableCatalog : ScriptableObject
{
    [System.Serializable]
    public class Entry
    {
        public string displayName;
        public PlaceableObject prefab;
        public Sprite preview;
    }

    [SerializeField] Entry[] entries;

    public int Count => entries.Length;

    public Entry Get(int index) => entries[index];
}
