namespace Core.Commands
{
    /// <summary>
    /// Команда над клеткой доски — используется UndoService для истории
    /// на 10 последних действий (без возможности "отменить отмену",
    /// согласно ГДД).
    /// </summary>
    public interface ICellCommand
    {
        void Execute();
        void Undo();
    }
}
