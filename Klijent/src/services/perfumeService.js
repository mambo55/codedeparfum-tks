import api from './api';

export const getBrands = async () => {
  try {
    const response = await api.get('/Brands');
    return response.data;
  } catch (error) {
    throw error.response?.data || "Greška pri dohvatanju brendova.";
  }
};

export const getNotes = async () => {
  try {
    const response = await api.get('/Notes');
    return response.data;
  } catch (error) {
    throw error.response?.data || "Greška pri dohvatanju nota.";
  }
};

export const getPerfumes = async (params = {}) => {
  try {
    const response = await api.get('/Perfumes', { params });
    return response.data;
  } catch (error) {
    throw error.response?.data || "Došlo je do greške prilikom dohvatanja parfema.";
  }
};

export const getPerfumeById = async (id) => {
  try {
    const response = await api.get(`/Perfumes/${id}`);
    return response.data;
  } catch (error) {
    console.warn(`API call failed for perfume ${id}, using mock data.`, error);
    return {
      id: parseInt(id),
      name: "Mock Parfem",
      brandName: "Luksuzni Brend",
      description: "Ovo je detaljan opis parfema. Ovaj parfem odiše elegancijom i senzualnošću. Gornje note se otvaraju svežim citrusima, dok srce parfema skriva cvetne tonove jasmina i ruže. Baza je topla i drvenasta, ostavljajući dugotrajan trag.",
      year: 2023,
      averageRating: 4.8,
      imageUrl: null,
      notes: [
        { id: 1, name: "Limun", type: "Gornja" },
        { id: 2, name: "Jasmin", type: "Srednja" },
        { id: 3, name: "Sandalovina", type: "Bazna" }
      ]
    };
  }
};
