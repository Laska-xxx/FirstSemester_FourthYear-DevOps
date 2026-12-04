using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Data;

namespace Presentation.Views
{
    /// <summary>
    /// Одна клетка доски. Переиспользуется через пул в BoardView для любого
    /// размера поля (9x9/16x16/25x25) — при смене режима лишние клетки
    /// просто деактивируются, новые не создаются заново.
    ///
    /// Цвета больше не в инспекторе — приходят через ApplyTheme(...) из
    /// BoardView. Клетки создаются через обычный Instantiate() в пуле, а
    /// не через Zenject-контейнер, так что [Inject] сюда не долетит —
    /// BoardView, который сам нормально заинжектен, явно прокидывает
    /// тему в каждую клетку при постройке доски и при смене темы.
    /// </summary>
    public class CellView : MonoBehaviour
    {
        [SerializeField] private Image _background;
        [SerializeField] private TMP_Text _valueText;
        [SerializeField] private TMP_Text _notesText;
        [SerializeField] private Button _button;

        private ColorThemeSO _theme;

        public int Row { get; private set; }
        public int Col { get; private set; }

        // Подсветка строки/столбца/бокса, подсветка "той же цифры" и
        // признак неверно заполненной клетки — три НЕЗАВИСИМЫХ состояния,
        // но все тянут один и тот же _background.color. Храним флаги и
        // пересчитываем итоговый цвет из комбинации при любом изменении.
        private bool _isPeerHighlighted;
        private bool _isSameValueHighlighted;
        private bool _isError;

        public event Action<CellView> Clicked;

        private void Awake()
        {
            _button.onClick.AddListener(() => Clicked?.Invoke(this));
        }

        /// <summary>Вызывается BoardView при постройке доски и при смене темы.</summary>
        public void ApplyTheme(ColorThemeSO theme)
        {
            _theme = theme;
            ApplyBackgroundColor();
            // Цвет цифры (fixed/filled) перевыставится на ближайшем SetValue(...) —
            // BoardView вызывает ApplyTheme перед RenderFullBoard, так что
            // отдельно гадать тут isFixed не нужно.
        }

        /// <summary>Вызывается при построении/перестроении доски в BoardView.</summary>
        public void Initialize(int row, int col)
        {
            Row = row;
            Col = col;
        }

        /// <summary>
        /// isWrong — клетка сейчас содержит значение, не совпадающее с
        /// решением судоку (считается снаружи через board.IsCorrectValue
        /// каждый раз при отрисовке). Благодаря этому ошибка выражается
        /// не разовой анимацией, а постоянным состоянием — переживает
        /// любые последующие перерисовки доски, пока значение реально не
        /// сотрут или не заменят на верное.
        /// </summary>
        public void SetValue(int value, bool isFixed, bool isWrong)
        {
            _valueText.text = value == 0 ? string.Empty : value.ToString();
            _valueText.color = isFixed ? _theme.FixedDigitText : _theme.FilledDigitText;

            if (value != 0)
                _notesText.text = string.Empty;

            _isError = isWrong;
            ApplyBackgroundColor();
        }

        public void SetNotes(IEnumerable<int> notes)
        {
            _notesText.text = string.Join(" ", notes);
        }

        /// <summary>Подсветка строки/столбца/бокса выбранной клетки (лёгкий цвет).</summary>
        public void SetHighlighted(bool highlighted)
        {
            _isPeerHighlighted = highlighted;
            ApplyBackgroundColor();
        }

        /// <summary>Подсветка клеток с тем же значением, что в выбранной клетке (или самой выбранной, если она пуста).</summary>
        public void SetSameValueHighlight(bool highlighted)
        {
            _isSameValueHighlighted = highlighted;
            ApplyBackgroundColor();
        }

        /// <summary>
        /// Приоритет: ошибка перекрывает всё остальное (это самая важная
        /// обратная связь для игрока), дальше sameValueColor, потом
        /// обычная peer-подсветка.
        /// </summary>
        private void ApplyBackgroundColor()
        {
            if (_theme == null) return;

            Color target = _isError ? _theme.CellError
                : _isSameValueHighlighted ? _theme.CellSameValue
                : _isPeerHighlighted ? _theme.CellHighlight
                : _theme.CellBackground;

            _background.DOColor(target, 0.1f);
        }

        public void PlayCorrectFillAnimation()
        {
            transform.DOKill();
            transform.localScale = Vector3.one;
            transform.DOPunchScale(Vector3.one * 0.15f, 0.2f);
        }

        /// <summary>
        /// Только визуальное моргание — к моменту вызова SetValue(...,
        /// isWrong: true) уже должен был проставить _isError = true, так
        /// что по завершении моргания ApplyBackgroundColor корректно
        /// осядет обратно на errorColor, а не на предыдущий цвет.
        /// </summary>
        public void PlayMistakeAnimation()
        {
            transform.DOKill();
            transform.DOShakePosition(0.3f, strength: 5f);

            _background.DOKill();
            _background.DOColor(_theme.CellError, 0.15f)
                .SetLoops(2, LoopType.Yoyo)
                .OnComplete(ApplyBackgroundColor);
        }

        public void ResetVisual()
        {
            _background.DOKill();
            transform.DOKill();
            _isPeerHighlighted = false;
            _isSameValueHighlighted = false;
            _isError = false;
            if (_theme != null) _background.color = _theme.CellBackground;
            transform.localScale = Vector3.one;
        }
    }
}
