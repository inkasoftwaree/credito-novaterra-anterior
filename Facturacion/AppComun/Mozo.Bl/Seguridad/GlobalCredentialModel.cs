using System.Text.Json.Serialization;

using Mozo.Model.ConfigModule;

namespace Mozo.Model.Seguridad;
public static class GlobalWin
{
    public static GlobalCredentialModel? Credential { get; set; }


    public static CreditoConfigModel? CreditoConfig { get; set; }
    public static FacturacionConfigModel? FacturacionConfig { get; set; }

}


[Serializable]
public class GlobalCredentialModel
{
    [JsonPropertyName("CoEmpresa")] public int? CoEmpresa { get; set; }
    [JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
    [JsonPropertyName("NoPersona")] public string? NoPersona { get; set; }
    [JsonPropertyName("NoApellidoP")] public string? NoApellidoP { get; set; }
    [JsonPropertyName("NoApellidoM")] public string? NoApellidoM { get; set; }
    [JsonPropertyName("NoArchivo")] public string? NoArchivo { get; set; }
    [JsonPropertyName("NoExtension")] public string? NoExtension { get; set; }
    [JsonPropertyName("Token")] public GlobalCredentialTokenModel? Token { get; set; }
    [JsonPropertyName("Empresa")] public GlobalCredentialEmpresaModel? Empresa { get; set; }
    [JsonPropertyName("Permiso")] public GlobalCredentialPermisoModel? Permiso { get; set; }
    [JsonPropertyName("Ingreso")] public GlobalCredentialIngresoModel? Ingreso { get; set; }


}

[Serializable]
public class GlobalCredentialTokenModel
{
    [JsonPropertyName("NoToken")] public string? NoToken { get; set; }
    [JsonPropertyName("NoRefresh")] public string? NoRefresh { get; set; }
    [JsonPropertyName("FeExpiration")] public long? FeExpiration { get; set; }
    [JsonPropertyName("FeIssued")] public long? FeIssued { get; set; }
}

[Serializable]
public class GlobalCredentialPermisoModel
{
    [JsonPropertyName("CoPermiso")] public int? CoPermiso { get; set; }
    [JsonPropertyName("NoUsuario")] public string? NoUsuario { get; set; }
    [JsonPropertyName("CoLang")] public string? CoLang { get; set; }
    //[JsonPropertyName("NoClave")] public string NoClave { get; set; }
}

[Serializable]
public class GlobalCredentialIngresoModel
{
    [JsonPropertyName("CoIngreso")] public int? CoIngreso { get; set; }
}

[Serializable]
public class GlobalCredentialEmpresaModel
{
    [JsonPropertyName("NoEmpresa")] public string? NoEmpresa { get; set; }
    [JsonPropertyName("NoEmpresaCorto")] public string? NoEmpresaCorto { get; set; }
    [JsonPropertyName("NoArchivoDark")] public string? NoArchivoDark { get; set; }
    [JsonPropertyName("NoExtensionDark")] public string? NoExtensionDark { get; set; }

    [JsonPropertyName("NoArchivoLigth")] public string? NoArchivoLigth { get; set; }
    [JsonPropertyName("NoExtensionLigth")] public string? NoExtensionLigth { get; set; }

}