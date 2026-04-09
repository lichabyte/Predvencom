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


namespace Predven
{
    public partial class RPTVentasPorDia: Form
    {
        public DateTime fechaInicio;
        public DateTime fechaFin;
        public RPTVentasPorDia()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            try
            {
                ReportDocument rpt = new ReportDocument();

                string path = Application.StartupPath + @"\Reportes\VentasPorDia.rpt";

                rpt.Load(path);

                // FILTRO DESDE - HASTA
                rpt.RecordSelectionFormula =
                    $"Date({{Ventas.Fecha}}) >= Date({fechaInicio.Year},{fechaInicio.Month},{fechaInicio.Day}) AND " +
                    $"Date({{Ventas.Fecha}}) <= Date({fechaFin.Year},{fechaFin.Month},{fechaFin.Day})";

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
