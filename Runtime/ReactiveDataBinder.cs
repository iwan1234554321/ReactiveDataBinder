using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Notteam.ReactiveDataBinder
{
    public class ReactiveDataBinder : MonoBehaviour
    {
        private static Dictionary<string, ReactiveDataBind> _binds    = new Dictionary<string, ReactiveDataBind>();
        private static List<ReactiveDataBind>               _bindList = new List<ReactiveDataBind>();

        private static bool _stopUpdate;

        private static float DynamicDeltaTime
        {
            get
            {
                return Time.deltaTime;
            }
        }

        public static event Action<ReactiveDataBind, bool> OnAddOrRemoveBinds;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static async void Initialization()
        {
            Application.quitting += OnDeinitialize;

            while (!_stopUpdate)
            {
                OnUpdate();

                await Task.Delay(TimeSpan.FromSeconds(DynamicDeltaTime));
            }
        }

        private static void OnUpdate()
        {
            try
            {
                for (var i = 0; i < _bindList.Count; i++)
                {
                    var bind = _bindList[i];

                    bind.OnUpdate();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[ERROR BIND] : {e} : STACK TRACE {StackTraceUtility.ExtractStackTrace()}");
            }
        }

        private static void OnDeinitialize()
        {
            _stopUpdate = true;

            _binds.Clear();
            _bindList.Clear();

            Application.quitting -= OnDeinitialize;
        }

        public static void AddBind(ReactiveDataBind bind)
        {
            if (Application.isPlaying)
            {
                if (!_binds.ContainsKey(bind.ID))
                {
                    _binds.Add(bind.ID, bind);
                    _bindList.Add(bind);

                    OnAddOrRemoveBinds?.Invoke(bind, true);
                }
            }
        }

        public static void RemoveBind(ReactiveDataBind bind)
        {
            if (Application.isPlaying)
            {
                if (_binds.ContainsKey(bind.ID))
                {
                    _binds.Remove(bind.ID);
                    _bindList.Remove(bind);

                    OnAddOrRemoveBinds?.Invoke(bind, false);
                }
            }
        }

        public static void RemoveBind(object data, string dataMember, string groupID = null)
        {
            if (Application.isPlaying)
            {
                var id = $"{data} {data.GetHashCode()} {dataMember} {groupID}";

                if (_binds.TryGetValue(id, out var bind))
                {
                    _binds.Remove(id);
                    _bindList.Remove(bind);

                    OnAddOrRemoveBinds?.Invoke(bind, false);
                }
            }
        }

        public static void RemoveBindsByGroup(string groupID)
        {
            if (Application.isPlaying)
            {
                for (var i = _bindList.Count - 1; i >= 0; i--)
                {
                    var bind = _bindList[i];

                    if (bind.GroupID == groupID)
                    {
                        RemoveBind(bind);
                    }
                }
            }
        }
    }
}