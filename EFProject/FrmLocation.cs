using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EFProject
{
    public partial class FrmLocation : Form
    {
        public FrmLocation()
        {
            InitializeComponent();
        }
        EgitimKampiEFTravelDbEntities db = new EgitimKampiEFTravelDbEntities();
        private void btnList_Click(object sender, EventArgs e)
        {
            var values = db.Location.ToList();
            dataGridView1.DataSource = values;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Location loc = new Location();
            loc.LocationCapacity = byte.Parse(nudCapacity.Value.ToString());
            loc.LocationCity = txtCity.Text;
            loc.LocationCountry = txtCountry.Text;
            loc.LocationPrice = decimal.Parse(txtPrice.Text);
            loc.DayNight = txtDayNight.Text;
            loc.GuideId = int.Parse(cmbGuide.SelectedValue.ToString());
            db.Location.Add(loc);
            db.SaveChanges();
            var values = db.Location.ToList();
            dataGridView1.DataSource = values;
            MessageBox.Show("Location eklendi");


        }

        // FrmLocation_Load metodu, form yüklendiğinde rehber listesini ComboBox'a yükler.
        private void FrmLocation_Load(object sender, EventArgs e)
        {
            var values = db.Guide.ToList(); // Rehberleri veritabanından alır.
            var guideList = values.Select(v => new
            {
                FullName = v.GuideName + " " + v.GuideSurname, // Rehberin tam adını oluşturur.
                v.GuideId // Rehberin kimlik numarasını alır.
            }).ToList(); // Anonim nesneleri listeye dönüştürür.

            cmbGuide.DisplayMember = "FullName"; // ComboBox'ta gösterilecek özelliği ayarlar.
            cmbGuide.ValueMember = "GuideId"; // ComboBox'ta her öğeye karşılık gelen değeri ayarlar.
            cmbGuide.DataSource = guideList; // ComboBox'ın veri kaynağını ayarlar.
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            var deletedValue = db.Location.Find(id);
            db.Location.Remove(deletedValue);
            db.SaveChanges();
            MessageBox.Show("Location silindi");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id= int.Parse(txtID.Text);
            var updatedValue = db.Location.Find(id);
            updatedValue.LocationCity = txtCity.Text;
            updatedValue.LocationCountry = txtCountry.Text;
            updatedValue.LocationCapacity = byte.Parse(nudCapacity.Value.ToString());
            updatedValue.LocationPrice = decimal.Parse(txtPrice.Text);
            updatedValue.DayNight = txtDayNight.Text;
            updatedValue.GuideId = int.Parse(cmbGuide.SelectedValue.ToString());
            db.SaveChanges();
            MessageBox.Show("Location güncellendi");

        }
    }
}
