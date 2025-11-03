namespace pryMendezSP4
{
    public partial class frmVentas : Form
    {
        public frmVentas()
        {
            InitializeComponent();
        }
        //delcaracion de Matriz
        float[,] vecDatos = new float[5, 4];

        int fila = 0;
        int col = 0;
        int importeMozo = 0;
        string mozoVenta = "";
        int contador = 0;
        int totalCom = 0;
        int totalBebAlcohol = 0;
        int totalBebida = 0;
        int totalPostre = 0;
        int totalFinal = 0;
        int totalAux = 0;




        private void frmVentas_Load(object sender, EventArgs e)
        {
            dgvDatos.Rows.Add("Julio", 0, 0, 0, 0);
            dgvDatos.Rows.Add("Esteban", 0, 0, 0, 0);
            dgvDatos.Rows.Add("Javier", 0, 0, 0, 0);
            dgvDatos.Rows.Add("Gonzalo", 0, 0, 0, 0);
            dgvDatos.Rows.Add("Alberto", 0, 0, 0, 0);

        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {

        }

        private void btnValidarDatos_Click(object sender, EventArgs e)
        {
            ValidarDatos();
        }
        private bool ValidarDatos()
        {
            for (fila = 0; fila < 5; fila++)
            {
                object celda = dgvDatos.Rows[fila].Cells[col].Value;
            }
            if (celda == null || celda.ToString() == "")
            {
                MessageBox.Show($"Hay una celda vacia en la fila {fila + 1}")
            }
        }
        private void btnMozoDelDia_Click(object sender, EventArgs e)
        {

        }

        private void btnTotales_Click(object sender, EventArgs e)
        {

        }
    }

}       

