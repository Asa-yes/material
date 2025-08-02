using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MaterialRecord.Command
{
    
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute)
        {  
            _execute = execute; 
        }

        public RelayCommand(Action execute,Func<bool> canExecute)
        {
            _execute= execute;
            _canExecute= canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute();
        }

        public void Execute(object parameter)
        {
            _execute();
        }

        public event EventHandler CanExecuteChanged
        {
            add { if (_canExecute != null) CommandManager.RequerySuggested += value; }
            remove { if (_canExecute != null) CommandManager.RequerySuggested -= value; }
        }
    }

    public class RelayCommand<T> : ICommand where T : class
    {
        private readonly Action<T> _execute;
        private readonly Predicate<T> _canExecute;

        public RelayCommand(Action<T> execute)
        {
            _execute = execute;      
        }

        public RelayCommand(Action<T> execute, Predicate<T> canExecute)
        {
            _execute= execute;
            _canExecute= canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter as T);
        }

        public void Execute(object parameter) 
        {
            _execute(parameter as T);
        }

        public event EventHandler CanExecuteChanged
        {
            add { if (_canExecute != null) CommandManager.RequerySuggested += value; }
            remove { if (_canExecute != null) CommandManager.RequerySuggested -= value; }
        }

    }

    public interface IAsyncCommand : ICommand
    {
        Task ExecuteAsync(object parameter);
    }

    public abstract class AsyncCommandBase : IAsyncCommand
    {
        public abstract bool CanExecute(object parameter);
        public abstract Task ExecuteAsync(object parameter);

        public async void Execute(object parameter)
        {
            await ExecuteAsync(parameter);
        }

        public event EventHandler CanExecuteChanged
        {
            add {CommandManager.RequerySuggested += value; }
            remove {CommandManager.RequerySuggested -= value; }
        }

        protected void RaiseCanExecuteChanged() 
        {
            CommandManager.InvalidateRequerySuggested();   
        }
    }

    public class AsyncRelayCommand : AsyncCommandBase
    {
        private readonly Func<Task> _execute;
        private readonly Func<bool> _canExecute;
        private bool _isExecuting;

        public AsyncRelayCommand(Func<Task> execute)
        {
            _execute = execute;
        }

        public AsyncRelayCommand(Func<Task> execute, Func<bool> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool IsExecuting
        {
            get { return _isExecuting; } 
            private set 
            { 
                _isExecuting = value; 
                RaiseCanExecuteChanged();
            }
        }

        public override bool CanExecute(object parameter)
        {
            return !IsExecuting && (_canExecute == null || _canExecute());
        }

        public override async Task ExecuteAsync(object parameter) 
        {
            var task = _execute();
            if(task != null)
            {
                IsExecuting = true;
                await task;
                IsExecuting = false;
            }
        }
    }

    public class AsyncRelayCommand<T> : AsyncCommandBase
    {
        private readonly Func<T, Task> _execute;
        private readonly Func<bool> _canExecute;
        private bool _isExecuting;

        public AsyncRelayCommand(Func<T, Task> execute)
        {
            _execute = execute;
        }

        public AsyncRelayCommand(Func<T, Task> execute, Func<bool> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool IsExecuting
        {
            get { return _isExecuting; }
            private set
            {
                _isExecuting = value;
                RaiseCanExecuteChanged();
            }
        }

        public override bool CanExecute(object parameter)
        {
            return !IsExecuting && (_canExecute == null || _canExecute());
        }

        public override async Task ExecuteAsync(object parameter)
        {
            var task = _execute((T)parameter);
            if (task != null)
            {
                IsExecuting = true;
                await task;
                IsExecuting = false;
            }
        }
    }

    /*
    public class AsyncRelayCommand<T> : AsyncCommandBase where T : class
    {      
        private readonly Func<T,Task> _execute;
        private readonly Predicate<T> _canExecute;
        private bool _isExecuting;

        public AsyncRelayCommand(Func<T, Task> execute)
        {
            _execute = execute;
        }

        public AsyncRelayCommand(Func<T, Task> execute, Predicate<T> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool IsExecuting
        {
            get { return _isExecuting; }
            private set
            {
                _isExecuting = value;
                RaiseCanExecuteChanged();
            }
        }

        public override bool CanExecute(object parameter)
        {
            return !IsExecuting && (_canExecute == null || _canExecute(parameter as T));
        }

        public override async Task ExecuteAsync(object parameter)
        {
            var task = _execute(parameter as T);
            if (task != null)
            {
                IsExecuting = true;
                await task;
                IsExecuting = false;
            }
        }
    }
    */

}
