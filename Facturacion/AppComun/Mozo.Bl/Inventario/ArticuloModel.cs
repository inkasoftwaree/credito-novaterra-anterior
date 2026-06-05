using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using Mozo.Model.Contabilidad;
using Mozo.Model.Maestro;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/09/2021	Created
///</history>
namespace Mozo.Model.Inventario;

[Serializable]
public partial class ArticuloModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoArticulo")] public int? CoArticulo { get; set; }
    [BasicAttr][JsonPropertyName("CoArticuloNorma")] public int? CoArticuloNorma { get; set; }
    [BasicAttr][JsonPropertyName("CoFamilia")][Required(ErrorMessage = "Seleccione la Familia")] public int? CoFamilia { get; set; }
    [BasicAttr][JsonPropertyName("CoClase")][Required(ErrorMessage = "Seleccione la Clase")] public int? CoClase { get; set; }
    [BasicAttr][JsonPropertyName("CoMarca")] public int? CoMarca { get; set; }
    [JsonPropertyName("CoLaboratorio")] public int? CoLaboratorio { get; set; }
    [JsonPropertyName("CoUnidadEntrada")] public int? CoUnidadEntrada { get; set; }
    [JsonPropertyName("CoUnidadSalida")] public int? CoUnidadSalida { get; set; }
    [JsonPropertyName("QtUnidadSalida")] public int? QtUnidadSalida { get; set; }
    [JsonPropertyName("QtUnidadEntrada")] public int? QtUnidadEntrada { get; set; }

    [BasicAttr][JsonPropertyName("NoArticulo")] public string? NoArticulo { get; set; }
    [BasicAttr][JsonPropertyName("NoModelo")] public string? NoModelo { get; set; }
    [JsonPropertyName("CoInterno")] public string? CoInterno { get; set; }
    [JsonPropertyName("CoTributario")] public string? CoTributario { get; set; }
    [JsonPropertyName("CoMoneda")] public int? CoMoneda { get; set; }
    [JsonPropertyName("SsPrecioCompra")] public decimal? SsPrecioCompra { get; set; }


    [JsonPropertyName("CoImpuesto")] public int? CoImpuesto { get; set; }
    [JsonPropertyName("PqDescuento")] public decimal? PqDescuento { get; set; }

    [JsonPropertyName("PqMargenMinimo")] public decimal? PqMargenMinimo { get; set; }

    [JsonPropertyName("CoProveedorPrincipal")] public int? CoProveedorPrincipal { get; set; }

    [BasicAttr][JsonPropertyName("CoCuentaContable")] public string? CoCuentaContable { get; set; }

    [BasicAttr][JsonPropertyName("CoCuentaCostoVenta")] public string? CoCuentaCostoVenta { get; set; }

    [BasicAttr][JsonPropertyName("CoCuentaInventario")] public string? CoCuentaInventario { get; set; }


    [JsonPropertyName("FlPadre")] public int? FlPadre { get; set; }
    [JsonPropertyName("FeAlta")] public string? FeAlta { get; set; }
    [JsonPropertyName("TxDescripcion")] public string? TxDescripcion { get; set; }



}

public partial class ArticuloModel
{
    #region Field join table primary


    [JsonPropertyName("CoSegmentoGrupo")] public int? CoSegmentoGrupo { get; set; }
    [JsonPropertyName("CoSegmento")] public int? CoSegmento { get; set; }


    [JsonPropertyName("NoEstadoAlmacen")] public string? NoEstadoAlmacen { get; set; }
    [BasicAttr][JsonPropertyName("NoSegmentoGrupo")] public string? NoSegmentoGrupo { get; set; }
    [BasicAttr][JsonPropertyName("NoSegmento")] public string? NoSegmento { get; set; }
    [BasicAttr][JsonPropertyName("NoFamilia")] public string? NoFamilia { get; set; }

