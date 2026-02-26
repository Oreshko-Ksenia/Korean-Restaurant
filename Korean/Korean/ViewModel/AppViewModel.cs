using Korean.View;
using Korean.View.ViewAdmin;
using Korean.View.ViewKitchen;
using Korean.View.ViewUser;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using Korean;

namespace Korean.ViewModel
{
    public class AppViewModel : INotifyPropertyChanged
    {
        private bool _isPanelVisible;
        private ICommand _showPanelCommand;
        private ICommand _hidePanelCommand;
        public static MessageManager GlobalMessageManager { get; } = new MessageManager();
        public AppViewModel()
        {
            IsPanelVisible = false;
        }

        public bool IsPanelVisible
        {
            get
            {
                return _isPanelVisible;
            }
            set
            {
                _isPanelVisible = value;
                OnPropertyChanged("IsPanelVisible");
            }
        }

        public void ShowPanel()
        {
            IsPanelVisible = true;
        }

        public ICommand ShowPanelCommand
        {
            get
            {
                if (_showPanelCommand == null)
                {
                    _showPanelCommand = new RelayCommand(p => ShowPanel());
                }
                return _showPanelCommand;
            }
        }

        public void HidePanel()
        {
            IsPanelVisible = false;
        }

        public ICommand HidePanelCommand
        {
            get
            {
                if (_hidePanelCommand == null)
                {
                    _hidePanelCommand = new RelayCommand(p => HidePanel());
                }
                return _hidePanelCommand;
            }
        }

        public void CloseApp(object obj)
        {
            Authorization authorization = new Authorization();
            Authorization auth = obj as Authorization;
            UserWindow win = obj as UserWindow;
            AdminWindow win1 = obj as AdminWindow;
            KitchenWindow win2 = obj as KitchenWindow;
            MenuAdmin menu = obj as MenuAdmin;
            Register reg = obj as Register;
            MainView main = obj as MainView;
            MenuEditAdmin edit = obj as MenuEditAdmin;
            ReserveAdmin res = obj as ReserveAdmin;
            UsersAdmin us = obj as UsersAdmin;
            ReserveEditAdmin editRes = obj as ReserveEditAdmin;

            if (win != null)
            {
                win.Close();
                authorization.Show();
            }
            else if (win1 != null)
            {
                win1.Close();
                authorization.Show();
            }
            else if (win2 != null)
            {
                win2.Close();
                authorization.Show();
            }
            else if (menu != null || reg != null)
            {
                menu.MainGrid.Children.Clear();
                menu.MainGrid.Children.Add(main);
            }
            else if (edit != null)
            {
                edit.Close();
            }
            else if (res != null)
            {
                res.MainGrid.Children.Clear();
                res.MainGrid.Children.Add(main);
            }
            else if (us != null)
            {
                us.MainGrid.Children.Clear();
                us.MainGrid.Children.Add(main);
            }
            else if (editRes != null)
            {
                editRes.Close();
            }
            else if (auth != null)
            {
                auth.Close();
            }
        }

        private ICommand _closeCommand;
        public ICommand CloseAppCommand
        {
            get
            {
                if (_closeCommand == null)
                {
                    _closeCommand = new RelayCommand(p => CloseApp(p));
                }
                return _closeCommand;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
