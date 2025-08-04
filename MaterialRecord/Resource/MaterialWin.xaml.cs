using MaterialRecord.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace MaterialRecord.Resource
{
    /// <summary>
    /// MaterialWin.xaml 的互動邏輯
    /// </summary>
    public partial class MaterialWin : UserControl
    {
        public MaterialWin()
        {
            InitializeComponent();     
        }

        public string PartName
        {
            get { return (string)GetValue(PartNameProperty); }
            set { SetValue(PartNameProperty, value); }
        }
        public static readonly DependencyProperty PartNameProperty = DependencyProperty.Register("PartName", 
                                                                                                  typeof(string),        
                                                                                                  typeof(MaterialWin),
                                                                                                  new PropertyMetadata(string.Empty));

        public string PartNumber
        {
            get { return (string)GetValue(PartNumberProperty); }
            set { SetValue(PartNumberProperty, value); }
        }
        public static readonly DependencyProperty PartNumberProperty = DependencyProperty.Register("PartNumber",
                                                                                                   typeof(string),
                                                                                                   typeof(MaterialWin),
                                                                                                   new PropertyMetadata(string.Empty));

        public int Quantity
        {
            get { return (int)GetValue(QuantityProperty); }
            set { SetValue(QuantityProperty, value); }
        }
        public static readonly DependencyProperty QuantityProperty = DependencyProperty.Register("Quantity",
                                                                                                  typeof(int),
                                                                                                  typeof(MaterialWin),
                                                                                                  new PropertyMetadata(0));

        public string MaterialDescription
        {
            get { return (string)GetValue(MaterialDescriptionProperty); }
            set { SetValue(MaterialDescriptionProperty, value); }
        }
        public static readonly DependencyProperty MaterialDescriptionProperty = DependencyProperty.Register("MaterialDescription",
                                                                                                            typeof(string),
                                                                                                            typeof(MaterialWin),
                                                                                                            new PropertyMetadata(string.Empty));

        public string Unit
        {
            get { return (string)GetValue(UnitProperty); }
            set { SetValue(UnitProperty, value); }
        }
        public static readonly DependencyProperty UnitProperty = DependencyProperty.Register("Unit",
                                                                                             typeof(string),
                                                                                             typeof(MaterialWin), 
                                                                                             new PropertyMetadata(string.Empty));

        public double UnitPrice
        {
            get { return (double)GetValue(UnitPriceProperty); }
            set { SetValue(UnitPriceProperty, value); }
        }
        public static readonly DependencyProperty UnitPriceProperty = DependencyProperty.Register("UnitPrice",
                                                                                                   typeof(double),
                                                                                                   typeof(MaterialWin),
                                                                                                   new PropertyMetadata(0.0));

        public double Cost
        {
            get { return (double)GetValue(CostProperty); }
            set { SetValue(CostProperty, value); }
        }
        public static readonly DependencyProperty CostProperty = DependencyProperty.Register("Cost",
                                                                                              typeof(double),
                                                                                              typeof(MaterialWin),
                                                                                              new PropertyMetadata(0.0));

        public ICommand Command
        {
            get { return (ICommand) GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }
        public static readonly DependencyProperty CommandProperty = DependencyProperty.Register("Command", 
                                                                                                 typeof(ICommand),
                                                                                                 typeof(MaterialWin),
                                                                                                 new PropertyMetadata(null));
    }
}
