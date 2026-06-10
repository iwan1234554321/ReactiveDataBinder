using System;
using UnityEngine;
using UnityEngine.UI;

namespace Notteam.ReactiveDataBinder
{
    /// <summary>
    /// Пример использования ReactiveDataBinder
    /// </summary>
    public class Sample : MonoBehaviour
    {
        /// <summary>
        /// Примерная структура данных для привязки
        /// </summary>
        [Serializable]
        public class SampleData
        {
            [SerializeField] private int count;

            public int Count { get => count; private set => count = value; }
        }

        [SerializeField] private SampleData data;
        [Space]
        [SerializeField] private Text textCount;

        private string _changedText;

        private Action<int> onChangedText;

        private void OnEnable()
        {
            _changedText = textCount.text;

            // Пример реализации привязки данных и обработке реакции изменения данных
            ReactiveDataBinder.AddBind(new ReactiveDataBindProperty<int>(data, nameof(data.Count), (bind) =>
            {
                bind.SetValueInitialized((value) =>
                {
                    textCount.text = $"{value}";
                });

                bind.SetValue((value) =>
                {
                    textCount.text = $"{value}";
                });

                // Если нам нужна поддержка двухстороннего общения данных
                // (Не обязательно использовать, обычно хватает SetValueInitialized и SetValue)
                bind.GetValue(ref onChangedText);
            }));
        }

        private void Update()
        {
            // Тестовый код для поддержки обратного вызова на измененение данных текста
            if (_changedText != textCount.text)
            {
                var parsedValue = int.TryParse(textCount.text, out var result) ? result : 0;

                onChangedText?.Invoke(parsedValue);

                _changedText = textCount.text;
            }
        }

        private void OnDisable()
        {
            // Удаление привязки для оптимизации и предотвращения реакции данных на какие-либо незапланированные изменения
            ReactiveDataBinder.RemoveBind(data, nameof(data.Count));
        }
    }
}
