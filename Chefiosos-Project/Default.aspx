 <%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Chefiosos_Project.Default" %> 

  <!DOCTYPE html>

  <html lang="pt-br" xmlns="http://www.w3.org/1999/xhtml">

  <head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-sRIl4kxILFvY47J16cr9ZwB07vP4J8+LH7qKQnuqkuIAvNWLzeN8tE5YBujZqJLB" crossorigin="anonymous">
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


      <div class="container">
        <div class="p-5 text-center bg-body-tertiary rounded-3"> 
            <img src="img/museu.jpeg" alt="Museu" class="img"/>
          <h1 class="text-body-emphasis">Chefiosos</h1>
          <p class="col-lg-8 mx-auto fs-5 text-muted">
            Bem-vindo ao cadastro de exposições e peças! Aqui, você poderá criar sua conta rapidamente para acessar todos os recursos exclusivos. Preencha as informações abaixo e comece a aproveitar as vantagens!
          </p>
          <div class="d-inline-flex gap-2 mb-5"> <button
              class="d-inline-flex align-items-center btn btn-outline-secondary btn-lg px-4 rounded-pill" type="button">
              <a href="frmPeca.aspx" class="cad1">Peça</a>
              <svg class="bi ms-2" width="24" height="24" aria-hidden="true"></svg> </button> <button
              class="btn btn-outline-secondary btn-lg px-4 rounded-pill" type="button">
              <a class="cad" href="frmExposicao.aspx">Exposição</a>
            </button> </div>
        </div>
      </div>

<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js" integrity="sha384-FKyoEForCGlyvwx9Hj09JcYn3nv7wiPVlz7YYwJrWVcXK/BmnVDxM+D2scQbITxI" crossorigin="anonymous"></script>
    </body>

  </html>