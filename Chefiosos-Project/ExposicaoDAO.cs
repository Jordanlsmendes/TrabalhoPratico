using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web.Services.Description;

namespace Chefiosos_Project
{
    internal class ExposicaoDAO
    {

        //internal static string Alterar(Exposicao exposicaoAtualizada)
        //{
        //    string mensagem = "";
        //    try
        //    {
        //        MuseuEntities ctx = new MuseuEntities();

        //        //Capturar a exposição que sera alterada (ja existe)
        //        Exposicao exposicao = ctx.Exposicoes.FirstOrDefault(c => c.IdExposicao == exposicaoAtualizada.IdExposicao);

        //        if (exposicao != null) 
        //        {
        //            exposicao.NomeExposicao = exposicaoAtualizada.NomeExposicao;
        //            exposicao.TemaExposicao = exposicaoAtualizada.TemaExposicao;
        //            exposicao.ResponsavelExposicao = exposicaoAtualizada.ResponsavelExposicao;
        //            exposicao.DataExposicao = exposicaoAtualizada.DataExposicao;

                    
        //            ctx.SaveChanges();
        //            mensagem = "A exposição " + exposicao.NomeExposicao +
        //                " foi atualizada com sucesso!";
        //        }
        //        else
        //        {
        //            mensagem = "A exposição não existe no sistema";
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

        internal static Exposicao Buscar(int id)
        {
            using (MuseuEntities ctx = new MuseuEntities())
            {
                return ctx.Exposicoes.FirstOrDefault(e => e.IdExposicao == id);
            }
        }

        internal static string Cadastrar(Exposicao exposicao)
        {
            string mensagem = "";

            try
            {
                MuseuEntities ctx = new MuseuEntities();
                ctx.Exposicoes.Add(exposicao);
                ctx.SaveChanges();

                mensagem = "Exposição " + exposicao.NomeExposicao + " cadastrada com sucesso!";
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

        internal static string Excluir(int id)
        {
            string mensagem = "";

            try
            {
                using (MuseuEntities ctx = new MuseuEntities())
                {
                    //Capturar a exposição que sera excluido (ja existe)
                    Exposicao exposicao = ctx.Exposicoes.FirstOrDefault(c => c.IdExposicao == id);

                    if (exposicao != null)
                    {
                        //Encontrou a exposição que sera excluido
                        ctx.Exposicoes.Remove(exposicao);
                        ctx.SaveChanges();
                        mensagem = "A exposição " + exposicao.NomeExposicao +
                            " foi excluída com sucesso!";
                    }
                    else
                    {
                        //Não encontrou a exposição
                        mensagem = "A exposição não existe no sistema!";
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

        internal static List<Exposicao> ListarExposicoes()
        {
            List<Exposicao> lista = null;

            try
            {
                MuseuEntities ctx = new MuseuEntities();
                lista = ctx.Exposicoes.OrderBy(c => c.NomeExposicao).ToList();
            }
            catch (Exception erro)
            {
            }

            return lista;

        }
}
}