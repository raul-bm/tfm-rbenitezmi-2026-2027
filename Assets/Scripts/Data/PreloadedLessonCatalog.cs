using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LessonCatalog", menuName = "TFM/Catalogo de lecciones")]
public class PreloadedLessonCatalog : ScriptableObject
{
    public List<PreloadedLessonData> lessons = new List<PreloadedLessonData>();
}
