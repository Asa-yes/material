using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaterialRecord.Model;
using MySql.Data.MySqlClient;


namespace MaterialRecord.DAL
{
    public class LocalDb
    {
        
        private MySqlDb _sql;

        public Dictionary<int, Product> Products {  get; set; } = new Dictionary<int, Product>();

        public Dictionary<int, Material> Materials { get; set; } = new Dictionary<int, Material>();

        public LocalDb()
        {
            _sql = new MySqlDb();
        }

        public bool SqlConnect() 
        { 
            return _sql.Connect(); 
        }

        public void SqlDisconnect()
        { 
            _sql.Disconnect(); 
        }

        public int GetKeyValue(Keys keys)
        {
            string sqlcmd = "select * from logkey";
            _sql.ReadKey(sqlcmd, out int key,keys);
            
            return key;
        }

        public int LogKeyValue(int id,Keys keys)
        {
            string sqlcmd = string.Empty;
            if(Keys.productkey == keys)
                sqlcmd = string.Format("update logkey set productkey = {0} where id = 1", id);
            if(Keys.materialkey == keys)
                sqlcmd = string.Format("update logkey set materialkey = {0} where id = 1", id);
            if (Keys.versionkey == keys)
                sqlcmd = string.Format("update logkey set versionkey = {0} where id = 1", id);

            return _sql.Update(sqlcmd);
        }

        public int AddProduct(Product product)
        {
            int result;
            string sqlcmd,values;
            sqlcmd = "insert into product (tag_id,product_name,product_number,product_version,product_note) ";
            values = string.Format("values({0},'{1}','{2}',{3},'{4}')", product.Ptag, product.ProductName, product.ProductNumber, product.Version.Version,product.Version.Note);
            sqlcmd += values;
            result = _sql.Insert(sqlcmd);
            return result;
        }

        public int UpdateProduct(Product product) 
        {
            int result;
            string sqlcmd,path1,path2;

            path1 = product.ProductIcon;
            path2 = product.ProductPicture;
            sqlcmd = string.Format("update product set product_description = '{0}' ," +
                                                       "product_icon = '{1}' ," +
                                                       "product_price = {2} ," +
                                                       "product_picture = '{3}' ," +
                                                       "product_version = {4} ," +
                                                       "product_note = '{5}' " +
                                                       "where tag_id = {6}"
                                                       ,product.ProductDescription, path1.Replace("\\","\\\\"),product.ProductPrice ,path2.Replace("\\", "\\\\"), product.Version.Version, product.Version.Note,product.Ptag);
            result = _sql.Update(sqlcmd);
            return result;
        }

        public int AddMaterial(Material material)
        {
            int result;
            string sqlcmd,values;
            sqlcmd = "insert into material(partname,partnumber,quantity,material_description,unit,unit_price,cost,version,mtag) ";
            values = string.Format("values('{0}','{1}',{2},'{3}','{4}',{5},{6},{7},{8})",
                                   material.PartName,material.PartNumber,material.Quantity,material.MaterialDescription,material.Unit,material.UnitPrice,material.Cost,material.Version,material.Mtag);
            sqlcmd += values;        
            result = _sql.Insert(sqlcmd);
            return result;
        }

        public int LogBomVersion(int id, BomVersion ver,int ptag)
        {
            int result;
            string sqlcmd;
            sqlcmd = string.Format("insert into logversion values({0}, {1}, '{2}', {3})",id,ver.Version,ver.Note,ptag);
            result= _sql.Insert(sqlcmd);

            return result;
        }

        public async Task QueryMaterial()
        {
            string sqlcmd;
            sqlcmd = "select * from material";
            await _sql.QueryMaterial(sqlcmd, Materials);

            //int a = Materials.ElementAt(0).Key;
        }

        public async Task QueryProduct()
        {
            await _sql.QueryProduct(Products);
        }

    }

    public class VersionTab
    {
        public int TagId { get; set; }
        public int Version { get; set; }
        public string Note { get; set; }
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

    public enum Keys : int
    {
        productkey = 1,
        materialkey,
        versionkey
    };

    public class MySqlDb
    {
        private MySqlConnection _connection = null;
        private string execptionMsg = string.Empty;

        
        public bool Connect()
        {        
            MySqlConnectionStringBuilder connectInfo = new MySqlConnectionStringBuilder();
            connectInfo.Database = "mydb";
            connectInfo.Server = "127.0.0.1";
            connectInfo.Port = 3306;            
            connectInfo.UserID = "root";
            connectInfo.Password = "12345";
            connectInfo.CharacterSet = "utf8";
           
            _connection = new MySqlConnection(connectInfo.ConnectionString);
            if(_connection != null)           
                return true;
            return false;           
        }

        public void Disconnect()
        {
            if(_connection != null)
            {
                if(_connection.State != System.Data.ConnectionState.Closed)
                {
                    _connection.Close();                  
                }
                _connection.Dispose();
            }
        }

