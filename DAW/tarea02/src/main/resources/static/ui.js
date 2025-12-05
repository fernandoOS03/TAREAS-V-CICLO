// este archivo maneja la manipulacion del DOM

import { state } from './state.js';

const tableBody = document.getElementById('entitiesTableBody');
const pageInfoElement = document.getElementById('pageInfo');
const entityIdInput = document.getElementById('businessEntityID');

// Elementos de paginación
const btnFirst = document.getElementById('btnFirst');
const btnPrev = document.getElementById('btnPrev');
const btnNext = document.getElementById('btnNext');
const btnLast = document.getElementById('btnLast');


export function renderTable(entities, onEdit, onDelete) {
    tableBody.innerHTML = '';

    if (!entities || entities.length === 0) {
        tableBody.innerHTML = '<tr><td colspan="7" class="text-center py-4 text-text-dark">No hay proveedores registrados.</td></tr>';
        return;
    }

    entities.forEach(entity => {
        const row = tableBody.insertRow();
        row.className = 'hover:bg-border-soft transition duration-100';
        
        // Mapeo EXACTO de los campos
        row.insertCell().textContent = entity.businessEntityID; 
        row.insertCell().textContent = entity.accountNumber;   
        row.insertCell().textContent = entity.name;           
        row.insertCell().textContent = entity.creditRating;   
        row.insertCell().textContent = entity.activeFlag ? 'Sí' : 'No'; 
        
        const date = new Date(entity.modifiedDate);
        row.insertCell().textContent = date.toLocaleDateString() + ' ' + date.toLocaleTimeString(); 

        const actionsCell = row.insertCell();
        actionsCell.className = 'px-4 py-2 whitespace-nowrap text-sm font-medium flex space-x-2';

        const editButton = document.createElement('button');
        editButton.textContent = 'Editar';
        editButton.className = 'text-xs px-2 py-1 bg-accent-blue text-white rounded hover:opacity-80 transition duration-150';
        editButton.onclick = () => onEdit(entity); // Llama al callback de edición
        actionsCell.appendChild(editButton);

        const deleteButton = document.createElement('button');
        deleteButton.textContent = 'Eliminar';
        deleteButton.className = 'text-xs px-2 py-1 bg-error-red text-white rounded hover:opacity-80 transition duration-150';
        deleteButton.onclick = () => onDelete(entity.businessEntityID); // Llama al callback de eliminación
        actionsCell.appendChild(deleteButton);
    });
}

/**
 * Actualiza los controles de paginación y la información de la página.
 */
export function renderPaginationControls() {
    const pageDisplay = state.totalElements > 0 
        ? `Página ${state.currentPage + 1} de ${state.totalPages} (${state.totalElements} Total)`
        : `Página 0 de 0 (0 Total)`;
    
    pageInfoElement.textContent = pageDisplay;

    const hasData = state.totalElements > 0;
    btnFirst.disabled = state.currentPage === 0 || !hasData;
    btnPrev.disabled = state.currentPage === 0 || !hasData;
    btnNext.disabled = state.currentPage === (state.totalPages - 1) || !hasData;
    btnLast.disabled = state.currentPage === (state.totalPages - 1) || !hasData;

    document.getElementById('pageSize').value = state.pageSize;
}


export function loadEntityToForm(entity) {
    document.getElementById('businessEntityID').value = entity.businessEntityID;
    document.getElementById('accountNumber').value = entity.accountNumber;
    document.getElementById('name').value = entity.name;
    document.getElementById('creditRating').value = entity.creditRating;
    document.getElementById('activeFlag').checked = entity.activeFlag;

    const date = new Date(entity.modifiedDate);
    const formattedDate = date.toISOString().slice(0, 16);
    document.getElementById('modifiedDate').value = formattedDate;
}


export function getFormData() {
    const id = entityIdInput.value;
    const modifiedDateISO = document.getElementById('modifiedDate').value; 

    const entityData = {
        accountNumber: document.getElementById('accountNumber').value,
        name: document.getElementById('name').value,
        creditRating: parseInt(document.getElementById('creditRating').value),
        activeFlag: document.getElementById('activeFlag').checked,             
        modifiedDate: modifiedDateISO,
    };
    return { entityData, id };
}

/**
 * Reinicia el formulario.
 */
export function resetForm() {
    document.getElementById('entityForm').reset();
    document.getElementById('businessEntityID').value = '';
}