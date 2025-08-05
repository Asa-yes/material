using MaterialRecord.Command;
using MaterialRecord.ViewModel;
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
using System.Windows.Shapes;


namespace MaterialRecord.View
{
    /// <summary>
    /// InputWindow.xaml 的互動邏輯
    /// </summary>
    public partial class EditWindow : Window
    {
        public EditWindow()
        {
            InitializeComponent();
            
            DataContext = MainViewModel.ViewModelData;
        }

        public ICommand EditMaterialSaveCmd { get { return new RelayCommand(EditMaterialSave, CanExe); } }

        private void EditMaterialSave()
        {
            DialogResult = true;
        }

        private bool CanExe()
        {
            return true;
        }
    }
}
