using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow.List
{
    [CreateAssetMenu(fileName = "StylesDatabase", menuName = "Data/Core/Editor/List Styles Database", order = 2)]
    public class BrickListStylesDatabase : ScriptableObject
    {
        [SerializeField] List<BrickCustomListStyle> styles;

        [BrickButton]
        private void AddDefaultStyle()
        {
            BrickCustomListStyle style = new BrickCustomListStyle();
            style.SetDefaultStyleValues();
            styles.Add(style);
        }

        public BrickCustomListStyle GetStyle(int index)
        {
            return styles[Mathf.Clamp(index, 0, styles.Count - 1)];
        }
    }

}
