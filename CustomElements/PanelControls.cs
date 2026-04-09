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

namespace saldy8rkis.CustomElements
{
    public partial class PanelControls: UserControl
    {
        public PanelControls()
        {
            InitializeComponent();
        }

        public void PanelControls_Load()
        {
            Model1 model1 = new Model1();
            model1.Product.ToList().ForEach(x => flowLayoutPanel1.Controls.Add(new ProductControl(x)));
        }
    }
}
