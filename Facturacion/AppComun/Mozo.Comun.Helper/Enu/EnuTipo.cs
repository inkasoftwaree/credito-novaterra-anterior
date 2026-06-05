using System.ComponentModel;

using DocumentFormat.OpenXml.Wordprocessing;

namespace Mozo.Comun.Helper.Enu;

[Description("Seleccion de los tipos")]
public class TipoSeleccionModel
{
    [Description("Empresa")] public int? CoEmpresa;

    [Description("Grupo del tipo")] public int CoGrupo;

    [Description("Módulo del tipo")] public int? CoModulo;

    [Description("Se graba directamente en la base de datos o una carpeta temporal")] public int? CoSendTo;

    [Description("Tipo entidad")] public int? CoTipoEntidad;

    // Formato archivo
    [Description("Formato archivo")] public int? CoTipoFormato;

    [Description("Tipo de persona")] public int? CoTipoPersona;

    [Description("Con vista preliminar de la imagen")] public int? FlMultiple;

    [Description("Multiples archivos")] public int? FlPreview;

    [Description("Codigo del registro de entidad")] public int? Id;

    public string NoArchivo;

    public string NoExtension;

    [Description("Funcion javaScript que indica que se selecciono el registro")] public string NoFuncion;

    [Description("Titulo del formulario")] public string TxTitulo;
}

public static class EnuTipoGeneral
{

    public const int Dia = 2;
    public const int Mes = 3;
    public const int Anio = 4;
    public const int EstadoCivil = 5;

    public const int DiaSemana = 10;
    public const int TipoPersona_ = 11;
    public const int EstadoRegistro_ = 29;



    public static class Maestro
    {
        public const int TipoTelCor = 17;
        public const int OrigenTelCor = 24;
        public const int ClasificacionTelCor = 25;
        public const int OrigenSocial = 26;
        public const int RedSocial_ = 27;

        public static class RedSocial
        {
            public const int Personal = 1;
            public const int Facebook = 2;
            public const int Twitter = 3;
            public const int Youtube = 4;
            public const int LinkedLn = 5;
            public const int Instagram = 6;
        }
    }


    public const int TipoDocumento_ = 1;
    public static class TipoDocumento
    {
        public const int Ninguno = -1;
        public const int DocumentoTributarioNoDomicilioSinRUC = 0;
        public const int DocumentoNacionalDeIdentidad = 1;
        public const int CarnetDeExtrangería = 4;
        public const int RegistroÚnicoDeContribuyentes = 6;
        public const int Pasaporte = 7;
    }

    public const int CoFormatoArchivo = 6;
    public static class FormatoArchivo
    {
        public static class Condominio
        {
            public static TipoSeleccionModel MinutaPredio = new()
            {
                FlMultiple = 0,
                FlPreview = 0,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 1,
                CoModulo = EnuSeguridad.Modulo.Condominio.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Minuta del predio"
            };

            public static TipoSeleccionModel ContratoAlquiler = new()
            {
                FlMultiple = 0,
                FlPreview = 0,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 2,
                CoModulo = EnuSeguridad.Modulo.Condominio.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Contrato de alquiler"
            };
        }

        public static class Soporte
        {
            public static TipoSeleccionModel Sustento = new()
            {
                FlMultiple = 0,
                FlPreview = 0,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 3,
                CoModulo = EnuSeguridad.Modulo.Soporte.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Sustento del soporte"
            };

            public static TipoSeleccionModel SustentoSeguimiento = new()
            {
                FlMultiple = 0,
                FlPreview = 0,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 18,
                CoModulo = EnuSeguridad.Modulo.Soporte.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Sustento del Seguimiento"
            };
        }

        public static class Maestro
        {
            //public static TipoSeleccionModel LogoEmpresa = new TipoSeleccionModel() { FlPreview = 1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 4, CoModulo = -2, CoGrupo = 6, TxTitulo = "Logo de la empresa" };
            public static TipoSeleccionModel FotoPersona = new()
            {
                FlMultiple = 0,
                FlPreview = 1,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 5,
                CoModulo = EnuSeguridad.Modulo.Maestro.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Foto de la persona"
            };
        }

