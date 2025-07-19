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
    /// UpgradeWindow.xaml 的互動邏輯
    /// </summary>
    public partial class UpgradeWindow : Window
    {
        public UpgradeWindow()
        {
            InitializeComponent();
            DataContext = MainViewModel.ViewModelData;
        }

        private void UpgradeBomVersionUpgrade_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }



        private void CheckBoxUpgrade_Click(object sender, RoutedEventArgs e)
        {
            var p = DataContext as MainViewModel;
            if(p != null) 
            {
                int key = p.Ptag;
                if (CheckBoxUpgrade.IsChecked.Value)
                {                    
                    TextBlockIsCheckUpgrade.Text = (p.Product.Versions[p.Product.Versions.Count - 1].Version + 1).ToString();
                }
                else
                {
                    TextBlockIsCheckUpgrade.Text = string.Empty;
                }
            }
        }
    }
}
