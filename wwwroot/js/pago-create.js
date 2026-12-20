(() => {
    /**
     * @typedef {{ Id: number, Nombre: string, Precio: number }} PagoTratamientoItem
     */

    /** @type {(value: unknown) => string} */
    const escapeHtml = (value) =>
        String(value ?? '')
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');

    /** @type {(value: unknown) => number} */
    const parseMoney = (value) => {
        const num = Number.parseFloat(String(value ?? '0'));
        return Number.isFinite(num) && num > 0 ? num : 0;
    };

    /** @type {(amount: number) => string} */
    const formatPen = (amount) => `S/ ${amount.toFixed(2)}`;

    /** @returns {PagoTratamientoItem[]} */
    function cargarTratamientosPago() {
        const dataEl = document.getElementById('pago-tratamientos-data');
        if (!dataEl?.textContent) return [];

        try {
            /** @type {unknown} */
            const parsed = JSON.parse(dataEl.textContent);
            if (!Array.isArray(parsed)) return [];

            return parsed.map((item) => {
                const obj = /** @type {{ Id?: unknown, Nombre?: unknown, Precio?: unknown }} */ (
                    item && typeof item === 'object' ? item : {}
                );
                return {
                    Id: Number(obj.Id) || 0,
                    Nombre: String(obj.Nombre ?? ''),
                    Precio: parseMoney(obj.Precio)
                };
            });
        } catch {
            return [];
        }
    }

    const listaTratamientosPago = cargarTratamientosPago();

    const bodyEl = document.querySelector('#detallesBody');
    const btnAgregar = document.querySelector('#btnAgregarDetalle');
    const montoPagadoInput = document.querySelector('#MontoPagado');
    const totalDisplay = document.querySelector('#TotalDisplay');
    const saldoDisplay = document.querySelector('#SaldoDisplay');
    const estadoDisplay = document.querySelector('#EstadoDisplay');
    const form = document.querySelector('#pagoForm');

    if (!(bodyEl instanceof HTMLTableSectionElement)) return;
    /** @type {HTMLTableSectionElement} */
    const tbody = bodyEl;

    const opcionesTratamientosHtml = listaTratamientosPago
        .map(
            (t) =>
                `<option value="${t.Id}" data-precio="${t.Precio.toFixed(2)}" data-nombre="${escapeHtml(t.Nombre)}">${escapeHtml(t.Nombre)}</option>`
        )
        .join('');

    function reindexarFilas() {
        const filas = tbody.querySelectorAll('tr');
        filas.forEach((tr) => {
            tr.querySelector('[data-field="concepto"]')?.setAttribute('name', 'detalleConcepto');
            tr.querySelector('[data-field="tratamiento"]')?.setAttribute('name', 'detalleTratamientoId');
            tr.querySelector('[data-field="cantidad"]')?.setAttribute('name', 'detalleCantidad');
            tr.querySelector('[data-field="precio"]')?.setAttribute('name', 'detallePrecioUnitario');
        });
    }

    /**
     * @param {HTMLTableRowElement} tr
     * @returns {number}
     */
    function recalcularFila(tr) {
        const cantidadEl = tr.querySelector('[data-field="cantidad"]');
        const precioEl = tr.querySelector('[data-field="precio"]');
        const subtotalEl = tr.querySelector('.subtotal-input');

        const cantidad = Math.max(1, Math.trunc(parseMoney(
            cantidadEl instanceof HTMLInputElement ? cantidadEl.value : '1'
        )));
        if (cantidadEl instanceof HTMLInputElement && cantidadEl.value !== '' && Number(cantidadEl.value) < 1) {
            cantidadEl.value = '1';
        }

        const precio = parseMoney(precioEl instanceof HTMLInputElement ? precioEl.value : '0');
        const subtotal = Math.round(cantidad * precio * 100) / 100;

        if (subtotalEl instanceof HTMLInputElement) {
            subtotalEl.value = subtotal.toFixed(2);
        }

        return subtotal;
    }

    function recalcularTotales() {
        let totalCents = 0;

        tbody.querySelectorAll('tr').forEach((tr) => {
            if (!(tr instanceof HTMLTableRowElement)) return;
            const subtotal = recalcularFila(tr);
            totalCents += Math.round(subtotal * 100);
        });

        const total = totalCents / 100;
        const montoPagado = montoPagadoInput instanceof HTMLInputElement
            ? parseMoney(montoPagadoInput.value)
            : 0;
        const saldo = Math.max(0, total - montoPagado);

        if (totalDisplay instanceof HTMLInputElement) {
            totalDisplay.value = formatPen(total);
        }
        if (saldoDisplay instanceof HTMLInputElement) {
            saldoDisplay.value = formatPen(saldo);
        }
        if (estadoDisplay instanceof HTMLInputElement) {
            if (total <= 0) {
                estadoDisplay.value = 'Sin detalle';
            } else if (montoPagado >= total) {
                estadoDisplay.value = 'Pagado';
            } else if (montoPagado > 0) {
                estadoDisplay.value = 'Parcial';
            } else {
                estadoDisplay.value = 'Pendiente';
            }
        }
    }

    /** @param {HTMLTableRowElement} tr */
    function bindRowEvents(tr) {
        const select = tr.querySelector('[data-field="tratamiento"]');
        const concepto = tr.querySelector('[data-field="concepto"]');
        const precio = tr.querySelector('[data-field="precio"]');
        const btnRemove = tr.querySelector('.btn-remove');

        select?.addEventListener('change', () => {
            if (!(select instanceof HTMLSelectElement)) return;
            const opcion = select.selectedOptions[0];
            if (!opcion || !select.value) {
                recalcularTotales();
                return;
            }

            if (precio instanceof HTMLInputElement) {
                precio.value = opcion.dataset.precio || '0.00';
            }

            if (
                concepto instanceof HTMLInputElement &&
                (!concepto.value.trim() || concepto.dataset.autofilled === '1')
            ) {
                concepto.value = opcion.dataset.nombre || '';
                concepto.dataset.autofilled = '1';
            }

            recalcularTotales();
        });

        concepto?.addEventListener('input', () => {
            if (concepto instanceof HTMLInputElement) {
                concepto.dataset.autofilled = concepto.value.trim() ? '0' : '1';
            }
        });

        tr.addEventListener('input', (/** @type {Event} */ event) => {
            const target = event.target;
            if (
                target instanceof HTMLInputElement &&
                (target.dataset.field === 'cantidad' || target.dataset.field === 'precio')
            ) {
                recalcularTotales();
            }
        });

        btnRemove?.addEventListener('click', () => {
            tr.remove();
            reindexarFilas();
            recalcularTotales();
            if (tbody.children.length === 0) {
                crearFila();
            }
        });
    }

    function crearFila() {
        const tr = document.createElement('tr');
        tr.innerHTML = `
            <td>
                <input type="text"
                       data-field="concepto"
                       class="form-control form-control-sm"
                       placeholder="Concepto..." />
            </td>
            <td>
                <select data-field="tratamiento" class="form-select form-select-sm">
                    <option value="">— Ninguno —</option>
                    ${opcionesTratamientosHtml}
                </select>
            </td>
            <td>
                <input type="number"
                       data-field="cantidad"
                       class="form-control form-control-sm"
                       value="1"
                       min="1"
                       step="1" />
            </td>
            <td>
                <input type="number"
                       data-field="precio"
                       class="form-control form-control-sm"
                       value="0.00"
                       step="0.01"
                       min="0" />
            </td>
            <td>
                <input type="text"
                       class="form-control form-control-sm subtotal-input text-end"
                       readonly
                       value="0.00" />
            </td>
            <td class="text-end">
                <button type="button"
                        class="btn btn-sm btn-outline-danger btn-remove"
                        title="Eliminar fila">
                    <i class="bi bi-x"></i>
                </button>
            </td>
        `;

        tbody.appendChild(tr);
        bindRowEvents(tr);
        reindexarFilas();
        recalcularTotales();
    }

    btnAgregar?.addEventListener('click', crearFila);
    montoPagadoInput?.addEventListener('input', recalcularTotales);

    form?.addEventListener('submit', () => {
        reindexarFilas();
    });

    crearFila();
})();