        public static class Seguridad
        {
            public static TipoSeleccionModel LogoDefaultEmpresa = new()
            {
                FlMultiple = 0,
                FlPreview = 1,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 4,
                CoModulo = EnuSeguridad.Modulo.Seguridad.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Logo Default de la empresa"
            };

            public static TipoSeleccionModel LogoLigthEmpresa = new()
            {
                FlMultiple = 0,
                FlPreview = 1,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 17,
                CoModulo = EnuSeguridad.Modulo.Seguridad.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Logo Ligth de la empresa"
            };
        }

        public static class Empresa
        {
            public static TipoSeleccionModel BlogImagen = new()
            {
                FlMultiple = 0,
                FlPreview = 1,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 6,
                CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Imagen del Blog"
            };

            public static TipoSeleccionModel ClienteImagen = new()
            {
                FlMultiple = 0,
                FlPreview = 1,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 9,
                CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Cliente de la empresa"
            };

            public static TipoSeleccionModel ServicioImagen = new()
            {
                FlMultiple = 0,
                FlPreview = 1,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 10,
                CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Servicio de la empresa"
            };

            public static TipoSeleccionModel ServicioCaracteristica = new()
            {
                FlMultiple = 0,
                FlPreview = 1,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 21,
                CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Servicio Caracteristica de la empresa"
            };

            public static TipoSeleccionModel ImagenPageWeb = new()
            {
                FlMultiple = 0,
                FlPreview = 1,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 16,
                CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Imagenes de la Pagina Web"
            };
        }

        public static class Expediente
        {
            public static TipoSeleccionModel DocumentoExpediente = new()
            {
                FlMultiple = 0,
                FlPreview = 0,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 7,
                CoModulo = EnuSeguridad.Modulo.Expediente.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Documento del expediente"
            };

            public static TipoSeleccionModel NotifiacionDocumento = new()
            {
                FlMultiple = 0,
                FlPreview = 0,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 8,
                CoModulo = EnuSeguridad.Modulo.Expediente.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Notificación del Documento"
            };
        }

        public static class Matricula
        {
            public static TipoSeleccionModel Recibo = new()
            {
                FlMultiple = 0,
                FlPreview = 0,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 11,
                CoModulo = EnuSeguridad.Modulo.Matricula.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Recibo de pago"
            };
            // public static TipoSeleccionModel NotifiacionDocumento = new TipoSeleccionModel() { FlPreview = 0, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 8, CoModulo = 8, CoGrupo = 6, TxTitulo = "Notificación del Documento" };
        }

        //public static class Compra
        //{
        //    public static TipoSeleccionModel Articulo = new TipoSeleccionModel() { FlMultiple = 0, FlPreview = 1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 12, CoModulo = EnuSeguridad.Modulo.Compra.CoModulo, CoGrupo = CoFormatoArchivo, TxTitulo = "Imagen del Artículo" };
        //    // public static TipoSeleccionModel ClienteImagen = new TipoSeleccionModel() { FlMultiple = 0, FlPreview = 1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 9, CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo, CoGrupo = 6, TxTitulo = "Cliente de la empresa" };
        //    //public static TipoSeleccionModel ServicioImagen = new TipoSeleccionModel() { FlMultiple = 0, FlPreview = 1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 10, CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo, CoGrupo = 6, TxTitulo = "Servicio de la empresa" };
        //}

        public static class Urbano
        {
            public static TipoSeleccionModel DocumentoPago = new()
            {
                FlMultiple = 0,
                FlPreview = 0,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 15,
                CoModulo = EnuSeguridad.Modulo.Urbano.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Documento de pago"
            };

