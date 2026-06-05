using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model;

namespace Logistica
{
    public partial class FrmCoEstReg : Form
    {
        private BaseModel Model { get; set; }
        public object? ModelParent { get; set; }
        public bool FlRemoveActivo { get; set; } = false;
        public bool FlRemoveInactivo { get; set; } = false;

        public event EventHandler<EventArgsModel>? eRefreshState;
        public FrmCoEstReg(BaseModel model)
        {
            InitializeComponent();
            Model = model;
        }

        private void FrmCoEstReg_Load(object sender, EventArgs e)
        {

            int[]? arrDelete = null;
            if (FlRemoveActivo)
            {
                arrDelete = new int[] { 1 };
            }
            else if (FlRemoveInactivo)
            {
                arrDelete = new int[] { 0 };
            }
            else if (FlRemoveInactivo && FlRemoveInactivo)
            {
                arrDelete = new int[] { 0, 1 };
            }
            ControlLoad.CboTipoGeneral(CoEstReg, EnuTipoGeneral.EstadoRegistro_, ".:Seleccionar:.", true, false, arrDelete);

            CoEstReg.SelectedValue = Model.CoEstReg ?? 0;
        }

        private void BtnSale_Click(object? sender, EventArgs e) => this.Hide2();


        private void BtnGraba_Click(object sender, EventArgs e)
        {
            if (CoEstReg.SelectedValue == null)
            {
                "Seleccione el estado".Answer(); return;
            }
            Model.CoEstReg = CoEstReg.SelectedValue.Text().Num();

            if (eRefreshState != null)
            {
                eRefreshState(sender, new EventArgsModel() { Model = Model, ModelParent = ModelParent });
            }
            this.Hide2();
        }
    }
}
