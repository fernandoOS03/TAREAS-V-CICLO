//Este modulo se encarga unicamente del llamado fetch de mi backend
const API_URL = '/api/proveedor';

export async function getEntities(page, size) {
    const ORDER_POR_CAMPO = 'businessEntityID,asc';
    const url = `${API_URL}?page=${page}&size=${size}&sort=${ORDER_POR_CAMPO}`;

    const response = await fetch(url);
    if (!response.ok) {
        throw new Error(`HTPP error! status : ${response.status}`);
    }
    return response.json();
}

export async function saveOrUpdateEntity(entityData, id) {
    let url = id ? `${API_URL}/${id}` : API_URL;
    let method = id ? 'PUT' : 'POST';

    const response = await fetch(url, {
        method: method,
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(entityData),
    });


    if (!response.ok) {
        const errorText = await response.text();
        throw new Error(`Fallo al guardar (${response.status}) : ${errorText}`);
    }
    return response.json();
}

export async function deleteEntityById(id) {
    const response = await fetch(`${API_URL}/${id}`, { method: 'DELETE' });
    if (response.status !== 204 && response.status !== 200) {
        throw new Error(`Fallo al eliminar: ${response.status}`);
    }
}