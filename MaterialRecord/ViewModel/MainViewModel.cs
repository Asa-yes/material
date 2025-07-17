using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation.Peers;
using MaterialRecord.Model;
using MaterialRecord.Notify;
using MaterialRecord.Lib;
using System.Windows.Input;
using MaterialRecord.Command;
using MaterialRecord.View;
using MaterialRecord;
using Microsoft.SqlServer.Server;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Forms;
using WinForms = System.Windows.Forms;


namespace MaterialRecord.ViewModel
{
    public class MainViewModel : NotifyPropertyChanged
    {
        #region material property 
        private string _itemName;
        public string ItemName
        {
            get { return _itemName; }
            set
            {
                _itemName = value;
                RaisePropertyChanged(nameof(ItemName));
            }
        }

        private string _itemNumber;
        public string ItemNumber
        {
            get { return _itemNumber; }
            set
            {
                _itemNumber = value;
                RaisePropertyChanged(nameof(ItemNumber));
            }
        }

        private int _quantity;
        public int Quantity
        {
            get { return _quantity; } 
            set 
            {
                _quantity = value;
                RaisePropertyChanged(nameof(Quantity));    
            }
        }

        private string _materialDescription;
        public string MaterialDescription
        {
            get { return _materialDescription; }
            set 
            {
                _materialDescription = value;
                RaisePropertyChanged(nameof(MaterialDescription));
            }
        }

        private string _unit;
        public string Unit
        {
            get { return _unit; } 
            set 
            { 
                _unit = value;
                RaisePropertyChanged(nameof(Unit));
            }
        }

        private double _unitPrice;
        public double UnitPrice
        {
            get { return _unitPrice; }
            set
            {
                _unitPrice = value;
                RaisePropertyChanged(nameof(UnitPrice));
            }
        }

        private double _cost;
        public double Cost
        {
            get { return _cost; }
            set 
            {
                _cost = value;
                RaisePropertyChanged(nameof(Cost));
            }
        }

        private int _mtag;
        public int Mtag
        {
            get { return _mtag; }
            set 
            {       _mtag = value; 
                    RaisePropertyChanged(nameof(Mtag));
            }
        }
        #endregion


        #region product property
        private Product _product = new Product();
        public Product Product
        {
            get { return _product; }
            set
            {
                _product = value;
                RaisePropertyChanged(nameof(Product));           
            }
        }

        private string _productName;
        public string ProductName
        {
            get { return _productName; }
            set 
            {
                _productName = value;
                RaisePropertyChanged(nameof(ProductName));
            }
        }

        private string _productNumber;
        public string ProductNumber
        {
            get {return _productNumber; }
            set 
            {
                _productNumber = value;
                RaisePropertyChanged(nameof(ProductNumber));
            }
        }
        /*
        private string _productDescription;
        public string ProductDescription
        {
            get { return _productDescription; }
            set
            {
                _productDescription = value;
                RaisePropertyChanged(nameof(ProductDescription));            
            }
        }*/
        /*
        private string _productIcon;
        public string ProductIcon
        {
            get { return _productIcon; }
            set 
            { 
                _productIcon = value;
                RaisePropertyChanged(nameof(ProductIcon));
            }
        }
        */
        private double _productPrice;
        public double ProductPrice
        {
            get { return _productPrice; }
            set 
            {
                _productPrice = value; 
                RaisePropertyChanged(nameof(ProductPrice)); 
            }
        }
        /*
        private string _productPicture;
        public string ProductPicture
        {
            get { return _productPicture; }
            set 
            { 
                _productPicture = value;
                RaisePropertyChanged(nameof(ProductPicture));
            }
        }
        */
        private int _ptag;
        public int Ptag
        {
            get { return _ptag;  }
            set 
            {
                _ptag = value; 
                RaisePropertyChanged(nameof(Ptag));
            }
        }

        private BomRevision _bomRevision = new BomRevision ();
        public BomRevision BomRevision
        {
            get { return _bomRevision; }
            set 
            {
                _bomRevision = value;
                RaisePropertyChanged(nameof(BomRevision));
            }
        }

        private int _revision;
        public int Revision
        {
            get { return _revision; }
            set 
            {           
                _revision = value;
                RaisePropertyChanged(nameof(Revision));
            }
        }

