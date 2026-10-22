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
using static Domain.MateriaPrima;

namespace UI_Winforms
{
    public partial class frmMateriaPrimaIngresar : Form, IFormObserver
    {
        #region FormUnico
        private static frmMateriaPrimaIngresar _instance = null;

        public static frmMateriaPrimaIngresar Ventana()
        {
            if (_instance == null)
            {
                _instance = new frmMateriaPrimaIngresar();
            }

            return _instance;
        }
        #endregion

        private MateriaPrima mpSinActualizar = new MateriaPrima();

        private readonly ToolTip cmbtooltip = new ToolTip();

        public frmMateriaPrimaIngresar()
        {
            InitializeComponent();
            this.txtColor.KeyDown += new KeyEventHandler(txtColor_KeyDown);
        }

        public void Update(Form form)
        {
            try
            {
                foreach (var label in this.Controls.OfType<Label>().ToList())
                {
                    label.Text = label.Text.Traducir();
                }
                foreach(var btn in this.Controls.OfType<Button>().ToList())
                {
                    btn.Text = btn.Text.Traducir();
                }
                this.Text = this.Text.Traducir();
                cmbCalidad.Format += new ListControlConvertEventHandler(this.cmbCalidad_Format);
                cmbUnidadMedida.Format += new ListControlConvertEventHandler(this.cmbUnidadMedida_Format);
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }

        private void frmMateriaPrimaIngresar_Load(object sender, EventArgs e)
        {
            CargarComboBox();
            LimpiarTodo();
            Update(this);
            LimpiarLbls();
        }

        private void CargarComboBox()
        {
            try
            {
                cmbTipoMP.DisplayMember = "Descripcion";
                cmbTipoMP.ValueMember = "IdMateriaPrimaTipo";
                cmbTipoMP.DataSource = MateriaPrimaTipoService.Current.GetAll();

                cmbUnidadMedida.DataSource = Enum.GetNames(typeof(Unidades)).ToList();

                List<string> listenums = Enum.GetNames(typeof(Unidades)).ToList();
                listenums.Sort();
                Switch(listenums, 2, 3); // Esto va a ser útil siempre y cuando el tercero sea "Litros" y el cuarto sea "Mililitros".
                cmbUnidadMedida.DataSource = listenums;

                cmbProveedor.DisplayMember = "RazonSocial";
                cmbProveedor.DataSource = ProveedorService.Current.GetAll();

                cmbCalidad.DisplayMember = "Descripcion";
                cmbCalidad.DataSource = MateriaPrimaCalidadService.Current.GetAll();

                cmbSucursal.DisplayMember = "Direccion";
                cmbSucursal.DataSource = SucursalService.Current.GetAll();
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
                foreach (var cmb in this.Controls.OfType<ComboBox>().ToList())
                {
                    cmb.SelectedIndex = -1;
                }
                foreach (var txt in this.Controls.OfType<TextBox>().ToList())
                {
                    txt.Text = "";
                }
                foreach (var list in this.Controls.OfType<ListBox>().ToList())
                {
                    list.Items.Clear();
                }

                lblMedidaVariable.Text = "";
                lblMedidaVariable.Visible = false;
               
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbCalidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(cmbCalidad.Text) && (cmbCalidad.Text != "Bien".Traducir()))
                {
                    lblCalidadDesc.Visible = true;
                    txtCalidadDesc.Visible = true;
                    txtCalidadDesc.Text = "";
                }
                else
                {
                    lblCalidadDesc.Visible = false;
                    txtCalidadDesc.Visible = false;
                    txtCalidadDesc.Text = "";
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
                if (CorroborarCalidadDesc() && CorroborarFormatosTXT() && CorroborarCompletacion())
                {
                    string alta = "Se va a dar de alta la siguiente materia prima:".Traducir();
                    string tipomp = "Tipo:".Traducir();
                    string subtipo = "Subtipo:".Traducir();
                    string color = "Color/es:".Traducir();
                    string proveedor = "Proveedor al que le compramos:".Traducir();
                    string cantidad = "Cantidad comprada:".Traducir();
                    string precio = "PrecioUnitario:".Traducir();
                    string gastototal = "Gasto total:".Traducir();
                    string calidad = "Calidad:".Traducir();
                    string sucursal = "Sucursal/Depósito guardado:".Traducir();
                    string stock = "Stock recomendado:".Traducir();
                    string extra = "Info extra:".Traducir();
                    string preguntafinal = "¿Es correcto esto?".Traducir();

                    DialogResult confirmacion = MessageBox.Show($"{alta}\n\n" +
                        $"{tipomp} {cmbTipoMP.Text}\n" +
                        $"{subtipo} {cmbSubtipo.Text}\n" +
                        $"{color} {listColores.Items.Cast<String>().ToList().Aggregate((i, j) => i + ", " + j)}\n" +
                        $"{proveedor} {cmbProveedor.Text}\n" +
                        $"{cantidad} {txtCantidadComprada.Text}" +
                        $" {cmbUnidadMedida.Text}\n" +
                        $"{precio} {txtPrecio.Text}" +
                        $" {lblXMedida.Text}\n" +
                        $"{calidad} {cmbCalidad.Text}\n" +
                        $"{sucursal} {cmbSucursal.Text}\n" +
                        $"{stock} {txtStockRec.Text}\n" +
                        $"{extra} {txtExtra.Text}\n \n" +
                        $"{preguntafinal}", "Confirmación".Traducir(), MessageBoxButtons.YesNo);

                    if (confirmacion == DialogResult.Yes)
                    {
                        MateriaPrima nuevamp = new MateriaPrima();
                        nuevamp.IdMateriaPrima = Guid.NewGuid();
                        nuevamp.Subtipo = (MateriaPrimaSubtipo)cmbSubtipo.SelectedItem;
                        Unidades unidad = (Unidades)Enum.Parse(typeof(Unidades), cmbUnidadMedida.Text);
                        if(unidad == Unidades.Gramos || unidad == Unidades.Kilogramos)
                        {
                            nuevamp.UnidadMedida = Unidades.Gramos;
                        }
                        else if (unidad == Unidades.Mililitros || unidad == Unidades.Litros)
                        {
                            nuevamp.UnidadMedida = Unidades.Mililitros;
                        }
                        else if (unidad == Unidades.Unidades)
                        {
                            nuevamp.UnidadMedida = Unidades.Unidades;
                        }
                        nuevamp.ProveedorComprado = (Proveedor)cmbProveedor.SelectedItem;
                        nuevamp.PrecioHistorico = CalcularPrecioMP(decimal.Parse(txtPrecio.Text), nuevamp.UnidadMedida);
                        nuevamp.PrecioActual = nuevamp.PrecioHistorico;
                        if (int.TryParse(txtStockRec.Text, out int numstock) == true)
                        {
                            nuevamp.StockRecomendado = numstock;
                        }
                        if (!string.IsNullOrEmpty(txtCalidadDesc.Text))
                        {
                            nuevamp.Extra = txtCalidadDesc.Text + " /// " + txtExtra.Text;
                        }
                        else
                        {
                            nuevamp.Extra = txtExtra.Text;
                        }
                        MateriaPrimaService.Current.Add(nuevamp);

                        StockMP stockmp = new StockMP();
                        stockmp.IdStockMP = Guid.NewGuid();
                        stockmp.MateriaPrima = nuevamp;
                        stockmp.Cantidad = Int32.Parse(txtCantidadComprada.Text);
                        /////////stockmp.Calidad = (MateriaPrimaCalidad)cmbCalidad.SelectedItem;

                        StockMPService.Current.Add(stockmp);
                        Sucursal sucursalstock = (Sucursal)cmbSucursal.SelectedItem;
                        StockMPService.Current.AsignarSucursal(nuevamp.IdMateriaPrima, sucursalstock.IdSucursal);


                        // Excepcion de si existe la materia prima.
                        MessageBox.Show("El alta de materia prima fue exitosa.".Traducir());
                        LimpiarTodo();
                    }

                }

            }
            catch (Exception ex)
            {

                throw;
            }
            
        }

        private bool CorroborarCalidadDesc()
        {
            try
            {
                if (cmbCalidad.Text == "Bien".Traducir() && txtCalidadDesc.Text == "")
                {
                    return true;
                }
                else if(cmbCalidad.Text != "Bien".Traducir() && txtCalidadDesc.Text != "")
                {
                    return true;
                }
                else
                {
                    string ingresarCalidadDesc = "Por favor, ingrese cuál fue su inconveniente con la calidad de la materia prima.";
                    MessageBox.Show(ingresarCalidadDesc);
                    return false;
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
                if (cmbTipoMP.SelectedIndex != -1 &&
                cmbSubtipo.SelectedIndex != -1 &&
                listColores.Items.Count > 0 &&
                cmbProveedor.SelectedIndex != -1 &&
                int.TryParse(txtCantidadComprada.Text, out _) == true &&
                decimal.TryParse(txtPrecio.Text, out _) == true &&
                cmbUnidadMedida.SelectedIndex != -1 &&
                cmbCalidad.SelectedIndex != -1 &&
                cmbSucursal.SelectedIndex != -1 &&
                int.TryParse(txtStockRec.Text, out _) == true)
                {
                    return true;
                }
                else if (cmbTipoMP.SelectedIndex != -1 &&
                    cmbSubtipo.SelectedIndex != -1 &&
                    listColores.Items.Count == 0 &&
                    cmbProveedor.SelectedIndex != -1 &&
                    int.TryParse(txtCantidadComprada.Text, out _) == true &&
                    decimal.TryParse(txtPrecio.Text, out _) == true &&
                    cmbUnidadMedida.SelectedIndex != -1 &&
                    cmbCalidad.SelectedIndex != -1 &&
                    cmbSucursal.SelectedIndex != -1 &&
                    int.TryParse(txtStockRec.Text, out _) == true)
                {
                    DialogResult confirmacion = MessageBox.Show("No has ingresado ningún color, ¿estás seguro de esto?".Traducir(), "Confirmar materia prima sin colores.".Traducir(), MessageBoxButtons.YesNo);
                    if (confirmacion == DialogResult.Yes)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    string revisarcontenidos = "Por favor, revisa haber ingresado al menos un dato en todas las características de la materia prima.".Traducir();
                    MessageBox.Show(revisarcontenidos);
                    return false;
                }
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
                if (txtStockRec.Text.All(char.IsDigit) && txtCantidadComprada.Text.All(char.IsDigit))
                {
                    return true;
                }
                else
                {
                    string revisarformato = "Por favor, revisa haber ingresado solamente datos numéricos en los campos: Cantidad, Gasto total y Stock recomendado.".Traducir();
                    MessageBox.Show(revisarformato);
                    return false;
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void cmbUnidadMedida_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(cmbUnidadMedida.Text))
                {
                    lblXMedida.Text = PrecioXUnidad(cmbUnidadMedida.Text);

                    lblMedidaVariable.Text = cmbUnidadMedida.SelectedValue.ToString();
                    lblMedidaVariable.Visible = true;
                }
                else
                {
                    lblMedidaVariable.Text = "";
                    lblMedidaVariable.Visible = false;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private string PrecioXUnidad(String unidad)
        {
            switch (unidad)
            {
                case "Unidades":
                    return "por unidad".Traducir();

                case "Gramos":
                    return "cada 100 gramos".Traducir();

                case "Kilogramos":
                    return "cada 1 kilo".Traducir();

                case "Mililitros":
                    return "cada 100 mililitros".Traducir();

                case "Litros":
                    return "cada 1 litro".Traducir();

                default:
                    return unidad;
            }
        }

        private void txtColor_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(txtColor.Text) && !listColores.Items.Contains(txtColor.Text.ToString().FirstLetterToUpperCase()))
                {
                    listColores.Items.Add(Mayusculas(txtColor.Text));
                    txtColor.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btnColorEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (listColores.SelectedItems.Count == 1)
                {
                    listColores.Items.RemoveAt(listColores.SelectedIndex);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void frmMateriaPrimaIngresar_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                IFormSubject form = new frmPrincipal();
                form.Detach(this);

                _instance = null;

                frmMateriaPrimaGestionar mpgestionar = frmMateriaPrimaGestionar.Ventana();
                List<MateriaPrima> mpListNula = null;
                mpgestionar.IngresarTabla(mpListNula);
                mpgestionar.Show();
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarTodo();
        }

        private void cmbTipoMP_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbTipoMP.SelectedIndex == -1)
                {
                    cmbSubtipo.DataSource = null;
                }
                else
                {
                    cmbSubtipo.DisplayMember = "Descripcion";
                    cmbSubtipo.DataSource = MateriaPrimaSubtipoService.Current.GetListByIdMateriaPrimaTipo(Guid.Parse(cmbTipoMP.SelectedValue.ToString()));
                    
                    cmbSubtipo.SelectedIndex = -1;
                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbSucursal_Format(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string localidad = ((Sucursal)e.ListItem).Localidad.Nombre;
                string direccion = ((Sucursal)e.ListItem).Direccion;
                e.Value = localidad + " - " + direccion;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private decimal CalcularPrecioMP(decimal precio, Unidades unidad)
        {
            try
            {
                return precio / ((int)unidad);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        
        /// <summary>
        /// Método para intercambiar los índices de dos objetos dentro de un listado.
        /// </summary>
        /// <param name="array">El listado que se va a utilizar para cambiar los índices de dos de sus objetos.</param>
        /// <param name="index1">El índice del primer objeto que querramos intercambiar.</param>
        /// <param name="index2">El índice del segundo objeto que querramos intercambiar.</param>
        private void Switch(IList<string> array, int index1, int index2)
        {
            try
            {
                //var aux = array[index1];
                //array[index1] = array[index2];
                //array[index2] = aux;
                (array[index2], array[index1]) = (array[index1], array[index2]);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbCalidad_Format(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string calidad = ((MateriaPrimaCalidad)e.ListItem).Descripcion;
                e.Value = calidad.Traducir();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbUnidadMedida_Format(object sender, ListControlConvertEventArgs e)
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

        /// <summary>
        /// Método que hace el primer carácter del string en mayúscula y todos los demás en minúsculas.
        /// </summary>
        /// <param name="str">El string con el cual realizar las modificaciones</param>
        /// <returns>Un objeto String con el primer carácter en mayúscula y las demas en minúscula.</returns>
        private string Mayusculas(string str)
        {
            try
            {
                if (string.IsNullOrEmpty(str))
                    return string.Empty;
                return char.ToUpper(str[0]) + str.Substring(1).ToLower();
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (CorroborarCalidadDesc() && CorroborarFormatosTXT() && CorroborarCompletacion())
                {
                    string alta = "Se va a actualizar la siguiente materia prima:".Traducir();
                    string antes = "Antes".Traducir();
                    string despues = "Después".Traducir();
                    string tipomp = "Tipo:".Traducir();
                    string subtipo = "Subtipo:".Traducir();
                    string color = "Color/es:".Traducir();
                    string proveedor = "Proveedor:".Traducir();
                    string calidad = "Calidad:".Traducir();
                    string unidad = "Unidad de medida:".Traducir();
                    string precio = "PrecioUnitario:".Traducir();
                    string stock = "Stock recomendado:".Traducir();
                    string extra = "Info extra:".Traducir();
                    string preguntafinal = "¿Es correcto esto?".Traducir();

                    string proveedorinfo = "";
                    if(mpSinActualizar.ProveedorComprado.RazonSocial == "" || mpSinActualizar.ProveedorComprado.RazonSocial == null)
                    {
                        proveedorinfo = mpSinActualizar.ProveedorComprado.Nombre + " " + mpSinActualizar.ProveedorComprado.Apellido;
                    }
                    else
                    {
                        proveedorinfo = mpSinActualizar.ProveedorComprado.RazonSocial + " - " + mpSinActualizar.ProveedorComprado.Nombre + " " + mpSinActualizar.ProveedorComprado.Apellido;
                    }
                    string precioXUnidad = PrecioXUnidad(mpSinActualizar.UnidadMedida.ToString());

                    DialogResult confirmacion = MessageBox.Show($"{alta}\n\n" +
                        $"                                     {antes} -----------------> {despues}\n\n" +
                        $"{tipomp}                     {mpSinActualizar.Subtipo.MPTipo.Descripcion} -------> {cmbTipoMP.Text}\n" +
                        $"{subtipo}                     {mpSinActualizar.Subtipo.Descripcion} -------> {cmbSubtipo.Text}\n" +
                        //$"{color}                    {mpSinActualizar.Color.Aggregate((x, z) => x + ", " + z)} -------> {listColores.Items.Cast<String>().ToList().Aggregate((i, j) => i + ", " + j)}\n" +
                        $"{proveedor}                 {proveedorinfo} -------> {cmbProveedor.Text}\n" +
                        $"{unidad}   {mpSinActualizar.UnidadMedida} -------> {cmbUnidadMedida.Text}\n" +
                        $"{precio}                         {mpSinActualizar.PrecioHistorico} {precioXUnidad} -------> {txtPrecio.Text} {lblXMedida.Text}\n" +
                        //$"{calidad}                      {mpSinActualizar.Calidad.Descripcion} -------> {cmbCalidad.Text}\n" +
                        $"{stock} {mpSinActualizar.StockRecomendado} -------> {txtStockRec.Text}\n" +
                        $"{extra}                   {mpSinActualizar.Extra} -------> {txtExtra.Text}\n \n" +
                        $"{preguntafinal}", "Confirmación".Traducir(), MessageBoxButtons.YesNo);

                    if (confirmacion == DialogResult.Yes)
                    {
                        MateriaPrima mpActualizada = new MateriaPrima();
                        mpActualizada.IdMateriaPrima = mpSinActualizar.IdMateriaPrima;
                        mpActualizada.Subtipo = (MateriaPrimaSubtipo)cmbSubtipo.SelectedItem;
                        //mpActualizada.Color = listColores.Items.Cast<String>().ToList();
                        //mpActualizada.Calidad = (MateriaPrimaCalidad)cmbCalidad.SelectedItem;
                        Unidades unidad2 = (Unidades)Enum.Parse(typeof(Unidades), cmbUnidadMedida.Text);
                        if (unidad2 == Unidades.Gramos || unidad2 == Unidades.Kilogramos)
                        {
                            mpActualizada.UnidadMedida = Unidades.Gramos;
                        }
                        else if (unidad2 == Unidades.Mililitros || unidad2 == Unidades.Litros)
                        {
                            mpActualizada.UnidadMedida = Unidades.Mililitros;
                        }
                        else if (unidad2 == Unidades.Unidades)
                        {
                            mpActualizada.UnidadMedida = unidad2;
                        }
                        mpActualizada.ProveedorComprado = (Proveedor)cmbProveedor.SelectedItem;
                        mpActualizada.PrecioHistorico = CalcularPrecioMP(decimal.Parse(txtPrecio.Text), mpActualizada.UnidadMedida);
                        mpActualizada.PrecioActual = mpActualizada.PrecioHistorico;
                        if (int.TryParse(txtStockRec.Text, out int numstock) == true)
                        {
                            mpActualizada.StockRecomendado = numstock;
                        }
                        if (!string.IsNullOrEmpty(txtCalidadDesc.Text))
                        {
                            mpActualizada.Extra = txtCalidadDesc.Text + " /// " + txtExtra.Text;
                        }
                        else
                        {
                            mpActualizada.Extra = txtExtra.Text;
                        }
                        MateriaPrimaService.Current.Update(mpActualizada);


                        // Excepcion de no existe la materia prima.
                        MessageBox.Show("La materia prima se actualizó exitosamente.".Traducir());
                        Close();
                    }

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        internal void RellenarInfo(Guid id)
        {
            try
            {
                MateriaPrima mp = MateriaPrimaService.Current.GetOne(id);
                mpSinActualizar = mp;

                btnActualizar.Visible = true;
                btnIngresar.Visible = false;

                lblUnidadMedida.Location = new Point(52, 391);
                cmbUnidadMedida.Location = new Point(55, 412);


                this.Text = "Actualización de materia prima existente".Traducir();
                lblTitulo.Text = "Actualizar materia prima existente".Traducir();

                cmbTipoMP.SelectedIndex = cmbTipoMP.FindStringExact(mp.Subtipo.MPTipo.Descripcion);
                cmbSubtipo.SelectedIndex = cmbSubtipo.FindStringExact(mp.Subtipo.Descripcion);
                //mp.Color.ForEach(x => listColores.Items.Add(x));

                int provrazon = cmbProveedor.FindStringExact($"{mp.ProveedorComprado.RazonSocial} - {mp.ProveedorComprado.Nombre} {mp.ProveedorComprado.Apellido}");
                int provnomyap = cmbProveedor.FindStringExact($"{mp.ProveedorComprado.Nombre} {mp.ProveedorComprado.Apellido}");
                if (provrazon >= provnomyap)
                {
                    cmbProveedor.SelectedIndex = provrazon;
                }
                else
                {
                    cmbProveedor.SelectedIndex = provnomyap;
                }
                txtPrecio.Text = mp.PrecioHistorico.ToString();
                //cmbCalidad.SelectedIndex = cmbCalidad.FindStringExact(mp.Calidad.Descripcion);
                //if (mp.Calidad.Descripcion != "Bien")
                //{
                //    txtCalidadDesc.Text = mp.Extra.Split(new string[] { " /// " }, StringSplitOptions.None)[0].Trim();
                //}
                cmbUnidadMedida.SelectedIndex = cmbUnidadMedida.FindStringExact(mp.UnidadMedida.ToString());
                txtStockRec.Text = mp.StockRecomendado.ToString();
                txtExtra.Text = mp.Extra;



                //Completo estos controles debido a que funcione correctamente los métodos CorroborarFormatosTXT() y CorroborarCompletacion()
                //Pero el texto que contienen no van a influir en el Update de la Materia Prima.
                txtCantidadComprada.Text = "1";
                cmbSucursal.SelectedIndex = 0;
                //A estos controles los dejo invisibles para que no interfieran durante el Update.
                lblCantidadComprada.Visible = false;
                txtCantidadComprada.Visible = false;
                lblSucursal.Visible = false;
                cmbSucursal.Visible = false;


            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbProveedorFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string razonsocial = ((Proveedor)e.ListItem).RazonSocial;
                string nombre = ((Proveedor)e.ListItem).Nombre;
                string apellido = ((Proveedor)e.ListItem).Apellido;

                if(razonsocial != "" || razonsocial != null)
                {
                    e.Value = razonsocial + " - " + nombre + " " + apellido;
                }
                else 
                {
                    e.Value = nombre + " " + apellido;
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void LimpiarLbls()
        {
            try
            {
                foreach (var lbl in this.Controls.OfType<Label>().ToList().Where(x => x.Text == "aaa"))
                {
                    lbl.Text = "";
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbSucursal_MouseHover(object sender, EventArgs e)
        {
            try
            {
                cmbtooltip.ToolTipTitle = "Sucursal seleccionado:";
                cmbtooltip.UseFading = true;
                cmbtooltip.UseAnimation = true;
                cmbtooltip.IsBalloon = true;
                cmbtooltip.ShowAlways = true;
                cmbtooltip.AutoPopDelay = 5000;
                cmbtooltip.InitialDelay = 1000;
                cmbtooltip.ReshowDelay = 0;

                cmbtooltip.SetToolTip(cmbSucursal, cmbSucursal.Text);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbProveedor_MouseHover(object sender, EventArgs e)
        {
            try
            {
                cmbtooltip.ToolTipTitle = "Proveedor seleccionado:";
                cmbtooltip.UseFading = true;
                cmbtooltip.UseAnimation = true;
                cmbtooltip.IsBalloon = true;
                cmbtooltip.ShowAlways = true;
                cmbtooltip.AutoPopDelay = 5000;
                cmbtooltip.InitialDelay = 1000;
                cmbtooltip.ReshowDelay = 0;

                cmbtooltip.SetToolTip(cmbProveedor, cmbProveedor.Text);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbTipoFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string tipo = e.ListItem.ToString();
                e.Value = tipo.Traducir();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void cmbSubtipoFormato(object sender, ListControlConvertEventArgs e)
        {
            try
            {
                string subtipo = e.ListItem.ToString();
                e.Value = subtipo.Traducir();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
