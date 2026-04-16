<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Productos.aspx.cs" Inherits="SistemaInventario.Vistas.Productos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<title>Gestión de Productos</title>
<link href="../Estilos/Estilos.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div style="font-family: Arial; padding: 20px;">
            <h2>Mantenimiento de Productos</h2>
            
            <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
            <br /><br />

            <asp:HiddenField ID="hdnIdProducto" runat="server" />

            <label>Nombre:</label><br />
            <asp:TextBox ID="txtNombre" runat="server" Width="200px"></asp:TextBox><br /><br />

            <label>Precio:</label><br />
            <asp:TextBox ID="txtPrecio" runat="server" Width="200px"></asp:TextBox><br /><br />

            <label>Cantidad:</label><br />
            <asp:TextBox ID="txtCantidad" runat="server" Width="200px"></asp:TextBox><br /><br />

            <label>Descripción:</label><br />
            <asp:TextBox ID="txtDescripcion" runat="server" Width="200px"></asp:TextBox><br /><br />

            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" />
            <asp:Button ID="btnCargar" runat="server" Text="Cargar" OnClick="btnCargar_Click" />
            <br /><br />

            <asp:GridView ID="dgvProductos" runat="server" AutoGenerateSelectButton="True" 
                OnSelectedIndexChanged="dgvProductos_SelectedIndexChanged" CellPadding="4"
                ShowHeaderWhenEmpty="True" EmptyDataText="No hay productos en la base de datos. Agregue uno nuevo.">
            </asp:GridView>
        </div>
    </form>
</body>
</html>