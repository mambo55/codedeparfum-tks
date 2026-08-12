import api from './api';

export const createBrand = async (data) => {
  const res = await api.post('/Admin/brands', data);
  return res.data;
};
export const updateBrand = async (id, data) => {
  const res = await api.put(`/Admin/brands/${id}`, data);
  return res.data;
};
export const deleteBrand = async (id) => {
  const res = await api.delete(`/Admin/brands/${id}`);
  return res.data;
};
export const getAllBrands = async () => {
  const res = await api.get('/Brands');
  return res.data;
};

export const createNote = async (data) => {
  const res = await api.post('/Admin/notes', data);
  return res.data;
};
export const updateNote = async (id, data) => {
  const res = await api.put(`/Admin/notes/${id}`, data);
  return res.data;
};
export const deleteNote = async (id) => {
  const res = await api.delete(`/Admin/notes/${id}`);
  return res.data;
};
export const getAllNotes = async () => {
  const res = await api.get('/Notes');
  return res.data;
};

export const createPerfume = async (data) => {
  const res = await api.post('/Admin/perfumes', data);
  return res.data;
};
export const updatePerfume = async (id, data) => {
  const res = await api.put(`/Admin/perfumes/${id}`, data);
  return res.data;
};
export const deletePerfume = async (id) => {
  const res = await api.delete(`/Admin/perfumes/${id}`);
  return res.data;
};

export const getBanRequests = async () => {
  const res = await api.get('/Moderation/ban-requests');
  return res.data;
};
export const resolveBanRequest = async (banRequestId, duration) => {
  const res = await api.post('/Moderation/ban-requests/resolve', { banRequestId, duration });
  return res.data;
};

export const getApprovedSuggestions = async () => {
  const res = await api.get('/Admin/approved-suggestions');
  return res.data;
};

export const createPerfumeFromSuggestion = async (data) => {
  const res = await api.post('/Admin/create-from-suggestion', data);
  return res.data;
};
