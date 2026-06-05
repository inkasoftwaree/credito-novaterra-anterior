using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.Mappers.Seguridad;

public static class EmpresaMapper
{
    public static EmpresaEntity? Map(EmpresaModel dto)
    {
        return dto == null ? null : new EmpresaEntity
        {
            NoEmpresa = dto.NoEmpresa,
            NoEmpresaCorto = dto.NoEmpresaCorto,

            NoVision = dto.NoVision,
            NoMision = dto.NoMision,
            TxQuienSoy = dto.TxQuienSoy,
            NoDireccion = dto.NoDireccion,
            CoUbigeo = dto.CoUbigeo,

            CoDepartamento = dto.CoDepartamento,
            CoProvincia = dto.CoProvincia,
            CoDistrito = dto.CoDistrito,

            NoDepartamento = dto.NoDepartamento,
            NoProvincia = dto.NoProvincia,
            NoDistrito = dto.NoDistrito,



            NoArchivo = dto.NoArchivo,
            NoExtension = dto.NoExtension,
            NuDocumento = dto.NuDocumento,

            NoLogoLigthExtension = dto.NoLogoLigthExtension,
            NoLogoLigthArchivo = dto.NoLogoLigthArchivo


            //Archivo = dto.Archivo == null ? null : new ArchivoEntity()
            //{
            //    BlArchivo = dto.Archivo.BlArchivo,
            //    NoArchivo = dto.Archivo.NoArchivo,
            //    NoExtension = dto.Archivo.NoExtension,
            //},
        }.SetValueDefault(dto);
    }

    public static EmpresaModel? Map(EmpresaEntity dto)
    {
        return dto == null
            ? null
            : new EmpresaModel
            {
                NoEmpresa = dto.NoEmpresa,
                NoEmpresaCorto = dto.NoEmpresaCorto,

                NoVision = dto.NoVision,
                NoMision = dto.NoMision,
                TxQuienSoy = dto.TxQuienSoy,
                NoDireccion = dto.NoDireccion,
                CoUbigeo = dto.CoUbigeo,

                CoDepartamento = dto.CoDepartamento,
                CoProvincia = dto.CoProvincia,
                CoDistrito = dto.CoDistrito,

                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,



                NoArchivo = dto.NoArchivo,
                NoExtension = dto.NoExtension,

                NuDocumento = dto.NuDocumento,
                NoLogoLigthExtension = dto.NoLogoLigthExtension,
                NoLogoLigthArchivo = dto.NoLogoLigthArchivo
            }.SetValueDefault(dto);
        ;
    }
}