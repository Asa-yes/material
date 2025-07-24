using System;
using System.Collections;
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

using MaterialRecord.Model;
using MaterialRecord;
using static MaterialRecord.Resource.ProductTab;
using MaterialRecord.ViewModel;
using MaterialRecord.Lib;
//using System.Windows.Forms;

namespace MaterialRecord.Resource
{
    /// <summary>
    /// ProductTab.xaml 的互動邏輯
    /// </summary>
    public partial class ProductTab : UserControl
    {
        public ProductTab()
        {
            InitializeComponent();
       
            DataContext = MainViewModel.ViewModelData;         
        }

        public string ProductName
        {
            get { return (string)GetValue(ProductNameProperty); }
            set { SetValue(ProductNameProperty,value); }
        }
        public static readonly DependencyProperty ProductNameProperty = DependencyProperty.Register("ProductName",
                                                                                                     typeof(string), 
                                                                                                     typeof(ProductTab), 
                                                                                                     new PropertyMetadata(string.Empty));

        public string ProductNumber
        {
            get { return (string)GetValue(ProductNumberProperty); }
            set { SetValue(ProductNumberProperty, value);}
        }
        public static readonly DependencyProperty ProductNumberProperty = DependencyProperty.Register("ProductNumber", 
                                                                                                       typeof(string), 
                                                                                                       typeof(ProductTab), 
                                                                                                       new PropertyMetadata(string.Empty));

        public string Description
        {
            get {return (string) GetValue(DescriptionProperty);}
            set { SetValue(DescriptionProperty, value);}
        }
        public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register("Description", 
                                                                                                    typeof(string), 
                                                                                                    typeof(ProductTab),
                                                                                                    new PropertyMetadata(string.Empty));

        public string IconPath
        {
            get { return (string)GetValue(IconPathProperty); }
            set { SetValue(IconPathProperty, value); }
        }
        public static readonly DependencyProperty IconPathProperty = DependencyProperty.Register("IconPath",
                                                                                                  typeof(string),
                                                                                                  typeof(ProductTab),
                                                                                                  new PropertyMetadata(string.Empty));
        
        public List<object> ItemsSource
        {
            get { return (List<object>)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }
        public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register("ItemsSource",
                                                                                                    typeof(List<object>),
                                                                                                    typeof(ProductTab),
                                                                                                    new PropertyMetadata(null));
        
        public static readonly RoutedEvent ClickEvent = EventManager.RegisterRoutedEvent("Click",
                                                                                          RoutingStrategy.Bubble, 
                                                                                          typeof(RoutedEventHandler),
                                                                                          typeof(ProductTab)); 

        public event RoutedEventHandler Click
        {
            add { AddHandler(ClickEvent, value); }
            remove { RemoveHandler(ClickEvent, value); }
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            RoutedEventArgs args = new RoutedEventArgs(ClickEvent, this);
            RaiseEvent(args);
        }

        private void ListBoxTab_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {           
            var p = DataContext as MainViewModel;
            if (p != null)
            {               
                bool keyflag = false;
                int key = p.Ptag;
                foreach (var k in p.PList.Keys)
                {
                    if(key == k)
                    {
                        keyflag = true;
                        break;
                    }
                }
                if (!keyflag)   //does check has key
                    return;

                p.PicturePath = p.PList[key].ProductPicture;
                p.ProductName = p.PList[key].ProductName;
                p.ProductNumber = p.PList[key].ProductNumber;
                p.Version = p.PList[key].Version.Version;
                if (p.PList[key].Versions.Count > 1)    //version of BOM more then 1
                    p.DeleteVersion = "1 ~ " + p.PList[key].Versions[p.PList[key].Versions.Count - 1].Version.ToString();
                else
                    p.DeleteVersion = "1";
            }
        }

        private void ListBoxTab_TargetUpdated(object sender, DataTransferEventArgs e)
        {
            var p = DataContext as MainViewModel;
            if (p != null)
            {
                p.EditMaterial.ObjItem = sender as ListBox; //for lock edit material using
            }
        }
    }

}
