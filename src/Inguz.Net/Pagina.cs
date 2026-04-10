using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
namespace Inguz.Net
{
    public class Pagina : System.Web.UI.Page
    {
        RadGrid ugmGestionarAcreditacion_rgAcred;
        RadGrid ugmMantenerEmpresaDivAsoc_rgDiv;
        RadButton ugmMantenerEmpresaDivAsoc_btnAgregar;
        RadGrid ugmMantenerPersonaRequisitos_rgReq;
        RadGrid ugmMantenerPersonaGeneral_rgCn;
        RadGrid ugmLineaContratistaEvaluacion_rgCn;
        RadGrid ugmRequisitoEstandarMantenerGeneral_rgReq;
        //HiddenField ugmMantenerEmpresaDivAsoc_hidRutEmp;
        string nombreUserControl = string.Empty;
        System.Web.UI.WebControls.PlaceHolder ph = null;
        protected void Page_Load(object sender, System.EventArgs e)
        {
            string path = Request.QueryString["url"];
            if ((path != null) && path.Trim().Length > 0)
            {
                path += ".ascx";
                if (System.IO.File.Exists(Server.MapPath(path)))
                {
                    System.IO.FileInfo fileInfo = new System.IO.FileInfo(Server.MapPath(path));
                    nombreUserControl = fileInfo.Name;
                    System.Web.UI.WebControls.ContentPlaceHolder MainContent = (System.Web.UI.WebControls.ContentPlaceHolder)Page.Master.FindControl("ContentPlaceHolder1");
                    ph = (System.Web.UI.WebControls.PlaceHolder)MainContent.FindControl("PlaceHolder1");

                    ph.Controls.Add(LoadControl(path));
                    if (nombreUserControl == "ugmGestionarAcreditacion.ascx")
                    {
                        ugmGestionarAcreditacion_rgAcred = (RadGrid)ph.Controls[0].FindControl("rgAcred");
                    }
                    else if (nombreUserControl == "ugmMantenerEmpresaCont.ascx")
                    {
                        RadTabStrip _RadTabStrip1 = (RadTabStrip)ph.Controls[0].FindControl("RadTabStrip1");
                        RadTab tab1 = _RadTabStrip1.FindTabByText("Divisiones Asociadas");
                        if (tab1 != null)
                        {
                            RadPageView PageView = tab1.PageView;
                            ugmMantenerEmpresaDivAsoc_rgDiv = (RadGrid)PageView.Controls[0].FindControl("ugmMantenerEmpresaDivAsoc_rgDiv");
                            ugmMantenerEmpresaDivAsoc_btnAgregar = (RadButton)PageView.Controls[0].FindControl("ugmMantenerEmpresaDivAsoc_btnAgregar");
                        }
                    }
                    else if (nombreUserControl == "ugmMantenerPersonaRequisitos.ascx")
                    {
                        ugmMantenerPersonaRequisitos_rgReq = (RadGrid)ph.Controls[0].FindControl("ugmMantenerPersonaRequisitos_rgReq");
                    }
                    else if (nombreUserControl == "ugmMantenerPersonaGeneral.ascx")
                    {
                        ugmMantenerPersonaGeneral_rgCn = (RadGrid)ph.Controls[0].FindControl("ugmMantenerPersonaGeneral_rgCn");
                    }
                    else if (nombreUserControl == "ugmLineaContratistaEvaluacion.ascx")
                    {
                        ugmLineaContratistaEvaluacion_rgCn = (RadGrid)ph.Controls[0].FindControl("ugmLineaContratistaEvaluacion_rgCn");
                    }
                    else if (nombreUserControl == "ugmRequisitoEstandarMantenerGeneral.ascx")
                    {
                        ugmRequisitoEstandarMantenerGeneral_rgReq = (RadGrid)ph.Controls[0].FindControl("ugmRequisitoEstandarMantenerGeneral_rgReq");
                    }
                }
            }
        }
        //protected void Page_PreRender(object sender, System.EventArgs e)
        //{
           
