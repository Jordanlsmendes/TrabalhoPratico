using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Chefiosos_Project
{
    public partial class frmPeca : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                AtualizarDDLExposicoes(ExposicaoDAO.ListarExposicoes());

                AtualizarLvPecas(PecasDAO.ListarPecas());
            }
        }
        private void AtualizarLvPecas(object pecas)
        {
            lvPecas.DataSource = pecas;
            lvPecas.DataBind();
        }


        private void AtualizarDDLExposicoes(List<Exposicao> exposicoes)
        {
            ddlExposicoes.DataSource = exposicoes;

            ddlExposicoes.DataTextField = "NomeExposicao";
            ddlExposicoes.DataValueField = "IdExposicao";
            ddlExposicoes.DataBind();

            ddlExposicoes.Items.Insert(0, "Selecione uma exposição");
        }

        protected void btnCadastrar_Click(object sender, EventArgs e)
        {
            string descricao = txtDescricaoPeca.Value;
            string artista = txtArtistaPeca.Value;
            if (string.IsNullOrEmpty(descricao) || string.IsNullOrEmpty(artista) || ddlExposicoes.SelectedIndex == 0)
            {
                if (string.IsNullOrEmpty(descricao))
                {
                    lblMensagem.InnerText = "O campo Descrição da Peça precisa ser preenchido!";
                    lblMensagem.Style.Add("color", "#E00");
                    lblMensagem.Style.Add("font-weight", "600");
                  
                }

                if (string.IsNullOrEmpty(artista))
                {
                    lblMensagem.InnerText = "O campo Artista da Peça precisa ser preenchido!";
                    lblMensagem.Style.Add("color", "#E00");
                    lblMensagem.Style.Add("font-weight", "600");
                    
                }
                if (ddlExposicoes.SelectedIndex == 0)
                {
                    lblMensagem.InnerText = "Selecione uma exposição!";
                    lblMensagem.Style.Add("color", "#E00");
                    lblMensagem.Style.Add("font-weight", "600");
                    
                }
             }

            else 
            {

                Peca peca = new Peca();
                peca.DescricaoPeca = descricao;
                peca.ArtistaPeca = artista;

                int idExposicao = Convert.ToInt32(ddlExposicoes.SelectedValue);
                peca.FkExposicao = idExposicao;            

                string mensagem = PecasDAO.Cadastrar(peca);

                lblMensagem.Style.Add("color", "#080");
                lblMensagem.Style.Add("font-weight", "400");
                lblMensagem.InnerText = mensagem;

                txtDescricaoPeca.Value = "";
                txtArtistaPeca.Value = "";
                ddlExposicoes.SelectedIndex = 0;

                AtualizarLvPecas(PecasDAO.ListarPecas());

            }
        }

        protected void lvPecas_ItemCommand(object sender, ListViewCommandEventArgs e)
        {

            if (e.CommandName == "Delete")
            {
                int id = Convert.ToInt32(
                    e.CommandArgument);

                string mensagem = PecasDAO.Excluir(id);

                AtualizarLvPecas(PecasDAO.ListarPecas());

                lblMensagem.InnerText = mensagem;
            }

            //if (e.CommandName == "Alterar")
            //{ 
            //    Peca peca = new Peca();         

            //    peca.FkExposicao = Convert.ToInt32(ddlExposicoes.SelectedValue);
            //    peca.DescricaoPeca = txtDescricaoPeca.Value;
            //    peca.ArtistaPeca = txtArtistaPeca.Value;
            //    peca.IdPeca = Convert.ToInt32(e.CommandArgument);

            //    string mensagem = PecasDAO.Alterar(peca);
            //    lblMensagem.InnerText = mensagem;
               
            //    lblMensagem.Style.Add("color", "#080");
            //    lblMensagem.Style.Add("font-weight", "400");
            //    lblMensagem.InnerText = mensagem;

            //    txtDescricaoPeca.Value = "";
            //    txtArtistaPeca.Value = "";
            //    ddlExposicoes.SelectedIndex = 0;

            //    AtualizarLvPecas(PecasDAO.ListarPecas());

            //}

            if (e.CommandName == "Search")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                Peca peca = PecasDAO.Buscar(id);

                if (peca != null)
                {
                    txtDescricaoPeca.Value = peca.DescricaoPeca;
                    txtArtistaPeca.Value = peca.ArtistaPeca;
                    ddlExposicoes.SelectedValue = peca.FkExposicao.ToString();


                    lblMensagem.Style.Add("color", "#080");
                    lblMensagem.Style.Add("font-weight", "400");
                    lblMensagem.InnerText = "Exposição carregada com sucesso!";
                }
                else
                {
                    lblMensagem.InnerText = "Exposição não encontrada!";
                }
            }
        }

        protected void lvPecas_ItemDeleting(object sender, ListViewDeleteEventArgs e)
        {

        }

        //protected void lvPecas_ItemUpdating(object sender, ListViewUpdateEventArgs e)
        //{

        //}
    }
}