using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Seguridad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.SeguridadData.Login
{
    public class IngresoData : IDisposable
    {
        BaseData access;
        public int Insert(IngresoModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoIngreso", c.CoIngreso),
            new("@CoPermiso", c.CoPermiso),
            new("@CoPersona", c.CoPersona),
            new("@FeUtcIngreso", c.FeUtcIngreso),
            new("@NoIp", c.NoIp),
            new("@NoRefreshToken", c.NoRefreshToken)
        };

            var result = access.ExecuteScalar<int>(
                "USP_INGRESO_INSERT"
                , ref parm
            );
            return result;
        }


        public IngresoModel GetByIdActive(IngresoModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoIngreso", c.CoIngreso)
        };

            var i = access.ExecuteReader<IngresoModel>(
                "USP_INGRESO_SELBYIDACTIVE"
                , ref parm
            ).FirstOrDefault();
            return i;
        }

        public int UpdateReNewToken(IngresoModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoIngreso", c.CoIngreso),
            new("@NoRefreshToken", c.NoRefreshToken)
        };


            var result = access.ExecuteScalar<int>(
                "USP_INGRESO_UPDATERENEWTOKEN"
                , ref parm
            );
            return result;
        }

        public int UpdateCloseToken(IngresoModel c)
        {
            Parameter[] parm =
            {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoIngreso", c.CoIngreso),
            new("@FeUtcSalida", c.FeUtcSalida)
        };

            var result = access.ExecuteScalar<int>(
                "USP_INGRESO_UPDATECLOSETOKEN"
                , ref parm
            );
            return result;
        }

        public int UpdateRevokeToken(IngresoModel c)
        {
            Parameter[] parm =
            {
                new("@CoEmpresa", c.CoEmpresa),
                new("@CoIngreso", c.CoIngreso)
            };


            var result = access.ExecuteScalar<int>(
                "USP_INGRESO_UPDATEREVOKETOKEN"
                , ref parm
            );
            return result;
        }


        public IngresoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Login);
        }
        public void Dispose() => access.Dispose();


    }
}