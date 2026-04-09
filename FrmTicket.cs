using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Web;

namespace Predven
{
    

    public partial class FrmTicket : Form
    {
        int idVenta;

        public FrmTicket(int ventaID)
        {
            InitializeComponent();
            idVenta = ventaID;
        }

        private void FrmTicket_Load(object sender, EventArgs e)
        {
            ReportDocument rpt = new ReportDocument();
            rpt.Load(@"C: \Users\hipol\Source\Repos\Predvencom\CrystalReport1.rpt"); // 🔥 cambia la ruta

            rpt.SetParameterValue("VentaID", idVenta);

            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.Refresh();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            try
            {
                ReportDocument rpt = new ReportDocument();
                rpt.Load(Application.StartupPath + @"\CrystalReport1.rpt");

                // 🔥 LOGIN A LA BD
                foreach (CrystalDecisions.CrystalReports.Engine.Table table in rpt.Database.Tables)
                {
                    var logonInfo = table.LogOnInfo;
                    logonInfo.ConnectionInfo.ServerName = "LAPLICHA\\ALICIAHIPOLITA";
                    logonInfo.ConnectionInfo.DatabaseName = "MiTiendaDB1";
                    logonInfo.ConnectionInfo.UserID = "sa";
                    logonInfo.ConnectionInfo.Password = "lichapony2706"; // 👈 pon tu contraseña

                    table.ApplyLogOnInfo(logonInfo);
                }

                rpt.SetParameterValue("VentaID", idVenta);

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
