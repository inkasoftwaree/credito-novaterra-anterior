using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;

namespace Mozo.Model.Control;

public class ButtonSettingModel
{
    //public int CoAppearance { get; set; }
    public string? CssBtnLg { get; set; }
    public string? CssBtnStandart { get; set; }
    public string? CssBtnSmall { get; set; }
    public string? CssBtnIcon { get; set; }
    public string? CssOnlyIcon { get; set; }

    public string? ValueDefault { get; set; }
    public string? ValueCustom { get; set; }
    public string? TooltipDefault { get; set; }
    public string? TooltipCustom { get; set; }

    public string? IconDefault { get; set; }
    public string? IconCustom { get; set; }
    public string? IconColorDefault { get; set; }
    public string? IconColorCustom { get; set; }
}

public class ButtonModel
{
    //private bool _leftPosition = false;
    //public ButtonModel(bool leftPosition)
    //{
    //    _leftPosition = leftPosition;
    //}

    private static readonly Dictionary<int, ButtonSettingModel> AppearanceButtonList
        = new()
        {
            {
                EnuCommon.CoTipoBoton.Exportar,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-light-primary btn-lg me-2",
                    CssBtnStandart = "btn btn-light-primary me-2",
                    CssBtnSmall = "btn btn-sm btn-light-primary me-2",
                    CssBtnIcon = "btn btn-sm btn-icon btn-light-primary me-2",
                    ValueDefault = "Exportar",
                    TooltipDefault = "Exportar registros",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><rect x='0' y='0' width='24' height='24'/><path d='M17,8 C16.4477153,8 16,7.55228475 16,7 C16,6.44771525 16.4477153,6 17,6 L18,6 C20.209139,6 22,7.790861 22,10 L22,18 C22,20.209139 20.209139,22 18,22 L6,22 C3.790861,22 2,20.209139 2,18 L2,9.99305689 C2,7.7839179 3.790861,5.99305689 6,5.99305689 L7.00000482,5.99305689 C7.55228957,5.99305689 8.00000482,6.44077214 8.00000482,6.99305689 C8.00000482,7.54534164 7.55228957,7.99305689 7.00000482,7.99305689 L6,7.99305689 C4.8954305,7.99305689 4,8.88848739 4,9.99305689 L4,18 C4,19.1045695 4.8954305,20 6,20 L18,20 C19.1045695,20 20,19.1045695 20,18 L20,10 C20,8.8954305 19.1045695,8 18,8 L17,8 Z' fill='#000000' fill-rule='nonzero' opacity='0.3'/><rect fill='#000000' opacity='0.3' transform='translate(12.000000, 8.000000) scale(1, -1) rotate(-180.000000) translate(-12.000000, -8.000000) ' x='11' y='2' width='2' height='12' rx='1'/><path d='M12,2.58578644 L14.2928932,0.292893219 C14.6834175,-0.0976310729 15.3165825,-0.0976310729 15.7071068,0.292893219 C16.0976311,0.683417511 16.0976311,1.31658249 15.7071068,1.70710678 L12.7071068,4.70710678 C12.3165825,5.09763107 11.6834175,5.09763107 11.2928932,4.70710678 L8.29289322,1.70710678 C7.90236893,1.31658249 7.90236893,0.683417511 8.29289322,0.292893219 C8.68341751,-0.0976310729 9.31658249,-0.0976310729 9.70710678,0.292893219 L12,2.58578644 Z' fill='#000000' fill-rule='nonzero' transform='translate(12.000000, 2.500000) scale(1, -1) translate(-12.000000, -2.500000) '/></g></svg></span>",
                    IconColorDefault = "svg-icon-primary"
                }
            },

