using System.Collections.ObjectModel;
using dp32trans.Abstractions;
using dp32trans.Models;

namespace dp32trans.AsmPaser
{
    public class AsmParser : IDisposable
    {
        private readonly Dictionary<string, Variable> _variables = new();
        private readonly Dictionary<string, uint> _marks = new();
        /// <summary>
        /// const value -> address
        /// </summary>
        private readonly Dictionary<int, uint> _intLiteralAddress = new();

        /// <summary>
        /// Псевдонимы регистров
        /// </summary>
        private readonly Dictionary<string, byte> _regAlias = new();

        /// <summary>
        /// ссылки на эти метки обрабатываются вконце
        /// </summary>
        private readonly Dictionary<string, List<uint>> _delayedMark = new();

        private readonly ITokenInfoSequence _tokenSeq;
        private readonly ICodeGen _codeGen;
        private readonly IDp32Logger _logger;
        private bool _hasError;

        public AsmParser(IScanner scanner, ICodeGen codeGen, IDp32Logger logger)
        {
            _tokenSeq = new TokenInfoSequence(
                            scanner ?? throw new ArgumentNullException(nameof(scanner)));

            _codeGen = codeGen ?? throw new ArgumentNullException(nameof(codeGen));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IReadOnlyDictionary<string, Variable> GetVariables() =>
            new ReadOnlyDictionary<string, Variable>(_variables);

        public IReadOnlyDictionary<string, uint> GetMarks() =>
            new Dictionary<string, uint>(_marks);

        public IReadOnlyDictionary<int, uint> GetIntLiterals() =>
            new Dictionary<int, uint>(_intLiteralAddress);

        private async Task<bool> FirstPassAsync()
        {
            // get int literals from code source

            var prevToken = Token.None;

            var codeFound = false;

            var result = await NextAsync();
            while (result)
            {
                if (codeFound)
                {
                    if (prevToken != Token.Dollar && _tokenSeq.Token == Token.Num)
                    {
                        var str = (prevToken == Token.Minus)
                            ? $"-{_tokenSeq.TokenValue}"
                            : _tokenSeq.TokenValue;

                        if (int.TryParse(str, out var i))
                        {
                            _intLiteralAddress[i] = 0;
                        }
                    }
                }
                else
                {
                    if (prevToken == Token.Dot 
                        && _tokenSeq.Token == Token.Id 
                        && _tokenSeq.TokenValue == Consts.Sections.Code)
                    {
                        codeFound = true;
                    }
                }

                prevToken = _tokenSeq.Token;

                result = await NextAsync();
            }
            
            return true;
        }

        public async Task<bool> SecondPassAsync()
        {
            // обнуление 
            _codeGen.AluCmd(
                OpCodesAlu.Xor,
                Consts.SpecRegisters.Zero,
                Consts.SpecRegisters.Zero,
                Consts.SpecRegisters.Zero);

            // 2 ячейки для команды перехода из начала за секцию данных
            var branchAddress = _codeGen.BranchIndexedCmd(BranchCondition.Jmp, Consts.SpecRegisters.Zero, 0);

            // сохранение констант, найденных на первом проходе
            foreach (var key in _intLiteralAddress.Keys.ToArray())
            {
                var i = _codeGen.SetValueToNext(key);
                _intLiteralAddress[key] = i;

                _logger.Info($"Constant '{key}' saved on address {i.AsHexCode()} ({i})");
            }

            var result = await DataSectionAsync();

            // перепрыгнули секцию данных
            _codeGen.SetValue(branchAddress + 1, (int)_codeGen.PeekNextAddress());

            if (!result || _hasError)
                return false;

            result = await CodeSectionAsync();
            if (!result || _hasError)
                return false;

            // обработка отложеных меток
            var notFoundMarks = new List<string>();
            foreach (var dm in _delayedMark)
            {
                if (!_marks.TryGetValue(dm.Key, out var address))
                {
                    notFoundMarks.Add(dm.Key);
                }
                else
                {
                    foreach (var dispAddress in dm.Value)
                    {
                        _logger.Info(
                            $"Process delayed mark '{dm.Key}': set disp32 value ({address.AsHexCode()} ({address})) in address {dispAddress.AsHexCode()} ({dispAddress})");
                        _codeGen.SetValue(dispAddress, (int)address);
                    }
                }
            }

            if (notFoundMarks.Count > 0)
            {
                _logger.Error($"Not found marks: {string.Join(", ", notFoundMarks)}");
                return false;
            }

            return true;
        }

        public async Task<bool> ParseAsync()
        {
            var result = await FirstPassAsync();
            if (!result)
                return false;

            _tokenSeq.MoveToStart();

            return await SecondPassAsync();
        }

        private void LogError(string message)
        {
            _logger.Error($"Line {_tokenSeq.TokenLine}, Pos {_tokenSeq.TokenPosInLine}. {message}");
            _hasError = true;
        }

        private async Task<bool> NextAsync(bool writeErrorIfNoData = false)
        {
            if (!await _tokenSeq.NextAsync())
            {
                if (writeErrorIfNoData)
                    LogError("Unexpected end of input");
                return false;
            }

            return true;
        }

        private async Task<bool> NextMustBeAsync(Token token)
        {
            if (!await NextAsync(true))
                return false;

            return MustBe(token);
        }

        private bool MustBe(Token token)
        {
            if (token != _tokenSeq.Token)
            {
                LogError($"Expected token is {token}, but actual is {_tokenSeq.Token} '{_tokenSeq.TokenValue}'");
                return false;
            }

            return true;
        }

        private bool MayBe(Token token)
        {
            return token == _tokenSeq.Token;
        }

        private async Task<bool> DataSectionAsync()
        {
            if (!await NextMustBeAsync(Token.Dot))
                return false;

            if (!await NextMustBeAsync(Token.Id))
                return false;

            if (_tokenSeq.TokenValue != Consts.Sections.Data)
            {
                LogError($"Expected section name is '{Consts.Sections.Data}', but actual is '{_tokenSeq.TokenValue}'");
                return false;
            }

            _logger.Info("Found data section");

            await VariablesAsync();

            return !_hasError;
        }

        private async Task VariablesAsync()
        {
            await VarDeclarationAsync();
            if (_hasError) return;

            while (!_hasError && await NextAsync())
            {
                if (!MayBe(Token.Comma))
                {
                    // вернули токен из последнего выполненного while (await NextAsync(false))
                    _tokenSeq.MoveToPrev();
                    return;
                }

                await VarDeclarationAsync();
                if (_hasError) return;
            }
        }

        private async Task VarDeclarationAsync()
        {
            var result = await NextAsync();
            if (!result) return;

            result = MayBe(Token.Id);
            if (!result)
            {
                _tokenSeq.MoveToPrev();
                return; // no vars
            }

            var varName = _tokenSeq.TokenValue;

            if (Consts.Commands.TryGetValue(varName!, out _))
            {
                LogError($"variable's name can't be '{varName}' (reserved word)");
                return;
            }

            if (_variables.TryGetValue(varName!, out _))
            {
                LogError($"Variable '{varName}' is already exist");
                return;
            }

            //_logger.Info($"Process variable '{varName}'");

            result = await NextAsync();
            if (!result) return;

            /////////////////////////////

            // var[len]

            int? len = null;
            if (MayBe(Token.LeftSquareBracket))
            {
                result = await NextMustBeAsync(Token.Num);
                if (!result) return;

                var lenStr = _tokenSeq.TokenValue;
                if (!int.TryParse(lenStr, out var initLen))
                {
                    LogError($"Length of array '{varName}' ({lenStr}) can't be present as int");
                    return;
                }

                len = initLen;

                if (initLen < 1)
                {
                    LogError($"Length of array '{varName}' ({lenStr}) can't be less than 1");
                    return;
                }

                result = await NextMustBeAsync(Token.RightSquareBracket);
                if (!result) return;

                result = await NextAsync();
                if (!result) return;
            }

            /////////////////////////////
            
            result = MayBe(Token.LeftBraces);
            if (!result)
            {
                // без инициализатора {}
                _tokenSeq.MoveToPrev();
                var address = _codeGen.SetValueToNext(0);

                var variable = new Variable(address, varName!, len ?? 1);
                _logger.Info(variable.ToString());
                _variables.Add(varName!, variable);

                --len;
            }
            else
            {
                // инициализация переменной/массива в скобках {}

                var initValues = new List<int>();

                var num = await MustBeSignNumAsync();
                if (num == null) return;

                initValues.Add(num.Value);

                // { num1 ...

                // add other numX
                while (await NextAsync())
                {
                    if (!MayBe(Token.Comma))
                    {
                        _tokenSeq.MoveToPrev(); // вернули токен из последнего выполненного while (await NextAsync(false))
                        break;
                    }

                    num = await MustBeSignNumAsync();
                    if (num == null) return;

                    initValues.Add(num.Value);
                }

                if (len != null && (len - initValues.Count) < 0)
                {
                    LogError($"Length of array '{varName}' ({len}) less than count of items in init list");
                    return;
                }

                // }

                result = await NextMustBeAsync(Token.RightBraces);
                if (!result) return;

                var address = _codeGen.SetValueToNext(initValues[0]);
                for (var i = 1; i < initValues.Count; i++)
                    _codeGen.SetValueToNext(initValues[i]);

                var variable = new Variable(address, varName!, len ?? initValues.Count);
                _logger.Info(variable.ToString());
                _variables.Add(varName!, variable);

                len -= initValues.Count;
            }

            // add other not initialized items
            while (len > 0)
            {
                _codeGen.SetValueToNext(0);
                --len;
            }
        }

        private async Task<bool> CodeSectionAsync()
        {
            if (!await NextMustBeAsync(Token.Dot))
                return false;

            if (!await NextMustBeAsync(Token.Id))
                return false;

            if (_tokenSeq.TokenValue != Consts.Sections.Code)
            {
                LogError($"Expected section name is '{Consts.Sections.Code}', but actual is '{_tokenSeq.TokenValue}'");
                return false;
            }

            _logger.Info("Found code section");

            // commandList
            while (!_hasError && await CommandAsync()) ;

            return !_hasError;
        }

        private async Task<string?> MayBeRegAliasAsync()
        {
            var result = await NextAsync();
            if (!result)
                return null;

            if (!MayBe(Token.Percent))
            {
                _tokenSeq.MoveToPrev();
                return null;
            }

            if (!await NextMustBeAsync(Token.Id))
                return null;

            var alias = _tokenSeq.TokenValue;
            if (SpacesBeforeToken)
            {
                LogError($"Unexpected id '{alias}'");
                return null;
            }

            return alias;
        }

        private async Task<bool> RegAliasDefAsync()
        {
            var alias = await MayBeRegAliasAsync();
            if (string.IsNullOrWhiteSpace(alias) || _hasError)
                return false;

            var reg = await MayBeRegisterAsync();
            if (_hasError)
                return false;

            if (reg == null)
            {
                LogError("Expected register");
                return false;
            }

            _regAlias[alias] = reg.Value;
            _logger.Info($"Register alias definition: %{alias} -> ${reg}");

            return true;
        }

        private async Task<bool> CommandAsync()
        {
            // метки
            while (await OneMarkAsync() || await RegAliasDefAsync()) ;
            if (_hasError)
                return false;

            var result = await NextAsync();
            if (!result) return false;

            if (!MustBe(Token.Id))
                return false;

            var cmdStr = _tokenSeq.TokenValue;

            if (!Consts.Commands.TryGetValue(cmdStr!, out var cmd))
            {
                LogError($"Unknown command '{cmdStr}'");
                return false;
            }

            if (cmd == AsmCommands.mov)
            {
                // перемещение
                return await MovCommandsAsync();
            }
            else if (cmd >= AsmCommands.jmp)
            {
                // команды переходов
                return await JumpCommandsAsync(cmd);
            }
            else if (cmd >= AsmCommands.add)
            {
                // АЛУ команды
                return await AluCommandAsync(cmd);
            }
            else
            {
                if (cmd != AsmCommands.nop)
                {
                    LogError($"Unsupported command '{cmdStr}'");
                    return false;
                }

                // command nop
                var i = _codeGen.AluCmd(OpCodesAlu.AddQuick,
                    Consts.SpecRegisters.Zero,
                    Consts.SpecRegisters.Zero,
                    0);

                _logger.Info($"Command 'nop' on address {i.AsHexCode()} ({i})");
                return true;
            }
        }

        private async Task<bool> AluCommandAsync(AsmCommands cmd)
        {
            if (!Consts.AluCommands.TryGetValue(cmd, out var opCode))
            {
                LogError($"There are no opCode for alu command '{opCode}'");
                return false;
            }

            var r3 = await MayBeArgumentAsync();
            if (_hasError)
                return false;

            if (r3 == null)
            {
                LogError("Expected register or variable, but not found");
                return false;
            }

            if (r3.ArgumentType == ArgumentType.IntValue)
            {
                LogError("Expected register or variable, but found int value");
                return false;
            }

            //--------------------------------------------------

            var result = await NextMustBeAsync(Token.Comma);
            if (!result)
                return false;

            var r1 = await MayBeArgumentAsync();
            if (_hasError)
                return false;

            if (r1 == null)
            {
                LogError("Expected register or variable or int");
                return false;
            }

            //--------------------------------------------------

            result = await NextMustBeAsync(Token.Comma);
            if (!result)
                return false;

            var r2 = await MayBeArgumentAsync();
            if (_hasError)
                return false;

            if (r2 == null)
            {
                LogError("Expected register or variable or int");
                return false;
            }

            _logger.Info($"{cmd} '{r3}', '{r1}', '{r2}'");

            return GenAluCommand(opCode, r3, r1, r2);
        }

        byte PrepareInputRegister(Argument arg, byte sysRegister)
        {
            byte resultRegister = 0;
            switch (arg.ArgumentType)
            {
                case ArgumentType.Register:
                    var rArg = arg.ToType<RegisterArgument>();
                    resultRegister = rArg.Num;
                    break;

                case ArgumentType.Variable:
                    var vArg = arg.ToType<VariableArgument>();
                    resultRegister = sysRegister;
                    GenerateCopyVarToReg(
                        vArg.Address,
                        vArg.Offset,
                        vArg.OffsetType,
                        resultRegister);
                    break;

                case ArgumentType.IntValue:
                    var iVar = arg.ToType<IntValueArgument>();
                    resultRegister = sysRegister;
                    GenerateCopyIntToReg(iVar.Value, resultRegister);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return resultRegister;
        }

        private bool GenAluCommand(OpCodesAlu opCode, Argument r3, Argument r1, Argument r2)
        {
            if (opCode > OpCodesAlu.LogicMask)
            {
                LogError($"Internal error. OpCode {opCode} is not supported");
                return false;
            }

            var r1reg = PrepareInputRegister(r1, Consts.SpecRegisters.R1);
            var r2reg = PrepareInputRegister(r2, Consts.SpecRegisters.R2);
            byte r3reg;
            uint adr;

            switch (r3.ArgumentType)
            {
                case ArgumentType.Register:
                    r3reg = r3.ToType<RegisterArgument>().Num;
                    adr = _codeGen.AluCmd(opCode, r3reg, r1reg, r2reg);
                    _logger.Info($"OpCode {opCode}, address of command: {adr.AsHexCode()} ({adr})");
                    return true;
                
                case ArgumentType.Variable:
                    r3reg = Consts.SpecRegisters.R3;

                    adr = _codeGen.AluCmd(opCode, r3reg, r1reg, r2reg);
                    _logger.Info($"OpCode {opCode}, address of command: {adr.AsHexCode()} ({adr})");

                    var r3var = r3.ToType<VariableArgument>();
                    GenerateCopyRegToVar(
                        r3reg,
                        r3var.Address,
                        r3var.Offset,
                        r3var.OffsetType);

                    return true;

                case ArgumentType.IntValue:
                    LogError($"{opCode}. r3 can't be literal");
                    return false;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private async Task<Argument?> MayBeArgumentAsync()
        {
            var reg = await MayBeRegisterAsync();
            if (_hasError)
                return null;

            if (reg != null)
                return new RegisterArgument(reg.Value);

            var regAlias = await MayBeRegAliasAsync();
            if (_hasError)
                return null;

            if (!string.IsNullOrWhiteSpace(regAlias))
            {
                if (!_regAlias.TryGetValue(regAlias, out var r))
                {
                    LogError($"Unknown register alias %{regAlias}");
                    return null;
                }

                _logger.Info($"Using register alias: %{regAlias} -> ${r}");
                return new RegisterArgument(r);
            }

            var variable = await MayBeVariableAsync();
            if (_hasError)
                return null;

            if (variable != null)
                return variable;

            var signValue = await MayBeSignNumAsync();
            if (_hasError)
                return null;

            if (signValue != null)
                return new IntValueArgument(signValue.Value);

            return null;
        }

        private async Task<VariableArgument?> MayBeVariableAsync()
        {
            var result = await NextAsync();
            if (!result) return null;

            if (!MayBe(Token.Id))
            {
                _tokenSeq.MoveToPrev();
                return null;
            }

            var varName = _tokenSeq.TokenValue;
            if (!_variables.TryGetValue(varName!, out var vi))
            {
                LogError($"Variable '{varName}' was not declared");
                return null;
            }

            // [
            // var[$r] + var[num]

            result = await NextAsync();
            if (!result)
                return new VariableArgument(varName!, vi.Address, 0, ArgumentOffsetType.Value);

            if (MayBe(Token.LeftSquareBracket))
            {
                // RegAlias
                var regAlias = await MayBeRegAliasAsync();
                if (_hasError)
                    return null;

                if (!string.IsNullOrWhiteSpace(regAlias))
                {
                    if (!_regAlias.TryGetValue(regAlias, out var r))
                    {
                        LogError($"Unknown register alias %{regAlias}");
                        return null;
                    }

                    _logger.Info($"Using register alias: %{regAlias} -> ${r}");

                    result = await NextMustBeAsync(Token.RightSquareBracket);
                    if (!result) return null;

                    return new VariableArgument(
                        varName!,
                        vi.Address,
                        r,
                        ArgumentOffsetType.Register);
                }

                // Reg
                var regNum = await MayBeRegisterAsync();
                if (_hasError)
                    return null;

                if (regNum != null)
                {
                    result = await NextMustBeAsync(Token.RightSquareBracket);
                    if (!result) return null;

                    return new VariableArgument(
                        varName!,
                        vi.Address,
                        regNum.Value,
                        ArgumentOffsetType.Register);
                }

                // Num
                result = await NextMustBeAsync(Token.Num);
                if (!result) return null;

                if (!uint.TryParse(_tokenSeq.TokenValue!, out var index))
                {
                    LogError($"Value {_tokenSeq.TokenValue} can't be index");
                    return null;
                }

                if (index >= vi.Length)
                {
                    LogError($"Value {_tokenSeq.TokenValue} can't be index for variable '{vi.Name}', once equal or greater than variable length ({vi.Length})");
                    return null;
                }

                result = await NextMustBeAsync(Token.RightSquareBracket);
                if (!result) return null;

                return new VariableArgument(
                    varName!,
                    vi.Address,
                    index,
                    ArgumentOffsetType.Value);
            }
            else
            {
                _tokenSeq.MoveToPrev();
            }

            // ]

            return new VariableArgument(varName!, vi.Address, 0, ArgumentOffsetType.Value); 
        }

        private async Task<byte?> MayBeRegisterAsync()
        {
            var result = await NextAsync();
            if (!result) return null;

            if (!MayBe(Token.Dollar))
            {
                _tokenSeq.MoveToPrev();
                return null;
            }

            result = await NextAsync();
            if (!result)
            {
                _tokenSeq.MoveToPrev();
                return null;
            }

            if (!MayBe(Token.Num) || SpacesBeforeToken)
            {
                _tokenSeq.MoveToPrev();
                _tokenSeq.MoveToPrev();
                return null;
            }

            if (!byte.TryParse(_tokenSeq.TokenValue!, out var regNum))
            {
                LogError($"Wrong register number '{_tokenSeq.TokenValue}', once is not a unsigned byte");
                return null;
            }

            if (regNum >= Consts.SpecRegisters.Zero)
            {
                LogError($"Wrong register number '{_tokenSeq.TokenValue}'. Register number must be from 0 to {Consts.SpecRegisters.Zero-1}");
                return null;
            }

            return regNum;
        }

        private async Task<bool> MovCommandsAsync()
        {
            var argTarget = await MayBeArgumentAsync();
            if (_hasError)
                return false;

            if (argTarget == null)
            {
                LogError("Expected register or variable, but not found");
                return false;
            }

            if (argTarget.ArgumentType == ArgumentType.IntValue)
            {
                LogError("Expected register or variable, but found int value");
                return false;
            }

            var result = await NextMustBeAsync(Token.Comma);
            if (!result)
                return false;

            var argFrom = await MayBeArgumentAsync();
            if (_hasError)
                return false;

            if (argFrom == null)
            {
                LogError("Expected register or variable or int");
                return false;
            }

            return GenerateMoveCommand(argTarget, argFrom);
        }

        private bool GenerateMoveCommand(Argument argTarget, Argument argFrom)
        {
            _logger.Info($"mov '{argTarget}', '{argFrom}'");

            byte fromReg;
            byte targetReg;
            switch (argFrom.ArgumentType)
            {
                case ArgumentType.Register:
                    fromReg = argFrom.ToType<RegisterArgument>().Num;
                    break;
                
                case ArgumentType.Variable:

                    if (argTarget.ArgumentType == ArgumentType.Register)
                    {
                        targetReg = argTarget.ToType<RegisterArgument>().Num;
                        var variable = argFrom.ToType<VariableArgument>();
                        GenerateCopyVarToReg(
                            variable.Address,
                            variable.Offset,
                            variable.OffsetType,
                            targetReg);
                        return true;
                    }
                    else
                    {
                        fromReg = Consts.SpecRegisters.Tmp1;
                        var variable = argFrom.ToType<VariableArgument>();
                        GenerateCopyVarToReg(
                            variable.Address,
                            variable.Offset,
                            variable.OffsetType,
                            fromReg);
                    }
                    
                    break;

                case ArgumentType.IntValue:

                    if (argTarget.ArgumentType == ArgumentType.Register)
                    {
                        targetReg = argTarget.ToType<RegisterArgument>().Num;
                        GenerateCopyIntToReg(
                            argFrom.ToType<IntValueArgument>().Value,
                            targetReg);
                        return true;
                    }
                    else
                    {
                        fromReg = Consts.SpecRegisters.Tmp1;
                        GenerateCopyIntToReg(
                            argFrom.ToType<IntValueArgument>().Value,
                            fromReg);
                    }
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }

            
            switch (argTarget.ArgumentType)
            {
                case ArgumentType.Register:
                    targetReg = argTarget.ToType<RegisterArgument>().Num;
                    _codeGen.AluCmd(
                        OpCodesAlu.Add,
                        targetReg,
                        fromReg,
                        Consts.SpecRegisters.Zero);
                    break;
                
                case ArgumentType.Variable:
                    var varTarget = argTarget.ToType<VariableArgument>();
                    GenerateCopyRegToVar(
                        fromReg,
                        varTarget.Address,
                        varTarget.Offset,
                        varTarget.OffsetType);
                    break;

                case ArgumentType.IntValue:
                    throw new InvalidOperationException("Target can't be int value");

                default:
                    throw new ArgumentOutOfRangeException();
            }

            

            return true;
        }

        private void GenerateCopyIntToReg(int value, byte reg)
        {
            if (!_intLiteralAddress.TryGetValue(value, out var address))
            {
                LogError($"Literal '{value}' is not found in internal table");
                return;
            }

            if (address > sbyte.MaxValue)
                _codeGen.MemCmd(OpCodesMem.Load, reg, Consts.SpecRegisters.Zero, address);
            else
                _codeGen.MemQuickCmd(OpCodesMemQuick.LoadQuick, reg, Consts.SpecRegisters.Zero, (sbyte)address);
        }

        private void GenerateCopyRegToVar(byte regNum, uint targetAddress, uint targetOffset, ArgumentOffsetType offsetType)
        {
            switch (offsetType)
            {
                case ArgumentOffsetType.Register:
                    if (targetAddress > sbyte.MaxValue)
                    {
                        _codeGen.MemCmd(
                            OpCodesMem.Store,
                            regNum,
                            (byte)targetOffset,
                            targetAddress);
                    }
                    else
                    {
                        _codeGen.MemQuickCmd(
                            OpCodesMemQuick.StoreQuick,
                            regNum,
                            (byte)targetOffset,
                            (sbyte)targetAddress);
                    }
                    break;

                case ArgumentOffsetType.Value:

                    var fullAddress = targetAddress + targetOffset;
                    if (fullAddress > sbyte.MaxValue)
                    {
                        _codeGen.MemCmd(
                            OpCodesMem.Store,
                            regNum,
                            Consts.SpecRegisters.Zero,
                            fullAddress);
                    }
                    else
                    {
                        _codeGen.MemQuickCmd(
                            OpCodesMemQuick.StoreQuick,
                            regNum,
                            Consts.SpecRegisters.Zero,
                            (sbyte)fullAddress);
                    }
                    
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(offsetType), offsetType, null);
            }
        }

        private void GenerateCopyVarToReg(uint address, uint offset, ArgumentOffsetType offsetType, byte targetRegister)
        {
            switch (offsetType)
            {
                case ArgumentOffsetType.Register:

                    if (address > sbyte.MaxValue)
                    {
                        _codeGen.MemCmd(OpCodesMem.Load,
                            targetRegister,
                            (byte)offset,
                            address);
                    }
                    else
                    {
                        _codeGen.MemQuickCmd(OpCodesMemQuick.LoadQuick,
                            targetRegister,
                            (byte)offset,
                            (sbyte)address);
                    }
                    break;

                case ArgumentOffsetType.Value:
                    var fullAddress = address + offset;
                    if (fullAddress > sbyte.MaxValue)
                    {
                        _codeGen.MemCmd(OpCodesMem.Load,
                            targetRegister,
                            Consts.SpecRegisters.Zero,
                            fullAddress);
                    }
                    else
                    {
                        _codeGen.MemQuickCmd(OpCodesMemQuick.LoadQuick,
                            targetRegister,
                            Consts.SpecRegisters.Zero,
                            (sbyte)fullAddress);
                    }
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private async Task<bool> JumpCommandsAsync(AsmCommands cmd)
        {
            if (!Consts.JmpCondition.TryGetValue(cmd, out var cond))
            {
                LogError($"No condition for jump command '{cmd}'");
                return false;
            }

            if (!await NextMustBeAsync(Token.Id))
                return false;

            var id = _tokenSeq.TokenValue;
            if (_marks.TryGetValue(id!, out var address))
            {
                _logger.Info($"Jump command '{cmd}', condition '{cond}' ({((int)cond).ToString("X")}), mark '{id}' {address.AsHexCode()} ({address})");

                _codeGen.BranchIndexedCmd(
                    cond,
                    Consts.SpecRegisters.Zero,
                    address);

                return true;
            }
            else
            {
                _logger.Info($"Jump command '{cmd}', mark '{id}' (address unknown in this point, delayed)");

                // метка еще не встречалась
                // сохранить инфу, адрес перехода заполнить позже

                // вторая ячейка команды - disp32
                var dispAddres = _codeGen.BranchIndexedCmd(cond, Consts.SpecRegisters.Zero, 0) + 1;

                if (!_delayedMark.TryGetValue(id!, out var list))
                {
                    list = new List<uint>();
                    _delayedMark.Add(id!, list);
                }

                // добавлен адрес для обработки вконце генерации
                list.Add(dispAddres);
            }

            return true;
        }

        private async Task<bool> OneMarkAsync()
        {
            var result = await NextAsync();
            if (!result) return false;

            if (!MayBe(Token.Id))
            {
                _tokenSeq.MoveToPrev(); // вернули токен, это не метка
                return false;
            }

            var id = _tokenSeq.TokenValue;

            // в метке между идентификатором и двоеточием не должно быть пробелов
            result = await NextAsync();
            if (!result)
            {
                _tokenSeq.MoveToPrev(); // вернули токен (id), это не метка
                return false;
            }

            if (!MayBe(Token.Colon) || SpacesBeforeToken)
            {
                // это не метка
                _tokenSeq.MoveToPrev(); // вернули последний токен
                _tokenSeq.MoveToPrev(); // вернули токен (id)
                return false;
            }

            // нашли метку
            if (_marks.ContainsKey(id!))
            {
                LogError($"Mark '{id}' is already exist");
                return false;
            }

            var i = _codeGen.PeekNextAddress();
            _marks.Add(id!, i);

            _logger.Info($"Mark '{id}': {i.AsHexCode()}");

            return true;
        }

        private bool SpacesBeforeToken => _tokenSeq.SpacesBeforeToken;

        private async Task<int?> MustBeSignNumAsync()
        {
            var num = await MayBeSignNumAsync();
            if (num == null)
                LogError("Expected int value");
            return num;
        }

        private async Task<int?> MayBeSignNumAsync()
        {
            var result = await NextAsync();
            if (!result) return null;

            string? k = null;
            bool hasSign = false;
            if (MayBe(Token.Plus) || MayBe(Token.Minus))
            {
                hasSign = true;
                result = await NextAsync();
                if (!result)
                {
                    _tokenSeq.MoveToPrev(); //  sign
                    return null;
                }

                k = MayBe(Token.Plus) ? null : "-";
            }

            if (!MustBe(Token.Num))
            {
                _tokenSeq.MoveToPrev();
                if (hasSign)
                    _tokenSeq.MoveToPrev();
                return null;
            }

            var valStr = $"{k}{_tokenSeq.TokenValue}";
            if (!int.TryParse(valStr, out var val))
            {
                LogError($"Value '{valStr}' can not be int");
                _tokenSeq.MoveToPrev();
                if (hasSign)
                    _tokenSeq.MoveToPrev();
                return null;
            }

            return val;
        }

        public void Dispose()
        {
            _tokenSeq.Dispose();
        }
    }
}
