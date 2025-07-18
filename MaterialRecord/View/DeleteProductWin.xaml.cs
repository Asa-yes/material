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
    /// DeleteProductWin.xaml 的互動邏輯
    /// </summary>
    public partial class DeleteProductWin : Window
    {
        public DeleteProductWin()
        {
            InitializeComponent();
            DataContext = MainViewModel.ViewModelData;
        }

        private void DeleteProductDelete_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

    }
}
