using dp32trans.AsmPaser;
using dp32trans.Models;

namespace dp32trans.Abstractions
{
    public interface ICodeGen
    {
        /// <summary>
        /// Сгенерировать команду АЛУ
        /// </summary>
        /// <param name="opCode">Код операции</param>
        /// <param name="r3">Регистр3</param>
        /// <param name="r1">Регистр1</param>
        /// <param name="r2i8">Регистр2 / байт (со знаком)</param>
        /// <returns>Адрес сгенерированной команды</returns>
        uint AluCmd(OpCodesAlu opCode, byte r3, byte r1, byte r2i8);

        /// <summary>
        /// Сгенерировать команду Load/Store
        /// </summary>
        /// <param name="opCode">Код операции</param>
        /// <param name="r3">Регистр3</param>
        /// <param name="r1">Регистр1</param>
        /// <param name="disp32">Смещение</param>
        /// <returns>Адрес начала команды</returns>
        uint MemCmd(OpCodesMem opCode, byte r3, byte r1, uint disp32);

        /// <summary>
        /// Сгенерировать команду Load/Store
        /// </summary>
        /// <param name="opCode">Код операции</param>
        /// <param name="r3">Регистр3</param>
        /// <param name="r1">Регистр1</param>
        /// <param name="i8">Смещение (+/-)</param>
        /// <returns>Адрес начала команды</returns>
        uint MemQuickCmd(OpCodesMemQuick opCode, byte r3, byte r1, sbyte i8);

        /// <summary>
        /// Длинный относительный переход по условию<br/>
        /// if (cond) PC = PC + disp32
        /// </summary>
        /// <param name="cond"></param>
        /// <param name="disp32"></param>
        /// <returns>Адрес начала команды</returns>
        uint BranchCmd(BranchCondition cond, int disp32);

        /// <summary>
        /// Короткий относительный переход по условию<br/>
        /// if (cond) PC = PC + i8
        /// </summary>
        /// <param name="cond"></param>
        /// <param name="i8"></param>
        /// <returns>Адрес начала команды</returns>
        uint BranchQuickCmd(BranchCondition cond, sbyte i8);

        /// <summary>
        /// Переход по индексу<br/>
        /// if (cond) PC = r1 + disp32
        /// </summary>
        /// <param name="cond"></param>
        /// <param name="r1"></param>
        /// <param name="disp32"></param>
        /// <returns>Адрес начала команды</returns>
        uint BranchIndexedCmd(BranchCondition cond, byte r1, uint disp32);

        /// <summary>
        /// Задать значение очередной ячейке
        /// </summary>
        /// <param name="value">Значение</param>
        /// <returns>Адрес ячейки</returns>
        uint SetValueToNext(int value);

        /// <summary>
        /// Задать значение очередной ячейке
        /// </summary>
        /// <param name="value">Значение</param>
        /// <returns>Адрес ячейки</returns>
        uint SetValueToNext(uint value);

        /// <summary>
        /// Задать значение в ячейку
        /// </summary>
        /// <param name="address">Адрес ячейки</param>
        /// <param name="value">Значение</param>
        void SetValue(uint address, int value);

        /// <summary>
        /// Задать значение в ячейку
        /// </summary>
        /// <param name="address">Адрес ячейки</param>
        /// <param name="value">Значение</param>
        void SetValue(uint address, uint value);

        /// <summary>
        /// Посмотреть следующий адрес (еще неиспользуемый)
        /// </summary>
        /// <returns>Адрес ячейки</returns>
        uint PeekNextAddress();
    }
}