            {
                EnuCommon.CoTipoBoton.Nuevo,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-primary btn-lg me-2",
                    CssBtnStandart = "btn btn-primary me-2",
                    CssBtnSmall = "btn btn-sm btn-primary me-2",
                    CssBtnIcon = "btn btn-sm btn-icon btn-primary me-2",
                    CssOnlyIcon = "btn btn-sm btn-active-light-primary me-2",
                    ValueDefault = "Nuevo",
                    TooltipDefault = "Nuevo registro",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><rect fill='#000000' x='4' y='11' width='16' height='2' rx='1'/><rect fill='#000000' opacity='0.5' transform='translate(12.000000, 12.000000) rotate(-270.000000) translate(-12.000000, -12.000000) ' x='4' y='11' width='16' height='2' rx='1'/></svg></span>",
                    IconColorDefault = "svg-icon-primary"
                }
            },
            //btn btn-icon-primary font-weight-bold btn-hover-bg-light btn-xs mz-btn-xxs btn-icon
            {
                EnuCommon.CoTipoBoton.Graba,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-primary btn-lg me-2", CssBtnStandart = "btn btn-primary me-2",
                    CssBtnSmall = "btn btn-sm btn-primary me-2", CssBtnIcon = "btn btn-sm btn-icon btn-primary me-2",
                    ValueDefault = "Grabar", TooltipDefault = "Grabar registro",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><polygon points='0 0 24 0 24 24 0 24'/><path d='M17,4 L6,4 C4.79111111,4 4,4.7 4,6 L4,18 C4,19.3 4.79111111,20 6,20 L18,20 C19.2,20 20,19.3 20,18 L20,7.20710678 C20,7.07449854 19.9473216,6.94732158 19.8535534,6.85355339 L17,4 Z M17,11 L7,11 L7,4 L17,4 L17,11 Z' fill='#000000' fill-rule='nonzero'/><rect fill='#000000' opacity='0.3' x='12' y='4' width='3' height='5' rx='0.5'/></g></svg></span>",
                    IconColorDefault = "svg-icon-primary"
                }
            },
            {
                EnuCommon.CoTipoBoton.Elimina,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-light-danger btn-lg me-2", CssBtnStandart = "btn btn-light-danger me-2",
                    CssBtnSmall = "btn btn-sm btn-light-danger me-2",
                    CssBtnIcon = "btn btn-sm btn-icon btn-light-danger me-2", ValueDefault = "Eliminar",
                    TooltipDefault = "Eliminar registro",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><rect x='0' y='0' width='24' height='24'/><path d='M6,8 L18,8 L17.106535,19.6150447 C17.04642,20.3965405 16.3947578,21 15.6109533,21 L8.38904671,21 C7.60524225,21 6.95358004,20.3965405 6.89346498,19.6150447 L6,8 Z M8,10 L8.45438229,14.0894406 L15.5517885,14.0339036 L16,10 L8,10 Z' fill='#000000' fill-rule='nonzero'/><path d='M14,4.5 L14,3.5 C14,3.22385763 13.7761424,3 13.5,3 L10.5,3 C10.2238576,3 10,3.22385763 10,3.5 L10,4.5 L5.5,4.5 C5.22385763,4.5 5,4.72385763 5,5 L5,5.5 C5,5.77614237 5.22385763,6 5.5,6 L18.5,6 C18.7761424,6 19,5.77614237 19,5.5 L19,5 C19,4.72385763 18.7761424,4.5 18.5,4.5 L14,4.5 Z' fill='#000000' opacity='0.3'/></g></svg></span>",
                    IconColorDefault = "svg-icon-danger"
                }
            },

            {
                EnuCommon.CoTipoBoton.Busca,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-primary btn-lg me-2", CssBtnStandart = "btn btn-primary me-2",
                    CssBtnSmall = "btn btn-sm btn-primary me-2", CssBtnIcon = "btn btn-sm btn-icon btn-primary me-2",
                    ValueDefault = "Buscar", TooltipDefault = "Buscar registro(s)",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><rect x='0' y='0' width='24' height='24'/><path d='M14.2928932,16.7071068 C13.9023689,16.3165825 13.9023689,15.6834175 14.2928932,15.2928932 C14.6834175,14.9023689 15.3165825,14.9023689 15.7071068,15.2928932 L19.7071068,19.2928932 C20.0976311,19.6834175 20.0976311,20.3165825 19.7071068,20.7071068 C19.3165825,21.0976311 18.6834175,21.0976311 18.2928932,20.7071068 L14.2928932,16.7071068 Z' fill='#000000' fill-rule='nonzero' opacity='0.3'/><path d='M11,16 C13.7614237,16 16,13.7614237 16,11 C16,8.23857625 13.7614237,6 11,6 C8.23857625,6 6,8.23857625 6,11 C6,13.7614237 8.23857625,16 11,16 Z M11,18 C7.13400675,18 4,14.8659932 4,11 C4,7.13400675 7.13400675,4 11,4 C14.8659932,4 18,7.13400675 18,11 C18,14.8659932 14.8659932,18 11,18 Z' fill='#000000' fill-rule='nonzero'/></g></svg></span>",
                    IconColorDefault = "svg-icon-primary"
                }
            },

            {
                EnuCommon.CoTipoBoton.Reporte,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-outline-info btn-lg me-2", CssBtnStandart = "btn btn-outline-info me-2",
                    CssBtnSmall = "btn btn-sm btn-outline-info me-2",
                    CssBtnIcon = "btn btn-sm btn-icon btn-outline-info me-2", ValueDefault = "Reporte",
                    TooltipDefault = "Reporte",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><path d='M16,17 L16,21 C16,21.5522847 15.5522847,22 15,22 L9,22 C8.44771525,22 8,21.5522847 8,21 L8,17 L5,17 C3.8954305,17 3,16.1045695 3,15 L3,8 C3,6.8954305 3.8954305,6 5,6 L19,6 C20.1045695,6 21,6.8954305 21,8 L21,15 C21,16.1045695 20.1045695,17 19,17 L16,17 Z M17.5,11 C18.3284271,11 19,10.3284271 19,9.5 C19,8.67157288 18.3284271,8 17.5,8 C16.6715729,8 16,8.67157288 16,9.5 C16,10.3284271 16.6715729,11 17.5,11 Z M10,14 L10,20 L14,20 L14,14 L10,14 Z' fill='#000000'/><rect fill='#000000' opacity='0.3' x='8' y='2' width='8' height='2' rx='1'/></svg></span>",
                    IconColorDefault = "svg-icon-info"
                }
            },
            //btn btn-icon-primary font-weight-bold btn-hover-bg-light btn-xs mz-btn-xxs btn-icon

            {
                EnuCommon.CoTipoBoton.Salir,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-warning btn-lg me-2", CssBtnStandart = "btn btn-warning me-2",
                    CssBtnSmall = "btn btn-sm btn-warning me-2", CssBtnIcon = "btn btn-sm btn-icon btn-warning me-2",
                    ValueDefault = "Salir", TooltipDefault = "Salir",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><rect x='0' y='0' width='24' height='24'/><path d='M14.0069431,7.00607258 C13.4546584,7.00607258 13.0069431,6.55855153 13.0069431,6.00650634 C13.0069431,5.45446114 13.4546584,5.00694009 14.0069431,5.00694009 L15.0069431,5.00694009 C17.2160821,5.00694009 19.0069431,6.7970243 19.0069431,9.00520507 L19.0069431,15.001735 C19.0069431,17.2099158 17.2160821,19 15.0069431,19 L3.00694311,19 C0.797804106,19 -0.993056895,17.2099158 -0.993056895,15.001735 L-0.993056895,8.99826498 C-0.993056895,6.7900842 0.797804106,5 3.00694311,5 L4.00694793,5 C4.55923268,5 5.00694793,5.44752105 5.00694793,5.99956624 C5.00694793,6.55161144 4.55923268,6.99913249 4.00694793,6.99913249 L3.00694311,6.99913249 C1.90237361,6.99913249 1.00694311,7.89417459 1.00694311,8.99826498 L1.00694311,15.001735 C1.00694311,16.1058254 1.90237361,17.0008675 3.00694311,17.0008675 L15.0069431,17.0008675 C16.1115126,17.0008675 17.0069431,16.1058254 17.0069431,15.001735 L17.0069431,9.00520507 C17.0069431,7.90111468 16.1115126,7.00607258 15.0069431,7.00607258 L14.0069431,7.00607258 Z' fill='#000000' fill-rule='nonzero' opacity='0.5' transform='translate(9.006943, 12.000000) scale(-1, 1) rotate(-90.000000) translate(-9.006943, -12.000000) '/><rect fill='#000000' opacity='0.5' transform='translate(14.000000, 12.000000) rotate(-270.000000) translate(-14.000000, -12.000000) ' x='13' y='6' width='2' height='12' rx='1'/><path d='M21.7928932,9.79289322 C22.1834175,9.40236893 22.8165825,9.40236893 23.2071068,9.79289322 C23.5976311,10.1834175 23.5976311,10.8165825 23.2071068,11.2071068 L20.2071068,14.2071068 C19.8165825,14.5976311 19.1834175,14.5976311 18.7928932,14.2071068 L15.7928932,11.2071068 C15.4023689,10.8165825 15.4023689,10.1834175 15.7928932,9.79289322 C16.1834175,9.40236893 16.8165825,9.40236893 17.2071068,9.79289322 L19.5,12.0857864 L21.7928932,9.79289322 Z' fill='#000000' fill-rule='nonzero' transform='translate(19.500000, 12.000000) rotate(-90.000000) translate(-19.500000, -12.000000) '/></g></svg></span>",
                    IconColorDefault = "svg-icon-warning"
                }
            },
            {
                EnuCommon.CoTipoBoton.Refresca,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-outline-primary btn-lg me-2", CssBtnStandart = "btn btn-outline-primary me-2",
                    CssBtnSmall = "btn btn-sm btn-outline-primary me-2",
                    CssBtnIcon = "btn btn-sm btn-icon btn-outline-primary me-2", ValueDefault = "Actualizar",
                    TooltipDefault = "Actualizar información",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><rect x='0' y='0' width='24' height='24'/><path d='M12,8 L8,8 C5.790861,8 4,9.790861 4,12 L4,13 C4,14.6568542 5.34314575,16 7,16 L7,18 C4.23857625,18 2,15.7614237 2,13 L2,12 C2,8.6862915 4.6862915,6 8,6 L12,6 L12,4.72799742 C12,4.62015048 12.0348702,4.51519416 12.0994077,4.42878885 C12.264656,4.2075478 12.5779675,4.16215674 12.7992086,4.32740507 L15.656242,6.46136716 C15.6951359,6.49041758 15.7295917,6.52497737 15.7585249,6.56395854 C15.9231063,6.78569617 15.876772,7.09886961 15.6550344,7.263451 L12.798001,9.3840407 C12.7118152,9.44801079 12.607332,9.48254921 12.5,9.48254921 C12.2238576,9.48254921 12,9.25869158 12,8.98254921 L12,8 Z' fill='#000000'/><path d='M12.0583175,16 L16,16 C18.209139,16 20,14.209139 20,12 L20,11 C20,9.34314575 18.6568542,8 17,8 L17,6 C19.7614237,6 22,8.23857625 22,11 L22,12 C22,15.3137085 19.3137085,18 16,18 L12.0583175,18 L12.0583175,18.9825492 C12.0583175,19.2586916 11.8344599,19.4825492 11.5583175,19.4825492 C11.4509855,19.4825492 11.3465023,19.4480108 11.2603165,19.3840407 L8.40328311,17.263451 C8.18154548,17.0988696 8.13521119,16.7856962 8.29979258,16.5639585 C8.32872576,16.5249774 8.36318164,16.4904176 8.40207551,16.4613672 L11.2591089,14.3274051 C11.48035,14.1621567 11.7936615,14.2075478 11.9589099,14.4287888 C12.0234473,14.5151942 12.0583175,14.6201505 12.0583175,14.7279974 L12.0583175,16 Z' fill='#000000' opacity='0.3'/></g></svg></span>",
                    IconColorDefault = "svg-icon-primary"
                }
            },
            {
                EnuCommon.CoTipoBoton.Ejecuta,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-outline-secondary btn-lg me-2",
                    CssBtnStandart = "btn btn-outline-secondary me-2",
                    CssBtnSmall = "btn btn-sm btn-outline-secondary me-2",
                    CssBtnIcon = "btn btn-sm btn-icon btn-outline-secondary me-2", ValueDefault = "Ejecutar",
                    TooltipDefault = "Ejecutar",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><rect x='0' y='0' width='24' height='24'/><path d='M9.82866499,18.2771971 L16.5693679,12.3976203 C16.7774696,12.2161036 16.7990211,11.9002555 16.6175044,11.6921539 C16.6029128,11.6754252 16.5872233,11.6596867 16.5705402,11.6450431 L9.82983723,5.72838979 C9.62230202,5.54622572 9.30638833,5.56679309 9.12422426,5.7743283 C9.04415337,5.86555116 9,5.98278612 9,6.10416552 L9,17.9003957 C9,18.1765381 9.22385763,18.4003957 9.5,18.4003957 C9.62084305,18.4003957 9.73759731,18.3566309 9.82866499,18.2771971 Z' fill='#000000'/></g></svg></span>",
                    IconColorDefault = "svg-icon-secondary"
                }
            },


            {
                EnuCommon.CoTipoBoton.Edita,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-outline-primary btn-lg me-2",
                    CssBtnStandart = "btn btn-outline-primary me-2",
                    CssBtnSmall = "btn btn-sm btn-outline-primary me-2",
                    CssBtnIcon = "btn btn-sm btn-icon btn-primary me-2",
                    CssOnlyIcon = "btn btn-sm btn-active-light-primary me-2",
                    ValueDefault = "Editar",
                    TooltipDefault = "Editar registro",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none'><rect opacity='0.25' x='3' y='21' width='18' height='2' rx='1' fill='#191213'/><path fill-rule='evenodd' clip-rule='evenodd' d='M4.08576 11.5L3.58579 12C3.21071 12.375 3 12.8838 3 13.4142V17C3 18.1045 3.89543 19 5 19H8.58579C9.11622 19 9.62493 18.7893 10 18.4142L10.5 17.9142L4.08576 11.5Z' fill='#121319'/><path fill-rule='evenodd' clip-rule='evenodd' d='M5.5 10.0858L11.5858 4L18 10.4142L11.9142 16.5L5.5 10.0858Z' fill='#121319'/><path opacity='0.25' fill-rule='evenodd' clip-rule='evenodd' d='M18.1214 1.70705C16.9498 0.535476 15.0503 0.535476 13.8787 1.70705L13 2.58576L19.4142 8.99997L20.2929 8.12126C21.4645 6.94969 21.4645 5.0502 20.2929 3.87862L18.1214 1.70705Z' fill='#191213'/></svg></span>",
                    IconColorDefault = "svg-icon-primary"
                }
            },

            {
                EnuCommon.CoTipoBoton.Adjunto,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-outline-primary btn-lg me-2", CssBtnStandart = "btn btn-outline-primary me-2",
                    CssBtnSmall = "btn btn-sm btn-outline-brand me-2",
                    CssBtnIcon = "btn btn-sm btn-icon btn-outline-brand me-2", ValueDefault = "Adjuntar",
                    TooltipDefault = "Adjuntar archivo",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><rect x='0' y='0' width='24' height='24'/><path d='M14,16 L12,16 L12,12.5 C12,11.6715729 11.3284271,11 10.5,11 C9.67157288,11 9,11.6715729 9,12.5 L9,17.5 C9,19.4329966 10.5670034,21 12.5,21 C14.4329966,21 16,19.4329966 16,17.5 L16,7.5 C16,5.56700338 14.4329966,4 12.5,4 L12,4 C10.3431458,4 9,5.34314575 9,7 L7,7 C7,4.23857625 9.23857625,2 12,2 L12.5,2 C15.5375661,2 18,4.46243388 18,7.5 L18,17.5 C18,20.5375661 15.5375661,23 12.5,23 C9.46243388,23 7,20.5375661 7,17.5 L7,12.5 C7,10.5670034 8.56700338,9 10.5,9 C12.4329966,9 14,10.5670034 14,12.5 L14,16 Z' fill='#000000' fill-rule='nonzero' transform='translate(12.500000, 12.500000) rotate(-315.000000) translate(-12.500000, -12.500000) '/></g></svg></span>",
                    IconColorDefault = "svg-icon-white"
                }
            },
            {
                EnuCommon.CoTipoBoton.Traspaso,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-outline-primary btn-lg me-2", CssBtnStandart = "btn btn-outline-primary me-2",
                    CssBtnSmall = "btn btn-sm btn-brand me-2", CssBtnIcon = "btn btn-sm btn-icon btn-brand me-2",
                    ValueDefault = "Traspasar", TooltipDefault = "Traspasar",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><polygon points='0 0 24 0 24 24 0 24'/><rect fill='#000000' opacity='0.5' transform='translate(13.000000, 6.000000) rotate(-450.000000) translate(-13.000000, -6.000000) ' x='12' y='8.8817842e-16' width='2' height='12' rx='1'/><path d='M9.79289322,3.79289322 C10.1834175,3.40236893 10.8165825,3.40236893 11.2071068,3.79289322 C11.5976311,4.18341751 11.5976311,4.81658249 11.2071068,5.20710678 L8.20710678,8.20710678 C7.81658249,8.59763107 7.18341751,8.59763107 6.79289322,8.20710678 L3.79289322,5.20710678 C3.40236893,4.81658249 3.40236893,4.18341751 3.79289322,3.79289322 C4.18341751,3.40236893 4.81658249,3.40236893 5.20710678,3.79289322 L7.5,6.08578644 L9.79289322,3.79289322 Z' fill='#000000' fill-rule='nonzero' transform='translate(7.500000, 6.000000) rotate(-270.000000) translate(-7.500000, -6.000000) '/><rect fill='#000000' opacity='0.5' transform='translate(11.000000, 18.000000) scale(1, -1) rotate(90.000000) translate(-11.000000, -18.000000) ' x='10' y='12' width='2' height='12' rx='1'/><path d='M18.7928932,15.7928932 C19.1834175,15.4023689 19.8165825,15.4023689 20.2071068,15.7928932 C20.5976311,16.1834175 20.5976311,16.8165825 20.2071068,17.2071068 L17.2071068,20.2071068 C16.8165825,20.5976311 16.1834175,20.5976311 15.7928932,20.2071068 L12.7928932,17.2071068 C12.4023689,16.8165825 12.4023689,16.1834175 12.7928932,15.7928932 C13.1834175,15.4023689 13.8165825,15.4023689 14.2071068,15.7928932 L16.5,18.0857864 L18.7928932,15.7928932 Z' fill='#000000' fill-rule='nonzero' transform='translate(16.500000, 18.000000) scale(1, -1) rotate(270.000000) translate(-16.500000, -18.000000) '/></g></svg></span>",
                    IconColorDefault = "svg-icon-white"
                }
            },
            {
                EnuCommon.CoTipoBoton.Seleccion,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-outline-success btn-lg me-2", CssBtnStandart = "btn btn-outline-success me-2",
                    CssBtnSmall = "btn btn-sm btn-outline-success me-2",
                    CssBtnIcon = "btn btn-sm btn-icon btn-outline-success me-2", ValueDefault = "Seleccionar",
                    TooltipDefault = "Selecionar registro", IconDefault = "fa fa-hand-pointer", IconColorDefault = null
                }
            },

            {
                EnuCommon.CoTipoBoton.Mas,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-secondary btn-lg me-2", CssBtnStandart = "btn btn-secondary me-2",
                    CssBtnSmall = "btn btn-sm btn-secondary me-2",
                    CssBtnIcon = "btn btn-sm btn-icon btn-secondary me-2", ValueDefault = "Aumentar",
                    TooltipDefault = "Aumentar",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><circle fill='#000000' opacity='0.3' cx='12' cy='12' r='10'/><path d='M11,11 L11,7 C11,6.44771525 11.4477153,6 12,6 C12.5522847,6 13,6.44771525 13,7 L13,11 L17,11 C17.5522847,11 18,11.4477153 18,12 C18,12.5522847 17.5522847,13 17,13 L13,13 L13,17 C13,17.5522847 12.5522847,18 12,18 C11.4477153,18 11,17.5522847 11,17 L11,13 L7,13 C6.44771525,13 6,12.5522847 6,12 C6,11.4477153 6.44771525,11 7,11 L11,11 Z' fill='#000000'/></svg></span>",
                    IconColorDefault = "svg-icon-white"
                }
            },
            {
                EnuCommon.CoTipoBoton.Menos,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-danger btn-lg me-2", CssBtnStandart = "btn btn-danger me-2",
                    CssBtnSmall = "btn btn-sm btn-danger me-2", CssBtnIcon = "btn btn-sm btn-icon btn-danger me-2",
                    ValueDefault = "Disminuir", TooltipDefault = "Disminuir",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><circle fill='#000000' opacity='0.3' cx='12' cy='12' r='10'/><rect fill='#000000' x='6' y='11' width='12' height='2' rx='1'/></svg></span>",
                    IconColorDefault = "svg-icon-white"
                }
            },


            {
                EnuCommon.CoTipoBoton.Check,
                new ButtonSettingModel
                {
                    CssBtnLg = null,
                    CssBtnStandart = null,
                    CssBtnSmall = null,
                    CssBtnIcon = null,
                    ValueDefault = "Activo",
                    ValueCustom = "Inactivo",
                    TooltipDefault = "Activo",
                    TooltipCustom = "Inactivo",
                    IconColorDefault = "svg-icon-success",
                    IconColorCustom = "svg-icon-gray-500", //text-
                    IconDefault =
                        "<span class=\"svg-icon {0} {1}\" {2}><svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\"><rect opacity=\"0.3\" x=\"2\" y=\"2\" width=\"20\" height=\"20\" rx=\"10\" fill=\"currentColor\"/><path d=\"M10.4343 12.4343L8.75 10.75C8.33579 10.3358 7.66421 10.3358 7.25 10.75C6.83579 11.1642 6.83579 11.8358 7.25 12.25L10.2929 15.2929C10.6834 15.6834 11.3166 15.6834 11.7071 15.2929L17.25 9.75C17.6642 9.33579 17.6642 8.66421 17.25 8.25C16.8358 7.83579 16.1642 7.83579 15.75 8.25L11.5657 12.4343C11.2533 12.7467 10.7467 12.7467 10.4343 12.4343Z\" fill=\"currentColor\"/></svg></span>",
                    IconCustom =
                        "<span class=\"svg-icon {0} {1}\" {2}><svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\"><rect opacity=\"0.3\" x=\"2\" y=\"2\" width=\"20\" height=\"20\" rx=\"10\" fill=\"currentColor\"/><rect x=\"6.01041\" y=\"10.9247\" width=\"12\" height=\"2\" rx=\"1\" fill=\"currentColor\"/></svg></span>"
                }
            }, //Solo para indicar q es de tipo check, donde cambia de estado a Activo E Inactivo

            //*Solo Icono*//
            //{ EnuCommon.CoTipoBoton.Activo, new() { CssBtnLg = "btn btn-light-primary btn-lg", CssBtnStandart = "btn btn-outline-success me-2", CssBtnSmall = "btn btn-sm btn-outline-success me-2", CssBtnIcon = "btn btn-sm btn-icon btn-outline-success me-2", ValueDefault = "Activo", TooltipDefault = "Activo", IconDefault = "<span class='svg-icon {0} {1}' {2}><svg xmlns='http://www.w3.org/2000/svg' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><circle fill='#000000' opacity='0.3' cx='12' cy='12' r='10'/><path d='M16.7689447,7.81768175 C17.1457787,7.41393107 17.7785676,7.39211077 18.1823183,7.76894473 C18.5860689,8.1457787 18.6078892,8.77856757 18.2310553,9.18231825 L11.2310553,16.6823183 C10.8654446,17.0740439 10.2560456,17.107974 9.84920863,16.7592566 L6.34920863,13.7592566 C5.92988278,13.3998345 5.88132125,12.7685345 6.2407434,12.3492086 C6.60016555,11.9298828 7.23146553,11.8813212 7.65079137,12.2407434 L10.4229928,14.616916 L16.7689447,7.81768175 Z' fill='#000000' fill-rule='nonzero'/></svg></span>", IconColorDefault = "svg-icon-success" } },
            //{ EnuCommon.CoTipoBoton.Inactivo, new() { CssBtnLg = "btn btn-light-primary btn-lg", CssBtnStandart = "btn btn-outline-danger me-2", CssBtnSmall = "btn btn-sm btn-outline-danger me-2", CssBtnIcon = "btn btn-sm btn-icon btn-sm btn-outline-danger me-2", ValueDefault = "Inactivo", TooltipDefault = "Inactivo", IconDefault = "<span class='svg-icon {0} {1}' {2}><svg xmlns='http://www.w3.org/2000/svg' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><circle fill='#000000' opacity='0.3' cx='12' cy='12' r='10'/><rect fill='#000000' x='6' y='11' width='12' height='2' rx='1'/></svg></span>", IconColorDefault = "svg-icon-info" } },
            //*Fin Solo Icono*//


            {
                EnuCommon.CoTipoBoton.Separator,
                new ButtonSettingModel
                {
                    CssBtnLg = null, CssBtnStandart = null, CssBtnSmall = null, CssBtnIcon = null, ValueDefault = null,
                    IconColorDefault = null
                }
            }, //Solo para indicar q es de tipo check, donde cambia de estado a Activo E Inactivo
            {
                EnuCommon.CoTipoBoton.TitleHeader,
                new ButtonSettingModel
                {
                    CssBtnLg = null, CssBtnStandart = null, CssBtnSmall = null, CssBtnIcon = null, ValueDefault = null,
                    IconColorDefault = null
                }
            },


            //{ EnuCommon.CoTipoBoton.LinkBlank, new() { CssBtnLg = null, CssBtnStandart = null, CssBtnSmall = null, CssBtnIcon = null, ValueDefault = "Link", TooltipDefault = "Link", IconDefault = "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><path d='M8,13.1668961 L20.4470385,11.9999863 L8,10.8330764 L8,5.77181995 C8,5.70108058 8.01501031,5.63114635 8.04403925,5.56663761 C8.15735832,5.31481744 8.45336217,5.20254012 8.70518234,5.31585919 L22.545552,11.5440255 C22.6569791,11.5941677 22.7461882,11.6833768 22.7963304,11.794804 C22.9096495,12.0466241 22.7973722,12.342628 22.545552,12.455947 L8.70518234,18.6841134 C8.64067359,18.7131423 8.57073936,18.7281526 8.5,18.7281526 C8.22385763,18.7281526 8,18.504295 8,18.2281526 L8,13.1668961 Z' fill='#000000'/><path d='M4,16 L5,16 C5.55228475,16 6,16.4477153 6,17 C6,17.5522847 5.55228475,18 5,18 L4,18 C3.44771525,18 3,17.5522847 3,17 C3,16.4477153 3.44771525,16 4,16 Z M1,11 L5,11 C5.55228475,11 6,11.4477153 6,12 C6,12.5522847 5.55228475,13 5,13 L1,13 C0.44771525,13 6.76353751e-17,12.5522847 0,12 C-6.76353751e-17,11.4477153 0.44771525,11 1,11 Z M4,6 L5,6 C5.55228475,6 6,6.44771525 6,7 C6,7.55228475 5.55228475,8 5,8 L4,8 C3.44771525,8 3,7.55228475 3,7 C3,6.44771525 3.44771525,6 4,6 Z' fill='#000000' opacity='0.3'/></svg></span>", IconColorDefault = "svg-icon-gray-600" } },
            {
                EnuCommon.CoTipoBoton.Link,
                new ButtonSettingModel
                {
                    CssBtnLg = null, CssBtnStandart = null, CssBtnSmall = null, CssBtnIcon = null,
                    ValueDefault = "Link", TooltipDefault = "Link",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><path d='M8,13.1668961 L20.4470385,11.9999863 L8,10.8330764 L8,5.77181995 C8,5.70108058 8.01501031,5.63114635 8.04403925,5.56663761 C8.15735832,5.31481744 8.45336217,5.20254012 8.70518234,5.31585919 L22.545552,11.5440255 C22.6569791,11.5941677 22.7461882,11.6833768 22.7963304,11.794804 C22.9096495,12.0466241 22.7973722,12.342628 22.545552,12.455947 L8.70518234,18.6841134 C8.64067359,18.7131423 8.57073936,18.7281526 8.5,18.7281526 C8.22385763,18.7281526 8,18.504295 8,18.2281526 L8,13.1668961 Z' fill='#000000'/><path d='M4,16 L5,16 C5.55228475,16 6,16.4477153 6,17 C6,17.5522847 5.55228475,18 5,18 L4,18 C3.44771525,18 3,17.5522847 3,17 C3,16.4477153 3.44771525,16 4,16 Z M1,11 L5,11 C5.55228475,11 6,11.4477153 6,12 C6,12.5522847 5.55228475,13 5,13 L1,13 C0.44771525,13 6.76353751e-17,12.5522847 0,12 C-6.76353751e-17,11.4477153 0.44771525,11 1,11 Z M4,6 L5,6 C5.55228475,6 6,6.44771525 6,7 C6,7.55228475 5.55228475,8 5,8 L4,8 C3.44771525,8 3,7.55228475 3,7 C3,6.44771525 3.44771525,6 4,6 Z' fill='#000000' opacity='0.3'/></svg></span>",
                    IconColorDefault = "svg-icon-gray-600"
                }
            },
            {
                EnuCommon.CoTipoBoton.Question,
                new ButtonSettingModel
                {
                    CssBtnLg = null, CssBtnStandart = null, CssBtnSmall = null, CssBtnIcon = null, ValueDefault = null,
                    TooltipDefault = null, IconDefault = "<i class='la la-question'></i>",
                    IconColorDefault = "svg-icon-white"
                }
            },
            //{ EnuCommon.CoTipoBoton.Link, new List<string>() { "btn btn-outline-info", null,"btn btn-outline-info btn-sm btn-icon",  "Reporte", "Reporte" }},
            //class="fas fa-toggle-@(ItemConsumoPredio.FlAcordadoInquilino == 1 ? "on":"off") @(ItemConsumoPredio.FlAcordadoInquilino == 1 ? "text-primary":"")"
            {
                EnuCommon.CoTipoBoton.ToggleOff,
                new ButtonSettingModel
                {
                    CssBtnLg = null, CssBtnStandart = null, CssBtnSmall = null,
                    CssBtnIcon =
                        "btn btn-icon-secondary font-weight-bold btn-hover-bg-light btn-xs mz-btn-xxs btn-icon me-2",
                    ValueDefault = "Cambiar activo", TooltipDefault = "Activo",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><rect x='0' y='0' width='24' height='24'/><rect fill='#000000' opacity='0.3' x='2' y='6' width='21' height='12' rx='6'/><circle fill='#000000' cx='17' cy='12' r='4'/></g></svg></span>",
                    IconColorDefault = "svg-icon-white"
                }
            },
            {
                EnuCommon.CoTipoBoton.ToggleOn,
                new ButtonSettingModel
                {
                    CssBtnLg = null, CssBtnStandart = null, CssBtnSmall = null,
                    CssBtnIcon =
                        "btn btn-icon-primary font-weight-bold btn-hover-bg-light btn-xs mz-btn-xxs btn-icon me-2",
                    ValueDefault = "Cambiar inactivo", TooltipDefault = "Inactivo",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><rect x='0' y='0' width='24' height='24'/><rect fill='#000000' opacity='0.3' x='2' y='6' width='21' height='12' rx='6'/><circle fill='#000000' cx='17' cy='12' r='4'/></g></svg></span>",
                    IconColorDefault = "svg-icon-white"
                }
            },

            {
                EnuCommon.CoTipoBoton.Filter,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-flex btn-light btn-active-primary btn-lg fw-bolder me-2",
                    CssBtnStandart = "btn btn-flex btn-light btn-active-primary fw-bolder me-2",
                    CssBtnSmall = "btn btn-sm btn-flex btn-light btn-active-primary fw-bolder me-2",
                    CssBtnIcon = "btn btn-sm btn-icon btn-flex btn-light btn-active-primary fw-bolder me-2",
                    ValueDefault = "Filtro", TooltipDefault = "Filtrar registros",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><rect x='0' y='0' width='24' height='24'/><path d='M5,4 L19,4 C19.2761424,4 19.5,4.22385763 19.5,4.5 C19.5,4.60818511 19.4649111,4.71345191 19.4,4.8 L14,12 L14,20.190983 C14,20.4671254 13.7761424,20.690983 13.5,20.690983 C13.4223775,20.690983 13.3458209,20.6729105 13.2763932,20.6381966 L10,19 L10,12 L4.6,4.8 C4.43431458,4.5790861 4.4790861,4.26568542 4.7,4.1 C4.78654809,4.03508894 4.89181489,4 5,4 Z' fill='#000000'/></g></svg></span>",
                    IconColorDefault = "svg-icon-white"
                }
            },
            {
                EnuCommon.CoTipoBoton.Reset,
                new ButtonSettingModel
                {
                    CssBtnLg = "btn btn-white btn-lg me-2", CssBtnStandart = "btn btn-white me-2",
                    CssBtnSmall = "btn btn-sm btn-white me-2", CssBtnIcon = "btn btn-sm btn-icon btn-white me-2",
                    ValueDefault = "Restaurar", TooltipDefault = "Restaurar registros",
                    IconDefault =
                        "<span class='svg-icon {0} {1} ' {2}><svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><rect x='0' y='0' width='24' height='24'/><path d='M8.43296491,7.17429118 L9.40782327,7.85689436 C9.49616631,7.91875282 9.56214077,8.00751728 9.5959027,8.10994332 C9.68235021,8.37220548 9.53982427,8.65489052 9.27756211,8.74133803 L5.89079566,9.85769242 C5.84469033,9.87288977 5.79661753,9.8812917 5.74809064,9.88263369 C5.4720538,9.8902674 5.24209339,9.67268366 5.23445968,9.39664682 L5.13610134,5.83998177 C5.13313425,5.73269078 5.16477113,5.62729274 5.22633424,5.53937151 C5.384723,5.31316892 5.69649589,5.25819495 5.92269848,5.4165837 L6.72910242,5.98123382 C8.16546398,4.72182424 10.0239806,4 12,4 C16.418278,4 20,7.581722 20,12 C20,16.418278 16.418278,20 12,20 C7.581722,20 4,16.418278 4,12 L6,12 C6,15.3137085 8.6862915,18 12,18 C15.3137085,18 18,15.3137085 18,12 C18,8.6862915 15.3137085,6 12,6 C10.6885336,6 9.44767246,6.42282109 8.43296491,7.17429118 Z' fill='#000000' fill-rule='nonzero'/></g></svg></span>",
                    IconColorDefault = "svg-icon-white"
                }
            }


            ////btn btn-sm btn-white btn-active-light-primary me-2
        };


    private string _txTooltip;
    private string _txTooltipCustom;
    // Leyenda 
    // {0} = TxUrl
    // {1} {2} = TxTarget
    // {2} = TxDataCodigo
    // {3} = TxIconoColor
    // {4} = TxIcono
    // {5} = TxValue
    // {6} = TxTooltip
    // {7} = TxCommand

    private string _txUrl;

    //public Icon Icon
    //{
    //    get
    //    {
    //        return new Icon() { CoTipoBoton = CoTipoBoton };
    //    }
    //}

    private string _txValue;

    private readonly ButtonSettingModel ButtonSetting;

    public ButtonModel(int coAppearance)
    {
        CoAppearance = coAppearance;
        ButtonSetting = AppearanceButtonList[coAppearance];
        //ButtonSetting.CoAppearance = coAppearance;
    }

    // -1 = CssLg {1} {2}
    // 0 = CssStandart {1} {2}
    // 1 = CssSmall
    // 2 = CssIcon
    // 3 = Value Button
    // 4 = Tooltip Button
    // 5 = Icono
    // 6 = Color icono

    public int CoAppearance { get; set; }

    public string TxUrl
    {
        get
        {
            if (_txUrl.EsNulo()) return "#";
            return _txUrl;
        }
        set => _txUrl = value;
    }

    public string TxNameSpace { get; set; }
    public string TxTarget { get; set; }
    public string TxCommand { get; set; }
    public string TxDataCodigo { get; set; }
    public int? CoLinkTarget { get; set; } = EnuCommon.LinkTarget.Blank;


    public object HtmlAttributes { get; set; }
    public object CustomAtributes { get; set; }
    public int CoButtonSize { get; set; } = EnuCommon.ButtonSize.BtnStandart;

    private string TxIconSize
    {
        get
        {
            if (CoButtonSize == EnuCommon.ButtonSize.BtnLg) return "svg-icon-2hx";
            if (CoButtonSize == EnuCommon.ButtonSize.BtnStandart) return "svg-icon-2qx";
            if (CoButtonSize == EnuCommon.ButtonSize.BtnSmall) return "svg-icon-1";

            if (CoButtonSize == EnuCommon.ButtonSize.BtnIcon) return "svg-icon-1";
            if (CoButtonSize == EnuCommon.ButtonSize.OnlyIcon) return "svg-icon-1";
            return "";
        }
    }

    public int CoTypeButton { get; set; } = EnuCommon.TypeButton.Button;

    public bool FlTieneIcono { get; set; } = true;

    public string TxCss
    {
        get
        {
            if (CoButtonSize == EnuCommon.ButtonSize.BtnLg)
                return ButtonSetting.CssBtnLg;
            if (CoButtonSize == EnuCommon.ButtonSize.BtnStandart) return ButtonSetting.CssBtnStandart;
            if (CoButtonSize == EnuCommon.ButtonSize.BtnSmall) return ButtonSetting.CssBtnSmall;
            if (CoButtonSize == EnuCommon.ButtonSize.BtnIcon) return ButtonSetting.CssBtnIcon;
            if (CoButtonSize == EnuCommon.ButtonSize.OnlyIcon) return ButtonSetting.CssOnlyIcon;
            return null;
        }
    }

    public string TxValue
    {
        get
        {
            if (_txValue.EsNulo()) return ButtonSetting.ValueDefault;
            return _txValue;
        }
        set => _txValue = value;
    }

    public string TxValueCustom => ButtonSetting.ValueCustom;

    public string TxTooltip
    {
        get
        {
            if (_txTooltip.EsNulo()) return ButtonSetting.TooltipDefault;
            return _txTooltip;
        }
        set => _txTooltip = value;
    }


    //public string TxTooltipCustom => ButtonSetting.TooltipCustom;
    public string TxTooltipCustom
    {
        get
        {
            if (_txTooltipCustom.EsNulo()) return ButtonSetting.TooltipCustom;
            return _txTooltipCustom;
        }
        set => _txTooltipCustom = value;
    }

    private string TxIconColorDefault => ButtonSetting.IconColorDefault;

    private string TxIconColorCustom => ButtonSetting.IconColorCustom;

    public string TxIconoDefault(string extraCss = null)
    {
        return string.Format(ButtonSetting.IconDefault, TxIconColorDefault,
            TxIconSize + (extraCss != null ? " " + extraCss : ""),
            CoButtonSize == EnuCommon.ButtonSize.OnlyIcon ? "title='" + TxTooltip + "'" : "");
    }

    public string TxIconoCustom(string extraCss = null)
    {
        return string.Format(ButtonSetting.IconCustom, TxIconColorCustom,
            TxIconSize + (extraCss != null ? " " + extraCss : ""),
            CoButtonSize == EnuCommon.ButtonSize.OnlyIcon ? "title='" + TxTooltipCustom + "'" : "");
    }
}