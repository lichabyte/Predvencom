using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Predven
{
    public partial class FrmReportes: Form
    {
        public FrmReportes()
        {
            InitializeComponent();
        }

        private void btnVMes_Click(object sender, EventArgs e)
        {
            
            RPTVentasMes frm = new RPTVentasMes();
            frm.Show();
        
    }
    }
}
