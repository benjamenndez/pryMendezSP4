namespace pryMendezSP4
{
    public partial class frmVentas : Form
    {
        public frmVentas()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void frmVentas_Load(object sender, EventArgs e)
        {
            dgvDatos.Rows.Add("Julio", 0, 0, 0, 0);
            dgvDatos.Rows.Add("Esteban", 0, 0, 0, 0);
            dgvDatos.Rows.Add("Javier", 0, 0, 0, 0);
            dgvDatos.Rows.Add("Gonzalo", 0, 0, 0, 0);
            dgvDatos.Rows.Add("Alberto", 0, 0, 0, 0);

        }
    }

}       

