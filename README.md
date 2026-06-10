# Reactive Data Binder (Zero-Boilerplate)

Легковесная реактивная система привязки данных (Data Binding) для Unity. Позволяет отслеживать изменения в обычных C#-классах без необходимости реализовывать `INotifyPropertyChanged`, наследоваться от `MonoBehaviour` или писать шаблонный (boilerplate) код событий.

## 🚀 Ключевые особенности

- **Отсутствие бойлерплейта:** Привязка к любому полю или свойству обычного `[Serializable]` C#-класса. Модели данных остаются чистыми.
- **Реактивные обновления:** Автоматический вызов колбэков при изменении наблюдаемого значения.
- **Мгновенная инициализация:** Поддержка колбэка `SetValueInitialized`, который срабатывает один раз при привязке с текущим значением (удобно для первичной настройки UI).
- **Групповое управление:** Возможность отвязать сразу несколько слушателей по `GroupID` (идеально для закрытия UI-панелей).
- **Независимый цикл обновлений:** Использует асинхронный `async/await` цикл, не требующий создания лишних `MonoBehaviour`-компонентов на сцене.
- **Безопасность типов:** Полностью дженерик API (`ReactiveDataBindProperty<T>`) с поддержкой оператора `nameof()` для безопасного рефакторинга.

## ⚙️ Как это работает (под капотом)

Вместо принудительного внедрения событий в модели данных, система использует подход **Dirty Checking через снапшоты состояния**:
1. При создании привязки система сериализует целевой объект данных в массив байтов (`byte[]`).
2. В фоновом цикле обновлений система создает новый снапшот байтов и сравнивает его с предыдущим.
3. **Оптимизация:** Если массивы байтов совпадают, дорогостоящая рефлексия не вызывается. Если обнаружены различия, система через Reflection проверяет, изменилось ли *конкретное привязанное свойство*.
4. Если свойство действительно изменилось, вызываются зарегистрированные колбэки, и снапшот обновляется.

## 💻 Пример использования

### 1. Модель данных (Plain C# Class)
Вам не нужно добавлять интерфейсы или наследовать классы Unity.

```csharp
using System;

[Serializable]
public class PlayerData
{
    public int Currency;
    public string PlayerName;
    public bool IsAlive;
}
```

### 2. Контроль данных

```csharp
using UnityEngine;
using Notteam.ReactiveDataBinder;

public class UIController : MonoBehaviour
{
    private PlayerData _playerData = new PlayerData 
    { 
        Currency = 100, 
        PlayerName = "Иван" 
    };

    private void Start()
    {
        // Привязка к свойству 'Currency' с использованием nameof для безопасности рефакторинга
        ReactiveDataBinder.AddBind(new ReactiveDataBindProperty<int>(_playerData, nameof(_playerData.Currency), (bind) =>
        {
            // Срабатывает один раз сразу при привязке с текущим значением
            bind.SetValueInitialized((currentValue) => 
            {
                Debug.Log($"[Init] Валюта: {currentValue}");
                UpdateUICurrency(currentValue);
            });

            // Срабатывает каждый раз при изменении значения
            bind.SetValue((newValue) => 
            {
                Debug.Log($"[Changed] Новая валюта: {newValue}");
                UpdateUICurrency(newValue);
            });
        }));
    }

    private void Update()
    {
        // Симуляция изменения данных (например, игрок заработал монеты)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _playerData.Currency += 50; 
            // ReactiveDataBinder автоматически обнаружит это и вызовет SetValue!
        }
    }

    private void OnDestroy()
    {
        // Очистка привязок при уничтожении объекта
        ReactiveDataBinder.RemoveBind(_playerData, nameof(_playerData.Currency));
    }

    private void UpdateUICurrency(int value)
    {
        // Обновление TextMeshPro или других UI-элементов
    }
}