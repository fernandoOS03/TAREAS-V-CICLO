//Este archivo solo importra las funciones y las conecta a los eventos del DOM entre si
import { getEntities, saveOrUpdateEntity, deleteEntityById } from "./api.js";
import { state, updateState, goToPage, nextPage, prevPage, changePageSize } from "./state.js";
import { renderTable,renderPaginationControls,loadEntityToForm,  getFormData,resetForm } from "./ui.js";

const entityForm = document.getElementById('entityForm');
const pageSizeSelect = document.getElementById('pageSize');

// ----------------------------------------------------
// 1. LÓGICA PRINCIPAL (Carga y Paginación)
// ----------------------------------------------------

async function loadPage() {
    try {
        const pageData = await getEntities(state.currentPage, state.pageSize);
        updateState(pageData); // Actualiza el estado global (totalPages, currentPage)
        
        // Renderiza la tabla con callbacks para los botones de la tabla
        renderTable(pageData.content, loadEntityToForm, handleDelete); 
        
        renderPaginationControls(); // Actualiza los botones y el texto de paginación
    } catch (error) {
        console.error('Error en la carga principal:', error);
        alert('Fallo al conectar con el servidor o cargar datos.');
    }
}

// ----------------------------------------------------
// 2. MANEJO DE EVENTOS CRUD
// ----------------------------------------------------

// Evento de Guardar (POST/PUT)
entityForm.addEventListener('submit', async (e) => {
    e.preventDefault();

    const { entityData, id } = getFormData();
    
    try {
        await saveOrUpdateEntity(entityData, id);
        
        alert(`Entidad ${id ? 'actualizada' : 'creada'} con éxito.`);
        resetForm();
        
        // Después de la operación, recargamos la página actual
        loadPage(); 
    } catch (error) {
        console.error('Error al guardar/actualizar:', error);
        alert('Hubo un error al guardar o actualizar. Revisa la consola para más detalles.');
    }
});

// Evento de Eliminar (DELETE) - Implementado como callback
async function handleDelete(id) {
    if (confirm(`¿Estás seguro de eliminar la entidad con ID: ${id}?`)) {
        try {
            await deleteEntityById(id);
            alert('Entidad eliminada con éxito.');
            loadPage(); // Recargar
        } catch (error) {
            console.error('Error al eliminar:', error);
            alert('Fallo al eliminar el registro.');
        }
    }
}

// ----------------------------------------------------
// 3. MANEJO DE EVENTOS DE PAGINACIÓN (Conexión de la UI a la Lógica de Estado)
// ----------------------------------------------------

// Conectar botones globales
window.goToPage = (pageNumber) => {
    goToPage(pageNumber) && loadPage();
};

window.nextPage = () => {
    nextPage() && loadPage();
};

window.prevPage = () => {
    prevPage() && loadPage();
};

window.changePageSize = (newSize) => {
    changePageSize(newSize); // La lógica de cambio de estado ya está en state.js
    loadPage();
};

// Conectar el formulario de edición (la función ya está en ui.js, solo la hacemos global)
window.loadEntityToForm = loadEntityToForm;


// Inicializar la aplicación al cargar la página
document.addEventListener('DOMContentLoaded', loadPage);