<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmPeca.aspx.cs" Inherits="Chefiosos_Project.frmPeca" %>

<!DOCTYPE html>

<html lang="pt-br" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-sRIl4kxILFvY47J16cr9ZwB07vP4J8+LH7qKQnuqkuIAvNWLzeN8tE5YBujZqJLB" crossorigin="anonymous"/>
    <link href="css/style.css" rel="stylesheet" />
    
    
    <title>Museu</title>
</head>
<body>
    <header>
  <nav class="menu">
    <a href="Default.aspx">Menu</a>
    <a href="frmExposicao.aspx">Exposição</a>
    <a href="frmPeca.aspx">Peça</a>
  </nav>
</header>

    <main class="p-4">
        <h1>Gerenciamento de Peças</h1>
        <form id="form1" runat="server" class="frm-cadastro">
    <div>
        <p>
            <label>Descrição da Peça:</label>
            <input type="text" id="txtDescricaoPeca" runat="server" />
        </p>

        <p>
            <label>Exposições:</label>
            <asp:DropDownList runat="server" ID="ddlExposicoes">
            </asp:DropDownList>
        </p>

        <p>
            <label>Artista Peça:</label>
            <input type="text" id="txtArtistaPeca" runat="server" />
        </p>

        <p>
            <label  id ="lblMensagem" runat="server"></label>
        </p>

        <p>
            <asp:Button Text="Cadastrar" runat="server" ID="btnCadastrar" OnClick="btnCadastrar_Click"/>
            <input type="reset" value="Limpar" />
        </p>

    </div>
    <div>

        <h3>Peças cadastradas</h3>

 

        <table class="table">
            <tr>
                <th>Código</th>
                <th>Exposição</th>
                <th>Descrição</th>
                <th>Artista</th>
                <th>Ações</th>
            </tr>
       
            <asp:ListView ID="lvPecas" runat="server" OnItemCommand="lvPecas_ItemCommand" OnItemDeleting="lvPecas_ItemDeleting">
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("IdPeca") %></td>
                        <td><%# Eval("Exposicao.NomeExposicao") %></td>
                        <td><%# Eval("DescricaoPeca") %></td>
                        <td><%# Eval("ArtistaPeca") %></td>
                        <td>

                            <asp:ImageButton ImageUrl="img/search.svg" 
                                runat="server" id="imbSearch"
                                CommandName="Search"
                                CommandArgument='<%# Eval("IdPeca") %>'/>

                            <%--<asp:ImageButton ImageUrl="img/edit.svg" 
                                runat="server" id="imbEdit"
                                CommandaName="Update"
                                CommandArgument='<%# Eval("IdPeca") %>'
                                OnClientClick="confirm('Tem certeza que deseja alterar esta Peca?');"/>--%>


                            <asp:ImageButton ImageUrl="img/delete.svg" 
                                runat="server" id="imbDelete"
                                CommandName="Delete"
                                CommandArgument='<%# Eval("IdPeca") %>'
                                OnClientClick="confirm('Tem certeza que deseja excluir esta Peca?');"/>

                        </td>
                    </tr>
                </ItemTemplate>
            </asp:ListView>
        </table>
    </div>
</form>
    </main>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js" integrity="sha384-FKyoEForCGlyvwx9Hj09JcYn3nv7wiPVlz7YYwJrWVcXK/BmnVDxM+D2scQbITxI" crossorigin="anonymous"></script>
</body>

</html>