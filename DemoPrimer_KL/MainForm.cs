using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DemoPrimer_KL
{
    public partial class MainForm : Form
    {
        DemkatestklContext datashoes = new DemkatestklContext();

        public MainForm()
        {
            InitializeComponent();
            upload();
            
        }

        void upload()
        { 
            var shoes = datashoes.Shoes.ToList();
            shoesGrid.DataSource = shoes;

            // Меняем заголовки колонок на русские
            shoesGrid.Columns["Shoebrand"].HeaderText = "Бренд обуви";
            shoesGrid.Columns["Shoesize"].HeaderText = "Размер";

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