            //public static TipoSeleccionModel CuotaDetalle = new TipoSeleccionModel() { FlMultiple = 0, FlPreview = 0, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 13, CoModulo = EnuSeguridad.Modulo.Urbano.CoModulo, CoGrupo = CoFormatoArchivo, TxTitulo = "Recibo cuota detalle" };
            public static TipoSeleccionModel LogoProyecto = new()
            {
                FlMultiple = 0,
                FlPreview = 1,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 14,
                CoModulo = EnuSeguridad.Modulo.Urbano.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Logo Proyecto"
            };
            // public static TipoSeleccionModel ClienteImagen = new TipoSeleccionModel() { FlMultiple = 0, FlPreview = 1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 9, CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo, CoGrupo = CoFormatoArchivo, TxTitulo = "Cliente de la empresa" };
            //public static TipoSeleccionModel ServicioImagen = new TipoSeleccionModel() { FlMultiple = 0, FlPreview = 1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 10, CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo, CoGrupo = 6, TxTitulo = "Servicio de la empresa" };
        }

        public static class Inventario
        {
            public static TipoSeleccionModel Articulo = new()
            {
                FlMultiple = 0,
                FlPreview = 1,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 19,
                CoModulo = EnuSeguridad.Modulo.Inventario.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Imagen del Producto"
            };
            public static TipoSeleccionModel Marca = new()
            {
                FlMultiple = 0,
                FlPreview = 1,
                CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo,
                CoTipoFormato = 20,
                CoModulo = EnuSeguridad.Modulo.Inventario.CoModulo,
                CoGrupo = CoFormatoArchivo,
                TxTitulo = "Imagen de la Marca"
            };
        }
    }

    public static class TipoPersona
    {
        public static class Seguridad
        {
            public static TipoSeleccionModel Sistema = new()
            {
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 3,
                TxTitulo = "Usuarios del Sistema"
            };
        }

        public static class Condominio
        {
            public static TipoSeleccionModel Inquilino = new()
            {
                CoModulo = EnuSeguridad.Modulo.Condominio.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 4,
                TxTitulo = "Inquilino"
            };

            public static TipoSeleccionModel Propietario = new()
            {
                CoModulo = EnuSeguridad.Modulo.Condominio.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 5,
                TxTitulo = "Propietarios"
            };
        }

        public static class FinanzaPersonal
        {
            public static TipoSeleccionModel Beneficiario = new()
            {
                CoModulo = EnuSeguridad.Modulo.FinanzaPersonal.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 7,
                TxTitulo = "Beneficiario"
            };

            public static TipoSeleccionModel Proveedor = new()
            {
                CoModulo = EnuSeguridad.Modulo.FinanzaPersonal.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 8,
                TxTitulo = "Proveedor"
            };
        }

        public static class Soporte
        {
            public static TipoSeleccionModel Cliente = new()
            {
                CoModulo = EnuSeguridad.Modulo.Soporte.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 6,
                TxTitulo = "Cliente"
            };
        }

        public static class Expediente
        {
            public static TipoSeleccionModel Abogado = new()
            {
                CoModulo = EnuSeguridad.Modulo.Expediente.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 9,
                TxTitulo = "Abogado"
            };

            public static TipoSeleccionModel Notificado = new()
            {
                CoModulo = EnuSeguridad.Modulo.Expediente.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 12,
                TxTitulo = "Notificado"
            };

            public static TipoSeleccionModel Parte = new()
            {
                CoModulo = EnuSeguridad.Modulo.Expediente.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 13,
                TxTitulo = "Parte"
            };
        }

        public static class Empresa
        {
            public static TipoSeleccionModel Bloguero = new()
            {
                CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 10,
                TxTitulo = "Bloguero"
            };

            public static TipoSeleccionModel Cliente = new()
            {
                CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 11,
                TxTitulo = "Cliente"
            };

            public static TipoSeleccionModel Equipo = new()
            {
                CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 20,
                TxTitulo = "Equipo"
            };
        }


