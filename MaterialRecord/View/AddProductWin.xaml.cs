using MaterialRecord.Model;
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
    /// AddWindow.xaml 的互動邏輯
    /// </summary>
    public partial class AddProductWin : Window
    {
        public AddProductWin(Product product)
        {
            InitializeComponent();

            DataContext = product;
        }

        private void AddProductSave_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;          
        }

        private void TextBlock_TargetUpdated(object sender, DataTransferEventArgs e)
        {
            var p = DataContext as Product;
            if (p != null) 
            {
                TextBlockRevision.Text = p.Revision.Revision.ToString();
            }           
        }
    }
}