        public int Update(string sqlcmd)
        {
            int result = 0;
            try 
            {             
                _connection.Open();

                MySqlCommand cmd = new MySqlCommand(sqlcmd, _connection);                
                result = cmd.ExecuteNonQuery();
            }
            catch(SqlException e)
            {
                execptionMsg = e.Message;
            }
            catch(Exception e)
            {
                execptionMsg = e.Message;
            }
            finally 
            { 
                _connection?.Close(); 
            }
            return result;
        }

        public int Insert(string sqlcmd)
        {
            int result = 0;
            try 
            {              
                _connection.Open();
              
                MySqlCommand cmd = new MySqlCommand(sqlcmd, _connection);
                result = cmd.ExecuteNonQuery();
            }
            catch(SqlException e)
            {
                execptionMsg = e.Message;
            }
            catch(Exception e)
            {
                execptionMsg = e.Message;
            }
            finally 
            { 
                _connection?.Close();
            }

            return result;
        }

        public void ReadKey(string sqlcmd,out int key,Keys keys) 
        {           
            key = 0;
            try
            {                              
                _connection.Open();

                MySqlCommand cmd = new MySqlCommand(sqlcmd,_connection);
                MySqlDataReader reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    if(Keys.productkey == keys)
                        key = reader.GetInt32(1);
                    if(Keys.materialkey == keys)
                        key = reader.GetInt32(2);
                    if (Keys.versionkey == keys)
                        key = reader.GetInt32(3);
                }               
            }
            catch(MySqlException e)
            {
                execptionMsg = e.Message;
            }
            catch(Exception e)
            {  
                execptionMsg = e.Message;
            }
            finally 
            {
                _connection?.Close(); 
            }       
        }

        public async Task QueryMaterial(string sqlcmd, Dictionary<int, Material>mats)
        {         
            try
            {
                await _connection.OpenAsync();
                MySqlCommand cmd = new MySqlCommand(sqlcmd,_connection);
                var reader = await cmd.ExecuteReaderAsync();

                while(await reader.ReadAsync())
                {
                    int key;
                    Material material = new Material();
                    key = reader.GetInt32(0);
                    material.PartName = reader.GetString(1);
                    material.PartNumber = reader.GetString(2);
                    material.Quantity = reader.GetInt32(3);
                    material.MaterialDescription = reader.GetString(4);
                    material.Unit = reader.GetString(5);
                    material.UnitPrice = (double)reader.GetValue(6);
                    material.Cost = (double)reader.GetValue(7);
                    material.Version = reader.GetInt32(8);
                    material.Mtag = reader.GetInt32(9);
                    mats.Add(key, material);
                }               
            }
            catch(SqlException e)
            {
                execptionMsg = e.Message;
            }
            catch(Exception e)
            {
                execptionMsg = e.Message;
            }
            finally 
            {
                _connection?.Close(); 
            }         
        }

        public async Task QueryProduct(Dictionary<int, Product> prods)
        {
            try
            {
                List<VersionTab> vertab = new List<VersionTab>();
                
                await _connection.OpenAsync();

                using(var cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = "select * from logversion order by vtag asc;";
                    using(var reader = await cmd.ExecuteReaderAsync())
                    {
                        while(await reader.ReadAsync())
                        {
                            VersionTab ver = new VersionTab();
                            ver.TagId = reader.GetInt32(3);
                            ver.Note = reader.GetString(2);
                            ver.Version = reader.GetInt32(1);
                            vertab.Add(ver);    
                        }
                    }
                }   
          
                using (var cmd = _connection.CreateCommand())
                {
                    cmd.CommandText = "select * from product;";
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        { 
                            Product product = new Product();                         
                            product.Ptag = reader.GetInt32(0);
                            product.ProductName = reader.GetString(1);
                            product.ProductNumber = reader.GetString(2);
                            product.ProductDescription = reader.GetString(3);
                            product.ProductIcon = reader.GetString(4);
                            product.ProductPrice = (double)reader.GetValue(5);
                            product.ProductPicture = reader.GetString(6);
                            product.Version.Version = reader.GetInt32(7);
                            product.Version.Note = reader.GetString(8);
                            prods.Add(product.Ptag, product);
                        }
                    }
                }
            
                for(int i = 0;i < prods.Count;i++)
                {
                    for(int j = 0;j < vertab.Count;j++ )
                    {
                        if(prods.ElementAt(i).Key == vertab[j].TagId)
                        {
                            Product p = prods.ElementAt(i).Value as Product;
                            if(p != null) 
                            { 
                                BomVersion version = new BomVersion();
                                version.Version = vertab[j].Version;
                                version.Note = vertab[j].Note;
                                p.Versions.Add(version);
                            }
                        }
                    }
                }
                vertab.Clear();    
            }
            catch (SqlException e)
            {
                execptionMsg = e.Message;
            }
            catch (Exception e)
            {
                execptionMsg = e.Message;
            }
            finally
            {
                _connection?.Close();
            }
        }

    }
}
