using System.ComponentModel;
using System.Windows.Input;
using ContadorMVVM.Model;

namespace ContadorMVVM.ViewModel
{
    public class ContadorViewModel : INotifyPropertyChanged
    {
        //ContadorModel é a classe do Model que armazena o valor do contador
        private ContadorModel _contador;

        public ContadorViewModel()
        {
            _contador = new ContadorModel();

            // Comando para incrementar o contador
            IncrementarCommand = new RelayCommand(Incrementar);

            // Comando para decrementar o contador
            DecrementarCommand = new RelayCommand(Decrementar);

            // Comando para zerar o contador
            ZerarCommand = new RelayCommand(Zerar);
        }

        public int Valor
        {
            //Recebe o valor do contador do Model
            get => _contador.Valor;
            set
            {
                //Seta o valor do contador no Model
                _contador.Valor = value;
                OnPropertyChanged(nameof(Valor));
            }
        }

        public ICommand IncrementarCommand { get; }
        public ICommand DecrementarCommand { get; }
        public ICommand ZerarCommand { get; }

        // Métodos para incrementar, decrementar e zerar o contador
        private void Incrementar() => Valor++;
        private void Decrementar() => Valor--;

        // Método para zerar o contador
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
