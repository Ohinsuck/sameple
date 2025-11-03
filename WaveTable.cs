using UnityEngine;
using CardGameTutorial;

[CreateAssetMenu(fileName = "WaveTable", menuName = "Waves/Table")]
public class WaveTable : ScriptableObject
{
    [System.Serializable] public class Entry { public Card card; public int count = 1; }
    [System.Serializable] public class Wave { public Entry[] enemies; }

    public Wave[] waves; // 1~N 웨이브 정의
}
