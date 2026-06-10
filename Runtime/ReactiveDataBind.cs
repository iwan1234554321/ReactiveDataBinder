using System;
using System.Reflection;
using UnityEngine;

namespace Notteam.ReactiveDataBinder
{
    [Serializable]
    public class ReactiveDataBind
    {
        protected object _dataObject;
        [SerializeField] protected string _dataObjectMemberName;

        [SerializeField] private string _id;
        [SerializeField] private string _groupID;

        public string ID
        {
            get
            {
                _id = $"{_dataObject} {_dataObject.GetHashCode()} {_dataObjectMemberName} {_groupID}";

                return _id;
            }
        }

        public string GroupID
        {
            get => _groupID;
        }

        /// <summary>
        /// Конструктор привязки
        /// </summary>
        /// <param name="dataObject">Объект данных</param>
        /// <param name="dataObjectMemberName">Член объекта данных</param>
        /// <param name="groupID">Дополнительный идентификатор, помогает создать множественную привязку к одним и тем же данным, если такой идентификатор уже существует</param>
        public ReactiveDataBind(object dataObject, string dataObjectMemberName, string groupID)
        {
            _dataObject           = dataObject;
            _dataObjectMemberName = dataObjectMemberName;
            _groupID              = groupID;
        }

        internal virtual void OnUpdate() { }
    }

    [Serializable]
    public class ReactiveDataBindProperty<T> : ReactiveDataBind
    {
        private byte[] _dataObjectByteArray;
        private object _dataObjectPropertyValue;

        private bool _settedValue;
        private bool _initialized;

        private Action<T> onSetValue;
        private Action<T> onSetValueInitialized;

        private Action<ReactiveDataBindProperty<T>> _bindAction;

        public ReactiveDataBindProperty(object dataObject, string dataObjectMemberName, string groupID = null) : base(dataObject, dataObjectMemberName, groupID)
        {
            UpdateDataObjectByteArray();
        }

        public ReactiveDataBindProperty(object dataObject, string dataObjectMemberName, Action<ReactiveDataBindProperty<T>> bindAction, string groupID = null) : base(dataObject, dataObjectMemberName, groupID)
        {
            _bindAction = bindAction;

            _bindAction?.Invoke(this);

            UpdateDataObjectByteArray();
        }

        private bool ChangedData()
        {
            var currentSourceByteArray = GetByteArray();

            var matchedCount = currentSourceByteArray.Length == _dataObjectByteArray.Length;
            var hasDifferences = false;

            for (var i = 0; i < currentSourceByteArray.Length; i++)
            {
                var currentSourceByte = currentSourceByteArray[i];
                var previousSourceByte = _dataObjectByteArray[i];

                if (!currentSourceByte.Equals(previousSourceByte))
                {
                    hasDifferences = true;

                    break;
                }
            }

            var changedDataObjectPropertyValue = false;

            if (hasDifferences)
            {
                var currentDataObjectPropertyValue = GetPropertyValue();

                changedDataObjectPropertyValue = !currentDataObjectPropertyValue.Equals(_dataObjectPropertyValue);
            }

            return (!matchedCount || hasDifferences) && changedDataObjectPropertyValue;
        }

        private void UpdateDataObjectByteArray()
        {
            _dataObjectByteArray     = GetByteArray();
            _dataObjectPropertyValue = GetPropertyValue();
        }

        private byte[] GetByteArray()
        {
            return ReactiveDataBindUtility.ObjectToByteArray(_dataObject);
        }

        private PropertyInfo GetProperty()
        {
            return _dataObject.GetType().GetProperty(_dataObjectMemberName, (BindingFlags)(-1));
        }

        #region Private Get/Set Values
        private void UpdateSetValueInitialized()
        {
            onSetValueInitialized?.Invoke((T)GetPropertyValue());
        }

        private void UpdateSetValue()
        {
            onSetValue?.Invoke((T)GetPropertyValue());
        }

        private void UpdateGetValue(T value)
        {
            if (value != null)
                SetPropertyValue(value);
        }
        #endregion

        protected object GetPropertyValue()
        {
            return _dataObject.GetType().GetProperty(_dataObjectMemberName, (BindingFlags)(-1)).GetValue(_dataObject);
        }

        protected void SetPropertyValue(object value)
        {
            _settedValue = true;

            GetProperty().SetValue(_dataObject, value);

            UpdateDataObjectByteArray();

            _settedValue = false;
        }

        internal override void OnUpdate()
        {
            if (!_initialized)
            {
                UpdateSetValueInitialized();

                _initialized = true;
            }

            if (ChangedData() && !_settedValue)
            {
                UpdateSetValue();

                UpdateDataObjectByteArray();
            }
        }

        #region Public Get/Set Values
        public void SetValueInitialized(Action<T> action)
        {
            onSetValueInitialized += action;
        }

        public void SetValue(Action<T> action)
        {
            onSetValue += action;
        }

        public void GetValue(ref Action<T> action)
        {
            action = UpdateGetValue;
        }
        #endregion
    }
}
