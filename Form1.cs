namespace StatusStrip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pbGuardado.Value = 0;
            lblEstadoEdicion.Text = "Sin cambios";
            lblEstadoEdicion.ForeColor = Color.DarkGreen;
            lblCursor.Text = "Pos: ";
            lblHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void textBox1_Actualizar(object sender, EventArgs e)
        {
            pbGuardado.Value = 0;
            lblCursor.Text = $"Pos: {textBox1.SelectionStart}";
            lblHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");

            if (textBox1.Text.Length == 0)
            {
                lblEstadoEdicion.Text = "Sin cambios";
                lblEstadoEdicion.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblEstadoEdicion.Text = "Editando...";
                lblEstadoEdicion.ForeColor = Color.DarkOrange;
            }
        }

        private void pbGuardar_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            pbGuardado.Value = 0;
            lblEstadoEdicion.Text = "Sin cambios";
            lblEstadoEdicion.ForeColor = Color.DarkGreen;
            lblCursor.Text = "Pos: 0";
            lblHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            lblHoraSistema.Text = DateTime.Now.ToString("HH:mm:ss");

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                lblEstadoEdicion.Text = "Escribe algo primero";
                lblEstadoEdicion.ForeColor = Color.DarkRed;
                return;
            }

            pbGuardado.Value = 0;
            while (pbGuardado.Value < pbGuardado.Maximum)
            {
                pbGuardado.Value = Math.Min(pbGuardado.Maximum, pbGuardado.Value + 10);
                Application.DoEvents();
                System.Threading.Thread.Sleep(25);
            }

            lblEstadoEdicion.Text = "Guardado (100%)";
            lblEstadoEdicion.ForeColor = Color.DarkGreen;
        }
    }
}
       