        public static class Matricula
        {
            public static TipoSeleccionModel Alumno = new()
            {
                CoModulo = EnuSeguridad.Modulo.Matricula.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 14,
                TxTitulo = "Alumno"
            };

            public static TipoSeleccionModel Profesor = new()
            {
                CoModulo = EnuSeguridad.Modulo.Matricula.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 15,
                TxTitulo = "Profesor"
            };
        }

        public static class Facturacion
        {
            public static TipoSeleccionModel Proveedor = new()
            {
                CoModulo = EnuSeguridad.Modulo.Facturacion.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 16,
                TxTitulo = "Proveedor"
            };
            public static TipoSeleccionModel Cliente = new()
            {
                CoModulo = EnuSeguridad.Modulo.Facturacion.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 17,
                TxTitulo = "Cliente"
            };
        }

        public static class Urbano
        {
            public static TipoSeleccionModel Cliente = new()
            {
                CoModulo = EnuSeguridad.Modulo.Urbano.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 18,
                TxTitulo = "Cliente"
            };

            public static TipoSeleccionModel Vendedor = new()
            {
                CoModulo = EnuSeguridad.Modulo.Urbano.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 19,
                TxTitulo = "Vendedor"
            };

            public static TipoSeleccionModel Entidad = new()
            {
                CoModulo = EnuSeguridad.Modulo.Urbano.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 22,
                TxTitulo = "Entidad"
            };
        }

        public static class Maestro
        {
            public static TipoSeleccionModel Entidad = new()
            {
                CoModulo = EnuSeguridad.Modulo.Maestro.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 21,
                TxTitulo = "Entidad"
            };

            public static TipoSeleccionModel Descendiente = new()
            {
                CoModulo = EnuSeguridad.Modulo.Maestro.CoModulo,
                CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona,
                CoTipoPersona = 24,
                TxTitulo = "Descendiente"
            };
        }
    }

    public static class Seguridad
    {
        public const int TipoPagina_ = 7;
        public static class TipoPagina
        {
            public const int Pagina = 1;
            public const int SubPagina = 2;
            public const int VistaFlotante = 3;
            public const int ServicioWeb = 4;
        }
    }

    public static class Urbano
    {
        public const int TipoCuota_ = 28;
        public const int MotivoAnulacionVenta_ = 30;
        public const int MotivoAnulacionCredito_ = 31;
        public const int TipoManzana_ = 32;

        public static class TipoManzana
        {
            public const int Lote = 1;
            public const int Jardin = 2;
            public const int Mercado = 3;
            public const int Colegio = 4;
            public const int Universidad = 5;
        }
        public static class TipoCuota
        {
            public const int Inicial = 1;
            public const int Separación = 2;
            public const int Penalidad = 3;
            public const int Abono = 4;
            public const int Cuota = 5; //Cuota Automatica
        }
        public static class MotivoAnulacionVenta
        {
            public const int EmisionNoDeberiaHaberRealizado = 1;
            public const int DevolucionProducto = 2;
            public const int CobroDeMasAlCliente = 3;
            public const int DescuentoQueNoFueAplicado = 4;
        }
        public static class MotivoAnulacionCredito
        {
            public const int CambioTitularidad = 1;
            public const int CambioInmueble = 2;
        }
    }
    public static class Condominio
    {
        public const int CalculoServicio = 8;


        public const int TipoPredio = 9;

        public static class CoCalculoServicio
        {
            public const int Calculo1 = 1;
            public const int Calculo2 = 2;
            public const int Calculo3 = 3;
            public const int Calculo4 = 4;
            public const int Calculo5 = 5;
            public const int Calculo6 = 6;
            public const int Calculo7 = 7;
            public const int Calculo8 = 8;
            public const int Calculo9 = 9;
        }


        public static class CoTipoPredio
        {
            public const int Condominio = 1;
            public const int Edificio = 2;
            public const int Apartamento = 3;
            public const int Cochera = 4;
        }
    }

