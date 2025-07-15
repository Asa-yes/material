using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaterialRecord.Model;

namespace MaterialRecord.DAL
{
    public class LocalDb
    {
        public  Dictionary<int, ProductTab> ProductList {  get; set; } = new Dictionary<int, ProductTab>();

    }

    public class ProductTab
    {
        public int Pid { get; set; }
        public Dictionary<int, MaterialTab> VersionList { get; set; } = new Dictionary<int, MaterialTab>();
    }

    public class MaterialTab
    {
        public int ProductId { get; set; }
        public int BomVersionId { get; set; }
        public List<Material> MaterialList { get; set; } = new List<Material>();
    }
}
