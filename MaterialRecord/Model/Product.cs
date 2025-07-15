using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialRecord.Model
{
    public class Product
    {
        public string ProductName { get; set; }

        public string ProductNumber { get; set; }

        public string ProductDescription { get; set; }

        public string ProductIcon { get; set; }

        public double ProductPrice { get; set; }

        public string ProductPicture { get; set; }

        public BomRevision Revision {  get; set; } = new BomRevision();

        public int Ptag {  get; set; }
    }

    public class BomRevision
    { 
        public int Revision { get; set; }

        public string Note { get; set; }
    }
}
