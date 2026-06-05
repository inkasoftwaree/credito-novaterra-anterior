using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Mappers.Empresa;
using Mozo.Model;
using Mozo.Model.Maestro;
using System.Text.Json.Serialization;

namespace Mozo.Mappers.Maestro
{

    public static class EntidadMapper
    {
        public static EntidadEntity? Map(EntidadModel dto)
        {
            return dto == null ? null : new EntidadEntity()
            {
                NoEntidad = dto.NoEntidad,
                NoDireccion = dto.NoDireccion,
                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,


            }.SetValueDefault(dto);
        }

        public static EntidadModel? Map(EntidadEntity dto)
        {
            return dto == null ? null : new EntidadModel()
            {
                NoEntidad = dto.NoEntidad,
                NoDireccion = dto.NoDireccion,
                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,

            }.SetValueDefault(dto);
        }


    }




    public static class PersonaMapper
    {

        public static PersonaEntity? Map(PersonaModel dto)
        {
            return dto == null ? null : new PersonaEntity()
            {

                CoPersona = dto.CoPersona,
                CoTipoPersona = dto.CoTipoPersona,
                CoTipoDocumento = dto.CoTipoDocumento,
                NoTipoDocumentoSigla = dto.NoTipoDocumentoSigla,
                NuDocumento = dto.NuDocumento,
                NoPersona = dto.NoPersona,
                NoApellidoP = dto.NoApellidoP,
                NoApellidoM = dto.NoApellidoM,
                FeNacimiento = dto.FeNacimiento.FechaBd(),

                NoDireccion = dto.NoDireccion,
                NoReferencia = dto.NoReferencia,
                NoCodigoPostal = dto.NoCodigoPostal,
                CoProfesion = dto.CoProfesion,
                CoRubro = dto.CoRubro,
                CoArea = dto.CoArea,
                CoSexo = dto.CoSexo,
                NoRubro = dto.NoRubro,
                NoProfesion = dto.NoProfesion,

                CoModulo = dto.CoModulo,

                CoEstadoCivil = dto.CoEstadoCivil,
                CoUbigeo = dto.CoUbigeo,
                CoDepartamento = dto.CoDepartamento,
                CoProvincia = dto.CoProvincia,
                CoDistrito = dto.CoDistrito,
                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,


                //NoTelefono = dto.NoTelefono,
                //NoCorreo = dto.NoCorreo,
                FeAlta = dto.FeAlta.FechaBd(),


                CoCargo = dto.CoCargo,
                SsIngresoMensual = dto.SsIngresoMensual,

                CoEntidad = dto.CoEntidad,


                CoPersonaPadre = dto.CoPersonaPadre,
                CoTipoDescendiente = dto.CoTipoDescendiente,

                NoCorreoElectronico = dto.NoCorreoElectronico,
                NoTelefonoFijo = dto.NoTelefonoFijo,
                NoTelefonoMovil = dto.NoTelefonoMovil,

                NoEmpresa = dto.NoEmpresa,
                NoEmpresaCorto = dto.NoEmpresaCorto,

                Entidad = EntidadMapper.Map(dto.Entidad),
                Area = AreaMapper.Map(dto.Area),
                Cargo = CargoMapper.Map(dto.Cargo),

                Permiso = Seguridad.PermisoMapper.Map(dto.Permiso),

                Filter = FilterMapper.Map(dto.Filter),


                #region Field execption
                Area_NoArea = dto.Area_NoArea,
                Area_NoSigla = dto.Area_NoSigla,
                Cargo_NoCargo = dto.Cargo_NoCargo,
                #endregion

            }.SetValueDefault(dto);
        }

        public static PersonaModel? Map(PersonaEntity dto)
        {
            return dto == null ? null : new PersonaModel()
            {
                CoPersona = dto.CoPersona,
                CoTipoPersona = dto.CoTipoPersona,
                CoTipoDocumento = dto.CoTipoDocumento,
                NoTipoDocumentoSigla = dto.NoTipoDocumentoSigla,
                NuDocumento = dto.NuDocumento,
                NoPersona = dto.NoPersona,
                NoApellidoP = dto.NoApellidoP,
                NoApellidoM = dto.NoApellidoM,
                FeNacimiento = dto.FeNacimiento,

                NoDireccion = dto.NoDireccion,
                NoReferencia = dto.NoReferencia,
                NoCodigoPostal = dto.NoCodigoPostal,
                CoRubro = dto.CoRubro,
                CoArea = dto.CoArea,
                CoSexo = dto.CoSexo,
                CoProfesion = dto.CoProfesion,
                NoRubro = dto.NoRubro,
                NoProfesion = dto.NoProfesion,

                CoEstadoCivil = dto.CoEstadoCivil,
                CoUbigeo = dto.CoUbigeo,
                CoDepartamento = dto.CoDepartamento,
                CoProvincia = dto.CoProvincia,
                CoDistrito = dto.CoDistrito,
                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,
                //NoTelefono = dto.NoTelefono,
                //NoCorreo = dto.NoCorreo,
                FeAlta = dto.FeAlta,

                CoCargo = dto.CoCargo,

                SsIngresoMensual = dto.SsIngresoMensual,



                CoEntidad = dto.CoEntidad,


                CoPersonaPadre = dto.CoPersonaPadre,
                CoTipoDescendiente = dto.CoTipoDescendiente,

                NoCorreoElectronico = dto.NoCorreoElectronico,
                NoTelefonoFijo = dto.NoTelefonoFijo,
                NoTelefonoMovil = dto.NoTelefonoMovil,

                NoEmpresa = dto.NoEmpresa,
                NoEmpresaCorto = dto.NoEmpresaCorto,

                Entidad = EntidadMapper.Map(dto.Entidad),
                Area = AreaMapper.Map(dto.Area),
                Cargo = CargoMapper.Map(dto.Cargo),

                Permiso = Seguridad.PermisoMapper.Map(dto.Permiso),

                #region Field execption
                Area_NoArea = dto.Area_NoArea,

                Area_NoSigla = dto.Area_NoSigla,
                Cargo_NoCargo = dto.Cargo_NoCargo,


                #endregion

            }.SetValueDefault(dto);
        }

    }
}