        private string _note;
        public string Note
        {
            get { return _note; }
            set 
            {
                _note = value;
                RaisePropertyChanged(nameof(Note));
            }
        }
        #endregion

      
        #region function property

        private int _selectedIndex = -1;
        public int SelectedIndex
        {
            get { return _selectedIndex; }
            set 
            {
                _selectedIndex= value;
                RaisePropertyChanged(nameof(SelectedIndex));
            }
        }




        #endregion


        private int _productKey = 0;

        public static MainViewModel ViewModelData = new MainViewModel();


        //public Dictionary<int, ProductTab> ProductList
        private ObservableDictionary<int, Product> pList = new ObservableDictionary<int, Product>();
        public ObservableDictionary<int, Product> PList
        {
            get { return  pList; }
            set 
            {              
                pList = value;
                RaisePropertyChanged(nameof(PList));
            }
        }

        #region show window cmd
        public ICommand NewProductCmd { get { return new RelayCommand(NewProductWindow, CanExe); } }
        public ICommand EditProductCmd { get { return new RelayCommand(EditProductWindow, CanExe); } }
        public ICommand DeleteProductCmd { get { return new RelayCommand(DeleteProductWindow, CanExe); } }
        public ICommand EditMaterialCmd { get { return new RelayCommand(EditMaterialWindow, CanExe); } }
        public ICommand SearchMaterialCmd { get { return new RelayCommand(SearchMaterialWindow,CanExe); } }
        public ICommand UpgradeBomVersionCmd { get { return new RelayCommand(UpgradeBomVersionWindow, CanExe); } }
        public ICommand IconOpenFileCmd { get { return new RelayCommand(IconOpenFileDialog, CanExe); } }
        public ICommand PictureOpenFileCmd { get { return new RelayCommand(PictureOpenFileDialog, CanExe); } }



        private void NewProductWindow()
        {                  
            Product product = new Product();
            product.Revision.Revision = 1;
         
            AddProductWin win = new AddProductWin(product);
            win.Owner = MainWindow.Instance;  //get -> this of MainWindow   
          
            var result = win.ShowDialog();
            if (result.Value)
            {
                _productKey++;
                PList.Add(_productKey, product);                            
            }       
        }


        public void Query()
        {
            /*
            Product product = new Product();
            product.Revision.Revision = 1;

            PList.Add(1, product);

            PList.Add(2, product);

            PList.Add(3, product);
            */
        }

        private void EditProductWindow()
        {
            if (SelectedIndex == -1)   //Not select for listboxitem of product 
                return;
           
            int key = 0;
           
            KeyValuePair<int, Product> kvp = PList.ElementAt(SelectedIndex);
            key = kvp.Key;
            Product = kvp.Value;

            

            var win = new EditProductWin();
            win.Owner = MainWindow.Instance;

            var result = win.ShowDialog();
            if(result.Value)
            {
                

            }
        }

        private void DeleteProductWindow()
        { 
            var win = new DeleteProductWin();
            win.Owner = MainWindow.Instance;

            var result = win.ShowDialog();
            if(result.Value)
            {

            }
        }

        private void EditMaterialWindow()
        {
            var win = new EditWindow();
            win.Owner = MainWindow.Instance;

            var result = win.ShowDialog();
            if(result.Value)
            {

            }
        }

        private void SearchMaterialWindow()
        {
            var win = new SearchWindow();
            win.Owner = MainWindow.Instance;

            var result = win.ShowDialog();
            if (result.Value)
            {

            }
        }

        private void UpgradeBomVersionWindow()
        {
            var win = new UpgradeWindow();
            win.Owner = MainWindow.Instance;

            var result = win.ShowDialog();
            if (result.Value)
            {

            }
        }

        private void IconOpenFileDialog()
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Image files |*.jpg;*.png";
            WinForms.DialogResult result = dialog.ShowDialog();
        
            if(result == WinForms.DialogResult.OK)
            {
                Product.ProductIcon = dialog.FileName;    
            }
        }

        private void PictureOpenFileDialog()
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Image files |*.jpg;*.png";
            WinForms.DialogResult result = dialog.ShowDialog();

            if(result == WinForms.DialogResult.OK)
            {
                Product.ProductPicture = dialog.FileName;    
            }
        }


        private bool CanExe()
        {
            return true;
        }
        #endregion

        public MainViewModel() 
        {


        }
    }
}
