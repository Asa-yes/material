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
using MaterialRecord.View;
using MaterialRecord.Resource;
using MaterialRecord.ViewModel;
using System.Collections;
using MaterialRecord.Model;
using MaterialRecord.Lib;
using System.Windows.Forms;


namespace MaterialRecord
{
    /// <summary>
    /// MainWindow.xaml 的互動邏輯
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();            
            Instance = this;
          
            DataContext = MainViewModel.ViewModelData;         
        }

        public static MainWindow Instance {  get; private set; }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            MainViewModel.ViewModelData.SqlConnect();    
        }

        private void NewMaterialItem_Click(object sender, RoutedEventArgs e)
        {
            var p = DataContext as MainViewModel;
            if(p != null)
            {            
                p.CheckNewOrEdit = 1;       //check add or edit material using
            }
        }

        private void EditMaterialItem_Click(object sender, RoutedEventArgs e)
        {
            var p = DataContext as MainViewModel;
            if (p != null)
            {            
                p.CheckNewOrEdit = 2;       //check add or edit material using
            }
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var p = DataContext as MainViewModel;
            if(p != null)
            {
                var v = sender as System.Windows.Controls.DataGrid;
                p.Material = (Material)v.SelectedItem;         
                p.ObjItem = v;
            }          
        }
    }

}
