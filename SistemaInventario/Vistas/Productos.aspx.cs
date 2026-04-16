using SistemaInventario.Models;
using SistemaInventario.Controladores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaInventario.Vistas
{
    public partial class Productos : System.Web.UI.Page
    {
        private ProductoController logicaProducto = new ProductoController();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarGrilla();
            }
        }

        private void cargarGrilla()
        {
            try
            {
                dgvProductos.DataSource = logicaProducto.obtenerProductos();
                dgvProductos.DataBind();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Ocurrió un error al cargar: " + ex.Message;
            }
        }

        private void limpiarCampos()
        {
            hdnIdProducto.Value = string.Empty;
            txtNombre.Text = string.Empty;
            txtPrecio.Text = string.Empty;
            txtCantidad.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
            lblMensaje.Text = string.Empty;
        }

        protected void btnCargar_Click(object sender, EventArgs e)
        {
            cargarGrilla();
            limpiarCampos();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Producto nuevoProducto = new Producto(
                    0,
                    txtNombre.Text,
                    Convert.ToDecimal(txtPrecio.Text),
                    Convert.ToInt32(txtCantidad.Text),
                    txtDescripcion.Text
                );

                logicaProducto.registrarProducto(nuevoProducto);

                cargarGrilla();
                limpiarCampos();
                lblMensaje.Text = "Producto agregado correctamente.";
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al agregar: " + ex.Message;
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hdnIdProducto.Value))
                {
                    lblMensaje.Text = "Seleccione un producto de la lista primero.";
                    return;
                }

                Producto productoExistente = new Producto();
                productoExistente.IdProducto = Convert.ToInt32(hdnIdProducto.Value);
                productoExistente.NombreProducto = txtNombre.Text;
                productoExistente.PrecioProducto = Convert.ToDecimal(txtPrecio.Text);
                productoExistente.CantidadProducto = Convert.ToInt32(txtCantidad.Text);
                productoExistente.DescripcionProducto = txtDescripcion.Text;

                logicaProducto.actualizarProducto(productoExistente);

                cargarGrilla();
                limpiarCampos();
                lblMensaje.Text = "Producto actualizado correctamente.";
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al actualizar: " + ex.Message;
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hdnIdProducto.Value))
                {
                    lblMensaje.Text = "Seleccione un producto de la lista primero.";
                    return;
                }

                int idEliminar = Convert.ToInt32(hdnIdProducto.Value);
                logicaProducto.eliminarProducto(idEliminar);

                cargarGrilla();
                limpiarCampos();
                lblMensaje.Text = "Producto eliminado correctamente.";
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al eliminar: " + ex.Message;
            }
        }

        protected void dgvProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow filaSeleccionada = dgvProductos.SelectedRow;

                hdnIdProducto.Value = filaSeleccionada.Cells[1].Text;
                txtNombre.Text = filaSeleccionada.Cells[2].Text;
                txtPrecio.Text = filaSeleccionada.Cells[3].Text;
                txtCantidad.Text = filaSeleccionada.Cells[4].Text;

                txtDescripcion.Text = filaSeleccionada.Cells[5].Text == "&nbsp;" ? "" : filaSeleccionada.Cells[5].Text;
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al seleccionar el registro: " + ex.Message;
            }
        }
    }
}