    public static class Contabilidad
    {
        public const int Moneda_ = 12;
        public const int DocumentoTributario_ = 13;
        public const int OperacionVenta = 14;
        public const int ModoPago_ = 15;
        public const int MedioPago_ = 16;
        public const int DocumentoTributarioInventario_ = 20;
        public const int DocumentoTributarioTransporteCompraVenta_ = 21;
        public const int Impuesto_ = 22;
        public const int NotaCredito_ = 33;
        public const int NotaDebito_ = 34;

        public static class Moneda
        {
            public const int Sol = 604;
            public const int Dolar = 840;
        }

        public static class DocumentoTributario
        {
            public const int Factura = 1;
            public const int Boleta = 3;
            public const int NotaCredito = 7;
            public const int NotaDebito = 8;
            public const int Ticket_Maquina_Registradora = 12;

        }
        public static class MedioPago
        {
            public const int DepositoCuenta = 1;
            public const int Giro = 2;
            public const int Transferencias = 3;
            public const int OrdenPago = 4;
            public const int TarjetaDebito = 5;
            public const int TarjetaCredito = 6;
            public const int Cheque = 7;
            public const int Efectivo = 8;
            public const int EfectivoOperaciones = 9;
            public const int OtrosMedios = 999;

        }
        public static class ModoPago
        {
            public const int Credito = 1;
            public const int Contado = 2;
        }

    }

    public static class Inventario
    {
        public const int TipoInventario = 19;
    }
}

public static class EnuTipo
{
    public static class Maestro
    {
        //public static TipoSeleccionModel Seccion = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 1, CoModulo = EnuSeguridad.Modulo.Maestro.CoModulo };
        public static TipoSeleccionModel Rubro = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 2,
            CoModulo = EnuSeguridad.Modulo.Maestro.CoModulo
        };

