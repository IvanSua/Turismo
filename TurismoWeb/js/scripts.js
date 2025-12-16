// =============================================
// Scripts para Modulo Web Ordenes de Ingreso Turismo
// Centro Recreativo
// =============================================

// Namespace principal
var TurismoApp = TurismoApp || {};

// Configuracion
TurismoApp.Config = {
    maxInvitados: 3
};

// Utilidades
TurismoApp.Utils = {
    // Formatear numero como moneda
    formatCurrency: function (value) {
        return '$ ' + parseFloat(value).toLocaleString('es-AR', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    },

    // Formatear fecha
    formatDate: function (date) {
        if (!date) return '';
        var d = new Date(date);
        return d.toLocaleDateString('es-AR');
    },

    // Mostrar mensaje
    showMessage: function (message, type) {
        var alertClass = 'alert-' + (type || 'info');
        var alertHtml = '<div class="alert ' + alertClass + '">' + message + '</div>';

        var container = document.getElementById('messageContainer');
        if (container) {
            container.innerHTML = alertHtml;
            setTimeout(function () {
                container.innerHTML = '';
            }, 5000);
        }
    },

    // Validar DNI (solo numeros)
    validateDNI: function (dni) {
        return /^\d{7,8}$/.test(dni);
    },

    // Validar que un campo no este vacio
    validateRequired: function (value) {
        return value && value.trim().length > 0;
    }
};

// Modulo de Transacciones
TurismoApp.Transacciones = {
    personas: [],
    afiliadoActual: null,

    init: function () {
        this.bindEvents();
    },

    bindEvents: function () {
        // Evento para cambio de medio de pago
        var medioPagoRadios = document.querySelectorAll('input[name="medioPago"]');
        medioPagoRadios.forEach(function (radio) {
            radio.addEventListener('change', TurismoApp.Transacciones.onMedioPagoChange);
        });

        // Evento para validar numero de cupon
        var nroCuponInput = document.getElementById('txtNroCupon');
        if (nroCuponInput) {
            nroCuponInput.addEventListener('input', function (e) {
                // Solo permitir numeros
                this.value = this.value.replace(/[^0-9]/g, '');
            });
        }
    },

    onMedioPagoChange: function () {
        var selectedValue = document.querySelector('input[name="medioPago"]:checked');
        var tarjetaSection = document.getElementById('tarjetaSection');
        var cuponSection = document.getElementById('cuponSection');

        if (selectedValue) {
            var isDebito = selectedValue.value !== '1'; // 1 = Efectivo

            if (tarjetaSection) {
                tarjetaSection.style.display = isDebito ? 'block' : 'none';
            }

            if (cuponSection) {
                cuponSection.style.display = isDebito ? 'block' : 'none';

                // Marcar/desmarcar campo como requerido
                var nroCuponInput = document.getElementById('txtNroCupon');
                if (nroCuponInput) {
                    nroCuponInput.required = isDebito;
                }
            }
        }
    },

    validarFormulario: function () {
        var isValid = true;
        var errors = [];

        // Validar que haya al menos una persona
        var personasGrid = document.getElementById('gvPersonas');
        if (!personasGrid || personasGrid.rows.length <= 1) {
            errors.push('Debe agregar al menos una persona a la transaccion.');
            isValid = false;
        }

        // Validar motivo seleccionado
        var motivoChecked = document.querySelector('input[name="motivo"]:checked');
        if (!motivoChecked) {
            errors.push('Debe seleccionar un motivo de pago.');
            isValid = false;
        }

        // Validar medio de pago seleccionado
        var medioChecked = document.querySelector('input[name="medioPago"]:checked');
        if (!medioChecked) {
            errors.push('Debe seleccionar un medio de pago.');
            isValid = false;
        }

        // Si es debito, validar numero de cupon
        if (medioChecked && medioChecked.value !== '1') {
            var nroCupon = document.getElementById('txtNroCupon');
            if (!nroCupon || !nroCupon.value.trim()) {
                errors.push('El numero de cupon es obligatorio para pagos con debito.');
                isValid = false;
            }
        }

        if (!isValid) {
            TurismoApp.Utils.showMessage(errors.join('<br>'), 'danger');
        }

        return isValid;
    },

    calcularTotal: function () {
        var total = 0;
        var montoElements = document.querySelectorAll('.monto-persona');

        montoElements.forEach(function (el) {
            var monto = parseFloat(el.dataset.monto || 0);
            total += monto;
        });

        var totalElement = document.getElementById('totalGeneral');
        if (totalElement) {
            totalElement.textContent = TurismoApp.Utils.formatCurrency(total);
        }

        return total;
    },

    contarInvitados: function () {
        var count = 0;
        var tipoElements = document.querySelectorAll('.tipo-persona');

        tipoElements.forEach(function (el) {
            if (el.dataset.tipo === '2') { // Invitado
                count++;
            }
        });

        return count;
    }
};

// Modulo de Reportes
TurismoApp.Reportes = {
    init: function () {
        this.bindEvents();
        this.setDefaultDates();
    },

    bindEvents: function () {
        // Validar fechas
        var fechaDesde = document.getElementById('txtFechaDesde');
        var fechaHasta = document.getElementById('txtFechaHasta');

        if (fechaDesde && fechaHasta) {
            fechaHasta.addEventListener('change', function () {
                if (new Date(fechaDesde.value) > new Date(fechaHasta.value)) {
                    TurismoApp.Utils.showMessage('La fecha desde no puede ser mayor a la fecha hasta.', 'warning');
                    fechaHasta.value = fechaDesde.value;
                }
            });
        }
    },

    setDefaultDates: function () {
        var today = new Date().toISOString().split('T')[0];
        var fechaDesde = document.getElementById('txtFechaDesde');
        var fechaHasta = document.getElementById('txtFechaHasta');

        if (fechaDesde && !fechaDesde.value) {
            fechaDesde.value = today;
        }

        if (fechaHasta && !fechaHasta.value) {
            fechaHasta.value = today;
        }
    },

    imprimir: function () {
        window.print();
    }
};

// Modulo ABM
TurismoApp.ABM = {
    init: function () {
        this.bindEvents();
    },

    bindEvents: function () {
        // Confirmacion de eliminacion
        var deleteButtons = document.querySelectorAll('.btn-delete');
        deleteButtons.forEach(function (btn) {
            btn.addEventListener('click', function (e) {
                if (!confirm('¿Esta seguro que desea eliminar este registro?')) {
                    e.preventDefault();
                    return false;
                }
            });
        });
    },

    validarFormulario: function (formId) {
        var form = document.getElementById(formId);
        if (!form) return true;

        var requiredFields = form.querySelectorAll('[required]');
        var isValid = true;

        requiredFields.forEach(function (field) {
            if (!field.value.trim()) {
                field.classList.add('error');
                isValid = false;
            } else {
                field.classList.remove('error');
            }
        });

        if (!isValid) {
            TurismoApp.Utils.showMessage('Por favor complete todos los campos obligatorios.', 'warning');
        }

        return isValid;
    }
};

// Inicializacion cuando el DOM este listo
document.addEventListener('DOMContentLoaded', function () {
    // Detectar pagina actual e inicializar modulo correspondiente
    var currentPage = window.location.pathname.toLowerCase();

    if (currentPage.indexOf('transacciones') > -1) {
        TurismoApp.Transacciones.init();
    } else if (currentPage.indexOf('reportes') > -1) {
        TurismoApp.Reportes.init();
    } else if (currentPage.indexOf('abm') > -1) {
        TurismoApp.ABM.init();
    }
});

// Funciones globales para uso desde ASP.NET
function confirmarEliminacion() {
    return confirm('¿Esta seguro que desea eliminar este registro?');
}

function validarFormularioTransaccion() {
    return TurismoApp.Transacciones.validarFormulario();
}

function mostrarSeccionTarjeta(mostrar) {
    var tarjetaSection = document.getElementById('pnlTarjetas');
    var cuponSection = document.getElementById('pnlCupon');

    if (tarjetaSection) {
        tarjetaSection.style.display = mostrar ? 'block' : 'none';
    }

    if (cuponSection) {
        cuponSection.style.display = mostrar ? 'block' : 'none';
    }
}
