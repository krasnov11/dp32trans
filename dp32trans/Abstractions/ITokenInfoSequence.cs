namespace dp32trans.Abstractions
{
    public interface ITokenInfoSequence : ITokenInfo, IDisposable
    {
        /// <summary>
        /// Получить след токен в последовательности
        /// </summary>
        /// <returns></returns>
        Task<bool> NextAsync();

        /// <summary>
        /// Перейти к предыдущему токену (сделать предыдущий текущим).
        /// Если предыдущий вызов <see cref="NextAsync"/> был в игнорированием пробельных символов,
        /// то возврат на 2 токена (с учетом пробельного), иначе на один
        /// </summary>
        /// <returns>true - успешно перешли, false - предыдущего токена не сущестует</returns>
        bool MoveToPrev();

        /// <summary>
        /// Переход к началу последовательности
        /// </summary>
        void MoveToStart();
    }
}
