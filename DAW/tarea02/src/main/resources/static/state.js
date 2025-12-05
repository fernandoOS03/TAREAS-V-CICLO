//La función mantendra el estado de la aplicación (Currentpage, pageSize,etc) y la logica de navegación

export const state = {
    currentPage: 0, // en que página estamos
    pageSize: 12, //cuantos registros veremos
    totalPages: 0, //total de paginas que existen
    totalElements: 0, //la cantidad de registros que existen en total
}

export function updateState(pageData) {
    state.totalPages = pageData.totalPages;
    state.currentPage = pageData.number;
    state.totalElements = pageData.totalElements;
}

export function goToPage(nroPagina) {
    if (nroPagina >= 0 && nroPagina < state.totalPages) {
        state.currentPage = nroPagina;
        return true; //Indica que la página cambió
    }
    return false;
}

export function nextPage() {
    return goToPage(state.currentPage + 1);
}

export function prevPage() {
    return goToPage(state.currentPage - 1);
}

export function changePageSize(newSize) {
    state.pageSize = parseInt(newSize);
    state.currentPage = 0; //resetear a la primer pagina
}

