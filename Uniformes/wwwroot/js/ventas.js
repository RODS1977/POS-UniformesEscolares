// En tu vista o archivo JS separado (wwwroot/js/ventas.js)
async function cargarDetallesVenta(ventaId) {
    try {
        const response = await fetch(`/api/VentasApi/detalles/${ventaId}`);

        if (!response.ok) {
            throw new Error('Error al obtener detalles');
        }

        const detalles = await response.json();
        renderizarDetalles(detalles);
    } catch (error) {
        console.error('Error:', error);
        mostrarError('No se pudieron cargar los detalles');
    }
}

function renderizarDetalles(detalles) {
    const contenedor = document.getElementById('detalles-venta-container');
    contenedor.innerHTML = '';

    if (detalles.length === 0) {
        contenedor.innerHTML = '<p>No hay detalles registrados</p>';
        return;
    }

    const tabla = document.createElement('table');
    tabla.className = 'table table-striped';

    // Crear cabecera
    const thead = document.createElement('thead');
    thead.innerHTML = `
        <tr>
            <th>Producto</th>
            <th>Cantidad</th>
            <th>Precio Unitario</th>
            <th>Subtotal</th>
        </tr>
    `;

    // Crear cuerpo
    const tbody = document.createElement('tbody');
    detalles.forEach(detalle => {
        const tr = document.createElement('tr');
        tr.innerHTML = `
            <td>${detalle.Producto}</td>
            <td>${detalle.Cantidad}</td>
            <td>${formatoMoneda(detalle.PrecioUnitario)}</td>
            <td>${formatoMoneda(detalle.Subtotal)}</td>
        `;
        tbody.appendChild(tr);
    });

    tabla.appendChild(thead);
    tabla.appendChild(tbody);
    contenedor.appendChild(tabla);
}

function formatoMoneda(valor) {
    return new Intl.NumberFormat('es-MX', {
        style: 'currency',
        currency: 'MXN'
    }).format(valor);
}