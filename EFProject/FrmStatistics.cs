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
    public partial class FrmStatistics : Form
    {
        public FrmStatistics()
        {
            InitializeComponent();
        }
        EgitimKampiEFTravelDbEntities db = new EgitimKampiEFTravelDbEntities();
        private void FrmStatistics_Load(object sender, EventArgs e)
        {
            lblLocationCount.Text = db.Location.Count().ToString();
   
            lblSumCapasity.Text = db.Location.Sum(x => x.LocationCapacity).ToString();
  
            lblGuideCount.Text = db.Guide.Count().ToString();
     
            lblAvgCapacity.Text = db.Location.Average(x => x.LocationCapacity)?.ToString("0.00");

            lblAvgLocationPrice.Text = db.Location.Average(x => x.LocationPrice)?.ToString("0.00") + "₺";
         
            int lastCountryId= db.Location.Max(x => x.LocationId);
            lblLastCountryName.Text = db.Location.Where(x => x.LocationId == lastCountryId).Select(y => y.LocationCountry).FirstOrDefault();
            lblCappadociaLocationCapacity.Text=db.Location.Where(l=> l.LocationCity== "Kapadokya").Select(y=>y.LocationCapacity).FirstOrDefault().ToString();
      
            lblTurkiyeCapacityAvg.Text = db.Location.Where(x => x.LocationCountry == "Türkiye").Average(y => y.LocationCapacity)?.ToString("0.00");
           
            var RomaGuideId = db.Location.Where(x => x.LocationCity == "Roma").Select(y => y.GuideId).FirstOrDefault();
            lblRomaGuideName.Text = db.Guide.Where(x => x.GuideId == RomaGuideId).Select(y => y.GuideName + " " + y.GuideSurname).FirstOrDefault();

            var maxCapacity = db.Location.Max(x => x.LocationCapacity);
            lblMaxCapacityLocation.Text = db.Location.Where(x => x.LocationCapacity == maxCapacity).Select(y => y.LocationCity).FirstOrDefault();


            var maxPrice = db.Location.Max(x => x.LocationPrice);
            lblMaxPriceLocation.Text = db.Location.Where(x => x.LocationPrice == maxPrice).Select(y => y.LocationCity).FirstOrDefault().ToString();

            var guideIdByNameAysegul = db.Guide.Where(x => x.GuideName == "Ayşegül" && x.GuideSurname== "Çınar").Select(y => y.GuideId).FirstOrDefault();
            var AysegulCinarLocationCount = db.Location.Where(x => x.GuideId == guideIdByNameAysegul).Count();
            lblAysegulCinarLocationCount.Text = AysegulCinarLocationCount.ToString();








        }
    }
}
