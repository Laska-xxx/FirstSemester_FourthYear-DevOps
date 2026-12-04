using System;
using System.Collections.Generic;
using Zenject;

namespace Controllers
{
    /// <summary>
    /// Резолвит экраны ЛЕНИВО (через DiContainer в момент Show/Hide), а не
    /// сразу при своём создании — иначе получается циклическая
    /// зависимость: любой контроллер, который в своём [Inject] Init()
    /// просит IScreenService, вызывал бы построение List&lt;IScreen&gt;
    /// прямо во время своего же конструирования, а тот пытался бы
    /// резолвить ЕГО ЖЕ повторно (Zenject падает с "Circular dependency
    /// detected"). Храним только типы — резолвим только когда реально
    /// нужно показать/скрыть экран (по клику, а не при старте).
    /// </summary>
    public class ScreenService : IScreenService
    {
        private readonly DiContainer _container;
        private readonly List<Type> _screenTypes;

        public ScreenService(DiContainer container, List<Type> screenTypes)
        {
            _container = container;
            _screenTypes = screenTypes;
        }

        public void Show<T>() where T : IScreen => Resolve<T>()?.Show();

        public void Hide<T>() where T : IScreen => Resolve<T>()?.Hide();

        public void ShowExclusive<T>() where T : IScreen
        {
            foreach (var type in _screenTypes)
            {
                var screen = (IScreen)_container.Resolve(type);
                if (type == typeof(T)) screen.Show();
                else screen.Hide();
            }
        }

        private T Resolve<T>() where T : IScreen
        {
            foreach (var type in _screenTypes)
                if (type == typeof(T))
                    return (T)_container.Resolve(type);
            return default;
        }
    }
}
