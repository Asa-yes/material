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

using MaterialRecord.Model;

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

            person = new Person()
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

            persons.Add(person);
            persons.Add(bill);
        }

        private Person person;
        public Person Person
        {
            get { return person; }
            set { person = value; }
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
            set { name = value;}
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
            set { money = value;  }
        }

        private string address;
        public string Address
        {
            get { return address; }
            set { address = value;  }
        }
    }




}