    [BasicAttr][JsonPropertyName("NoClase")] public string? NoClase { get; set; }
    //[JsonPropertyName("CoSunat")] public string? CoSunat { get; set; }
    [BasicAttr][JsonPropertyName("NoMarca")] public string? NoMarca { get; set; }
    [BasicAttr][JsonPropertyName("NoLaboratorio")] public string? NoLaboratorio { get; set; }
    [JsonPropertyName("NoMoneda")] public string? NoMoneda { get; set; }
    [JsonPropertyName("NoMonedaSigla")] public string? NoMonedaSigla { get; set; }
    [JsonPropertyName("NoImpuesto")] public string? NoImpuesto { get; set; }
    [JsonPropertyName("NoImpuestoSigla")] public string? NoImpuestoSigla { get; set; }
    [JsonPropertyName("NoUnidadEntrada")] public string? NoUnidadEntrada { get; set; }
    [JsonPropertyName("NoUnidadSalida")] public string? NoUnidadSalida { get; set; }
    [JsonPropertyName("NoTipoPrecio")] public string? NoTipoPrecio { get; set; }
    [JsonPropertyName("SsPrecioVenta")] public decimal? SsPrecioVenta { get; set; }
    [JsonPropertyName("SsPrecioVentaMinimo")] public decimal? SsPrecioVentaMinimo { get; set; }


    //      <div class="col-12 col-sm-12 col-md-5">
    //                @Html2.StateRow(Item.CoEstReg) @Item.NoArticuloCompletoCorto<i class="far fa-lightbulb fs-1x text-warning" title="@string.Concat(Item.NoArticuloCompleto, " | Unidad de medida: (Entrada) => (", Item.QtUnidadEntrada,") ",  Item.NoUnidadEntrada, " (Salida) => (",Item.QtUnidadSalida, ") ", Item.NoUnidadSalida )"></i>


    //                @if(Item.CoSunat.NoNulo())
    //    {
    //                    < i title = "@string.Concat("Codigo SUNAT => ", Item.CoSunat)" class="fas fa-code"></i>
    //                }

    //@if(Item.NoEstadoAlmacen == "INVENTARIABLE")
    //{
    //                    < span class="badge badge-success">Inventariable</span>
    //                }
    //                else if (Item.NoEstadoAlmacen == "NOINVENTARIABLE")
    //{
    //                    < span class= "badge badge-info" > No Inventariable </ span >
    //                }
    //            </ div >

    [JsonPropertyName("NoArticuloCompleto")]
    public string? NoArticuloCompleto =>
        (NoSegmentoGrupo.NoNulo() ? NoSegmentoGrupo : "") +
        (NoSegmento.NoNulo() ? "/ " + NoSegmento : "") +
        (NoFamilia.NoNulo() ? "/ " + NoFamilia : "") +
        (NoClase.NoNulo() ? "/ " + NoClase : "") +
        (NoArticulo.NoNulo() ? "/ " + NoArticulo : "") +
        (NoMarca.NoNulo() ? "/ " + NoMarca : "") +
        (NoModelo.NoNulo() ? "/ " + NoModelo : "");


    [JsonPropertyName("NoArticuloCompletoCorto")]
    public string? NoArticuloCompletoCorto =>
      (NoArticulo.NoNulo() ? NoArticulo : "") +
      (NoMarca.NoNulo() ? "/ " + NoMarca : "") +
      (NoModelo.NoNulo() ? "/ " + NoModelo : "");


    [JsonPropertyName("NoArticuloCompletoCortoAndUnidad")]
    public string NoArticuloCompletoCortoAndUnidad =>
    (NoArticulo.NoNulo() ? NoArticulo : "") +
    (NoMarca.NoNulo() ? "/ " + NoMarca : "") +
    (NoModelo.NoNulo() ? "/ " + NoModelo : "") +
        " | Unidad de medida: (Entrada) => (" + QtUnidadEntrada + ") " + NoUnidadEntrada +
       " (Salida) => (" + QtUnidadSalida + ") " + NoUnidadSalida;


    #endregion

    [JsonPropertyName("Proveedor")] public PersonaModel? Proveedor { get; set; }
    [JsonPropertyName("ArticuloStock")] public ArticuloStockModel? ArticuloStock { get; set; }
    [JsonPropertyName("ArticuloPrecioLst")] public List<ArticuloPrecioModel?>? ArticuloPrecioLst { get; set; }
    [JsonPropertyName("Inventario")] public InventarioModel? Inventario { get; set; }

    [JsonPropertyName("TipoCambio")] public TipoCambioModel? TipoCambio { get; set; }

    #region Control
    [JsonPropertyName("FlSimpleView")] public int? FlSimpleView { get; set; }

    #endregion



    [JsonPropertyName("Filter")] public FilterModel? Filter { get; set; }

}