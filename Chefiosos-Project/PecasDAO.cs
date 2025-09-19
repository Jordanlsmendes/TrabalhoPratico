using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;

namespace Chefiosos_Project
{
    internal class PecasDAO
    {
        //internal static string Alterar(Peca pecaAtualizada)
        //{
        //    string mensagem = "";
        //    try
        //    {
        //        MuseuEntities ctx = new MuseuEntities();

        //        //Capturar a peça que sera alterada (ja existe)
        //        Peca peca = ctx.Pecas.FirstOrDefault(c => c.IdPeca == pecaAtualizada.IdPeca);

        //        if (peca != null)
        //        {
        //            peca.DescricaoPeca = pecaAtualizada.DescricaoPeca;
        //            peca.ArtistaPeca = pecaAtualizada.ArtistaPeca;
        //            peca.FkExposicao = pecaAtualizada.FkExposicao;

        //            ctx.SaveChanges();

        //            mensagem = "A peça " + peca.DescricaoPeca +
        //                " foi atualizada com sucesso!";
        //        }
        //        else
        //        {
        //            mensagem = "A peça não existe no sistema";
        //        }
        //    }

        //    catch (Exception erro)
        //    {
        //        mensagem = erro.Message;

        //        if (erro.InnerException != null)
        //        {
        //            mensagem += " | Inner: " + erro.InnerException.Message;
        //            if (erro.InnerException.InnerException != null)
        //            {
        //                mensagem += " | Inner 2: " + erro.InnerException.InnerException.Message;
        //            }
        //        }

        //    }
        //    return mensagem;
        //}

        internal static Peca Buscar(int id)
        {
            using (MuseuEntities ctx = new MuseuEntities())
            {
                return ctx.Pecas.FirstOrDefault(e => e.IdPeca == id);
            }
        }

        internal static string Cadastrar(Peca peca)
        {
            string mensagem = "";

            try
            {
                MuseuEntities ctx = new MuseuEntities();
                ctx.Pecas.Add(peca);
                ctx.SaveChanges();

                mensagem = "A peça " + peca.DescricaoPeca +
                    " foi cadastrada com sucesso!";

            }
            catch (Exception erro)
            {
                mensagem = erro.Message;
            }


            return mensagem;
        }

        internal static string Excluir(int id)
        {
            string mensagem = "";

            try
            {
                using (MuseuEntities ctx = new MuseuEntities())
                {
                    //Capturar a peça que sera excluida (ja existe)
                    Peca peca = ctx.Pecas.FirstOrDefault(c => c.IdPeca == id);

                    if (peca != null)
                    {
                        //Encontrou a peça que sera excluida
                        ctx.Pecas.Remove(peca);
                        ctx.SaveChanges();
                        mensagem = "A peça " + peca.DescricaoPeca +
                            " foi excluída com sucesso!";
                    }
                    else
                    {
                        //Não encontrou a peca
                        mensagem = "A peça não existe no sistema!";
                    }
                }
            }
            catch (Exception erro)
            {
                mensagem = erro.Message;

                if (erro.InnerException != null)
                {
                    mensagem += " | Inner: " + erro.InnerException.Message;
                    if (erro.InnerException.InnerException != null)
                    {
                        mensagem += " | Inner 2: " + erro.InnerException.InnerException.Message;
                    }
                }
            }


            return mensagem;
        }
        

        internal static object ListarPecas()
        {
            List<Peca> lista = null;

            try
            {
                MuseuEntities ctx = new MuseuEntities();
                lista = ctx.Pecas.OrderBy(c => c.DescricaoPeca).ToList();
            }
            catch (Exception erro)
            {

            }

            return lista;
        }
    }
}