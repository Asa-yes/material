using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation.Peers;
using MaterialRecord.Model;
using MaterialRecord.Notify;


namespace MaterialRecord.ViewModel
{
    internal class ViewModel : NotifyPropertyChanged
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

        private string _productDescription;
        public string ProductDescription
        {
            get { return _productDescription; }
            set
            {
                _productDescription = value;
                RaisePropertyChanged(nameof(ProductDescription));            
            }
        }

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

        private BomRevision _bomRevision;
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










        public ViewModel() 
        {
          
        }
    }
}
