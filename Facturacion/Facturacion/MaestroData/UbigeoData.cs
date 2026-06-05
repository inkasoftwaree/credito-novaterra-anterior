using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.MaestroData
{
    public class UbigeoData : IDisposable
    {
        BaseData access;

        public UbigeoModel GetById(UbigeoModel c)
        {
            Parameter[] parm =  {
                 new ("@CoUbigeo", c.CoUbigeo)
                };

            UbigeoModel i = access.ExecuteReader<UbigeoModel>(
            "UBIGEOGet"
            , ref parm
            ).FirstOrDefault();
            return i;

        }

        public IEnumerable<UbigeoModel> GetAllDepartamento(UbigeoModel c)
        {
            Parameter[] parm =  {
                };

            IEnumerable<UbigeoModel> r = access.ExecuteReader<UbigeoModel>(
            "UBIGEOGetsDepartamento"
            , ref parm
            );
            return r;

        }
        public IEnumerable<UbigeoModel> GetAllProvincia(UbigeoModel c)
        {
            Parameter[] parm =  {
                 new ("@CoDepartamento", c.CoDepartamento)
                };

            IEnumerable<UbigeoModel> r = access.ExecuteReader<UbigeoModel>(
            "UBIGEOGetsProvincia"
            , ref parm
            );
            return r;


        }
        public IEnumerable<UbigeoModel> GetAllDistrito(UbigeoModel c)
        {
            Parameter[] parm =  {
                 new ("@CoDepartamento", c.CoDepartamento),
                 new ("@CoProvincia", c.CoProvincia)
                };

            IEnumerable<UbigeoModel> r = access.ExecuteReader<UbigeoModel>(
            "UBIGEOGetsDistrito"
            , ref parm
            );
            return r;

        }


        public UbigeoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Maestro);
        }
        public void Dispose() => access.Dispose();
    }
}