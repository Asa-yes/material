using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation.Peers;
using System.Windows.Input;
using Microsoft.SqlServer.Server;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Forms;
using WinForms = System.Windows.Forms;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls.Primitives;
using MaterialRecord.Command;
using MaterialRecord.View;
using MaterialRecord;
using MaterialRecord.Model;
using MaterialRecord.Notify;
using MaterialRecord.Lib;
using MaterialRecord.DAL;


namespace MaterialRecord.ViewModel
{
    public class MainViewModel : NotifyPropertyChanged
    {
        #region material property 

        private Material _material;
        public Material Material
        {  
            get { return _material; }
            set 
            {
                _material = value;
                RaisePropertyChanged(nameof(Material));
            }
        }

        private string _partName;
        public string PartName
        {
            get { return _partName; }
            set
            {
                _partName = value;
                RaisePropertyChanged(nameof(PartName));
            }
        }

        private string _partNumber;
        public string PartNumber
        {
            get { return _partNumber; }
            set
            {
                _partNumber = value;
                RaisePropertyChanged(nameof(PartNumber));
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
                CalculateTotal();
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
                CalculateTotal();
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

        private int _id;
        public int Id
        {
            get { return _id; }
            set
            {
                _id = value;
                RaisePropertyChanged(nameof(Id));
            }
        }


        #endregion


        #region product property

        private Product _product = new Product();
        public Product Product
        {
            get { return _product; }
            set
            {
                _product = value;
                RaisePropertyChanged(nameof(Product));           
            }
        }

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

        private BomVersion _bomVersion = new BomVersion();
        public BomVersion BomVersion
        {
            get { return _bomVersion; }
            set 
            {
                _bomVersion = value;
                RaisePropertyChanged(nameof(BomVersion));
            }
        }

        private int _version;
        public int Version
        {
            get { return _version; }
            set 
            {           
                _version = value;
                RaisePropertyChanged(nameof(Version));
            }
        }

        private string _notes;
        public string Notes
        {
            get { return _notes; }
            set 
            {
                _notes = value;
                RaisePropertyChanged(nameof(Notes));
            }
        }

        private string _deleteVersion;
        public string DeleteVersion
        {
            get { return _deleteVersion; }
            set
            {
                _deleteVersion = value;
                RaisePropertyChanged(nameof(DeleteVersion));
            }
        }
        #endregion

      
        #region function property

        private int _selectedIndex = -1;
        public int SelectedIndex
        {
            get { return _selectedIndex; }
            set 
            {
                _selectedIndex= value;
                RaisePropertyChanged(nameof(SelectedIndex));
            }
        }

        private int _comboxIndex;
        public int ComBoxIndex
        {
            get { return _comboxIndex; }
            set
            {
                _comboxIndex = value;
                RaisePropertyChanged(nameof(ComBoxIndex));
            }
        }

        private string _picturePath = string.Empty;
        public string PicturePath
        {
            get { return _picturePath; }
            set 
            { 
                _picturePath= value;
                RaisePropertyChanged(nameof(PicturePath));

            }
        }

        private bool _isVersionUpgrade;
        public bool IsVersionUpgrade
        {
            get { return _isVersionUpgrade; }
            set 
            {
                _isVersionUpgrade = value;
                RaisePropertyChanged(nameof(IsVersionUpgrade));
            }
        }
       
        private int _materialIndex;
        public int MaterialIndex
        {
            get { return _materialIndex; }
            set
            {
                _materialIndex = value; 
                RaisePropertyChanged(nameof(MaterialIndex));
            }
        }

        private object _objItem;
        public object ObjItem
        { 
            get { return _objItem; } 
            set 
            {   
                _objItem = value; 
                RaisePropertyChanged(nameof(ObjItem)); 
            }
        }

        private EditMaterial _editMaterial = new EditMaterial();
        public EditMaterial EditMaterial
        {
            get { return _editMaterial; }   
            set 
            {
                _editMaterial = value;
                RaisePropertyChanged(nameof(EditMaterial));
            }
        }

        private bool _searchProductNameIsChecked;
        public bool SearchProductNameIsChecked
        {
            get { return _searchProductNameIsChecked; }
            set 
            {
                _searchProductNameIsChecked = value;
                RaisePropertyChanged(nameof(SearchProductNameIsChecked));
            }
        }

        private bool _searchProductNumberIsChecked;
        public bool SearchProductNumberIsChecked
        {
            get { return _searchProductNumberIsChecked; }
            set
            {
                _searchProductNumberIsChecked = value;
                RaisePropertyChanged(nameof(SearchProductNumberIsChecked));
            }
        }

        private string _search;
        public string Search
        {
            get { return _search; }
            set 
            { 
                _search = value; 
                RaisePropertyChanged(nameof(Search)); 
            }
        }

        #endregion

        private LocalDb _localDb;
              
        public int CheckNewOrEdit;

        public static MainViewModel ViewModelData = new MainViewModel();


        private ObservableDictionary<int, Product> pList = new ObservableDictionary<int, Product>();
        public ObservableDictionary<int, Product> PList
        {
            get { return  pList; }
            set 
            {              
                pList = value;
                RaisePropertyChanged(nameof(PList));
            }
        }

        private ObservableCollection<Material> _materials = new ObservableCollection<Material>();
        public ObservableCollection<Material> Materials
        {
            get { return _materials; }
            set 
            {                
                _materials = value;
                RaisePropertyChanged(nameof(Materials));
            } 
        }

        #region show window cmd
        public ICommand NewProductCmd { get { return new RelayCommand(NewProductWindow, CanExe); } }
        //public ICommand EditProductCmd { get { return new RelayCommand(EditProductWindow, CanExe); } }
        public ICommand EditProductCmd { get { return new AsyncRelayCommand(EditProductWindow, CanExe); } }
        public ICommand DeleteProductCmd { get { return new RelayCommand(DeleteProductWindow, CanExe); } }
        public ICommand EditMaterialCmd { get { return new RelayCommand(EditMaterialWindow, CanExe); } }
        public ICommand SearchMaterialCmd { get { return new RelayCommand(SearchMaterialWindow,CanExe); } }
        public ICommand DeleteMaterialItemCmd { get { return new RelayCommand(DeleteMaterialItem, CanExe); } }
        public ICommand UpgradeBomVersionCmd { get { return new RelayCommand(UpgradeBomVersionWindow, CanExe); } }
        public ICommand IconOpenFileCmd { get { return new RelayCommand(IconOpenFileDialog, CanExe); } }
        public ICommand PictureOpenFileCmd { get { return new RelayCommand(PictureOpenFileDialog, CanExe); } }
        public ICommand SqlConnectCmd { get { return new RelayCommand(SqlConnect, CanExe); } }
        public ICommand SqlDisconnectCmd { get { return new RelayCommand(SqlDisconnect, CanExe); } }
        public ICommand SqlQueryProductCmd { get { return new AsyncRelayCommand(SqlQueryProduct, CanExe); } }


        public async Task SqlQueryProduct()
        {
            if(EditMaterial.IsChecked)
            {
                System.Windows.MessageBox.Show("Can't load in editing.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            await _localDb.QueryProduct();
            
            List<string> items = new List<string>();

            if(_localDb.Products.Count > 0)
            {
                items.Clear();
                PList.Clear();
                MainWindow.Instance.MenuItems.Items.Clear();              
                for (int i = 0; i < _localDb.Products.Count; i++)
                {
                    KeyValuePair<int, Product> kvp = _localDb.Products.ElementAt(i);
                    PList.Add(kvp);
                }
                SelectedIndex = -1;

                KeyValuePair<int, Product> def = _localDb.Products.ElementAt(0);
                items.Add(def.Value.ProductName);
                for(int i=1;i < _localDb.Products.Count;i++)
                {
                    bool exist = false;
                    for(int j=0;j < items.Count;j++)
                    {
                        if(_localDb.Products.ElementAt(i).Value.ProductName.CompareTo(items[j]) == 0)
                        {
                            exist = true;
                            break;
                        }
                    }
                    if(!exist)
                    {
                        items.Add(_localDb.Products.ElementAt(i).Value.ProductName);
                    }
                }
                foreach(string header in items)
                {           
                    var style = MainWindow.Instance.FindResource("menuit2");
                    System.Windows.Controls.MenuItem item = new System.Windows.Controls.MenuItem();
                    item.Header = header;
                    item.Style = style as Style;
                    MainWindow.Instance.MenuItems.Items.Add(item);
                    item.Click += Item_Click;
                }              
            }
            //it can edit material
            //EditMaterial.IsEnableEdit(true);
        }

        private void Item_Click(object sender, RoutedEventArgs e)
        {
            if(EditMaterial.IsChecked)
            {
                System.Windows.MessageBox.Show("Can't load in editing.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var item = sender as System.Windows.Controls.MenuItem;
            string header = item.Header as string;
            PList.Clear();
            foreach(KeyValuePair<int, Product> key in _localDb.Products)
            {
                if (key.Value.ProductName.CompareTo(header) == 0)
                    PList.Add(key);
            }
            //it can edit material
            //EditMaterial.IsEnableEdit(true);
        }

        private void NewProductWindow()
        {         
            Product product = new Product();
            
            product.Version.Version = 1;
            product.Version.Note = string.Empty;
            product.ProductDescription = string.Empty;
            product.ProductIcon = string.Empty;
            product.ProductPicture = string.Empty;
            product.ProductPrice = 0;
            product.Versions.Add(product.Version);
         
            AddProductWin win = new AddProductWin(product);
            win.Owner = MainWindow.Instance;  //get -> this of MainWindow   
          
            var result = win.ShowDialog();
            if (result.Value)
            {
                //added a new tag_id number
                product.Ptag = LogKey(DAL.Keys.productkey); //tag_id of product as pk
                
                if(_localDb.AddProduct(product) == 1)
                    PList.Add(product.Ptag, product);

                int key = LogKey(DAL.Keys.versionkey);
                _localDb.LogBomVersion(key, product.Version, product.Ptag);
            }       
        }

        private async Task EditProductWindow()
        {
            if(SelectedIndex == -1)   //Not select for listboxitem of product 
                return;
  
            int key;     
            KeyValuePair<int, Product> kvp = PList.ElementAt(SelectedIndex);
            key = kvp.Key;
            Product = kvp.Value;
            
            var win = new EditProductWin();
            win.Owner = MainWindow.Instance;

            var result = win.ShowDialog();
            if(result.Value)
            {             
                Product.ProductPicture = PicturePath;               
                _localDb.UpdateProduct(Product);
                int ver = Version;
                //Query material if want edit material
                if(EditMaterial.IsChecked)
                {                   
                    await _localDb.QueryMaterial(Product.Ptag,ver);
                    Materials.Clear();
                    if(_localDb.Materials.Count > 0)
                    {
                        foreach(KeyValuePair<int,Material> m in _localDb.Materials)
                        {
                            Materials.Add(m.Value);
                        }
                    }                   
                }
            }
        }

        private void DeleteProductWindow()
        {
            if(SelectedIndex == -1)
                return;

            if(EditMaterial.IsChecked)
            {
                System.Windows.MessageBox.Show("Can't delete in editing.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int key;
            KeyValuePair<int,Product> kvp = PList.ElementAt(SelectedIndex);
            key = kvp.Key;
            Product = kvp.Value;
            
            var win = new DeleteProductWin();
            win.Owner = MainWindow.Instance;

            var result1 = win.ShowDialog();
            if(result1.Value)
            {
                string s1 = string.Format("Delete {0} with product number is {1}.",Product.ProductName,Product.ProductNumber);
                MessageBoxResult result2 = System.Windows.MessageBox.Show(s1,"Delete Product",MessageBoxButton.YesNo, MessageBoxImage.Question);
                if(result2 == MessageBoxResult.Yes)     //delete product and clear relational
                {
                    if(_localDb.DeleteProduct(key) != 0)
                    {
                        PList.Remove(key);
                        PicturePath = string.Empty;                       
                        Notes = string.Empty;
                        Version = 0;
                        if(Materials.Count > 0)
                        {
                            if(Materials.ElementAt(0).Mtag == key)
                                Materials.Clear();
                        }
                    }
                }
            }
        }

        private void EditMaterialWindow()
        {
            if(SelectedIndex == -1 || EditMaterial.IsChecked == false) //return if no any product selected
                return;

            int key = 0;
            KeyValuePair<int, Product> kvp = PList.ElementAt(SelectedIndex);
            key = kvp.Key;
            Product = kvp.Value;

            var win = new EditWindow();
            win.Owner = MainWindow.Instance;

            Material item = Material;
            if(CheckNewOrEdit == 1)     //init the window is add or edit status
                ClearEditWindow();

            if(CheckNewOrEdit == 2)
            {
                if(MaterialIndex == -1 || Materials.Count < 1) //return if no material item selected or no any material item
                    return;

                RecordEditWindow(item);
            }   
                           
            var result = win.ShowDialog();
            if(result.Value)
            {              
                //add new item otherwise edit item
                if (CheckNewOrEdit == 1)
                {                    
                    Material material = new Material();
                    material.PartName = PartName;
                    material.PartNumber = PartNumber;
                    material.Quantity = Quantity;
                    material.MaterialDescription = MaterialDescription;
                    material.Unit = Unit;
                    material.UnitPrice = UnitPrice;
                    material.Cost = Cost;
                    material.Version = Version;
                    material.Mtag = Product.Ptag;                  
                    material.Id = LogKey(DAL.Keys.materialkey);
                    if(_localDb.AddMaterial(material.Id, material) == 1)
                        Materials.Add(material);
                   //else insert database failed
                }
                if(CheckNewOrEdit == 2)
                {                  
                    item.PartName = PartName;
                    item.PartNumber = PartNumber;
                    item.Quantity = Quantity; 
                    item.MaterialDescription = MaterialDescription;
                    item.Unit = Unit;
                    item.UnitPrice = UnitPrice;
                    item.Cost = Cost;
                    item.Version = Version;           
                    //針對要改的部分回寫到db                                       
                    if(_localDb.UpdateMaterial(item.Id, item) == 1)
                    {
                        Materials[MaterialIndex] = item;
                        var obj = ObjItem as System.Windows.Controls.DataGrid;
                        if(obj != null)
                            obj.Items.Refresh();
                    }
                }
            }
        }

        private void ClearEditWindow()
        {
            PartName = string.Empty;
            PartNumber = string.Empty;
            Quantity = 0;
            MaterialDescription = string.Empty;
            Unit = string.Empty; ;
            UnitPrice = 0.0;
            Cost = 0.0;
        }

        private void RecordEditWindow(Material item)
        {
            PartName = item.PartName;
            PartNumber = item.PartNumber;
            Quantity = item.Quantity;
            MaterialDescription = item.MaterialDescription;
            Unit = item.Unit;
            UnitPrice = item.UnitPrice;
            Cost = item.Cost;
        }

        private void SearchMaterialWindow()
        {
            if(Materials.Count < 1 || EditMaterial.IsChecked == false)
                return;

            var win = new SearchWindow();
            win.Owner = MainWindow.Instance;

            var result = win.ShowDialog();
            if (result.Value)
            {               
                var obj = ObjItem as System.Windows.Controls.DataGrid;
                if (obj != null)
                {
                    if(string.IsNullOrEmpty(Search))
                    {
                        obj.Items.Refresh();
                        return;
                    }                                             
                    if(SearchProductNameIsChecked)
                    {                      
                        int i = 0;
                        foreach(Material item in obj.Items)
                        {                           
                            if(item.PartName.Contains(Search))
                            {
                                System.Windows.Controls.DataGridCell cell = GetCell(obj, i, 0);
                                cell.Foreground = Brushes.Red;                            
                                cell.Selected += Cell_Selected;
                            }
                            i++;
                        }
                    }
                    if(SearchProductNumberIsChecked)
                    {
                        int i = 0;
                        foreach(Material item in obj.Items)
                        {
                            if(item.PartNumber.CompareTo(Search) == 0)
                            {
                                System.Windows.Controls.DataGridCell cell = GetCell(obj, i, 1);
                                cell.Foreground = Brushes.Red;
                                cell.Selected += Cell_Selected;
                            }
                            i++;
                        }
                    }                    
                }
            }
        }

        private void Cell_Selected(object sender, RoutedEventArgs e)
        {
            //System.Windows.Controls.DataGridCell cell = sender as System.Windows.Controls.DataGridCell;                  
            //cell.Foreground = Brushes.Black; 
            var obj = ObjItem as System.Windows.Controls.DataGrid;
            obj.Items.Refresh();
        }

        private System.Windows.Controls.DataGridRow GetRow(System.Windows.Controls.DataGrid dataGrid, int rowIndex)
        {
            DataGridRow rowContainer = (DataGridRow)dataGrid.ItemContainerGenerator.ContainerFromIndex(rowIndex);
            if (rowContainer == null)
            {
                dataGrid.UpdateLayout();
                dataGrid.ScrollIntoView(dataGrid.Items[rowIndex]);
                rowContainer = (DataGridRow)dataGrid.ItemContainerGenerator.ContainerFromIndex(rowIndex);
            }
            return rowContainer;
        }

        private System.Windows.Controls.DataGridCell GetCell(System.Windows.Controls.DataGrid dataGrid, int rowIndex, int columnIndex)
        {
            DataGridRow rowContainer = GetRow(dataGrid,rowIndex);
            if (rowContainer != null)
            {
                DataGridCellsPresenter presenter = GetVisualChild<DataGridCellsPresenter>(rowContainer);
                System.Windows.Controls.DataGridCell cell = (System.Windows.Controls.DataGridCell)presenter.ItemContainerGenerator.ContainerFromIndex(columnIndex);
                if (cell == null)
                {
                    dataGrid.ScrollIntoView(rowContainer, dataGrid.Columns[columnIndex]);
                    cell = (System.Windows.Controls.DataGridCell)presenter.ItemContainerGenerator.ContainerFromIndex(columnIndex);
                }
                return cell;
            }
            return null;
        }

        private T GetVisualChild<T>(Visual parent) where T : Visual
        {
            T child = default(T);
            int numVisuals = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < numVisuals; i++)
            {
                Visual v = (Visual)VisualTreeHelper.GetChild(parent, i);
                child = v as T;
                if (child == null)
                {
                    child = GetVisualChild<T>(v);
                }
                if (child != null)
                {
                    break;
                }
            }
            return child;
        }

        private void DeleteMaterialItem()
        {
            if(MaterialIndex == -1 || Materials.Count < 1)
                return;

            int key = Materials.ElementAt(MaterialIndex).Id;
            if(_localDb.DeleteMaterial(key) == 1)
                Materials.RemoveAt(MaterialIndex);
        }

        private void UpgradeBomVersionWindow()
        {
            if(SelectedIndex == -1)
                return;

            int key;
            KeyValuePair<int, Product> kvp = PList.ElementAt(SelectedIndex);
            key = kvp.Key;
            Product = kvp.Value;

            IsVersionUpgrade = false;

            var win = new UpgradeWindow();
            win.Owner = MainWindow.Instance;

            var result1 = win.ShowDialog();
            if (result1.Value)
            {
                if(!IsVersionUpgrade)
                    return;
                if(string.IsNullOrEmpty(Notes))
                {
                    MessageBoxResult result2 = System.Windows.MessageBox.Show("Notes can't empty.", "Warning", MessageBoxButton.OK,MessageBoxImage.Warning);
                    if (result2 == MessageBoxResult.OK)
                        return;
                }
                BomVersion newver = new BomVersion();
                newver.Version = Product.Versions[Product.Versions.Count - 1].Version + 1;
                newver.Note = Notes;
                Product.Versions.Add(newver);
                Product.Version = newver;   //Product.Version = newver使Product.Version總是紀錄最後一版,在EditProductWindow() save後_localDb.UpdateProduct(Product)
                Version = newver.Version;   //或目前UpgradeBomVersionWindow()的_localDb.UpdateProduct(Product) -> product_version只做做後一版的紀錄
                ComBoxIndex = Version - 1;  //To change combox move last version 
                _localDb.UpdateProduct(Product);                
                int pk = LogKey(DAL.Keys.versionkey);
                _localDb.LogBomVersion(pk, Product.Version, Product.Ptag);
                //update old material version data,after add new edit data
                if(Materials.Count > 0)
                {
                    for(int i=0;i<Materials.Count;i++)
                    {
                        Materials[i].Id = LogKey(DAL.Keys.materialkey);
                        Materials[i].Version = newver.Version;
                        _localDb.AddMaterial(Materials[i].Id, Materials[i]);
                    }
                }
            }
        }

        private void IconOpenFileDialog()
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Image files |*.jpg;*.png";
            WinForms.DialogResult result = dialog.ShowDialog();
        
            if(result == WinForms.DialogResult.OK)
            {
                Product.ProductIcon = dialog.FileName;    
            }
        }

        private void PictureOpenFileDialog()
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Image files |*.jpg;*.png";
            WinForms.DialogResult result = dialog.ShowDialog();

            if(result == WinForms.DialogResult.OK)
            {
                PicturePath = dialog.FileName;    
            }
        }

        public void SqlConnect()
        {                   
            if(_localDb.SqlConnect())
            {
                System.Windows.MessageBox.Show("資料庫連線成功","SQL");
            }    
        }

        public void SqlDisconnect() 
        {
            _localDb.SqlDisconnect();
            System.Windows.MessageBox.Show("資料庫斷線離開", "SQL");
        }

        private bool CanExe()
        {
            return true;
        }
        #endregion

        private void CalculateTotal()
        {
            Cost = Quantity * UnitPrice;
        }

        private int LogKey(DAL.Keys keys)
        {
            int ver;
            ver = _localDb.GetKeyValue(keys);
            //update value (counting) for db pk using
            _localDb.LogKeyValue(++ver, keys);

            return ver;
        }


        public MainViewModel() 
        {
            _localDb = new LocalDb();
        
        }
    }

    public class EditMaterial:NotifyPropertyChanged
    {
        private object _objItem;
        public object ObjItem
        {
            get { return _objItem; }
            set
            {
                _objItem = value;
                RaisePropertyChanged(nameof(ObjItem));
            }
        }

        private bool _isChecked;
        public bool IsChecked
        {
            get { return _isChecked; }
            set
            {
                _isChecked = value;
                RaisePropertyChanged(nameof(IsChecked));
            }
        }

        public void IsEnableEdit(bool value) 
        {
            if (ObjItem != null)
            {
                var v = ObjItem as System.Windows.Controls.ListBox;
                v.IsEnabled = value;
            }
        }
    }



}
