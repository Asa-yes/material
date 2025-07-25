using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaterialRecord.Model;
using MySql.Data.MySqlClient;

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

        public void Read() 
        { 
            string sqlcmd = "select * from logkey";

            try
            {
                _connection.Open();

                MySqlCommand cmd = new MySqlCommand(sqlcmd,_connection);
                MySqlDataReader reader = cmd.ExecuteReader();

                List<object> list = new List<object>();

                while(reader.Read())
                {
                    list.Add(reader.GetInt32("productkey"));    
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






    }
}
