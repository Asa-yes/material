using MaterialRecord.Model;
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
    /// EditProductWin.xaml 的互動邏輯
    /// </summary>
    public partial class EditProductWin : Window
    {
        public EditProductWin()
        {
            InitializeComponent();        
            DataContext = MainViewModel.ViewModelData;
        }
             
        private void EditProductSave_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void Window_TargetUpdated(object sender, DataTransferEventArgs e)
        {
            var p = DataContext as Product;
            if (p != null) 
            {
                TextBlockProductName.Text = p.ProductName;
                TextBlockProductNumber.Text = p.ProductNumber;
                TextBlockBomRevision.Text = p.Revision.Revision.ToString();
            }           
        }

    }
}
