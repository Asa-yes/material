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

            mvvm = new Mvvm();
            DataContext = mvvm;
        }

        public Mvvm mvvm { get; set; }

        public class Mvvm
        {
            public Mvvm()
            {
                var bmw = new Person()
                {
                    Name = "Michael Jackson",
                    Occupation = "Musicians",
                    Age = 25,
                    Money = 9999999,
                    Address = "深圳市光明区智慧招商城B4栋5楼"
                };

                var bill = new Person()
                {
                    Name = "比尔·盖茨（Bill Gates）",
                    Occupation = "微软公司创始人",
                    Age = 61,
                    Money = 9999999,
                    Address = "美国华盛顿州西雅图"
                };

                persons.Add(bmw);
                persons.Add(bill);
            }

            private Person person1;
            public Person Person1
            {
                get { return person1; }
                set { person1 = value; }
            }

            private List<Person> persons = new List<Person>();
            public List<Person> Persons
            {
                get { return persons; }
                set { persons = value; }
            }
        }




        public class Person
        {
            private string name;
            public string Name
            {
                get { return name; }
                set { name = value; }
            }

            private string occupation;
            public string Occupation
            {
                get { return occupation; }
                set { occupation = value; }
            }

            private int age;
            public int Age
            {
                get { return age; }
                set { age = value; }
            }

            private int money;
            public int Money
            {
                get { return money; }
                set { money = value; }
            }

            private string address;
            public string Address
            {
                get { return address; }
                set { address = value; }
            }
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
       
    }

}
