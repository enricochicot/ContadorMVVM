using System.ComponentModel;
using System.Windows.Input;
using ContadorMVVM.Model;

namespace ContadorMVVM.ViewModel
{
    public class ContadorViewModel : INotifyPropertyChanged
    {
        private ContadorModel _contador;

        public ContadorViewModel()
        {
            _contador = new ContadorModel();
            IncrementarCommand = new RelayCommand(Incrementar);
            DecrementarCommand = new RelayCommand(Decrementar);
            ZerarCommand = new RelayCommand(Zerar);
        }

        public int Valor
        {
            get => _contador.Valor;
            set
            {
                _contador.Valor = value;
                OnPropertyChanged(nameof(Valor));
            }
        }

        public ICommand IncrementarCommand { get; }
        public ICommand DecrementarCommand { get; }
        public ICommand ZerarCommand { get; }

        private void Incrementar() => Valor++;
        private void Decrementar() => Valor--;
        private void Zerar() => Valor = 0;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string nomePropriedade)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomePropriedade));
        }
    }

    // Classe auxiliar para comandos
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute();

        public void Execute(object? parameter) => _execute();
    }
}
