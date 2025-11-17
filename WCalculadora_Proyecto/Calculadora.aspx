<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Calculadora.aspx.cs" Inherits="WCalculadora_Proyecto.Calculadora" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Calculadora</title>
    <link href="Estilos/Estilo1.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="disenodemarco">
            <h1>Calculadora</h1>

            
            <asp:Label ID="lresultado" runat="server" Font-Size="XX-Large" ForeColor="Black" />
            <br /><br />

            <!-- FILA 1 -->
            <asp:Button ID="b7" Text="7" CssClass="button button2" runat="server" OnClick="Numero_Click" />
            <asp:Button ID="b8" Text="8" CssClass="button button2" runat="server" OnClick="Numero_Click" />
            <asp:Button ID="b9" Text="9" CssClass="button button2" runat="server" OnClick="Numero_Click" />
            <br />

            <!-- FILA 2 -->
            <asp:Button ID="b4" Text="4" CssClass="button button2" runat="server" OnClick="Numero_Click" />
            <asp:Button ID="b5" Text="5" CssClass="button button2" runat="server" OnClick="Numero_Click" />
            <asp:Button ID="b6" Text="6" CssClass="button button2" runat="server" OnClick="Numero_Click" />
            
            <br />

            <!-- FILA 3 -->
            <asp:Button ID="b1" Text="1" CssClass="button button2" runat="server" OnClick="Numero_Click" />
            <asp:Button ID="b2" Text="2" CssClass="button button2" runat="server" OnClick="Numero_Click" />
            <asp:Button ID="b3" Text="3" CssClass="button button2" runat="server" OnClick="Numero_Click" />
            <asp:Button ID="b0" Text="0" CssClass="button button2" runat="server" OnClick="Numero_Click" />
           
            <br />

            <!-- FILA 4 -->
            <asp:Button ID="bmult" Text="×" CssClass="button button3" runat="server" OnClick="Operacion_Click" />
            <asp:Button ID="bresta" Text="-" CssClass="button button3" runat="server" OnClick="Operacion_Click" />
            <asp:Button ID="bp2" Text="x²" CssClass="button button3" runat="server" OnClick="OperacionEsp_Click" />
            <asp:Button ID="bp3" Text="x³" CssClass="button button3" runat="server" OnClick="OperacionEsp_Click" />
            <asp:Button ID="bdiv" Text="÷" CssClass="button button3" runat="server" OnClick="Operacion_Click" />
            <asp:Button ID="bsuma" Text="+" CssClass="button button3" runat="server" OnClick="Operacion_Click" />
            <br />

            <!-- FILA 5 -->
            <asp:Button ID="braiz" Text="√" CssClass="button button3" runat="server" OnClick="OperacionEsp_Click" />
            <asp:Button ID="bfact" Text="n!" CssClass="button button3" runat="server" OnClick="OperacionEsp_Click" />
            <asp:Button ID="bfibo" Text="Fib" CssClass="button button3" runat="server" OnClick="OperacionEsp_Click" />
            <asp:Button ID="bresultado" Text="=" CssClass="button button4" runat="server" OnClick="bresultado_Click" />
            <br />

            <!-- LIMPIAR -->
            <asp:Button ID="bclear" Text="C" CssClass="button button5" runat="server" OnClick="bclear_Click" />

        </div>
    </form>
</body>
</html>