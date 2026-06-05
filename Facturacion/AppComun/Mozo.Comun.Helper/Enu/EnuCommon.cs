namespace Mozo.Comun.Helper.Enu;

public static class EnuCommon
{
    //public static int PROYECTO_1 = 1;
    //public static int PROYECTO_2 = 2;
    public static class Bd
    {
        public static class Schema
        {
            public static string dbo = "dbo";
            public static string Maestro = "Maestros";
            public static string Seguridad = "Seguridad";
            public static string Login = "Login";
            public static string Urbano = "Urbano";
            public static string Empresa = "Empresa";

            public static string Contabilidad = "Contabilidad";
            public static string Facturacion = "Facturacion";

            public static string Inventario = "Inventario";
            public static string Rrhh = "Rrhh";
        }
    }

    public static class UserSystem
    {
        public const int CoEmpresa = -1;
        public const int CoPersona = -1;
        public const string NoUsuario = "system";
        public const string NoClave = "9d29a69a-b2ab-499c-bd2c-2ac075d92a5c";
    }




    //public static readonly int GLOBAL_ID_USER_EXTERNAL = -100;

    // public static  Func<int, string> GLOBAL_NAME_SESSION = (CoEmpresa) => System.AppDomain.CurrentDomain.FriendlyName + CoEmpresa.ToString();
    public static readonly string GLOBAL_NAME_SESSION_CREDENTIAL = AppDomain.CurrentDomain.FriendlyName + "Session";

    public static readonly string GLOBAL_NAME_SESSION_MENU = AppDomain.CurrentDomain.FriendlyName + "Menu";


    public static readonly string GLOBAL_NAME_SESSION_TOKEN = AppDomain.CurrentDomain.FriendlyName + "Token";

    public static readonly string GLOBAL_NAME_SESSION_MESSAGE = AppDomain.CurrentDomain.FriendlyName + "Mensaje";

    public static readonly string GLOBAL_NAME_SESSION_CAPCHA = AppDomain.CurrentDomain.FriendlyName + "Capcha";

    public static readonly string GLOBAL_NAME_FOLDER_DOCUMENT = "Document";

    public static readonly long GLOBAL_TOTAL_MINUTE_EXTRA_TOKEN = -3;

    public static bool GLOBAL_IS_AJAX = false;


    //"dd/MM/yyyy HH:mm:tt";
    //"dd/MM/yyyy hh:mm:ss tt" site.js
    public static readonly string formatoFecha = "dd/MM/yyyy HH:mm:ss";

    //public static readonly string formatoFechaBD = "dd/MM/yyyy";
    public static readonly string formatoFechaHTML5 = "yyyy-MM-dd";
    // EXITO = 1, INFORMACION = 2, ADVERTENCIA = 3, PELIGRO = 4

    public static readonly string menRegistroModificacion = "Se registró las modificaciones";

    public static readonly string menExito = "Se realizo los cambios correctamente";
    public static readonly string menInformacion = "Se esta procesando la información";
    public static readonly string menAdvertencia = "Tenga precaución al registrar";
    public static readonly string menPeligro = "Existe errores";


    //public static string msgExito(string msg = null)
    //{
    //    return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = CoTipoMensaje.Exito }.Serializa();
    //}

    //public static string msgInformacion(string msg = null)
    //{
    //    return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = CoTipoMensaje.Informacion }.Serializa();
    //}
    //public static string msgAdvertencia(string msg = null)
    //{
    //    return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = CoTipoMensaje.Advertencia }.Serializa();
    //}

    //public static string msgPeligro(string msg = null)
    //{
    //    return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = CoTipoMensaje.Peligro }.Serializa();
    //}

    public static readonly string menMuestraRegistro = "Se visualiza el registro";
    public static readonly string menNoMuestraRegistro = "No se encontro el registro";
    public static readonly string menMuestranRegistros = "Se vizualizan los registros";
    public static readonly string menRegistroElimino = "Se eliminó el registro";

    public static readonly string menSeleccionHtmlSelect = "Seleccionar..";

    //  public static readonly string RutaVistaMensaje = "~/_Mensaje";//Ruta de la vista del mensaje al usuario


    //private static readonly string _RutaCarpetaTemporal = "Temporal";


    //public static string RutaCarpetaTemporal2(bool FlWeb = false)
    //{
    //    if (FlWeb == true)
    //    {
    //        return string.Concat("~/", _RutaCarpetaTemporal);
    //    }
    //    else
    //    {
    //        string NoRuta = Directory.GetCurrentDirectory();
    //        NoRuta = string.Concat(NoRuta, "\\", _RutaCarpetaTemporal, "\\");
    //        //NoRuta = NoRuta.Replace("\\", "/");
    //        return NoRuta;
    //    }
    //}

    public static List<int> RandomListUnica = new();

    public static class CoTipoEntidad
    {
        public const int Tipo = 1;
        public const int Persona = 2;
        public const int FormatoArchivo = 3;
    }

    public static class LinkTarget
    {
        public const int Blank = 0;
        public const int Self = 1;
        public const int Top = 2;
    }

