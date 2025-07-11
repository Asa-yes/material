using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialRecord.Model
{
    internal class Product
    {
        public string ProductName { get; set; }

        public string ProductNumber { get; set; }

        public string ProductDescription { get; set; }

        public string ProductIcon { get; set; }

        public double ProductPrice { get; set; }

        public string ProductPicture { get; set; }

        public BomRevision Revision {  get; set; }

        public int Ptag {  get; set; }
    }

    internal class BomRevision
    { 
        public int Revision { get; set; }

        public string Note { get; set; }
    }
}
