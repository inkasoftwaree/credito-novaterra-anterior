using Microsoft.Data.SqlClient;
using Mozo.Comun.Data;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Urbano;
using Mozo.UrbanoData;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.UrbanoBusiness;
public class CreditoBusiness : SqlBaseBussines
{
    CreditoData data;
    public int Insert(CreditoModel c)
    {
        return data.Insert(c);
    }

    public void Update(CreditoModel c)
    {
        data.Update(c);
    }
    public void Delete(CreditoModel c)
    {
        data.Delete(c);
    }

    public List<CreditoModel> GetAll(CreditoModel c)
    {
        List<CreditoModel> r = new List<CreditoModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetAll(cn, c);
            while (dr.Read())
            {
                CreditoModel i = new CreditoModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoProyecto = dr.Num("CoProyecto");
                i.CoCredito = dr.Num("CoCredito");
                i.CoCliente = dr.Num("CoCliente");
                i.CoVendedor = dr.Num("CoVendedor");
                i.CoEtapa = dr.Num("CoEtapa");
                i.CoLote = dr.Num("CoLote");
                i.FeCredito = dr.Text("FeCredito");
                i.NoEtapa = dr.Text("NoEtapa");
                i.CoModoPago = dr.Num("CoModoPago");
                i.SsMonto = dr.Deci("SsMonto");
                i.CoEstReg = dr.Num("CoEstReg");
                i.NoEstReg = dr.Text("NoEstReg");

                i.Cliente = new();
                i.Cliente.NoTipoDocumentoSigla = dr.Text("Cliente.NoTipoDocumentoSigla");
                i.Cliente.NuDocumento = dr.Text("Cliente.NuDocumento");
                i.Cliente.NoPersona = dr.Text("Cliente.NoPersona");
                i.Cliente.NoApellidoP = dr.Text("Cliente.NoApellidoP");
                i.Cliente.NoApellidoM = dr.Text("Cliente.NoApellidoM");

                i.Lote = new();
                i.Lote.CoLote = dr.Num("Lote.CoLote");
                i.Lote.NoManzana = dr.Text("Lote.NoManzana");
                i.Lote.NuLote = dr.Num("Lote.NuLote");
                i.Lote.NuArea = dr.Deci("Lote.NuArea");

                i.Pago = new();
                i.Pago.CoDocPago = dr.Num("Pago.CoDocPago");
                i.Pago.FeOperacion = dr.Text("Pago.FeOperacion");
                i.Pago.CoBanco = dr.Num("Pago.CoBanco");
                i.Pago.NoBanco = dr.Text("Pago.NoBanco");
                i.Pago.NuOperacion = dr.Text("Pago.NuOperacion");
                i.Pago.NuSubOperacion = dr.Text("Pago.NuSubOperacion");
                i.Pago.TxDescripcion = dr.Text("Pago.TxDescripcion");
                i.Pago.SsMonto = dr.Deci("Pago.SsMonto");

                i.Pago.FeDocumento = dr.Text("Pago.FeDocumento");
                i.Pago.NuDocumento = dr.Text("Pago.NuDocumento");
                i.Pago.NoTipoDocumentoTributario = dr.Text("Pago.NoTipoDocumentoTributario");

                i.Pago.FeDocumentoCredito = dr.Text("Pago.FeDocumentoCredito");
                i.Pago.NuDocumentoCredito = dr.Text("Pago.NuDocumentoCredito");

                i.Pago.CoEstReg = dr.Num("Pago.CoEstReg");
                i.Pago.NoEstReg = dr.Text("Pago.NoEstReg");

                i.Pago.CoTipoPago = dr.Num("Pago.CoTipoPago");
                i.Pago.NoTipoPago = dr.Text("Pago.NoTipoPago");

                i.Pago.NuPagoFinal = dr.Num("Pago.NuPagoFinal") ?? 0;
                i.Pago.NuPagoInicial = dr.Num("Pago.NuPagoInicial") ?? 0;


                i.Vendedor = new();
                i.Vendedor.NoPersona = dr.Text("Vendedor.NoPersona");
                i.Vendedor.NoApellidoP = dr.Text("Vendedor.NoApellidoP");
                i.Vendedor.NoApellidoM = dr.Text("Vendedor.NoApellidoM");

                r.Add(i);
            }
            return r;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pCloseDR(cn, dr);
        }
    }

    public List<CreditoModel> GetAll2(CreditoModel c)
    {
        List<CreditoModel> r = new List<CreditoModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetAll2(cn, c);
            while (dr.Read())
            {
                CreditoModel i = new CreditoModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoProyecto = dr.Num("CoProyecto");
                i.CoCredito = dr.Num("CoCredito");
                i.CoCliente = dr.Num("CoCliente");
                i.CoVendedor = dr.Num("CoVendedor");
                i.CoEtapa = dr.Num("CoEtapa");
                i.CoLote = dr.Num("CoLote");
                i.FeCredito = dr.Text("FeCredito");
                i.NoEtapa = dr.Text("NoEtapa");
                i.CoModoPago = dr.Num("CoModoPago");
                i.SsMonto = dr.Deci("SsMonto");
                i.SsTotalPago = dr.Deci("SsTotalPago");
                i.CoEstReg = dr.Num("CoEstReg");
                i.NoEstReg = dr.Text("NoEstReg");

                i.Cliente = new();
                i.Cliente.NoTipoDocumentoSigla = dr.Text("Cliente.NoTipoDocumentoSigla");
                i.Cliente.NuDocumento = dr.Text("Cliente.NuDocumento");
                i.Cliente.NoPersona = dr.Text("Cliente.NoPersona");
                i.Cliente.NoApellidoP = dr.Text("Cliente.NoApellidoP");
                i.Cliente.NoApellidoM = dr.Text("Cliente.NoApellidoM");

                i.Lote = new();
                i.Lote.CoLote = dr.Num("Lote.CoLote");
                i.Lote.NoManzana = dr.Text("Lote.NoManzana");
                i.Lote.NuLote = dr.Num("Lote.NuLote");
                i.Lote.NuArea = dr.Deci("Lote.NuArea");
                i.Vendedor = new();
                i.Vendedor.NoPersona = dr.Text("Vendedor.NoPersona");
                i.Vendedor.NoApellidoP = dr.Text("Vendedor.NoApellidoP");
                i.Vendedor.NoApellidoM = dr.Text("Vendedor.NoApellidoM");

                r.Add(i);
            }
            return r;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pCloseDR(cn, dr);
        }
    }
    public List<CreditoModel> RptAll2(CreditoModel c)
    {
        List<CreditoModel> r = new List<CreditoModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.RptAll2(cn, c);
            while (dr.Read())
            {
                CreditoModel i = new CreditoModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoProyecto = dr.Num("CoProyecto");
                i.CoCredito = dr.Num("CoCredito");
                i.CoCliente = dr.Num("CoCliente");
                i.CoVendedor = dr.Num("CoVendedor");
                i.CoEtapa = dr.Num("CoEtapa");
                i.CoLote = dr.Num("CoLote");
                i.FeCredito = dr.Text("FeCredito");
                i.NoEtapa = dr.Text("NoEtapa");
                i.CoModoPago = dr.Num("CoModoPago");
                i.SsMonto = dr.Deci("SsMonto");
                i.SsTotalPago = dr.Deci("SsTotalPago");
                i.CoEstReg = dr.Num("CoEstReg");
                i.NoEstReg = dr.Text("NoEstReg");

                i.Cliente = new();
                i.Cliente.NoTipoDocumentoSigla = dr.Text("Cliente.NoTipoDocumentoSigla");
                i.Cliente.NuDocumento = dr.Text("Cliente.NuDocumento");
                i.Cliente.NoPersona = dr.Text("Cliente.NoPersona");
                i.Cliente.NoApellidoP = dr.Text("Cliente.NoApellidoP");
                i.Cliente.NoApellidoM = dr.Text("Cliente.NoApellidoM");

                i.Lote = new();
                i.Lote.CoLote = dr.Num("Lote.CoLote");
                i.Lote.NoManzana = dr.Text("Lote.NoManzana");
                i.Lote.NuLote = dr.Num("Lote.NuLote");
                i.Lote.NuArea = dr.Deci("Lote.NuArea");
                i.Vendedor = new();
                i.Vendedor.NoPersona = dr.Text("Vendedor.NoPersona");
                i.Vendedor.NoApellidoP = dr.Text("Vendedor.NoApellidoP");
                i.Vendedor.NoApellidoM = dr.Text("Vendedor.NoApellidoM");

                r.Add(i);
            }
            return r;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pCloseDR(cn, dr);
        }
    }
    public List<CreditoModel> RptAll(CreditoModel c)
    {
        List<CreditoModel> r = new List<CreditoModel>();
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.RptAll(cn, c);
            while (dr.Read())
            {
                CreditoModel i = new CreditoModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoProyecto = dr.Num("CoProyecto");
                i.CoCredito = dr.Num("CoCredito");
                i.CoCliente = dr.Num("CoCliente");
                i.CoVendedor = dr.Num("CoVendedor");
                i.CoEtapa = dr.Num("CoEtapa");
                i.CoLote = dr.Num("CoLote");
                i.FeCredito = dr.Text("FeCredito");
                i.NoEtapa = dr.Text("NoEtapa");
                i.CoModoPago = dr.Num("CoModoPago");
                i.SsMonto = dr.Deci("SsMonto");
              
                i.CoEstReg = dr.Num("CoEstReg");
                i.NoEstReg = dr.Text("NoEstReg");

                i.Cliente = new();
                i.Cliente.NoTipoDocumentoSigla = dr.Text("Cliente.NoTipoDocumentoSigla");
                i.Cliente.NuDocumento = dr.Text("Cliente.NuDocumento");
                i.Cliente.NoPersona = dr.Text("Cliente.NoPersona");
                i.Cliente.NoApellidoP = dr.Text("Cliente.NoApellidoP");
                i.Cliente.NoApellidoM = dr.Text("Cliente.NoApellidoM");

                i.Lote = new();
                i.Lote.CoLote = dr.Num("Lote.CoLote");
                i.Lote.NoManzana = dr.Text("Lote.NoManzana");
                i.Lote.NuLote = dr.Num("Lote.NuLote");
                i.Lote.NuArea = dr.Deci("Lote.NuArea");

                i.Pago = new();
                i.Pago.CoDocPago = dr.Num("Pago.CoDocPago");
                if (i.Pago.CoDocPago == null) i.Pago.CoDocPago = 0;
                i.Pago.FeOperacion = dr.Text("Pago.FeOperacion");
                i.Pago.CoBanco = dr.Num("Pago.CoBanco");
                i.Pago.NoBanco = dr.Text("Pago.NoBanco");
                i.Pago.NuOperacion = dr.Text("Pago.NuOperacion");
                i.Pago.NuSubOperacion = dr.Text("Pago.NuSubOperacion");
                i.Pago.TxDescripcion = dr.Text("Pago.TxDescripcion");
                i.Pago.SsMonto = dr.Deci("Pago.SsMonto");

                i.Pago.FeDocumento = dr.Text("Pago.FeDocumento");
                i.Pago.NuDocumento = dr.Text("Pago.NuDocumento");
                i.Pago.NoTipoDocumentoTributario = dr.Text("Pago.NoTipoDocumentoTributario");
                i.Pago.FeDocumentoCredito = dr.Text("Pago.FeDocumentoCredito");
                i.Pago.NuDocumentoCredito = dr.Text("Pago.NuDocumentoCredito");

                i.Pago.CoEstReg = dr.Num("Pago.CoEstReg");
                i.Pago.NoEstReg = dr.Text("Pago.NoEstReg");

                i.Pago.CoTipoPago = dr.Num("Pago.CoTipoPago");
                i.Pago.NoTipoPago = dr.Text("Pago.NoTipoPago");
                i.Pago.NuPagoFinal = dr.Num("Pago.NuPagoFinal")??0;
                i.Pago.NuPagoInicial = dr.Num("Pago.NuPagoInicial")??0;

                i.Vendedor = new();
                i.Vendedor.NoPersona = dr.Text("Vendedor.NoPersona");
                i.Vendedor.NoApellidoP = dr.Text("Vendedor.NoApellidoP");
                i.Vendedor.NoApellidoM = dr.Text("Vendedor.NoApellidoM");

                r.Add(i);
            }
            return r;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pCloseDR(cn, dr);
        }
    }

    public CreditoModel? GetById(CreditoModel c)
    {
        CreditoModel? i = null;
        SqlConnection cn = new SqlConnection(RecaudacionSchema);
        SqlDataReader? dr = null;
        try
        {
            dr = data.GetById(cn, c);
            if (dr.Read())
            {
                i = new CreditoModel();
                i.CoEmpresa = dr.Num("CoEmpresa");
                i.CoProyecto = dr.Num("CoProyecto");
                i.CoCredito = dr.Num("CoCredito");
                i.CoCliente = dr.Num("CoCliente");
                i.CoVendedor = dr.Num("CoVendedor");
                i.CoEtapa = dr.Num("CoEtapa");
                i.CoLote = dr.Num("CoLote");
                i.FeCredito = dr.Text("FeCredito");
                i.CoModoPago = dr.Num("CoModoPago");
                i.SsMonto = dr.Deci("SsMonto");
                i.SsTotalPago = dr.Deci("SsTotalPago");
                i.CoEstReg = dr.Num("CoEstReg");
                i.NoEstReg = dr.Text("NoEstReg");

                i.Cliente = new();
                i.Cliente.NoPersona = dr.Text("Cliente.NoPersona");
                i.Cliente.NoApellidoP = dr.Text("Cliente.NoApellidoP");
                i.Cliente.NoApellidoM = dr.Text("Cliente.NoApellidoM");

                i.Lote = new();
                i.Lote.CoLote = dr.Num("Lote.CoLote");
                i.Lote.NoManzana = dr.Text("Lote.NoManzana");
                i.Lote.NuLote = dr.Num("Lote.NuLote");
                i.Lote.NuArea = dr.Deci("Lote.NuArea");
            }
            return i;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            pCloseDR(cn, dr);
        }
    }

    public CreditoBusiness()
    {
        data = new CreditoData();
    }

    //Destruir Objetos
    bool disposed = false;
    protected override void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
            data = new CreditoData();
        }
        disposed = true;
        base.Dispose(disposing);
    }

    ~CreditoBusiness() { Dispose(false); }
}