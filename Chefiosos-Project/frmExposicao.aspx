<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmExposicao.aspx.cs" Inherits="Chefiosos_Project.frmExposicao" %>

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
        <h1>Gerenciamente de Exposicao</h1>
        <form id="form1" runat="server" class="frm-cadastro">
            <div>
                <p>
                    <label>Nome Exposição:</label>
                    <input type="text" id="txtNomeExposicao" runat="server" />
                </p>

                <p>
                     <label>Tema Exposição:</span></label>
                     <input type="text" id="txtTemaExposicao" runat="server" />
                </p>

                <p>
                    <label>Responsavel Exposição:</label>
                    <input type="text" id="txtResponsavelExposicao" runat="server" />
                </p>
                <p>
                    <label>Data da Exposição:</label>
                    <input type="date" id="txtData" runat="server" class="form-control"/>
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

                <h3>Exposições cadastradas</h3>

         

                <table class="table">
                    <tr>
                        <th>Código</th>
                        <th>Exposição</th>
                        <th>Tema</th>
                        <th>Responsável</th>
                        <th>Data</th>
                        <th>Ações</th>
                    </tr>
               
                    <asp:ListView ID="lvExposicoes" runat="server" OnItemCommand="lvExposicoes_ItemCommand" OnItemDeleting="lvExposicoes_ItemDeleting">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("IdExposicao") %></td>     
                                <td><%# Eval("NomeExposicao") %></td>
                                <td><%# Eval("TemaExposicao") %></td>
                                <td><%# Eval("ResponsavelExposicao") %></td>
                                <td><%# Eval("DataExposicao", "{0:dd/MM/yyyy}") %></td>  
                                <td>

                                    <asp:ImageButton ImageUrl="img/search.svg" 
                                        runat="server" id="imbSearch"
                                        CommandName="Search"
                                        CommandArgument='<%#Eval("IdExposicao") %>'/>

                                    <%--<asp:ImageButton ImageUrl="img/edit.svg" 
                                        runat="server" id="imbEdit"
                                        CommandName="Update"
                                        CommandArgument='<%#Eval("IdExposicao") %>'
                                        OnClientClick="confirm('Tem certezxa que deseja atualizar esta Exposição?')"/>--%>


                                    <asp:ImageButton ImageUrl="img/delete.svg" 
                                        runat="server" id="imbDelete"
                                        CommandName="Delete"
                                        CommandArgument='<%# Eval("IdExposicao") %>'
                                        OnClientClick="confirm('Tem certeza que deseja excluir esta Exposição?');"
                                        />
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