        //}
        public static void desplegarMensaje (Page page,string mensaje)
        {
            string scriptStr = string.Concat("<script language='JavaScript'>alert('" , mensaje , "');</script>");
            System.Web.UI.ClientScriptManager cs = page.ClientScript;
            cs.RegisterStartupScript(page.GetType(), "MENSAJE", scriptStr);
        }
        public static void DesplegarMensajeErrorGeneral(Page page)
        {
            string mensaje = System.Configuration.ConfigurationManager.AppSettings.Get("Inguz.Net.Error.Mensaje");
            string scriptStr = "<script language='JavaScript'>alert('" + mensaje + "');</script>";
            System.Web.UI.ClientScriptManager cs = page.ClientScript;
            cs.RegisterStartupScript(page.GetType(), "MENSAJE", scriptStr);
        }
        protected void RadAjaxManager1_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            if (e.Argument == "ugmGestionarAcreditacionRebind")
            {
                //string x = "x";
                ugmGestionarAcreditacion_rgAcred.DataSource = (DataSet)Session["dsDivAntPerTemp"];
                ugmGestionarAcreditacion_rgAcred.Rebind();
            }
            else if (e.Argument == "ugmMantenerEmpresaDivAsocRebind")
            {
                ugmMantenerEmpresaDivAsoc_rgDiv.DataSource = (DataSet)Session["ugmMantenerEmpresaDivAsoc.dsDiv"];
                ugmMantenerEmpresaDivAsoc_rgDiv.Rebind();
                //if ((DataSet)Session["ugmMantenerEmpresaDivAsoc.dsDiv"] != null)
                //{
                //    if (((DataSet)Session["ugmMantenerEmpresaDivAsoc.dsDiv"]).Tables[0].Rows.Count == 0)
                //        ugmMantenerEmpresaDivAsoc_btnAgregar.Visible = true;
                //    else
                //        ugmMantenerEmpresaDivAsoc_btnAgregar.Visible = false;
                //}
            }
            else if (e.Argument == "ugmMantenerPersonaRequisitosRebind")
            {
                ugmMantenerPersonaRequisitos_rgReq.DataSource = (DataSet)Session["ugmMantenerPersonaRequisitos_dsAntPer"];
                ugmMantenerPersonaRequisitos_rgReq.Rebind();
            }
            else if (e.Argument == "ugmMantenerPersonaGeneralRebind")
            {
                DataView dv = new DataView(((DataSet)Session["ugmMantenerPersonaGeneral_dsResultado"]).Tables[0]);
                dv.Sort = "nombreempresa_str";
                ugmMantenerPersonaGeneral_rgCn.DataSource = dv;
                ugmMantenerPersonaGeneral_rgCn.Rebind();

            }
            else if (e.Argument == "ugmLineaContratistaEvaluacionRebind")
            {
                ugmLineaContratistaEvaluacion_rgCn.DataSource = (DataSet)Session["ugmLineaContratistaEvaluacion_dsResultado"];
                ugmLineaContratistaEvaluacion_rgCn.Rebind();
            }
            else if (e.Argument=="ugmRequisitoEstandarMantenerGeneralRebind")
            {
                if (ugmRequisitoEstandarMantenerGeneral_rgReq.Items.Count > 0)
                {
                    ugmRequisitoEstandarMantenerGeneral_rgReq.Items[0].FireCommandEvent("RebindGrid", string.Empty);
                }
            }
        }
        public static void descargarArchivo(System.Web.UI.Page page, string file)
        {
            System.IO.FileInfo fileInfo= new System.IO.FileInfo(file);
            if (fileInfo.Exists)
            {
                page.Response.Clear();
                System.IO.FileStream fs = System.IO.File.Open(file, System.IO.FileMode.Open);
                byte[] btFile = new byte[fs.Length];
                fs.Read(btFile, 0, (int)fs.Length);
                fs.Close();

                page.Response.AddHeader("Content-Disposition", "attachment; filename=" + fileInfo.Name);
                page.Response.AddHeader("Content-Length", fileInfo.Length.ToString());
                page.Response.ContentType = "application/octet-stream";
                page.Response.Flush();
                page.Response.BinaryWrite(btFile);
            }
        }
    }
}
