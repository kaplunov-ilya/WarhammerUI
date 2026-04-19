using UnityEngine;
using UnityEngine.UI;

namespace UI.Views.Elements
{
    public sealed class DragAndDropContainer : MonoBehaviour
    {
        [SerializeField] private Image _backgroundModificationImage;
        [SerializeField] private Image _iconModificationImage;
        [field: SerializeField] public RectTransform Rect { get; private set; }

        public void SetSprites(Color color, Sprite icon)
        {
            _backgroundModificationImage.color = color;
            _iconModificationImage.sprite = icon;
        }
    }
}