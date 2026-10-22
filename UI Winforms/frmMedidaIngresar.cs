using BLL.Services;
using BLL.Services.Enums;
using Domain;
using Domain.Enums;
using Services.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI_Winforms.Domain.Interfaces;
using static Domain.Medida;

namespace UI_Winforms
{
    public partial class frmMedidaIngresar : Form, IFormObserver
    {

        #region FormUnico
        private static frmMedidaIngresar _instance = null;

        public static frmMedidaIngresar Ventana()
        {
            try
            {
                if (_instance == null)
                {
                    _instance = new frmMedidaIngresar();
                }

                return _instance;
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        // Recordar cambiar el valor de _instance a null cuando el form se cierra (evento FormClosing).
        #endregion

        private Medida medidaSinActualizar = new Medida();

        public frmMedidaIngresar()
        {
            InitializeComponent();
        }

        public void Update(Form form)
        {

            try
            {
                foreach (var label in this.Controls.OfType<Label>().ToList())
                {
                    label.Text = label.Text.Traducir();
                }
                foreach (var btn in this.Controls.OfType<Button>().ToList())
                {
                    btn.Text = btn.Text.Traducir();
                }
                foreach (var rbtn in this.Controls.OfType<RadioButton>().ToList())
                {
                    rbtn.Text = rbtn.Text.Traducir();
                }

                this.Text = this.Text.Traducir();
                gpbOpcion.Text = gpbOpcion.Text.Traducir();
                cmbUnidadMedida.Format += new ListControlConvertEventHandler(this.cmbUnidadFormato);
                cmbTipoMedida.Format += new ListControlConvertEventHandler(this.cmbTipoMedidaFormato);
                cmbSubtipoMedida.Format += new ListControlConvertEventHandler(this.cmbSubtipoMedidaFormato);
                cmbTipoProducto.Format += new ListControlConvertEventHandler(this.cmbTipoProductoFormato);
                cmbSubtipoProducto.Format += new ListControlConvertEventHandler(this.cmbSubtipoProductoFormato);
            }
            catch (Exception ex)
            {

                throw;
            }

        }


        private void rbtnProducto_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtnProducto.Checked == true)
                {
                    EsconderControles2();
                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }


        private void rbtnMedida_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if(rbtnMedida.Checked == true)
                {
                    EsconderControles2();
                    cmbUnidadMedida.Visible = false;
                    cmbUnidadMedida.SelectedIndex = -1;
                    lblUnidadMedida.Visible = false;
                    txtNumeroMedida.Visible = false;
                    txtNumeroMedida.Text = "";
                    lblNumeroMedida.Visible = false;
                }       
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                if (CorroborarFormatosTXT() && CorroborarCompletacion())
                {
                    ProductoFinalSubtipo pfsubtipo = (ProductoFinalSubtipo)cmbSubtipoProducto.SelectedItem;

                    if (pfsubtipo.MedidasPredeterminadas.Any())
                    {
                        List<string> textomedidas = new List<string>();
                        List<MedidaSubtipo> medidasingresadas = new List<MedidaSubtipo>();
                        List<TextBox> txtsingresados = new List<TextBox>();
                        string cm = "centímetros".Traducir();


                        foreach (var medida in pfsubtipo.MedidasPredeterminadas)
                        {

                            List<TextBox> txts = this.Controls.OfType<TextBox>().Where(x => x.Visible == true && x.Name == medida.Control).ToList();
                            if (txts.Any())
                            {
                                textomedidas.Add($"{medida.Descripcion} - {txts[0].Text} {cm}");
                                medidasingresadas.Add(medida);
                                txtsingresados.Add(txts[0]);
                            }
                        }

                        string alta = "Se va a dar de alta la siguiente medida:".Traducir();
                        string descripcion = "Descripción de la/s medida/s:".Traducir();
                        string medidapregunta = "Medida:".Traducir();
                        string medidas = string.Join(Environment.NewLine, textomedidas);
                        string preguntafinal = "¿Es correcto esto?".Traducir();

                        DialogResult confirmacion = MessageBox.Show($"{alta}\n\n" +
                            $"{descripcion} {txtDescripcionProducto.Text}\n" +
                            $"{medidapregunta} {medidas}\n \n" +
                            $"{preguntafinal}", "Confirmación".Traducir(), MessageBoxButtons.YesNo);

                        if (confirmacion == DialogResult.Yes)
                        {
                            for (int i = 0; i < medidasingresadas.Count(); i++)
                            {
                                Medida nuevamedida = new Medida();
                                nuevamedida.IdMedida = Guid.NewGuid();
                                nuevamedida.Subtipo = medidasingresadas[i];
                                nuevamedida.Descripcion = txtDescripcionProducto.Text;
                                nuevamedida.Unidad = EnumUnidad.Centimetros;
                                nuevamedida.Numero = decimal.Parse(txtsingresados[i].Text);

                                MedidaService.Current.Add(nuevamedida);
                            }
                            
                            // Excepcion de si existe la materia prima.
                            MessageBox.Show("El alta de la medida fue exitosa.".Traducir());
                            LimpiarTodo();
                        }
                    }
                    else
                    {
                        Medida nuevamedida = new Medida();
                        nuevamedida.IdMedida = Guid.NewGuid();
                        nuevamedida.Subtipo = (MedidaSubtipo)cmbSubtipoMedida.SelectedItem;
                        nuevamedida.Descripcion = txtDescripcionMedida.Text;
                        nuevamedida.Unidad = (EnumUnidad)Enum.Parse(typeof(EnumUnidad), cmbUnidadMedida.Text);
                        nuevamedida.Numero = decimal.Parse(txtNumeroMedida.Text);

                        MedidaService.Current.Add(nuevamedida);

                        // Excepcion de si existe la materia prima.
                        MessageBox.Show("El alta de la medida fue exitosa.".Traducir());
                        LimpiarTodo();
                    }

                    

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {

        }

        private void frmMedidaIngresar_Load(object sender, EventArgs e)
        {
            try
            {
                CargarComboBox();
                LimpiarTodo();
                //Update();
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void LimpiarTodo()
        {
            try
            {
                rbtnMedida.Checked = false;
                rbtnProducto.Checked = false;

                EsconderControles2();
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        private void CargarComboBox()
        {
            try
            {
                cmbTipoMedida.DisplayMember = "Descripcion";
                cmbTipoMedida.ValueMember = "IdMedidaTipo";
                cmbTipoMedida.DataSource = MedidaTipoService.Current.GetAll();

                cmbTipoProducto.DisplayMember = "Descripcion";
                cmbTipoProducto.ValueMember = "IdProductoFinalTipo";
                cmbTipoProducto.DataSource = ProductoFinalTipoService.Current.GetAll();

                cmbUnidadMedida.DataSource = Enum.GetNames(typeof(EnumUnidad)).ToList();
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void frmMedidaIngresar_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                IFormSubject form = new frmPrincipal();
                form.Detach(this);

                _instance = null;

                frmMedidaGestionar medidagestionar = frmMedidaGestionar.Ventana();
                List<Medida> mpListNula = null;
                medidagestionar.IngresarTabla(mpListNula);
                medidagestionar.Show();
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void EsconderTodo2()
        {
            try
            {
                this.Size = new Size(456, 677);

                pbImagen.Visible = false;

                foreach (var txt in this.Controls.OfType<TextBox>().ToList())
                {
                    if (!txt.Name.Contains("Producto"))
                    {
                        txt.Visible = false;
                        txt.Text = "";
                    }
                }

                foreach (var lbl in this.Controls.OfType<Label>().ToList())
                {
                    if (!lbl.Name.Contains("Producto") && !lbl.Name.Contains("Titulo"))
                    {
                        lbl.Visible = false;
                    }
                }

                foreach (var cmb in this.Controls.OfType<ComboBox>().ToList())
                {
                    if (!cmb.Name.Contains("Producto"))
                    {
                        cmb.Visible = false;
                        cmb.SelectedIndex = -1;
                    }
                }

                txtDescripcionProducto.Visible = true;
                lblDescripcionProducto.Visible = true;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void EsconderControles(string nombre)
        {
            try
            {
                //frmPrincipal prin = new frmPrincipal();
                // Si es 0, significa que el subtipo de producto NO tiene medidas predeterminadas, por ende no necesita la foto.
                if (nombre.Contains("Producto"))
                {
                    //prin.Width = (int)Math.Round(Ventana().Width * 1.03f);
                    //prin.Height = (int)Math.Round(Ventana().Height * 1.2f);
                    //prin.frmPrincipal_ResizeEnd(sender, e);

                    this.Size = new Size(456, 677);

                    pbImagen.Visible = false;

                    foreach (var txt in this.Controls.OfType<TextBox>().ToList())
                    {
                        if (!txt.Name.Contains("Producto") && !txt.Name.Contains("Titulo") && !txt.Name.Contains("Medida"))
                        {
                            txt.Visible = false;
                        }
                        else if (txt.Name.Contains("Medida"))
                        {
                            txt.Visible = true;
                        }
                    }

                    foreach (var lbl in this.Controls.OfType<Label>().ToList())
                    {
                        if (!lbl.Name.Contains("Producto") && !lbl.Name.Contains("Titulo") && !lbl.Name.Contains("Medida"))
                        {
                            lbl.Visible = false;
                        }
                        else if (lbl.Name.Contains("Medida"))
                        {
                            lbl.Visible = true;
                        }
                    }

                    foreach (var cmb in this.Controls.OfType<ComboBox>().ToList())
                    {
                        if (!cmb.Name.Contains("Producto") && !cmb.Name.Contains("Titulo") && !cmb.Name.Contains("Medida"))
                        {
                            cmb.Visible = false;
                        }
                        else if (cmb.Name.Contains("Medida"))
                        {
                            cmb.Visible = true;
                        }
                    }

                    txtDescripcionProducto.Text = "";
                    txtDescripcionProducto.Visible = false;
                    lblDescripcionProducto.Visible = false;
                }
                else if (nombre.Contains("Medida"))
                {
                    foreach (var txt in this.Controls.OfType<TextBox>().ToList())
                    {
                        if (txt.Name.Contains("Medida") || (!txt.Name.Contains("Producto") && !txt.Name.Contains("Titulo")))
                        {
                            txt.Visible = false;
                        }
                    }

                    foreach (var lbl in this.Controls.OfType<Label>().ToList())
                    {
                        if (lbl.Name.Contains("Medida") || (!lbl.Name.Contains("Producto") && !lbl.Name.Contains("Titulo")))
                        {
                            lbl.Visible = false;
                        }
                    }

                    foreach (var cmb in this.Controls.OfType<ComboBox>().ToList())
                    {
                        if (cmb.Name.Contains("Medida") || (!cmb.Name.Contains("Producto") && !cmb.Name.Contains("Titulo")))
                        {
                            cmb.Visible = false;
                        }
                    }

                    this.Size = new Size(943, 791);

                    //prin.Width = (int)Math.Round(this.Width * 1.03f);
                    //prin.Height = (int)Math.Round(this.Height * 1.2f);
                    //prin.frmPrincipal_ResizeEnd(sender, e);

                    pbImagen.Visible = true;

                    txtDescripcionMedida.Text = "";
                    txtDescripcionMedida.Visible = true;
                    lblDescripcionMedida.Visible = true;
                }
                else
                {
                    this.Size = new Size(456, 677);

                    pbImagen.Visible = false;

                    foreach (var txt in this.Controls.OfType<TextBox>().ToList())
                    {
                        txt.Visible = false;
                        txt.Text = "";
                    }

                    foreach (var lbl in this.Controls.OfType<Label>().ToList())
                    {
                        if (!lbl.Name.Contains("Titulo"))
                        {
                            lbl.Visible = false;
                        }
                    }

                    foreach (var cmb in this.Controls.OfType<ComboBox>().ToList())
                    {
                        cmb.Visible = false;
                        cmb.SelectedIndex = -1;
                    }
                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }
       private void EsconderControles2()
        {
            try
            {
                //frmPrincipal prin = new frmPrincipal();
                // Si es 0, significa que el subtipo de producto NO tiene medidas predeterminadas, por ende no necesita la foto.
                if (RbtnChecked().Contains("Producto"))
                {
                    this.Size = new Size(456, 677);

                    pbImagen.Visible = false;

                    foreach (var txt in this.Controls.OfType<TextBox>().ToList())
                    {


                        if (txt.Name.Contains("Producto"))
                        {
                            txt.Visible = true;
                        }
                        else
                        {
                            txt.Text = "";
                            txt.Visible = false; 
                        }
                    }

                    foreach (var lbl in this.Controls.OfType<Label>().ToList())
                    {
                        if (lbl.Name.Contains("Producto") || lbl.Name.Contains("Titulo"))
                        {
                            lbl.Visible = true; 
                        }
                        else
                        {
                            lbl.Visible = false;
                        }
                    }

                    foreach (var cmb in this.Controls.OfType<ComboBox>().ToList())
                    {
                        if (cmb.Name.Contains("Producto"))
                        {
                            cmb.Visible = true; 
                        }
                        else
                        {
                            cmb.SelectedIndex = -1;
                            cmb.Visible = false;
                        }
                    }

                    //txtDescripcionProducto.Text = "";
                    txtDescripcionProducto.Visible = true;
                    lblDescripcionProducto.Visible = true;
                }
                else if (RbtnChecked().Contains("Medida"))
                {
                    this.Size = new Size(456, 677);

                    pbImagen.Visible = false;

                    foreach (var txt in this.Controls.OfType<TextBox>().ToList())
                    {

                        if (txt.Name.Contains("Medida"))
                        {
                            txt.Visible = true;
                        }
                        else
                        {
                            txt.Text = "";
                            txt.Visible = false;
                        }
                    }

                    foreach (var lbl in this.Controls.OfType<Label>().ToList())
                    {
                        if (lbl.Name.Contains("Medida") || lbl.Name.Contains("Titulo"))
                        {
                            lbl.Visible = true;
                        }
                        else
                        {
                            lbl.Visible = false;
                        }
                    }

                    foreach (var cmb in this.Controls.OfType<ComboBox>().ToList())
                    {


                        if (cmb.Name.Contains("Medida"))
                        {
                            cmb.Visible = true;
                        }
                        else
                        {
                            cmb.SelectedIndex = -1;
                            cmb.Visible = false;
                        }
                    }

                    //txtDescripcionMedida.Text = "";
                    txtDescripcionMedida.Visible = true;
                    lblDescripcionMedida.Visible = true;
                }
                else
                {
                    this.Size = new Size(456, 677);

                    pbImagen.Visible = false;

                    foreach (var txt in this.Controls.OfType<TextBox>().ToList())
                    {
                        txt.Visible = false;
                        txt.Text = "";
                    }

                    foreach (var lbl in this.Controls.OfType<Label>().ToList())
                    {
                        if (!lbl.Name.Contains("Titulo"))
                        {
                            lbl.Visible = false;
                        }
                    }

                    foreach (var cmb in this.Controls.OfType<ComboBox>().ToList())
                    {
                        cmb.Visible = false;
                        cmb.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        private bool CorroborarCompletacion()
        {
            try
            {
                foreach (var cmb in this.Controls.OfType<ComboBox>().Where(x => x.Visible == true).ToList())
                {
                    if (cmb.Name.Contains("Producto"))
                    {
                        if (cmb.SelectedIndex == -1)
                        {
                            string revisarcontenidos = "Por favor, revisa haber ingresado al menos un dato en todas las características de la medida.".Traducir();
                            MessageBox.Show(revisarcontenidos);
                            return false;
                        }
                    }
                }

                foreach (var txt in this.Controls.OfType<TextBox>().Where(x => x.Visible == true).ToList())
                {
                    if (txt.Name.Contains("Numero") || txt.Name.Contains("Descripcion") || (!txt.Name.Contains("Producto") && !txt.Name.Contains("Titulo")))
                    {
                        if (txt.Text == "")
                        {
                            string revisarcontenidos = "Por favor, revisa haber ingresado al menos un dato en todas las características de la medida.".Traducir();
                            MessageBox.Show(revisarcontenidos);
                            return false;
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private bool CorroborarFormatosTXT()
        {
            try
            {
                foreach (var txt in this.Controls.OfType<TextBox>().Where(x => x.Visible == true).ToList())
                {
                    if (txt.Name.Contains("Numero") || (!txt.Name.Contains("Producto") && !txt.Name.Contains("Titulo")))
                    {
                        if (!txt.Text.All(char.IsDigit))
                        {
                            string revisarformato = "Por favor, revisa haber ingresado solamente datos numéricos en los campos de las mediciones.".Traducir();
                            MessageBox.Show(revisarformato);
                            return false;
                        }
                    }
                }

                return true;

            }
            catch (Exception ex)
            {

                throw;
            }

        }
        private void cmbUnidadFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string unidadmedida = e.ListItem.ToString();
                e.Value = unidadmedida.Traducir();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbTipoMedidaFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string tipo = ((MedidaTipo)e.ListItem).Descripcion;
                e.Value = tipo.Traducir();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbSubtipoMedidaFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string subtipo = ((MedidaSubtipo)e.ListItem).Descripcion;
                e.Value = subtipo.Traducir();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbTipoProducto_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (cmbTipoProducto.SelectedIndex == -1)
                {
                    cmbSubtipoProducto.DataSource = null;
                    EsconderControles2();
                }
                else
                { 
                    cmbSubtipoProducto.DisplayMember = "Descripcion";
                    cmbSubtipoProducto.DataSource = ProductoFinalSubtipoService.Current.GetListByIdProductoFinalTipo(Guid.Parse(cmbTipoProducto.SelectedValue.ToString()));

                    cmbSubtipoProducto.SelectedIndex = -1;

                    if (cmbSubtipoProducto.Items.Count > 0)
                    {
                        MostrarControlesMedida();
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbSubtipoProducto_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (cmbSubtipoProducto.SelectedIndex == -1)
                {
                    pbImagen.Visible = false;
                    EsconderTodo2();
                }
                else
                {
                    ProductoFinalSubtipo pfsubtipo = (ProductoFinalSubtipo)cmbSubtipoProducto.SelectedItem;

                    if (pfsubtipo.MedidasPredeterminadas.Count() > 0)
                    {
                        EsconderControles("Producto");

                        switch (pfsubtipo.MedidasPredeterminadas[0].MedidaTipo.Descripcion)
                        {
                            case "Torso":
                            case "Pierna":
                                {
                                    pbImagen.Image = Properties.Resources.cuerpo_referencia___frente;
                                    pbImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                                    pbImagen.Location = new Point(528, 105);
                                    pbImagen.Size = new Size(255, 625);
                                    break;
                                }
                            case "Cabeza":
                                {
                                    pbImagen.Image = Properties.Resources.cabeza_modelo_referencia;
                                    pbImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                                    pbImagen.Location = new Point(461, 160);
                                    pbImagen.Size = new Size(285, 367);
                                    break;
                                }
                            case "Pie":
                                {
                                    pbImagen.Image = Properties.Resources.pie_referencia___copia;
                                    pbImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                                    pbImagen.Location = new Point(461, 160);
                                    pbImagen.Size = new Size(285, 367);
                                    break;
                                }
                            case "Mano":
                                {
                                    pbImagen.Image = Properties.Resources.mano_referencia;
                                    pbImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                                    pbImagen.Location = new Point(579, 197);
                                    pbImagen.Size = new Size(144, 310);
                                    break;
                                }
                            default:
                                break;
                        }

                        foreach (var medida in pfsubtipo.MedidasPredeterminadas)
                        {
                            this.Controls.OfType<Label>().Where(x => x.Text == medida.Descripcion).ToList().ForEach(y => y.Visible = true);
                            this.Controls.OfType<TextBox>().Where(x => x.Name == medida.Control).ToList().ForEach(y => y.Visible = true);
                        }
                    }
                    else
                    {
                        MostrarControlesMedida();
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbTipoMedida_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (cmbTipoMedida.SelectedIndex == -1)
                {
                    cmbSubtipoMedida.DataSource = null;
                    EsconderTodo2();
                }
                else if (cmbSubtipoProducto.SelectedIndex != -1)
                {
                    //EsconderTodo2();
                    cmbSubtipoMedida.DisplayMember = "Descripcion";
                    cmbSubtipoMedida.DataSource = MedidaSubtipoService.Current.GetListByIdMedidaTipo(Guid.Parse(cmbTipoMedida.SelectedValue.ToString()));

                    cmbSubtipoMedida.SelectedIndex = -1;
                }
                else
                {
                    ProductoFinalSubtipo pfsubtipo = (ProductoFinalSubtipo)cmbSubtipoProducto.SelectedItem;

                    if (pfsubtipo.MedidasPredeterminadas.Count() > 0)
                    {
                        EsconderControles("Producto");

                        switch (pfsubtipo.MedidasPredeterminadas[0].MedidaTipo.Descripcion)
                        {
                            case "Torso":
                            case "Pierna":
                                {
                                    pbImagen.Image = Properties.Resources.cuerpo_referencia___frente;
                                    pbImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                                    pbImagen.Location = new Point(528, 105);
                                    pbImagen.Size = new Size(255, 625);
                                    break;
                                }
                            case "Cabeza":
                                {
                                    pbImagen.Image = Properties.Resources.cabeza_modelo_referencia;
                                    pbImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                                    pbImagen.Location = new Point(461, 160);
                                    pbImagen.Size = new Size(285, 367);
                                    break;
                                }
                            case "Pie":
                                {
                                    pbImagen.Image = Properties.Resources.pie_referencia___copia;
                                    pbImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                                    pbImagen.Location = new Point(461, 160);
                                    pbImagen.Size = new Size(285, 367);
                                    break;
                                }
                            case "Mano":
                                {
                                    pbImagen.Image = Properties.Resources.mano_referencia;
                                    pbImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                                    pbImagen.Location = new Point(579, 197);
                                    pbImagen.Size = new Size(144, 310);
                                    break;
                                }
                            default:
                                break;
                        }

                        foreach (var medida in pfsubtipo.MedidasPredeterminadas)
                        {
                            this.Controls.OfType<Label>().Where(x => x.Text == medida.Descripcion).ToList().ForEach(y => y.Visible = true);
                            this.Controls.OfType<TextBox>().Where(x => x.Name == medida.Control).ToList().ForEach(y => y.Visible = true);
                        }
                    }
                    else
                    {
                        EsconderControles("");
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void cmbTipoProductoFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string tipo = ((ProductoFinalTipo)e.ListItem).Descripcion;
                e.Value = tipo.Traducir();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbSubtipoProductoFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string tipo = ((ProductoFinalSubtipo)e.ListItem).Descripcion;
                e.Value = tipo.Traducir();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private string RbtnChecked()
        {
            try
            {
                foreach (var rbtn in this.Controls.OfType<RadioButton>().ToList())
                {
                    if (rbtn.Checked)
                    {
                        return rbtn.Name;
                    }
                }

                return "";
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void MostrarControlesMedida()
        {
            try
            {
                this.Size = new Size(456, 677);

                pbImagen.Visible = false;

                foreach (var txt in this.Controls.OfType<TextBox>().ToList())
                {
                    if (!txt.Name.Contains("Producto") && !txt.Name.Contains("Titulo") && !txt.Name.Contains("Medida"))
                    {
                        txt.Visible = false;
                    }
                    else if (txt.Name.Contains("Medida"))
                    {
                        txt.Visible = true;
                    }
                }

                foreach (var lbl in this.Controls.OfType<Label>().ToList())
                {
                    if (!lbl.Name.Contains("Producto") && !lbl.Name.Contains("Titulo") && !lbl.Name.Contains("Medida"))
                    {
                        lbl.Visible = false;
                    }
                    else if (lbl.Name.Contains("Medida"))
                    {
                        lbl.Visible = true;
                    }
                }

                foreach (var cmb in this.Controls.OfType<ComboBox>().ToList())
                {
                    if (!cmb.Name.Contains("Producto") && !cmb.Name.Contains("Titulo") && !cmb.Name.Contains("Medida"))
                    {
                        cmb.Visible = false;
                    }
                    else if (cmb.Name.Contains("Medida"))
                    {
                        cmb.Visible = true;
                    }
                }

                txtDescripcionProducto.Text = "";
                txtDescripcionProducto.Visible = false;
                lblDescripcionProducto.Visible = false;

                cmbUnidadMedida.Visible = true;
                lblUnidadMedida.Visible = true;
                txtNumeroMedida.Visible = true;
                lblNumeroMedida.Visible = true;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
