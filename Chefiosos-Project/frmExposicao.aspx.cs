using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Chefiosos_Project
{
    public partial class frmExposicao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                AtualizarLvExposicoes(ExposicaoDAO.ListarExposicoes());
            }
        }

        private void AtualizarLvExposicoes(List<Exposicao> exposicoes)
        {
            lvExposicoes.DataSource = exposicoes;
            lvExposicoes.DataBind();
        }

        protected void btnCadastrar_Click(object sender, EventArgs e)
        {
            string nome = txtNomeExposicao.Value;
            string tema = txtTemaExposicao.Value;
            string responsavel = txtResponsavelExposicao.Value;
            string data = txtData.Value;

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(tema) || string.IsNullOrEmpty(responsavel) || string.IsNullOrEmpty(data))
            {
                if (string.IsNullOrEmpty(nome))
                {
                    lblMensagem.InnerText = "O campo Nome da Exposição precisa ser preenchido!";
                    lblMensagem.Style.Add("color", "#E00");
                    lblMensagem.Style.Add("font-weight", "600");

                }

                if (string.IsNullOrEmpty(tema))
                {
                    lblMensagem.InnerText = "O campo Tema da Exposição precisa ser preenchido!";
                    lblMensagem.Style.Add("color", "#E00");
                    lblMensagem.Style.Add("font-weight", "600");

                }
                if (string.IsNullOrEmpty(responsavel))
                {
                    lblMensagem.InnerText = "O campo Responsável da Exposição precisa ser preenchido!";
                    lblMensagem.Style.Add("color", "#E00");
                    lblMensagem.Style.Add("font-weight", "600");

                }
                if (string.IsNullOrEmpty(data))
                {
                    lblMensagem.InnerText = "O campo Ano da Exposição precisa ser preenchido!";
                    lblMensagem.Style.Add("color", "#E00");
                    lblMensagem.Style.Add("font-weight", "600");

                }
            }

            else
            {
                Exposicao exposicao = new Exposicao();
                exposicao.NomeExposicao = txtNomeExposicao.Value;
                exposicao.TemaExposicao = txtTemaExposicao.Value;
                exposicao.ResponsavelExposicao = txtResponsavelExposicao.Value;
                exposicao.DataExposicao = DateTime.Parse(txtData.Value);

                string mensagem = ExposicaoDAO.Cadastrar(exposicao);
                lblMensagem.InnerText = mensagem;

                lblMensagem.Style.Add("color", "#080");
                lblMensagem.Style.Add("font-weight", "400");
                lblMensagem.InnerText = mensagem;

                txtNomeExposicao.Value = "";
                txtTemaExposicao.Value = "";
                txtResponsavelExposicao.Value = "";
                txtData.Value = "";


                AtualizarLvExposicoes(ExposicaoDAO.ListarExposicoes());
            }

                
        }
       
      
        protected void lvExposicoes_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int id = Convert.ToInt32(
                    e.CommandArgument);

                string mensagem = ExposicaoDAO.Excluir(id);

                AtualizarLvExposicoes(ExposicaoDAO.ListarExposicoes());

                lblMensagem.InnerText = mensagem;
            }

            //if (e.CommandName == "Alterar")
            //{

            //    Exposicao exposicao = new Exposicao();

            //    exposicao.NomeExposicao = txtNomeExposicao.Value;
            //    exposicao.TemaExposicao = txtTemaExposicao.Value;
            //    exposicao.ResponsavelExposicao = txtResponsavelExposicao.Value;
            //    exposicao.DataExposicao = DateTime.Parse(txtData.Value);
            //    exposicao.IdExposicao = Convert.ToInt32(e.CommandArgument);

            //    string mensagem = ExposicaoDAO.Alterar(exposicao);


            //    lblMensagem.InnerText = mensagem;

            //    lblMensagem.Style.Add("color", "#080");
            //    lblMensagem.Style.Add("font-weight", "400");
            //    lblMensagem.InnerText = mensagem;

            //    txtNomeExposicao.Value = "";
            //    txtTemaExposicao.Value = "";
            //    txtResponsavelExposicao.Value = "";
            //    txtData.Value = "";

            //    AtualizarLvExposicoes(ExposicaoDAO.ListarExposicoes());

            //}

            if (e.CommandName == "Search")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                Exposicao exposicao = ExposicaoDAO.Buscar(id);

                if (exposicao != null)
                {
                    txtNomeExposicao.Value = exposicao.NomeExposicao;
                    txtTemaExposicao.Value = exposicao.TemaExposicao;
                    txtResponsavelExposicao.Value = exposicao.ResponsavelExposicao;
                    txtData.Value = exposicao.DataExposicao.ToString("yyyy-MM-dd");

                    lblMensagem.InnerText = "Exposição carregada com sucesso!";
                }
                else
                {
                    lblMensagem.InnerText = "Exposição não encontrada!";
                }
            }
        }

        protected void lvExposicoes_ItemDeleting(object sender, ListViewDeleteEventArgs e)
        {

        }

        //protected void lvExposicoes_ItemUpdating(object sender, ListViewUpdateEventArgs e)
        //{

        //}
    }
}