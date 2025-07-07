using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialRecord.Model
{
    internal class Material
    {
        public string ItemNumber { get; set; }

        public string PartNumber {  get; set; }

        public int Quantity {  get; set; }

        public string MaterialDescription { get; set; }

        public string Unit {  get; set; }

        public double UnitPrice { get; set; }

        public double Cost { get; set; }

        public int Tag {  get; set; }
    }
}
