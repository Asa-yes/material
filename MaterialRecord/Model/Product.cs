using MaterialRecord.Notify;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialRecord.Model
{
    public class Product : NotifyPropertyChanged
    {
        public string ProductName { get; set; }

        public string ProductNumber { get; set; }
      
        private string _productDescription;     //text real time updating
        public string ProductDescription
        {
            get { return _productDescription; }
            set
            {
                _productDescription = value;
                RaisePropertyChanged(nameof(ProductDescription));
            }
        }
     
        private string _productIcon = string.Empty;   //Icon real time updating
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

        private string _productPicture = string.Empty;     //picture real time updating
        public string ProductPicture
        {
            get { return _productPicture; }
            set 
            { 
                _productPicture = value; 
                RaisePropertyChanged(nameof(ProductPicture));
            }
        }

        public BomVersion Version{  get; set; } = new BomVersion();

        public ObservableCollection<BomVersion> Versions { get; set; } = new ObservableCollection<BomVersion>();

        public int Ptag {  get; set; }
    }

    public class BomVersion
    { 
        public int Version { get; set; }

        public string Note { get; set; }
    }

}