    public static class ButtonSize
    {
        public const int BtnLg = 1;
        public const int BtnStandart = 2;
        public const int BtnSmall = 3;
        public const int BtnIcon = 4;
        public const int OnlyIcon = 5;
    }

    public static class Alineacion
    {
        public const int Derecho = 1;
        public const int Izquierdo = 2;
    }

    public static class TypeButton
    {
        public const int Button = 1;
        public const int Submit = 2;
        public const int Reset = 3;
    }

    public static class FormatoFecha
    {
        public const int SoloFecha = 1;
        public const int SoloHora = 2;
        public const int FechaYHora = 3;
        public const int FechaNombre = 4;
        public const int FechaYHoraNombre = 5;
        public const int MesNombre = 6;
        public const int DiaNombre = 7;
        public const int DiaNumero = 8;
        public const int AditionHora = 9;

        public const int MesAnio = 10;
        //public const int FechaYHora24 = 9;
    }


    public static class IconConfig
    {
        //public static class Type
        //{
        //    public static class General
        //    {
        //        public const int Gen021 = 1; //gen021.svg//Search
        //        public const int Gen005 = 2;  //gen005.svg//File
        //        public const int Gen025 = 3;  //gen025.svg//Menu
        //    }
        //    public static class Arros
        //    {
        //        public const int Arr079 = 4; //arr079.svg //Arrow
        //        public const int Arr066 = 5; //arr066.svg //Arrow

        //    }
        //    public static class Coding
        //    {
        //        public const int Cod003 = 6; //cod003.svg //
        //        public const int Cod004 = 7; //cod004.svg

        //    }

        //    public static class Comunication
        //    {
        //        public const int Com008 = 7; //com008.svg //Clip

        //    }
        //}
        public static class Size
        {
            public const int _1 = 1;
            public const int _2 = 2;
            public const int _3 = 3;
            public const int _4 = 4;
            public const int _5 = 5;
            public const int _6 = 6;
            public const int _7 = 7;
            public const int _8 = 8;
            public const int _9 = 9;
            public const int _10 = 10;
            public const int Base = 11;
            public const int Fluid = 12;

            public const int _2x = 13;
            public const int _2qx = 14;
            public const int _2hx = 15;
            public const int _2tx = 16;
            public const int _3x = 17;
            public const int _3qx = 18;
            public const int _3hx = 19;
            public const int _3tx = 20;
            public const int _4x = 21;
            public const int _4qx = 22;
            public const int _4hx = 23;
            public const int _4tx = 24;
            public const int _5x = 25;
            public const int _5qx = 26;
            public const int _5hx = 27;
            public const int _5tx = 28;
        }

        public static class Color
        {
            public const int White = 1;
            public const int Primary = 2;
            public const int Secondary = 3;
            public const int Light = 4;
            public const int Success = 5;
            public const int Info = 6;
            public const int Warning = 7;
            public const int Danger = 8;
            public const int Dark = 9;
            public const int Muted = 10;
            public const int Gray100 = 11;
            public const int Gray200 = 12;
            public const int Gray300 = 13;
            public const int Gray400 = 14;
            public const int Gray500 = 15;
            public const int Gray600 = 16;
            public const int Gray700 = 17;
            public const int Gray800 = 18;
            public const int Gray900 = 19;
        }
    }

    public static class CoTipoBoton
    {
        public const int Nuevo = 1;
        public const int Graba = 2;
        public const int Elimina = 3;
        public const int Busca = 4;
        public const int Reporte = 5;
        public const int Salir = 6;
        public const int Refresca = 7;
        public const int Ejecuta = 8;
        public const int Edita = 9;
        public const int Adjunto = 10;

        public const int Mas = 11;
        public const int Menos = 12;

        public const int Exportar = 13; //Sin Icono

        public const int Traspaso = 14;

        public const int Seleccion = 15;

        public const int Check = 16;
        //public const int Activo = 17;
        //public const int Inactivo = 18;

        public const int Separator = 19;

        public const int Link = 20;

        //public const int LinkSelf = 20;
        //public const int LinkBlank = 21;

        public const int Question = 22;

        public const int ToggleOff = 23;
        public const int ToggleOn = 24;

        public const int Filter = 25;
        public const int Reset = 26;

        public const int TitleHeader = 27;
    }

    public static class CoEstadoPagina
    {
        public const int None = 0;
        public const int Nuevo = 1;
        public const int Edicion = 2;
        public const int Preliminar = 3;
        public const int Insert = 4;
        public const int FirstNew = 5;

        public const int Delete = 6;
        //public const int Delete = 7;
    }

    public static class CoTipoMensaje
    {
        public const int Exito = 1;
        public const int Informacion = 2;
        public const int Advertencia = 3;
        public const int Peligro = 4;
    }


    // Agrupados por Area


    //Otros//

    public static class CoEnviarA
    {
        public const int CarpetaDocumento = 1;
        public const int CarpetaTemporal = 2;
        public const int BaseDatos = 3;
    }
}