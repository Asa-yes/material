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
using System.Windows.Forms;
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
            var p = DataContext as MainViewModel;
            if(p != null) 
            {             
                int key = p.Ptag;            
                ComBoxVersion.SelectedValue = p.Products[key].Versions.ElementAt(p.Products[key].Versions.Count - 1).Version.ToString();  //last version
            }
        }

        private void CheckBox_Click(object sender, RoutedEventArgs e)
        {
            var p = DataContext as MainViewModel;
            if (p != null)
            {
                var v = sender as System.Windows.Controls.CheckBox;
                if (v.IsChecked.Value)
                {
                    p.EditMaterial.IsChecked = true;
                    var item = p.EditMaterial.ObjItem as System.Windows.Controls.ListBox;
                    item.IsEnabled = false;
                }
                else
                {
                    p.EditMaterial.IsChecked = false;
                    var item = p.EditMaterial.ObjItem as System.Windows.Controls.ListBox;
                    item.IsEnabled = true;
                }
            }
        }

        private void ComBoxVersion_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var p = DataContext as MainViewModel;
            if(p != null) 
            {
                if(ComBoxVersion.SelectedIndex != -1)
                {
                    p.Notes = p.Product.Versions[ComBoxVersion.SelectedIndex].Note;
                    p.Version = int.Parse(ComBoxVersion.SelectedValue.ToString());
                }                    
            }
        }
    }
}
