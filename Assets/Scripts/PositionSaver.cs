using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DefaultNamespace
{
    public class PositionSaver : MonoBehaviour
    {
        [Serializable]
        public struct Data
        {
            public Vector3 Position;
            public float Time;
        }

        [SerializeField] // Добавляем для сохранения
        [ReadOnly]
        [Tooltip("Для заполнения этого поля воспользуйтесь контекстным меню в инспекторе и командой 'Create File'")]
        private TextAsset _json;

        [SerializeField]
        [HideInInspector]
        private List<Data> records = new List<Data>(10);

        public List<Data> Records
        {
            get => records;
            private set => records = value;
        }

        private void Awake()
        {
            //todo comment: Что будет, если в теле этого условия не сделать выход из метода?
            //Ответ: Если не сделать выход из метода (return), то выполнение продолжится дальше,
            //и будет вызван JsonUtility.FromJsonOverwrite(_json.text, this).
            //Но поскольку _json == null, попытка обратиться к _json.text вызовет NullReferenceException,
            //что приведёт к крашу игры. Return здесь необходим для безопасного выхода из метода
            //при обнаружении ошибки, чтобы предотвратить дальнейшее выполнение кода с некорректными данными.
            if (_json == null)
            {
                Debug.LogError("Please, create TextAsset and add in field _json. Use context menu 'Create File'", this);
                enabled = false;
                return;
            }

            JsonUtility.FromJsonOverwrite(_json.text, this);
            //todo comment: Для чего нужна эта проверка (что она позволяет избежать)?
            //Ответ: Эта проверка позволяет избежать NullReferenceException при попытке работы со списком Records.
            //JsonUtility.FromJsonOverwrite десериализует JSON в текущий объект. Если в JSON-файле поле Records
            //отсутствует или равно null, то после десериализации Records останется null.
            //Создавая новый пустой список, мы гарантируем, что Records всегда будет инициализирован,
            //и последующие операции (например, Records.Add(), Records.Count, итерации) не вызовут ошибок.
            if (records == null)
                records = new List<Data>(10);

            Debug.Log($"PositionSaver initialized with {records.Count} records from {_json.name}");
        }

        private void OnDrawGizmos()
        {
            //todo comment: Зачем нужны эти проверки (что они позволяют избежать)?
            //Ответ: Эти проверки позволяют избежать ошибок при отрисовке Gizmos в редакторе.
            //Первая проверка (Records == null) предотвращает NullReferenceException, если список ещё не инициализирован.
            //Вторая проверка (Records.Count == 0) предотвращает выход за границы массива при обращении к data[0].
            //Без этих проверок, при попытке отрисовать Gizmos для объекта с пустым или неинициализированным списком,
            //Unity может выбросить исключение, что прервёт отрисовку сцены в редакторе.
            if (records == null || records.Count == 0) return;
            var data = records;
            var prev = data[0].Position;
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(prev, 0.3f);
            //todo comment: Почему итерация начинается не с нулевого элемента?
            //Ответ: Итерация начинается с индекса 1, потому что нулевой элемент уже обработан отдельно:
            //он используется как начальная точка (prev) для построения линий и отрисовки первой сферы.
            //В цикле мы соединяем каждую следующую точку с предыдущей (prev), чтобы нарисовать непрерывную линию.
            //Если бы мы начали с i = 0, то пытались бы соединить data[-1] (несуществующий элемент) с data[0],
            //что привело бы к ошибке. Такой подход позволяет эффективно рисовать линии между парами точек:
            //(0-1), (1-2), (2-3) и т.д., где 0 - это начальная точка, а каждая следующая соединяется с предыдущей.
            for (int i = 1; i < data.Count; i++)
            {
                var curr = data[i].Position;
                Gizmos.DrawWireSphere(curr, 0.3f);
                Gizmos.DrawLine(prev, curr);
                prev = curr;
            }
        }

#if UNITY_EDITOR
        [ContextMenu("Create File")]
        private void CreateFile()
        {
            //todo comment: Что происходит в этой строке?
            //Ответ: Эта строка создаёт новый пустой файл по указанному пути.
            //File.Create() создаёт или перезаписывает файл "Path.txt" в папке Assets проекта.
            //Метод возвращает FileStream, который представляет собой поток для записи данных в файл.
            //В данном случае файл создаётся пустым, без какого-либо содержимого.
            string filePath = Path.Combine(Application.dataPath, "Path.txt");
            string initialData = "{\"records\":[]}";
            File.WriteAllText(filePath, initialData);
            UnityEditor.AssetDatabase.Refresh();
            System.Threading.Thread.Sleep(100);
            string assetPath = "Assets/Path.txt";
            TextAsset textAsset = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(assetPath);

            if (textAsset != null)
            {
                _json = textAsset;
                UnityEditor.EditorUtility.SetDirty(this);
                UnityEditor.AssetDatabase.SaveAssets();
                UnityEditor.AssetDatabase.Refresh();
                Debug.Log($"File created and assigned to _json at path: {assetPath}", this);
                UnityEditor.Selection.activeObject = this;
            }
            else
            {
                Debug.LogError($"Failed to create or load file at {assetPath}", this);
            }
        }

        private void OnDestroy()
        {
            if (_json != null)
            {
                string json = JsonUtility.ToJson(this, true);
                string path = UnityEditor.AssetDatabase.GetAssetPath(_json);
                if (!string.IsNullOrEmpty(path))
                {
                    File.WriteAllText(path, json);
                    UnityEditor.AssetDatabase.Refresh();
                    Debug.Log($"Data saved to {path}", this);
                }
            }
        }
#endif
    }
}