        public static TipoSeleccionModel PersonaDescendiente = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 3,
            CoModulo = EnuSeguridad.Modulo.Maestro.CoModulo
        };



        //public static TipoSeleccionModel Telefono = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 5, CoModulo = EnuSeguridad.Modulo.Maestro.CoModulo };
        public static TipoSeleccionModel Profesion = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 6,
            CoModulo = EnuSeguridad.Modulo.Maestro.CoModulo
        };

        public static TipoSeleccionModel Area = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 7,
            CoModulo = EnuSeguridad.Modulo.Maestro.CoModulo
        };

        //public static TipoSeleccionModel NivelEstudio = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 8, CoModulo = EnuSeguridad.Modulo.Maestro.CoModulo };
        public static TipoSeleccionModel Sede = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 34,
            CoModulo = EnuSeguridad.Modulo.Maestro.CoModulo
        };
        //public static TipoSeleccionModel Banco = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 35, CoModulo = EnuSeguridad.Modulo.Maestro.CoModulo };
    }

    public static class Condominio
    {
        public static TipoSeleccionModel Servicio = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 9,
            CoModulo = EnuSeguridad.Modulo.Condominio.CoModulo
        };
        //public static TipoSeleccionModel CuentaContable = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 10, CoModulo = EnuSeguridad.Modulo.Condominio.CoModulo };

        //WHERE        (CoGrupo IN (17, 18))
        //public const int Servicio = 9;
        //public const int CuentaContable = 10;
        //public const int Banco = 17;
        //public const int ModoPago = 18;
    }

    //        Categoria	14	3
    //Sub Categoria	15	3
    //Cuenta	16	3

    public static class FinanzaPersonal
    {
        public static TipoSeleccionModel Categoria = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 14,
            CoModulo = EnuSeguridad.Modulo.FinanzaPersonal.CoModulo
        };

        public static TipoSeleccionModel SubCategoria = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 15,
            CoModulo = EnuSeguridad.Modulo.FinanzaPersonal.CoModulo
        };

        public static TipoSeleccionModel CuentaAhorro = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 16,
            CoModulo = EnuSeguridad.Modulo.FinanzaPersonal.CoModulo
        };
        //public const int Categoria = 14;
        //public const int SubCategoria = 15;
        //public const int Cuenta = 16;
    }

    //        Formato material	19	4
    //Idioma	20	4
    //Forma adquisición	21	4
    //Perioricidad	22	4
    //Documento	23	4
    //Sección Periodico	24	4

    public static class Biblioteca
    {
        public static TipoSeleccionModel FormatoMaterial = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 19,
            CoModulo = EnuSeguridad.Modulo.Biblioteca.CoModulo
        };

        public static TipoSeleccionModel Idioma = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 20,
            CoModulo = EnuSeguridad.Modulo.Biblioteca.CoModulo
        };

        public static TipoSeleccionModel FormaAdquisicion = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 21,
            CoModulo = EnuSeguridad.Modulo.Biblioteca.CoModulo
        };

        public static TipoSeleccionModel Periodicidad = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 22,
            CoModulo = EnuSeguridad.Modulo.Biblioteca.CoModulo
        };

        public static TipoSeleccionModel Documento = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 23,
            CoModulo = EnuSeguridad.Modulo.Biblioteca.CoModulo
        };

        public static TipoSeleccionModel SeccionPeriodico = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 24,
            CoModulo = EnuSeguridad.Modulo.Biblioteca.CoModulo
        };

        //public const int FormatoMaterial = 19;
        //public const int Idioma = 20;
        //public const int FormaAdquisicion = 21;
        //public const int Periodicidad = 22;
        //public const int Documento = 23;
        //public const int SeccionPeriodico = 24;
    }

    //        Soporte	11	5
    //Sub soporte	12	5
    //Grupo	13	5
    public static class Soporte
    {
        public static TipoSeleccionModel Categoria = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 11,
            CoModulo = EnuSeguridad.Modulo.Soporte.CoModulo
        };

        public static TipoSeleccionModel SubCategoria = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 12,
            CoModulo = EnuSeguridad.Modulo.Soporte.CoModulo
        };

        public static TipoSeleccionModel Grupo = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 13,
            CoModulo = EnuSeguridad.Modulo.Soporte.CoModulo
        };

        //public const int Categoria = 11;
        //public const int SubCategoria = 12;
        //public const int Grupo = 13;
    }

    //        Etiqueta	25	-3
    //Servicios	26	-3
    //Área prácticas	27	-3
    //Sub Servicios	31	-3
    public static class Empresa
    {
        public static TipoSeleccionModel Estadistica = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 1,
            CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo
        };

        public static TipoSeleccionModel BandejaEtiqueta = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 25,
            CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo
        };

        public static TipoSeleccionModel Servicio = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 26,
            CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo
        };

        public static TipoSeleccionModel SubServicio = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 31,
            CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo
        };

        public static TipoSeleccionModel AreaPractica = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 27,
            CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo
        };

        public static TipoSeleccionModel Ventaja = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 8,
            CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo
        };


        //public const int BandejaEtiqueta = 25;
        //public const int Servicio = 26;
        //public const int AreaPractica = 27;
        //public const int SubServicio = 31;
    }


    public static class Expediente
    {
        public static TipoSeleccionModel MateriaExpediente = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 28,
            CoModulo = EnuSeguridad.Modulo.Expediente.CoModulo
        };

        public static TipoSeleccionModel TipoDocumento = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 29,
            CoModulo = EnuSeguridad.Modulo.Expediente.CoModulo
        };

        public static TipoSeleccionModel EstadoExpediente = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 30,
            CoModulo = EnuSeguridad.Modulo.Expediente.CoModulo
        };

        public static TipoSeleccionModel SubMateriaExpediente = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 32,
            CoModulo = EnuSeguridad.Modulo.Expediente.CoModulo
        };

        public static TipoSeleccionModel ParteExpediente = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 33,
            CoModulo = EnuSeguridad.Modulo.Expediente.CoModulo
        };
        //public const int MateriaExpediente = 28;
        //public const int TipoDocumento = 29;
        //public const int EstadoExpediente = 30;
    }

    public static class Matricula
    {
        public static TipoSeleccionModel GradoAcademico = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 36,
            CoModulo = EnuSeguridad.Modulo.Matricula.CoModulo
        };

        public static TipoSeleccionModel TipoNota = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 37,
            CoModulo = EnuSeguridad.Modulo.Matricula.CoModulo
        };

        public static TipoSeleccionModel TipoHorario = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 38,
            CoModulo = EnuSeguridad.Modulo.Matricula.CoModulo
        };

        public static TipoSeleccionModel TipoPension = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 39,
            CoModulo = EnuSeguridad.Modulo.Matricula.CoModulo
        };

        public static TipoSeleccionModel CategoriaCurso = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 40,
            CoModulo = EnuSeguridad.Modulo.Matricula.CoModulo
        };

        public static TipoSeleccionModel CategoriaCarrera = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 41,
            CoModulo = EnuSeguridad.Modulo.Matricula.CoModulo
        };
    }

    public static class Inventario
    {
        public static TipoSeleccionModel ArticuloGrupoSegmento = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 4,
            CoModulo = EnuSeguridad.Modulo.Inventario.CoModulo
        };
        public static TipoSeleccionModel ArticuloSegmento = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 7,
            CoModulo = EnuSeguridad.Modulo.Inventario.CoModulo
        };

        public static TipoSeleccionModel ArticuloPrecio = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 49,
            CoModulo = EnuSeguridad.Modulo.Inventario.CoModulo
        };

        //public static TipoSeleccionModel Familia = new()
        //{
        //    CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
        //    CoGrupo = 42,
        //    CoModulo = EnuSeguridad.Modulo.Inventario.CoModulo
        //};

        //public static TipoSeleccionModel SubFamilia = new()
        //{
        //    CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
        //    CoGrupo = 43,
        //    CoModulo = EnuSeguridad.Modulo.Inventario.CoModulo
        //};

        public static TipoSeleccionModel UnidadMedida = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 44,
            CoModulo = EnuSeguridad.Modulo.Inventario.CoModulo
        };

        //public static TipoSeleccionModel MarcaArticulo = new()
        //{
        //    CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
        //    CoGrupo = 45,
        //    CoModulo = EnuSeguridad.Modulo.Inventario.CoModulo
        //};

        public static TipoSeleccionModel LaboratorioArticulo = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 46,
            CoModulo = EnuSeguridad.Modulo.Inventario.CoModulo
        };
    }

    public static class Contabilidad
    {
        public static TipoSeleccionModel Banco = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 17,
            CoModulo = EnuSeguridad.Modulo.Contabilidad.CoModulo
        };

        //public static TipoSeleccionModel Impuesto = new()
        //{
        //    CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
        //    CoGrupo = 47,
        //    CoModulo = EnuSeguridad.Modulo.Contabilidad.CoModulo
        //};

        public static TipoSeleccionModel TipoCuentaContable = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 48,
            CoModulo = EnuSeguridad.Modulo.Contabilidad.CoModulo
        };

        //  public static TipoSeleccionModel TipoCambio = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 49, CoModulo = EnuSeguridad.Modulo.Contabilidad.CoModulo };
    }

    public static class Urbano
    {
        public static TipoSeleccionModel TipoBono = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 5,
            CoModulo = EnuSeguridad.Modulo.Urbano.CoModulo
        };

        public static TipoSeleccionModel EstadoBono = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 13,
            CoModulo = EnuSeguridad.Modulo.Urbano.CoModulo
        };


    }

    public static class Rrhh
    {
        public static TipoSeleccionModel PerfilPuesto = new()
        {
            CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo,
            CoGrupo = 18,
            CoModulo = EnuSeguridad.Modulo.Rrhh.CoModulo
        };




    }

}