using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace calculator
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new CalculatorViewModel();

            // Поддержка клавиатуры
            this.PreviewKeyDown += MainWindow_PreviewKeyDown;
            this.Loaded += (s, e) => Display.Focus();
        }

        private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var vm = DataContext as CalculatorViewModel;
            if (vm == null) return;

            switch (e.Key)
            {
                case Key.D0:
                case Key.NumPad0: vm.NumberCommand.Execute("0"); break;
                case Key.D1:
                case Key.NumPad1: vm.NumberCommand.Execute("1"); break;
                case Key.D2:
                case Key.NumPad2: vm.NumberCommand.Execute("2"); break;
                case Key.D3:
                case Key.NumPad3: vm.NumberCommand.Execute("3"); break;
                case Key.D4:
                case Key.NumPad4: vm.NumberCommand.Execute("4"); break;
                case Key.D5:
                case Key.NumPad5: vm.NumberCommand.Execute("5"); break;
                case Key.D6:
                case Key.NumPad6: vm.NumberCommand.Execute("6"); break;
                case Key.D7:
                case Key.NumPad7: vm.NumberCommand.Execute("7"); break;
                case Key.D8:
                case Key.NumPad8: vm.NumberCommand.Execute("8"); break;
                case Key.D9:
                case Key.NumPad9: vm.NumberCommand.Execute("9"); break;
                case Key.Add:
                case Key.OemPlus: vm.AddCommand.Execute(null); break;
                case Key.Subtract:
                case Key.OemMinus: vm.SubtractCommand.Execute(null); break;
                case Key.Multiply: vm.MultiplyCommand.Execute(null); break;
                case Key.Divide: vm.DivideCommand.Execute(null); break;
                case Key.Decimal:
                case Key.OemPeriod: vm.DecimalCommand.Execute(null); break;
                case Key.Enter: vm.EqualsCommand.Execute(null); break;
                case Key.Escape: vm.ClearCommand.Execute(null); break;
                case Key.Back: vm.BackspaceCommand.Execute(null); break;
                case Key.Delete: vm.ClearEntryCommand.Execute(null); break;
                case Key.F2: vm.NegateCommand.Execute(null); break;
                case Key.F3: vm.SquareCommand.Execute(null); break;
                case Key.F4: vm.SquareRootCommand.Execute(null); break;
                case Key.F5: vm.FactorialCommand.Execute(null); break;
                case Key.F6: vm.PercentCommand.Execute(null); break;
                case Key.F7: vm.PowerCommand.Execute(null); break;
            }
        }
    }
}
