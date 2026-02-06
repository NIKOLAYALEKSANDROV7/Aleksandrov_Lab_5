using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Aleksandrov_Lab_5.FolderforModel;

namespace Aleksandrov_Lab_5.FolderforModel
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }
        // Метод для заполнения данного User Control
        public void Fill(Table_Motorbike Motorbike) // Внимательно: на входе в метод экземпляр класса Table_Motorbike
        {


            label7.Text = Motorbike.ID.ToString();
            label8.Text = Motorbike.Model;
            label9.Text = Motorbike.Brand;
            label10.Text = Motorbike.Price.ToString();
            label11.Text = Motorbike.Horsepower.ToString();
            label12.Text = Motorbike.Mileage.ToString();


            pictureBoxMotorbike.Image = Image.FromFile($@"Pictures\{Motorbike.Picture}");
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }
    }


}

