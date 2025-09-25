using BusinessLayer.Abstract;
using BusinessLayer.Concrete;
using DataAccessLayer.EntityFraemwork;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class FrmProduct : Form
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService; 

        public FrmProduct()
        {
            _productService = new ProductManager(new EFProductDal());
            _categoryService = new CategoryManager(new EFCategoryDal());

            InitializeComponent();
        }

        void Clear()
        {
            txtProductName.Text = "";
            txtProductID.Text = "";
            txtDescreption.Text = "";
            txtProductPrice.Text = "";
            txtProductStock.Text = "";
            cmbCategory.SelectedIndex = -1;
        }

        void list()
        {
            var productValues = _productService.TGetAll();
            dataGridView1.DataSource = productValues;
        }

        void LoadCategories()
        {
            var categories = _categoryService.TGetAll();
            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryId";
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            list();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            Product product = new Product();
            product.Productname = txtProductName.Text;
            product.ProductStock = int.Parse(txtProductStock.Text);
            product.ProductPrice = decimal.Parse(txtProductPrice.Text);
            product.ProductDescription = txtDescreption.Text;
            product.CategoryId = int.Parse(cmbCategory.SelectedValue.ToString());
            _productService.TInsert(product);
            list();
            Clear();
            MessageBox.Show("Ürün Eklendi");

        }

        private void btnDel_Click(object sender, EventArgs e)
        {

            int id = int.Parse(txtProductID.Text);
            var deletedProductValues = _productService.TGetById(id);
            _productService.TDelete(deletedProductValues);
            list();
            Clear();
            MessageBox.Show("Ürün Silindi");

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id= int.Parse(txtProductID.Text);
            var updateProductValues = _productService.TGetById(id);
            updateProductValues.Productname = txtProductName.Text;
            updateProductValues.ProductStock = int.Parse(txtProductStock.Text);
            updateProductValues.ProductPrice = decimal.Parse(txtProductPrice.Text);
            updateProductValues.ProductDescription = txtDescreption.Text;
            updateProductValues.CategoryId = int.Parse(cmbCategory.SelectedValue.ToString());
            _productService.TUpdate(updateProductValues);
            list();
            Clear();
            MessageBox.Show("Ürün Güncellendi");
           


        }

        private void btnGetById_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtProductID.Text);
            var productValue = _productService.TGetById(id);
            if (productValue != null)
            {
                // DataGridView bir nesne koleksiyonu bekler, tek bir nesneyi listeye alıp atayın
                dataGridView1.DataSource = new List<Product> { productValue };
            }
            else
            {
                dataGridView1.DataSource = null;
                MessageBox.Show("Ürün bulunamadı");
            }
            Clear();
            MessageBox.Show("ID'ye Göre Ürün Getirildi");
           
        }
        
        private void btnList2_Click(object sender, EventArgs e)
        {
            var values = _productService.TGetProductWithCategory();
            dataGridView1.DataSource = values;
        }

        private void FrmProduct_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }
    }
}
