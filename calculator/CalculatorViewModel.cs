using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace calculator
{
    internal class CalculatorViewModel: INotifyPropertyChanged
    {
        private string _displayText = "0";
        private string _history = "";
        private double? _firstNumber;
        private double? _secondNumber;
        private string _operation;
        private bool _isNewNumber = true;
        private bool _waitingForSecondNumber = false;
        private List<string> _calculationHistory = new List<string>();

        public string DisplayText
        {
            get => _displayText;
            set => SetField(ref _displayText, value);
        }

        public string History
        {
            get => _history;
            set => SetField(ref _history, value);
        }

        // Команды для цифр
        public ICommand NumberCommand => new RelayCommand<string>(AppendNumber);

        // Основные операции
        public ICommand AddCommand => new RelayCommand(() => SetOperation("+"));
        public ICommand SubtractCommand => new RelayCommand(() => SetOperation("-"));
        public ICommand MultiplyCommand => new RelayCommand(() => SetOperation("×"));
        public ICommand DivideCommand => new RelayCommand(() => SetOperation("÷"));

        // Специальные функции
        public ICommand SquareCommand => new RelayCommand(Square);
        public ICommand PowerCommand => new RelayCommand(() => SetOperation("^"));
        public ICommand SquareRootCommand => new RelayCommand(SquareRoot);
        public ICommand FactorialCommand => new RelayCommand(Factorial);
        public ICommand PercentCommand => new RelayCommand(Percent);

        // Управление
        public ICommand EqualsCommand => new RelayCommand(Calculate);
        public ICommand ClearCommand => new RelayCommand(ClearAll);
        public ICommand ClearEntryCommand => new RelayCommand(ClearEntry);
        public ICommand BackspaceCommand => new RelayCommand(Backspace);
        public ICommand DecimalCommand => new RelayCommand(AddDecimal);
        public ICommand NegateCommand => new RelayCommand(Negate);

        private void AppendNumber(string number)
        {
            try
            {
                if (_isNewNumber || DisplayText == "0" || DisplayText == "Ошибка")
                {
                    DisplayText = number;
                    _isNewNumber = false;
                }
                else
                {
                    // Ограничение длины числа
                    if (DisplayText.Length < 20)
                    {
                        DisplayText += number;
                    }
                }
            }
            catch (Exception)
            {
                DisplayText = "Ошибка";
            }
        }

        private void SetOperation(string operation)
        {
            try
            {
                if (_waitingForSecondNumber && _firstNumber.HasValue)
                {
                    // Если уже ждем второе число, но нажали новую операцию
                    _operation = operation;
                    return;
                }

                if (double.TryParse(DisplayText, out double currentValue))
                {
                    if (_firstNumber == null)
                    {
                        _firstNumber = currentValue;
                        _operation = operation;
                        AddToHistory($"{currentValue} {operation}");
                        _isNewNumber = true;
                        _waitingForSecondNumber = true;
                    }
                    else
                    {
                        // Вычисляем предыдущую операцию перед установкой новой
                        CalculateInternal();
                        _operation = operation;
                        _waitingForSecondNumber = true;
                    }
                }
            }
            catch (Exception)
            {
                DisplayText = "Ошибка";
                ClearAll();
            }
        }

        private void Calculate()
        {
            try
            {
                if (_operation == null || !_firstNumber.HasValue) return;

                if (double.TryParse(DisplayText, out double secondValue))
                {
                    _secondNumber = secondValue;
                    CalculateInternal();
                }
            }
            catch (DivideByZeroException)
            {
                DisplayText = "Деление на ноль";
                ClearAll();
            }
            catch (OverflowException)
            {
                DisplayText = "Переполнение";
                ClearAll();
            }
            catch (Exception)
            {
                DisplayText = "Ошибка";
                ClearAll();
            }
        }

        private void CalculateInternal()
        {
            if (!_firstNumber.HasValue || _operation == null) return;

            double result = 0;
            bool isUnary = false;

            switch (_operation)
            {
                case "+":
                    result = _firstNumber.Value + (_secondNumber ?? 0);
                    break;
                case "-":
                    result = _firstNumber.Value - (_secondNumber ?? 0);
                    break;
                case "×":
                    result = _firstNumber.Value * (_secondNumber ?? 1);
                    break;
                case "÷":
                    if (_secondNumber == 0 || (_secondNumber == null && !_waitingForSecondNumber))
                        throw new DivideByZeroException();
                    result = _firstNumber.Value / (_secondNumber ?? 1);
                    break;
                case "^":
                    result = Math.Pow(_firstNumber.Value, _secondNumber ?? 2);
                    break;
                default:
                    isUnary = true;
                    break;
            }

            if (!isUnary)
            {
                AddToHistory($"{_firstNumber} {_operation} {_secondNumber} = {result}");
                DisplayText = FormatResult(result);
                _firstNumber = result;
                _secondNumber = null;
                _operation = null;
                _isNewNumber = true;
                _waitingForSecondNumber = false;
            }
        }

        private void Square()
        {
            try
            {
                if (double.TryParse(DisplayText, out double value))
                {
                    double result = value * value;
                    AddToHistory($"{value}² = {result}");
                    DisplayText = FormatResult(result);
                    _firstNumber = result;
                    _isNewNumber = true;
                }
            }
            catch (OverflowException)
            {
                DisplayText = "Переполнение";
            }
            catch (Exception)
            {
                DisplayText = "Ошибка";
            }
        }

        private void SquareRoot()
        {
            try
            {
                if (double.TryParse(DisplayText, out double value))
                {
                    if (value < 0)
                    {
                        DisplayText = "Ошибка";
                        return;
                    }

                    double result = Math.Sqrt(value);
                    AddToHistory($"√{value} = {result}");
                    DisplayText = FormatResult(result);
                    _firstNumber = result;
                    _isNewNumber = true;
                }
            }
            catch (Exception)
            {
                DisplayText = "Ошибка";
            }
        }

        private void Factorial()
        {
            try
            {
                if (double.TryParse(DisplayText, out double value))
                {
                    if (value < 0 || value > 170 || value != Math.Truncate(value))
                    {
                        DisplayText = "Ошибка";
                        return;
                    }

                    long result = 1;
                    for (int i = 2; i <= (int)value; i++)
                    {
                        result *= i;
                        if (result < 0) // Проверка на переполнение
                            throw new OverflowException();
                    }

                    AddToHistory($"{value}! = {result}");
                    DisplayText = result.ToString();
                    _firstNumber = result;
                    _isNewNumber = true;
                }
            }
            catch (OverflowException)
            {
                DisplayText = "Переполнение";
            }
            catch (Exception)
            {
                DisplayText = "Ошибка";
            }
        }

        private void Percent()
        {
            try
            {
                if (double.TryParse(DisplayText, out double value))
                {
                    double result = value / 100.0;

                    if (_firstNumber.HasValue && _operation != null)
                    {
                        // Процент от первого числа для операций
                        switch (_operation)
                        {
                            case "+":
                                result = _firstNumber.Value + (_firstNumber.Value * value / 100);
                                break;
                            case "-":
                                result = _firstNumber.Value - (_firstNumber.Value * value / 100);
                                break;
                            case "×":
                                result = _firstNumber.Value * (value / 100);
                                break;
                            case "÷":
                                result = _firstNumber.Value / (value / 100);
                                break;
                        }
                    }

                    AddToHistory($"{value}% = {result}");
                    DisplayText = FormatResult(result);
                    _isNewNumber = true;
                }
            }
            catch (Exception)
            {
                DisplayText = "Ошибка";
            }
        }

        private void ClearAll()
        {
            DisplayText = "0";
            History = "";
            _firstNumber = null;
            _secondNumber = null;
            _operation = null;
            _isNewNumber = true;
            _waitingForSecondNumber = false;
            _calculationHistory.Clear();
        }

        private void ClearEntry()
        {
            DisplayText = "0";
            _isNewNumber = true;
        }

        private void Backspace()
        {
            if (DisplayText == "Ошибка" || DisplayText.Length <= 1)
            {
                DisplayText = "0";
                _isNewNumber = true;
            }
            else
            {
                DisplayText = DisplayText.Substring(0, DisplayText.Length - 1);
            }
        }

        private void AddDecimal()
        {
            if (!DisplayText.Contains(",") && DisplayText.Length < 20)
            {
                DisplayText += ",";
                _isNewNumber = false;
            }
        }

        private void Negate()
        {
            if (double.TryParse(DisplayText, out double currentValue))
            {
                DisplayText = (-currentValue).ToString();
                _isNewNumber = true;
            }
        }

        private string FormatResult(double result)
        {
            // Форматирование результата для красивого отображения
            if (Math.Abs(result) > 1e12 || (Math.Abs(result) < 1e-6 && result != 0))
            {
                return result.ToString("E6");
            }

            string strResult = result.ToString();
            if (strResult.Length > 15)
            {
                return result.ToString("G12");
            }

            return strResult;
        }

        private void AddToHistory(string calculation)
        {
            _calculationHistory.Add(calculation);
            if (_calculationHistory.Count > 5)
            {
                _calculationHistory.RemoveAt(0);
            }

            History = string.Join(Environment.NewLine, _calculationHistory);
        }

        // Реализация INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
