using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LeDuel
{
    /// <summary>
    /// Petit composant de bouton pour les images de l'UI : clic, survol (léger grossissement)
    /// et une échelle de base que le jeu peut changer (carte sélectionnée = plus grosse).
    /// </summary>
    public sealed class DuelClickable : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public Action OnClick;
        public bool Interactable = true;
        public float BaseScale = 1f;
        public float HoverScale = 1.04f;

        private bool _hover;

        public void OnPointerEnter(PointerEventData e) { _hover = true; }
        public void OnPointerExit(PointerEventData e) { _hover = false; }

        public void OnPointerClick(PointerEventData e)
        {
            if (e.button != PointerEventData.InputButton.Left) return;
            if (Interactable && OnClick != null) OnClick();
        }

        private void OnDisable()
        {
            _hover = false;
            transform.localScale = Vector3.one * BaseScale;
        }

        private void Update()
        {
            float target = BaseScale * (_hover && Interactable ? HoverScale : 1f);
            float s = Mathf.Lerp(transform.localScale.x, target, 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime));
            transform.localScale = new Vector3(s, s, 1f);
        }
    }
}
