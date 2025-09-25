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
    public partial class FrmCategory : Form
    {
        private readonly ICategoryService _categoryService;

        public FrmCategory()
        {
            _categoryService = new CategoryManager(new EFCategoryDal());
            InitializeComponent();
        }

        void list()
        {
            var categoryValues = _categoryService.TGetAll();
            dataGridView1.DataSource = categoryValues;
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            list();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Category category = new Category();
            category.CategoryName = txtCategoryName.Text;
            category.CategoryStatus = true;
            _categoryService.TInsert(category);

            list();

            MessageBox.Show("Kategori Eklendi");
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtCategoryID.Text);
            var deletedCategoryValues = _categoryService.TGetById(id);
            _categoryService.TDelete(deletedCategoryValues);

            list();

            MessageBox.Show("Kategori Silindi");

        }

        private void btnGetById_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtCategoryID.Text);
            var categoryValues = _categoryService.TGetById(id);

            dataGridView1.DataSource = new List<Category> { categoryValues };


        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            
            int updateId = int.Parse(txtCategoryID.Text);
            var updatedCategoryValues = _categoryService.TGetById(updateId);
            updatedCategoryValues.CategoryName = txtCategoryName.Text;
            updatedCategoryValues.CategoryStatus = true;
            _categoryService.TUpdate(updatedCategoryValues);
            list();
            MessageBox.Show("Kategori Güncellendi");

        }
    }
}
