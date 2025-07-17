using MaterialRecord.Notify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialRecord.Model
{
    public class Product : NotifyPropertyChanged
    {
        public string ProductName { get; set; }

        public string ProductNumber { get; set; }

        //public string ProductDescription { get; set; }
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

        //public string ProductIcon { get; set; }
        private string _productIcon;   //Icon real time updating
        public string ProductIcon
        {
            get { return _productIcon; }
            set
            {
                _productIcon = value;
                RaisePropertyChanged(nameof(ProductIcon));
            }
        }

        public double ProductPrice { get; set; }

        //public string ProductPicture { get; set; }
        private string _productPicture;     //picture real time updating
        public string ProductPicture
        {
            get { return _productPicture; }
            set 
            { 
                _productPicture = value; 
                RaisePropertyChanged(nameof(ProductPicture));
            }
        }

        public BomRevision Revision {  get; set; } = new BomRevision();

        public int Ptag {  get; set; }
    }

    public class BomRevision
    { 
        public int Revision { get; set; }

        public string Note { get; set; }
    }
}
