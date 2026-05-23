using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Keys", menuName = "Scriptable Objects/Keys")]

[System.Serializable]
public class Key
{
    public char key;
    public GameObject PrefabKey;
}
public class Keys : ScriptableObject
{
    public List<Key> keys;
}
