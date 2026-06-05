using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	23/06/2022	Created
///</history>
namespace Mozo.Mappers.Maestro
{
    public static class PersonaDescendienteMapper
    {
        public static PersonaDescendienteEntity? Map(PersonaDescendienteModel dto)
        {
            return dto == null ? null : new PersonaDescendienteEntity()
            {
                CoPersonaDescendiente = dto.CoPersonaDescendiente,
                CoTipoDescendiente = dto.CoTipoDescendiente,
                CoPersonaPadre = dto.CoPersonaPadre,
                CoPersonaHijo = dto.CoPersonaHijo,

                NoTipoDescendiente = dto.NoTipoDescendiente,

            }.SetValueDefault(dto);
        }

        public static PersonaDescendienteModel? Map(PersonaDescendienteEntity dto)
        {
            return dto == null ? null : new PersonaDescendienteModel()
            {
                CoPersonaDescendiente = dto.CoPersonaDescendiente,
                CoTipoDescendiente = dto.CoTipoDescendiente,
                CoPersonaPadre = dto.CoPersonaPadre,
                CoPersonaHijo = dto.CoPersonaHijo,
                NoTipoDescendiente = dto.NoTipoDescendiente,

                Persona = dto.Persona == null ? null : new PersonaModel()
                {
                    CoPersona = dto.Persona.CoPersona,
                    NoTipoDocumentoSigla = dto.Persona.NoTipoDocumentoSigla,
                    NuDocumento = dto.Persona.NuDocumento,
                    NoPersona = dto.Persona.NoPersona,
                    NoApellidoP = dto.Persona.NoApellidoP,
                    NoApellidoM = dto.Persona.NoApellidoM,
                    FeNacimiento = dto.Persona.FeNacimiento,
                    NoEstadoCivil = dto.Persona.NoEstadoCivil,
                    NoTelefonoMovil = dto.Persona.NoTelefonoMovil,
                    NoCorreoElectronico = dto.Persona.NoCorreoElectronico,
                    NoTelefonoFijo = dto.Persona.NoTelefonoFijo,
                    NoProfesion = dto.Persona.NoProfesion,
                    SsIngresoMensual = dto.Persona.SsIngresoMensual
                },


            }.SetValueDefault(dto);
        }


    }
}