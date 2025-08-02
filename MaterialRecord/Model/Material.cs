using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialRecord.Model
{
    public class Material
    {
        public string PartName { get; set; }

        public string PartNumber { get; set; }

        public int Quantity { get; set; }

        public string MaterialDescription { get; set; }

        public string Unit { get; set; }

        public double UnitPrice { get; set; }

        public double Cost { get; set; }

        public int Version { get; set; }

        public int Mtag { get; set; }

        public int Id { get; set; }
    }

    public enum Units : int 
    {
        piece = 1, 
        set, 
        box,
        bottle,
        can,
        tube,
        bag,
        roll,
        drop,
        mm,
        cm,
        m,
        inch,
        foot,
        tsun,
        tfoot,
        ml,
        l,
        g,
        oz,
        kg,
        lb
    }

}
