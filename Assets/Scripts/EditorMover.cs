using UnityEngine;

namespace DefaultNamespace
{
    [RequireComponent(typeof(PositionSaver))]
    public class EditorMover : MonoBehaviour
    {
        private PositionSaver _save;
        private float _currentDelay;

        //todo comment: Что произойдёт, если _delay > _duration?
        //Ответ: Если _delay > _duration, то запись позиций не произойдёт ни разу, так как первая проверка _duration <= 0f 
        //сработает раньше, чем _currentDelay достигнет нуля. Ошибки не будет, но запись окажется бесполезной.
        //Также стоит отметить, что даже если _delay чуть меньше _duration, записей будет очень мало (1-2), 
        //что может быть недостаточно для плавного воспроизведения движения.
        [SerializeField]
        [Range(0.2f, 1.0f)]
        private float _delay = 0.5f;
        [SerializeField]
        [Min(0.2f)]
        private float _duration = 5f;

        private void Start()
        {
            //todo comment: Почему этот поиск производится здесь, а не в начале метода Update?
            //Ответ: GetComponent() - это затратная операция, которая выполняет поиск по всем компонентам объекта.
            //В Start() она выполняется один раз при инициализации объекта, что эффективно.
            //Если бы мы поместили её в Update(), то поиск выполнялся бы каждый кадр (60+ раз в секунду),
            //что создавало бы лишнюю нагрузку на процессор и снижало производительность игры.
            _save = GetComponent<PositionSaver>();
            if (_save == null)
            {
                Debug.LogError("PositionSaver component not found!", this);
                enabled = false;
                return;
            }

            _save.Records.Clear();

            if (_duration <= _delay)
            {
                _duration = _delay * 5f;
                Debug.LogWarning($"Duration was less than delay. Auto-set to {_duration}", this);
            }

            Debug.Log($"EditorMover started. Duration: {_duration}s, Delay: {_delay}s");
        }

        private void Update()
        {
            _duration -= Time.deltaTime;
            if (_duration <= 0f)
            {
                enabled = false;
                Debug.Log($"<b>{name}</b> finished with {_save.Records.Count} records", this);
                return;
            }

            //todo comment: Почему не написать (_delay -= Time.deltaTime;) по аналогии с полем _duration?
            //Ответ: Потому что _delay - это константное значение интервала между записями (период), 
            //которое не должно изменяться. Мы используем _currentDelay как счётчик, который каждый раз 
            //сбрасывается до значения _delay после достижения нуля. Если бы мы изменяли сам _delay, 
            //то потеряли бы исходное значение интервала, и не могли бы его повторно использовать для сброса.
            //По сути, _duration - это таймер до окончания всего процесса, а _delay - это эталон интервала,
            //а _currentDelay - рабочий счётчик этого интервала.
            _currentDelay -= Time.deltaTime;
            if (_currentDelay <= 0f)
            {
                _currentDelay = _delay;
                _save.Records.Add(new PositionSaver.Data
                {
                    Position = transform.position,
                    //todo comment: Для чего сохраняется значение игрового времени?
                    //Ответ: Сохранение Time.time (игрового времени с момента запуска приложения) позволяет 
                    //в будущем при воспроизведении (ReplayMover) точно восстановить временные промежутки 
                    //между записанными позициями. Это важно, потому что движение объекта могло быть 
                    //неравномерным (ускорения, замедления, паузы), и простое линейное воспроизведение 
                    //между равномерными точками не передаст реальную динамику движения. 
                    //Благодаря Time.time мы можем воспроизвести движение с точной временной привязкой.
                    Time = Time.time,
                });
            }
        }
    }
}