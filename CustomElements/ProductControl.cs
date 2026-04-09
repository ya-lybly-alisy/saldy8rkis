using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using saldy8rkis.DB;
using System.IO;

namespace saldy8rkis.CustomElements
{
    public partial class ProductControl: UserControl
    {
        public ProductControl(Product product)
        {
            InitializeComponent();
            Fill(product);

        }
        private void Fill(Product product)
        {
            labelName.Text = product.Title;
            DataMinCost.Text = product.MinCostForAgent.ToString();
            MemoryStream ms = new MemoryStream(product.Image, 0, product.Image.Length);
            pictureBox1.Image = Image.FromStream(ms);
        }
    }
}
