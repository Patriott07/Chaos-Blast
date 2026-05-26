using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class QuestionStructure
{
    public string pertanyaan;
    public List<string> pilihanGanda;
    public string jawaban;

}

[CreateAssetMenu(fileName = "Questions", menuName = "Scriptable Objects/Questions")]
public class Questions : ScriptableObject
{
    public List<QuestionStructure> questions;
}
