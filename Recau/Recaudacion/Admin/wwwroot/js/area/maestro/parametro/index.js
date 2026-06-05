"use strict";
(function (xyz, undefined) {
    const ctn = new prefijElementStandart("Parametro");
    let winParametro;

    let filter = param => {
        let data = extend(param, toJson(ctn.filterHeader));
        getV('Maestro/Parametro/Title', { d: data }).then(d => {
            if (nvl(d, null) !== null) {
                _(ctn.title).html(d);
                xyz.getAll();
                _(ctn.container).fadeIn();
            } else {
                _(ctn.container).fadeOut();
            }
        });
    };

    let getAll2 = (data, e) => {
        let code = e.keyCode || e.which;
        if (code === 13) {
            e.preventDefault();
            getAll();
        }
    };

    xyz.init = rol => {
        ctn.setPrefijRol = rol;
        _(ctn.container).hide();
        if (ctn.getPrefijRol === "Admin") {
            initAdmin();
        } else if (ctn.getPrefijRol === "User"){
            initUser();
        }

        _(ctn.filterHeaderFilter).on("click", filter);
        _(ctn.filterHeaderReset).on("click", () => { _(ctn.all).html(" "); _(ctn.container).fadeOut(); });
    };

    let initAdmin = () => {
        _(ctn.containerY("NoParametro")).on("keypress", getAll2);
        _(ctn.filterHeaderY("CoEmpresa")).on("change", getAllModulo);
    };

    let initUser = () => {
        _(ctn.containerY("NoParametro")).on("keypress", getAll2);
       // xyz.getAll();
    };


    xyz.getAll = param => {
        let data = extend(toJson(ctn.breadCrumb), param);
        data.NoParametro = _(ctn.containerY("NoParametro"))[0].value;
        getV('Maestro/Parametro/GetAll' + ctn.getPrefijRol, { d: data }).then(d => {
            MzCmd("parametro", {
                ctn: ctn, all: ("getAll" + ctn.getPrefijRol), view: d,
                list: [["edit", "getById"]]
            });
        });
    }

    xyz.getById = param => {
        let data = extend(toJson(ctn.breadCrumb), param);
        getV('Maestro/Parametro/GetById', { d: data }).then(d => {
            winParametro = new MzWin(d, {
                id: 'ParametroGetById',
                title: 'Editar parametro',
                saveButton: {
                    function: ctn.nameSpace + 'insertAndUpdate'
                },
                activePlugin: {
                    formList: ["FrmParametroGetById"],
                    validateForm: true
                }
            });
        });
    };

    xyz.insertAndUpdate = () => {
        if (winParametro.getValidateForm().valid()) {
            let data = toJson("#FrmParametroGetById");
            postV('ParametroApi/InsertAndUpdate', { d: data, ws: mz.Maestro.api, ctn: ctn }).then(item => {
                msgExito();
                xyz.getById(item);
                xyz.getAll(item);
            });
        }
    };

    let getAllModulo = () => {
        let coModulo = _(ctn.filterHeaderY("CoModulo")).html("<option>Módulo..</option>")[0];
        let data = { CoEmpresa: toInt(_(ctn.filterHeaderY("CoEmpresa"))[0].value) };
        getV('EmpresaModuloApi/GetAllActivo', { d: data, ws: mz.Seguridad.api, responseType: mz.ajax.responseType.json }).then(result => {
            result.forEach(item => {
                coModulo.appendChild(new Option(item.NoModulo, item.CoModulo));
            });
        });
    };


}(window.parametro = window.xyz || {}));